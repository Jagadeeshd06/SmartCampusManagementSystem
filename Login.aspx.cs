using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SmartCampusSystem
{
    public partial class Login : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RefreshCaptcha();
                if (Request.QueryString["timeout"] == "1")
                    litError.Text = "<div class='alert alert-warning'>Your session timed out due to inactivity. Please log in again.</div>";
            }
        }

        private void RefreshCaptcha()
        {
            int a, b, answer;
            AuthHelper.GenerateCaptcha(out a, out b, out answer);
            litCaptchaQuestion.Text = $"What is {a} + {b}?";
            Session["CaptchaAnswer"] = answer;
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (Session["CaptchaAnswer"] == null ||
                txtCaptchaAnswer.Text.Trim() != Session["CaptchaAnswer"].ToString())
            {
                litError.Text = "<div class='alert alert-danger'>Incorrect CAPTCHA answer.</div>";
                RefreshCaptcha();
                return;
            }

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            int minutesLeft;
            if (AuthHelper.IsLoginLocked(email, out minutesLeft))
            {
                litError.Text = $"<div class='alert alert-danger'>Too many failed attempts. Try again in {minutesLeft} minute(s).</div>";
                RefreshCaptcha();
                return;
            }

            int userId = 0;
            string storedHash = null, roleName = null, fullName = null;
            bool isActive = false, isTemp = false, found = false;
            int? deptId = null;

            using (var conn = new SqlConnection(connStr))
            {
                string query = @"SELECT u.UserId, u.FullName, u.PasswordHash, u.IsTemporaryPwd, u.IsActive,
                                         u.DepartmentId, r.RoleName
                                  FROM Users u
                                  INNER JOIN Roles r ON u.RoleId = r.RoleId
                                  WHERE u.Email = @Email";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        found = true;
                        isActive = (bool)reader["IsActive"];
                        storedHash = reader["PasswordHash"].ToString();
                        isTemp = (bool)reader["IsTemporaryPwd"];
                        roleName = reader["RoleName"].ToString();
                        fullName = reader["FullName"].ToString();
                        userId = (int)reader["UserId"];
                        deptId = reader["DepartmentId"] as int?;
                    }
                }
            }

            // Same message for "no such user" and "wrong password" so accounts can't be enumerated.
            if (!found || !AuthHelper.VerifyPassword(password, storedHash))
            {
                AuthHelper.RegisterLoginFailure(email);
                litError.Text = "<div class='alert alert-danger'>Invalid email or password.</div>";
                RefreshCaptcha();
                return;
            }

            if (!isActive)
            {
                litError.Text = "<div class='alert alert-danger'>This account is deactivated.</div>";
                RefreshCaptcha();
                return;
            }

            AuthHelper.ResetLoginFailures(email);

            // Upgrade old unsalted SHA-256 hashes to PBKDF2 on successful login.
            if (AuthHelper.NeedsRehash(storedHash))
            {
                using (var conn = new SqlConnection(connStr))
                using (var up = new SqlCommand("UPDATE Users SET PasswordHash = @H WHERE UserId = @Id", conn))
                {
                    up.Parameters.AddWithValue("@H", AuthHelper.HashPassword(password));
                    up.Parameters.AddWithValue("@Id", userId);
                    conn.Open();
                    up.ExecuteNonQuery();
                }
            }

            Session["UserId"] = userId;
            Session["RoleName"] = roleName;
            Session["FullName"] = fullName;
            Session["Email"] = email;
            Session["DepartmentId"] = deptId;

            if (isTemp)
            {
                Response.Redirect("~/ChangePassword.aspx");
                return;
            }
            Response.Redirect(AuthHelper.GetDashboardUrl(roleName));
        }
    }
}
