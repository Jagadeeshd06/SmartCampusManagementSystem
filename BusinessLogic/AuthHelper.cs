using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Web.SessionState;

namespace SmartCampusSystem
{
    public enum OtpResult { Ok, Wrong, Expired, TooManyAttempts, Missing }

    /// <summary>
    /// Password hashing, OTP handling, login throttling and role-based
    /// dashboard redirect logic.
    /// </summary>
    public static class AuthHelper
    {
        // ---------- Password hashing (PBKDF2 + per-user salt) ----------
        // Format: PBKDF2$<iterations>$<base64 salt>$<base64 hash>
        // Old accounts that still hold a plain SHA-256 hex hash keep working
        // and are upgraded to PBKDF2 automatically the next time they log in.

        private const string HashPrefix = "PBKDF2";
        private const int Iterations = 100000;
        private const int SaltBytes = 16;
        private const int HashBytes = 32;

        public static string HashPassword(string plainPassword)
        {
            byte[] salt = new byte[SaltBytes];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            byte[] hash = Pbkdf2(plainPassword, salt, Iterations, HashBytes);
            return HashPrefix + "$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string plainPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || plainPassword == null) return false;

            if (storedHash.StartsWith(HashPrefix + "$", StringComparison.Ordinal))
            {
                string[] parts = storedHash.Split('$');
                if (parts.Length != 4) return false;
                int iterations;
                if (!int.TryParse(parts[1], out iterations) || iterations < 1) return false;
                byte[] salt, expected;
                try
                {
                    salt = Convert.FromBase64String(parts[2]);
                    expected = Convert.FromBase64String(parts[3]);
                }
                catch (FormatException) { return false; }
                byte[] actual = Pbkdf2(plainPassword, salt, iterations, expected.Length);
                return ConstantTimeEquals(actual, expected);
            }

            // Legacy unsalted SHA-256 hash.
            return ConstantTimeEquals(
                Encoding.UTF8.GetBytes(LegacySha256(plainPassword)),
                Encoding.UTF8.GetBytes(storedHash.ToLowerInvariant()));
        }

        /// <summary>True when the stored hash is the old SHA-256 format and should be upgraded.</summary>
        public static bool NeedsRehash(string storedHash)
        {
            return string.IsNullOrEmpty(storedHash) || !storedHash.StartsWith(HashPrefix + "$", StringComparison.Ordinal);
        }

        private static byte[] Pbkdf2(string password, byte[] salt, int iterations, int length)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return kdf.GetBytes(length);
        }

