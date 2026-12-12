using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SmartCampusSystem.Dashboards
{
    public partial class AdminDashboard : SecurePage
    {
        public AdminDashboard() { RequiredRole = "Admin"; }

        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                LoadUsers();
                LoadComplaints();
                LoadStats();
            }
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

        private void LoadUsers()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                SELECT u.UserId, u.FullName, u.Email, r.RoleName, d.DepartmentName, u.IsActive
                FROM Users u
                INNER JOIN Roles r ON u.RoleId = r.RoleId
                LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId
                ORDER BY u.CreatedAt DESC", conn))
            {
                conn.Open();
                gvUsers.DataSource = cmd.ExecuteReader();
                gvUsers.DataBind();
            }
        }

        protected void gvUsers_Command(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            if (e.CommandName != "ToggleActive") return;

            int targetUserId = int.Parse(e.CommandArgument.ToString());
            if (targetUserId == CurrentUserId)
            {
                litMessage.Text = "<div class='alert alert-danger'>You can't deactivate your own account.</div>";
                return;
            }

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "UPDATE Users SET IsActive = 1 - IsActive WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", targetUserId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadUsers();
        }

        private void LoadComplaints()
        {
            gvComplaints.DataSource = ComplaintHelper.GetComplaintsInScope(null);
            gvComplaints.DataBind();
        }

        private void LoadStats()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Users", conn))
            {
                conn.Open();
                litTotalUsers.Text = cmd.ExecuteScalar().ToString();
            }
            var counts = ComplaintHelper.GetStatusCounts(null);
            litAwaitingVerification.Text = ComplaintHelper.GetQueueForStage("Admin", null).Count.ToString();
            litInReview.Text = counts["InReview"].ToString();
            litResolved.Text = counts["Resolved"].ToString();
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string tempPassword = Guid.NewGuid().ToString("N").Substring(0, 10);
            string hash = AuthHelper.HashPassword(tempPassword);

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                INSERT INTO Users (FullName, Email, PasswordHash, RoleId, DepartmentId, IsTemporaryPwd, IsActive)
                VALUES (@FullName, @Email, @Hash,
                        (SELECT RoleId FROM Roles WHERE RoleName = @RoleName),
                        @DeptId, 1, 1)", conn))
            {
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Hash", hash);
                cmd.Parameters.AddWithValue("@RoleName", ddlRole.SelectedValue);
                object deptValue = string.IsNullOrEmpty(ddlDepartment.SelectedValue)
                    ? (object)DBNull.Value
                    : int.Parse(ddlDepartment.SelectedValue);
                cmd.Parameters.AddWithValue("@DeptId", deptValue);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            litMessage.Text = $"<div class='alert alert-success'>Account created. Temporary password: <b>{tempPassword}</b> " +
                               "(share this with the user securely - they'll be forced to change it on first login).</div>";
            LoadUsers();
            LoadStats();
        }
    }
}
