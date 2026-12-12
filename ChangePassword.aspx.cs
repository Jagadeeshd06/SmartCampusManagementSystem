using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SmartCampusSystem
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) Response.Redirect("~/Login.aspx");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int userId = (int)Session["UserId"];
            string newHash = AuthHelper.HashPassword(txtNewPassword.Text);

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "UPDATE Users SET PasswordHash = @Hash, IsTemporaryPwd = 0 WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@Hash", newHash);
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            Response.Redirect(AuthHelper.GetDashboardUrl(Session["RoleName"].ToString()));
        }
    }
}
