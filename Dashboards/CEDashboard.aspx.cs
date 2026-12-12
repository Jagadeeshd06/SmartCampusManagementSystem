using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SmartCampusSystem.Dashboards
{
    // The Chief Executor (CE) tracks the process end to end and gives final
    // operational approval: once the Principal signs off, the CE oversees the
    // actual work getting done, uploads a photo as proof, and forwards to
    // Admin for final verification. (Renamed from "Civil Engineer" - CE
    // stands for Chief Executor and isn't limited to civil/infrastructure work.)
    public partial class CEDashboard : SecurePage
    {
        public CEDashboard() { RequiredRole = "CE"; }

        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadAll();
        }

        private void LoadAll()
        {
            gvComplaints.DataSource = ComplaintHelper.GetComplaintsInScope(null);
            gvComplaints.DataBind();

            litPending.Text = ComplaintHelper.GetQueueForStage("CE", null).Count.ToString();

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Complaints WHERE Status = 'Resolved' AND MONTH(ResolvedAt) = MONTH(GETDATE()) AND YEAR(ResolvedAt) = YEAR(GETDATE())", conn))
            {
                conn.Open();
                litClosedMonth.Text = cmd.ExecuteScalar().ToString();
            }

            var counts = ComplaintHelper.GetStatusCounts(null);
            litResolved.Text = counts["Resolved"].ToString();
        }
    }
}
