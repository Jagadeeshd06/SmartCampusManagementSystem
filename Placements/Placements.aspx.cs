using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace SmartCampusSystem.Placements
{
    // Visible to every logged-in role. Admin and Principal can post new
    // drives and remove old ones; everyone else (Students especially) just
    // sees the active list.
    public partial class Placements : SecurePage
    {
        private string connStr = ConfigurationManager.ConnectionStrings["SmartCampusDB"].ConnectionString;
        private bool CanManage => CurrentRole == "Admin" || CurrentRole == "Principal";

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlPostForm.Visible = CanManage;
            if (!IsPostBack) LoadPlacements();
        }

        private void LoadPlacements()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                SELECT PlacementId, CompanyName, RoleTitle, PackageDetails, EligibilityCriteria, DriveDate, Description
                FROM Placements
                WHERE IsActive = 1
                ORDER BY ISNULL(DriveDate, CreatedAt) DESC", conn))
            {
                conn.Open();
                gvPlacements.DataSource = cmd.ExecuteReader();
                gvPlacements.DataBind();
            }

            if (CanManage)
            {
                foreach (GridViewRow row in gvPlacements.Rows)
                {
                    var lnk = row.FindControl("lnkDeactivate") as LinkButton;
                    if (lnk != null) lnk.Visible = true;
                }
            }
        }

        protected void btnPost_Click(object sender, EventArgs e)
        {
            if (!CanManage) return;   // only Admin/Principal may post, even if the form is forged
            if (string.IsNullOrWhiteSpace(txtCompany.Text) || string.IsNullOrWhiteSpace(txtRole.Text))
            {
                litMessage.Text = "<div class='alert alert-danger'>Company and Role are required.</div>";
                return;
            }

            DateTime? driveDate = null;
            DateTime parsed;
            if (DateTime.TryParse(txtDriveDate.Text, out parsed)) driveDate = parsed;

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                INSERT INTO Placements (CompanyName, RoleTitle, PackageDetails, EligibilityCriteria, DriveDate, Description, PostedByUserId, CreatedAt, IsActive)
                VALUES (@Company, @Role, @Package, @Eligibility, @DriveDate, @Description, @PostedBy, GETDATE(), 1)", conn))
            {
                cmd.Parameters.AddWithValue("@Company", txtCompany.Text.Trim());
                cmd.Parameters.AddWithValue("@Role", txtRole.Text.Trim());
                cmd.Parameters.AddWithValue("@Package", string.IsNullOrWhiteSpace(txtPackage.Text) ? (object)DBNull.Value : txtPackage.Text.Trim());
                cmd.Parameters.AddWithValue("@Eligibility", string.IsNullOrWhiteSpace(txtEligibility.Text) ? (object)DBNull.Value : txtEligibility.Text.Trim());
                cmd.Parameters.AddWithValue("@DriveDate", (object)driveDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@PostedBy", CurrentUserId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            litMessage.Text = "<div class='alert alert-success'>Placement drive posted.</div>";
            txtCompany.Text = txtRole.Text = txtPackage.Text = txtEligibility.Text = txtDriveDate.Text = txtDescription.Text = "";
            LoadPlacements();
        }

        protected void gv_Command(object sender, CommandEventArgs e)
        {
            if (!CanManage) return;
            if (e.CommandName == "Deactivate")
            {
                int placementId;
                if (!int.TryParse(e.CommandArgument.ToString(), out placementId)) return;
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("UPDATE Placements SET IsActive = 0 WHERE PlacementId = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", placementId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadPlacements();
            }
        }
    }
}
