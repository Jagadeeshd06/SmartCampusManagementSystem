using System;

namespace SmartCampusSystem.Dashboards
{
    public partial class HODDashboard : SecurePage
    {
        public HODDashboard() { RequiredRole = "HOD"; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadAll();
        }

        private void LoadAll()
        {
            gvComplaints.DataSource = ComplaintHelper.GetComplaintsInScope(CurrentDepartmentId);
            gvComplaints.DataBind();

            litPending.Text = ComplaintHelper.GetQueueForStage("HOD", CurrentDepartmentId).Count.ToString();

            var counts = ComplaintHelper.GetStatusCounts(CurrentDepartmentId);
            litSubmitted.Text = counts["Submitted"].ToString();
            litInReview.Text = counts["InReview"].ToString();
            litResolved.Text = counts["Resolved"].ToString();
        }
    }
}
