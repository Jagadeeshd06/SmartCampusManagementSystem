using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SmartCampusSystem
{
    // Self-registration is scoped to Students only.
    // Faculty/HOD/Principal/CE/Admin accounts are created by Admin from AdminDashboard.
    //
    // Registration now requires email verification before the account is
    // actually created: submitting the form doesn't write to the database
    // yet — it stashes the entered details in Session, emails a one-time
    // code, and only creates the Users/Students rows once that code is
    // verified. This stops someone from registering with an email address
    // they don't actually own.
    public partial class Register : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadDepartments();
        }

        private void LoadDepartments()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT DepartmentId, DepartmentName FROM Departments ORDER BY DepartmentName", conn))
            {
                conn.Open();
                ddlDepartment.DataSource = cmd.ExecuteReader();
                ddlDepartment.DataBind();
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail.Text.Trim();

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                if ((int)cmd.ExecuteScalar() > 0)
                {
                    litMessage.Text = "<div class='alert alert-danger'>An account with this email already exists.</div>";
                    return;
                }
            }

            // Stash the form values — nothing is written to Users/Students yet.
            Session["PendingReg_FullName"] = txtFullName.Text.Trim();
            Session["PendingReg_Email"] = email;
            Session["PendingReg_RollNumber"] = txtRollNumber.Text.Trim();
            Session["PendingReg_DeptId"] = int.Parse(ddlDepartment.SelectedValue);
            Session["PendingReg_Year"] = int.Parse(ddlYear.SelectedValue);
            Session["PendingReg_PasswordHash"] = AuthHelper.HashPassword(txtPassword.Text);

            SendVerificationCode(email);
        }

        private void SendVerificationCode(string email)
        {
            string otp = AuthHelper.GenerateOtp();
            AuthHelper.StoreOtp(Session, "PendingReg", otp);

            try
            {
                AuthHelper.SendOtpEmail(email, otp, "Smart Campus - Verify Your Email",
                    "Thanks for registering with Smart Campus.");
                litVerifyEmail.Text = email;
                pnlForm.Visible = false;
                pnlVerify.Visible = true;
            }
            catch (Exception)
            {
                litMessage.Text = "<div class='alert alert-danger'>Could not send verification email. Check SMTP settings in Web.config.</div>";
            }
        }

        protected void lnkResendOtp_Click(object sender, EventArgs e)
        {
            if (Session["PendingReg_Email"] == null)
            {
                // Session expired between steps — send them back to start over.
                pnlVerify.Visible = false;
                pnlForm.Visible = true;
                litMessage.Text = "<div class='alert alert-warning'>Your session expired — please fill in the form again.</div>";
                return;
            }
            // 30-second cooldown so the resend link can't be used to spam an inbox.
            if (Session["PendingReg_LastSend"] is DateTime &&
                (DateTime.UtcNow - (DateTime)Session["PendingReg_LastSend"]).TotalSeconds < 30)
            {
                litVerifyMessage.Text = "<div class='alert alert-warning'>Please wait a few seconds before requesting another code.</div>";
                return;
            }
            Session["PendingReg_LastSend"] = DateTime.UtcNow;
            SendVerificationCode(Session["PendingReg_Email"].ToString());
            litVerifyMessage.Text = "<div class='alert alert-success'>A new code was sent.</div>";
        }

        protected void btnVerifyOtp_Click(object sender, EventArgs e)
        {
            OtpResult result = AuthHelper.CheckOtp(Session, "PendingReg", txtOtp.Text);
            if (result == OtpResult.Missing)
            {
                pnlVerify.Visible = false;
                pnlForm.Visible = true;
                litMessage.Text = "<div class='alert alert-warning'>Your session expired — please fill in the form again.</div>";
                return;
            }
            if (result != OtpResult.Ok)
            {
                litVerifyMessage.Text = "<div class='alert alert-danger'>" + AuthHelper.OtpMessage(result) + "</div>";
                return;
            }

            CreateVerifiedAccount();
        }

        private void CreateVerifiedAccount()
        {
            string fullName = Session["PendingReg_FullName"].ToString();
            string email = Session["PendingReg_Email"].ToString();
            string rollNumber = Session["PendingReg_RollNumber"].ToString();
            int deptId = (int)Session["PendingReg_DeptId"];
            int year = (int)Session["PendingReg_Year"];
            string passwordHash = Session["PendingReg_PasswordHash"].ToString();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    // Re-check uniqueness — time has passed since the first check,
                    // and someone else could have registered the same email meanwhile.
                    var existing = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", conn, tx);
                    existing.Parameters.AddWithValue("@Email", email);
                    if ((int)existing.ExecuteScalar() > 0)
                    {
                        tx.Rollback();
                        litVerifyMessage.Text = "<div class='alert alert-danger'>An account with this email was just created. Please log in instead.</div>";
                        return;
                    }

                    var insertUser = new SqlCommand(@"
                        INSERT INTO Users (FullName, Email, PasswordHash, RoleId, DepartmentId, IsTemporaryPwd, IsActive)
                        OUTPUT INSERTED.UserId
                        VALUES (@FullName, @Email, @Hash, (SELECT RoleId FROM Roles WHERE RoleName = 'Student'), @DeptId, 0, 1)", conn, tx);
                    insertUser.Parameters.AddWithValue("@FullName", fullName);
                    insertUser.Parameters.AddWithValue("@Email", email);
                    insertUser.Parameters.AddWithValue("@Hash", passwordHash);
                    insertUser.Parameters.AddWithValue("@DeptId", deptId);
                    int userId = (int)insertUser.ExecuteScalar();

                    var insertStudent = new SqlCommand(@"
                        INSERT INTO Students (UserId, RollNumber, Year)
                        VALUES (@UserId, @RollNumber, @Year)", conn, tx);
                    insertStudent.Parameters.AddWithValue("@UserId", userId);
                    insertStudent.Parameters.AddWithValue("@RollNumber", rollNumber);
                    insertStudent.Parameters.AddWithValue("@Year", year);
                    insertStudent.ExecuteNonQuery();

                    tx.Commit();
                }
            }

            Session.Remove("PendingReg_FullName");
            Session.Remove("PendingReg_Email");
            Session.Remove("PendingReg_RollNumber");
            Session.Remove("PendingReg_DeptId");
            Session.Remove("PendingReg_Year");
            Session.Remove("PendingReg_PasswordHash");
            AuthHelper.ClearOtp(Session, "PendingReg");

            pnlVerify.Visible = false;
            pnlSuccess.Visible = true;
        }
    }
}