        private static string LegacySha256(string plainPassword)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainPassword));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static bool ConstantTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        // ---------- Role routing ----------

        public static string GetDashboardUrl(string roleName)
        {
            switch (roleName)
            {
                case "Student": return "~/Dashboards/StudentDashboard.aspx";
                case "Faculty": return "~/Dashboards/FacultyDashboard.aspx";
                case "HOD": return "~/Dashboards/HODDashboard.aspx";
                case "Principal": return "~/Dashboards/PrincipalDashboard.aspx";
                case "CE": return "~/Dashboards/CEDashboard.aspx";
                case "Admin": return "~/Dashboards/AdminDashboard.aspx";
                default: return "~/Login.aspx";
            }
        }

        /// <summary>
        /// Friendly label for a RoleName value - shown in the nav bar and
        /// dashboard headers. The underlying RoleName in the database stays
        /// short (e.g. "Faculty", "CE") so existing accounts/queries aren't
        /// affected; only the display text changes here.
        /// </summary>
        public static string GetRoleDisplayName(string roleName)
        {
            switch (roleName)
            {
                case "Faculty": return "Department In-charge";
                case "CE": return "Chief Executor";
                default: return roleName;
            }
        }

        // ---------- Randomness ----------

        /// <summary>Cryptographically secure random integer in [minInclusive, maxExclusive).</summary>
        public static int RandomInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) throw new ArgumentOutOfRangeException("maxExclusive");
            uint range = (uint)(maxExclusive - minInclusive);
            uint limit = uint.MaxValue - (uint.MaxValue % range);
            byte[] buf = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                uint value;
                do
                {
                    rng.GetBytes(buf);
                    value = BitConverter.ToUInt32(buf, 0);
                } while (value >= limit);
                return (int)(minInclusive + (value % range));
            }
        }

        public static void GenerateCaptcha(out int a, out int b, out int answer)
        {
            a = RandomInt(1, 20);
            b = RandomInt(1, 20);
            answer = a + b;
        }

        // ---------- OTP (6 digits, 10-minute expiry, max 5 attempts) ----------

        private const int OtpMinutesValid = 10;
        private const int OtpMaxAttempts = 5;

        public static string GenerateOtp()
        {
            return RandomInt(0, 1000000).ToString("D6");
        }

        /// <summary>Stores an OTP in session together with its expiry and a fresh attempt counter.</summary>
        public static void StoreOtp(HttpSessionState session, string key, string otp)
        {
            session[key + "_Otp"] = otp;
            session[key + "_OtpExpiry"] = DateTime.UtcNow.AddMinutes(OtpMinutesValid);
            session[key + "_OtpAttempts"] = 0;
        }

        public static OtpResult CheckOtp(HttpSessionState session, string key, string input)
        {
            string stored = session[key + "_Otp"] as string;
            if (stored == null) return OtpResult.Missing;

            object expiry = session[key + "_OtpExpiry"];
            if (expiry is DateTime && DateTime.UtcNow > (DateTime)expiry)
            {
                ClearOtp(session, key);
                return OtpResult.Expired;
            }

            int attempts = session[key + "_OtpAttempts"] is int ? (int)session[key + "_OtpAttempts"] : 0;
            if (attempts >= OtpMaxAttempts)
            {
                ClearOtp(session, key);
                return OtpResult.TooManyAttempts;
            }

            bool ok = ConstantTimeEquals(
                Encoding.UTF8.GetBytes(stored),
                Encoding.UTF8.GetBytes((input ?? "").Trim()));
            if (ok) return OtpResult.Ok;

            session[key + "_OtpAttempts"] = attempts + 1;
            return OtpResult.Wrong;
        }

        public static void ClearOtp(HttpSessionState session, string key)
        {
            session.Remove(key + "_Otp");
            session.Remove(key + "_OtpExpiry");
            session.Remove(key + "_OtpAttempts");
        }

        public static string OtpMessage(OtpResult r)
        {
            switch (r)
            {
                case OtpResult.Wrong: return "Incorrect code. Please try again.";
                case OtpResult.Expired: return "This code has expired. Please request a new one.";
                case OtpResult.TooManyAttempts: return "Too many incorrect attempts. Please request a new code.";
                default: return "No active code. Please request a new one.";
            }
        }

        /// <summary>
        /// Sends an OTP email via the Gmail SMTP settings in Web.config /
        /// secrets.config. Shared by Register.aspx and ForgotPassword.aspx.
        /// </summary>
        public static void SendOtpEmail(string toEmail, string otp, string subject, string bodyPrefix)
        {
            var smtpHost = System.Configuration.ConfigurationManager.AppSettings["SmtpHost"];
            var smtpPort = int.Parse(System.Configuration.ConfigurationManager.AppSettings["SmtpPort"]);
            var smtpUser = System.Configuration.ConfigurationManager.AppSettings["SmtpUser"];
            var smtpPass = System.Configuration.ConfigurationManager.AppSettings["SmtpAppPassword"];

            using (var client = new System.Net.Mail.SmtpClient(smtpHost, smtpPort))
            {
                client.EnableSsl = true;
                client.Credentials = new System.Net.NetworkCredential(smtpUser, smtpPass);
                var mail = new System.Net.Mail.MailMessage(smtpUser, toEmail, subject,
                    $"{bodyPrefix} Your code is: {otp}. It expires in {OtpMinutesValid} minutes.");
                client.Send(mail);
            }
        }

        // ---------- Login throttling (5 failures => 10-minute lock per email) ----------

        private class Attempt { public int Failures; public DateTime LockedUntil; }
        private static readonly ConcurrentDictionary<string, Attempt> LoginAttempts =
            new ConcurrentDictionary<string, Attempt>();
        private const int MaxLoginFailures = 5;
        private const int LockoutMinutes = 10;

        public static bool IsLoginLocked(string email, out int minutesLeft)
        {
            minutesLeft = 0;
            Attempt a;
            if (LoginAttempts.TryGetValue(Normalize(email), out a) && a.LockedUntil > DateTime.UtcNow)
            {
                minutesLeft = (int)Math.Ceiling((a.LockedUntil - DateTime.UtcNow).TotalMinutes);
                return true;
            }
            return false;
        }

        public static void RegisterLoginFailure(string email)
        {
            if (LoginAttempts.Count > 10000) LoginAttempts.Clear();   // memory safety valve
            var a = LoginAttempts.GetOrAdd(Normalize(email), _ => new Attempt());
            lock (a)
            {
                if (a.LockedUntil != default(DateTime) && a.LockedUntil <= DateTime.UtcNow)
                {
                    a.Failures = 0;
                    a.LockedUntil = default(DateTime);
                }
                a.Failures++;
                if (a.Failures >= MaxLoginFailures)
                    a.LockedUntil = DateTime.UtcNow.AddMinutes(LockoutMinutes);
            }
        }

        public static void ResetLoginFailures(string email)
        {
            Attempt removed;
            LoginAttempts.TryRemove(Normalize(email), out removed);
        }

        private static string Normalize(string email)
        {
            return (email ?? "").Trim().ToLowerInvariant();
        }
    }
}
