using System;

namespace SmartCampusSystem.Dashboards
{
    public partial class FacultyDashboard : SecurePage
    {
        public FacultyDashboard() { RequiredRole = "Faculty"; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadAll();
        }

        private void LoadAll()
        {
            gvComplaints.DataSource = ComplaintHelper.GetComplaintsInScope(CurrentDepartmentId);
            gvComplaints.DataBind();

            litPending.Text = ComplaintHelper.GetQueueForStage("DeptInCharge", CurrentDepartmentId).Count.ToString();

            var counts = ComplaintHelper.GetStatusCounts(CurrentDepartmentId);
            litDeptOpen.Text = (counts["Submitted"] + counts["InReview"]).ToString();
            litDeptResolved.Text = counts["Resolved"].ToString();
        }
    }
}
