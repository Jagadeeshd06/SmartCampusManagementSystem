using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SmartCampusSystem
{
    // OTP-over-SMTP password reset (10-minute expiry, 5 attempts, no account enumeration).
    public partial class ForgotPassword : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSendOtp_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            bool exists;

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                exists = (int)cmd.ExecuteScalar() > 0;
            }

            // Same response whether or not the account exists, so this page
            // can't be used to find out which emails are registered.
            if (exists)
            {
                string otp = AuthHelper.GenerateOtp();
                AuthHelper.StoreOtp(Session, "Reset", otp);
                Session["ResetEmail"] = email;

                try
                {
                    AuthHelper.SendOtpEmail(email, otp, "Smart Campus - Password Reset OTP", "You requested a password reset.");
                }
                catch (Exception)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Could not send email. Check SMTP settings in Web.config / secrets.config.</div>";
                    return;
                }
            }

            litMessage.Text = "<div class='alert alert-success'>If that email is registered, a code has been sent to it.</div>";
            pnlEmail.Visible = false;
            pnlReset.Visible = true;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            OtpResult result = AuthHelper.CheckOtp(Session, "Reset", txtOtp.Text);
            if (result != OtpResult.Ok || Session["ResetEmail"] == null)
            {
                litMessage.Text = "<div class='alert alert-danger'>" + AuthHelper.OtpMessage(result == OtpResult.Ok ? OtpResult.Missing : result) + "</div>";
                return;
            }

            if (txtNewPassword.Text.Length < 8)
            {
                litMessage.Text = "<div class='alert alert-danger'>Password must be at least 8 characters.</div>";
                return;
            }

            string email = Session["ResetEmail"].ToString();
            string newHash = AuthHelper.HashPassword(txtNewPassword.Text);

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("UPDATE Users SET PasswordHash = @Hash WHERE Email = @Email", conn))
            {
                cmd.Parameters.AddWithValue("@Hash", newHash);
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            AuthHelper.ClearOtp(Session, "Reset");
            Session.Remove("ResetEmail");
            litMessage.Text = "<div class='alert alert-success'>Password updated. You can log in now.</div>";
            pnlReset.Visible = false;
        }
    }
}
