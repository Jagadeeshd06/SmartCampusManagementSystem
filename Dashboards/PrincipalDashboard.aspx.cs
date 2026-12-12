using System;

namespace SmartCampusSystem.Dashboards
{
    public partial class PrincipalDashboard : SecurePage
    {
        public PrincipalDashboard() { RequiredRole = "Principal"; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadAll();
        }

        private void LoadAll()
        {
            gvComplaints.DataSource = ComplaintHelper.GetComplaintsInScope(null);
            gvComplaints.DataBind();

            litPending.Text = ComplaintHelper.GetQueueForStage("Principal", null).Count.ToString();

            var counts = ComplaintHelper.GetStatusCounts(null);
            litSubmitted.Text = counts["Submitted"].ToString();
            litInReview.Text = counts["InReview"].ToString();
            litResolved.Text = counts["Resolved"].ToString();
        }
    }
}
