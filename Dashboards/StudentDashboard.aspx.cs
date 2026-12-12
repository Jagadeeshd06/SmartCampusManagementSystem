using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SmartCampusSystem.Dashboards
{
    public partial class StudentDashboard : SecurePage
    {
        public StudentDashboard() { RequiredRole = "Student"; }

        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
                LoadComplaints();
                LoadNotifications();
            }
        }

        private void LoadStats()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "SELECT AttendancePct, CGPA FROM Students WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", CurrentUserId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        litAttendance.Text = reader["AttendancePct"] == DBNull.Value ? "-" : reader["AttendancePct"] + "%";
                        litCgpa.Text = reader["CGPA"] == DBNull.Value ? "-" : reader["CGPA"].ToString();
                    }
                }
            }

            var all = ComplaintHelper.GetComplaintsForStudent(CurrentUserId);
            int open = 0, resolved = 0;
            foreach (var c in all)
            {
                if (c.Status == "Resolved") resolved++;
                else if (c.Status != "Rejected") open++;
            }
            litOpenComplaints.Text = open.ToString();
            litResolved.Text = resolved.ToString();
        }

        private void LoadComplaints()
        {
            gvComplaints.DataSource = ComplaintHelper.GetComplaintsForStudent(CurrentUserId);
            gvComplaints.DataBind();
        }

        private void LoadNotifications()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "SELECT TOP 10 Message, CreatedAt FROM Notifications WHERE UserId = @UserId ORDER BY CreatedAt DESC", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", CurrentUserId);
                conn.Open();
                rptNotifications.DataSource = cmd.ExecuteReader();
                rptNotifications.DataBind();
            }
        }

        protected void lnkRate_Command(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            var row = (System.Web.UI.WebControls.GridViewRow)((System.Web.UI.WebControls.LinkButton)sender).NamingContainer;
            var ddl = (System.Web.UI.WebControls.DropDownList)row.FindControl("ddlRating");
            if (!string.IsNullOrEmpty(ddl.SelectedValue))
            {
                int complaintId = int.Parse(e.CommandArgument.ToString());
                ComplaintHelper.RateComplaint(complaintId, CurrentUserId, int.Parse(ddl.SelectedValue));
                LoadComplaints();
            }
        }
    }
}
