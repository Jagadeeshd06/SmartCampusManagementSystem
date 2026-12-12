using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SmartCampusSystem.Complaints
{
    public partial class NewComplaint : SecurePage
    {
        public NewComplaint() { RequiredRole = "Student"; }

        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadCategories();
        }

        private void LoadCategories()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT CategoryId, CategoryName FROM ComplaintCategory ORDER BY CategoryName", conn))
            {
                conn.Open();
                ddlCategory.DataSource = cmd.ExecuteReader();
                ddlCategory.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string photoUrl = null;
            if (fuPhoto.HasFile)
            {
                string error;
                photoUrl = UploadHelper.SaveImage(fuPhoto.PostedFile, Server, out error);
                if (photoUrl == null)
                {
                    litMessage.Text = "<div class='alert alert-danger'>" + Server.HtmlEncode(error) + "</div>";
                    return;
                }
            }

            ComplaintHelper.CreateComplaint(
                CurrentUserId,
                int.Parse(ddlCategory.SelectedValue),
                CurrentDepartmentId,
                txtTitle.Text.Trim(),
                txtDescription.Text.Trim(),
                txtBuilding.Text.Trim(),
                txtRoom.Text.Trim(),
                ddlPriority.SelectedValue,
                photoUrl);

            Response.Redirect("~/Dashboards/StudentDashboard.aspx");
        }
    }
}
