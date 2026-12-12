using System;

namespace SmartCampusSystem.Complaints
{
    // Shared "Show Description" / "Show Tracking" view for every role.
    // Which action panel (if any) is visible depends on the viewer's role
    // and the complaint's current stage.
    public partial class ComplaintDetails : SecurePage
    {
        private int complaintId;
        private ComplaintRow complaint;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out complaintId))
            {
                Response.Redirect(AuthHelper.GetDashboardUrl(CurrentRole));
                return;
            }

            complaint = ComplaintHelper.GetComplaintById(complaintId);
            if (complaint == null)
            {
                Response.Redirect(AuthHelper.GetDashboardUrl(CurrentRole));
                return;
            }

            // Students can only open their own complaints. Faculty/HOD are checked
            // against department when deciding whether to show the action panel;
            // Principal/CE/Admin can view any complaint (matches their dashboard scope).
            if (CurrentRole == "Student" && complaint.UserId != CurrentUserId)
            {
                Response.Redirect(AuthHelper.GetDashboardUrl(CurrentRole));
                return;
            }

            if (!IsPostBack)
            {
                BindDescription();
                BindTracking();
                BindActionPanel();
            }
        }

        private static string H(object value)
        {
            return System.Web.HttpUtility.HtmlEncode(Convert.ToString(value) ?? "");
        }

        private void BindDescription()
        {
            // Everything a user typed is HTML-encoded before it reaches the page.
            litHeader.Text = $"<strong>{H(complaint.Title)}</strong><br/>" +
                              $"<span class='text-muted small'>{H(complaint.CategoryName)} &middot; {H(complaint.DepartmentName ?? "-")} &middot; " +
                              $"{H(complaint.Building)} {H(complaint.Room)} &middot; Priority: {H(complaint.Priority)}</span><br/>" +
                              $"<span class='badge bg-secondary mt-1'>{H(complaint.Status)}</span> " +
                              $"<span class='text-muted small'>Submitted by {H(complaint.SubmittedByName)} on {complaint.CreatedAt:d MMM yyyy}</span>";
            litDescription.Text = string.IsNullOrEmpty(complaint.Description)
                ? "<em>No description provided.</em>"
                : H(complaint.Description).Replace("\r\n", "<br/>").Replace("\n", "<br/>");

            if (!string.IsNullOrEmpty(complaint.PhotoUrl))
            {
                imgPhoto.ImageUrl = complaint.PhotoUrl;
                imgPhoto.Visible = true;
            }
            if (!string.IsNullOrEmpty(complaint.WorkProofUrl))
            {
                litWorkProofLabel.Text = "<strong>Completed work photo:</strong>";
                litWorkProofLabel.Visible = true;
                imgWorkProof.ImageUrl = complaint.WorkProofUrl;
                imgWorkProof.Visible = true;
            }
        }

        private void BindTracking()
        {
            rptTimeline.DataSource = ComplaintHelper.GetStageHistory(complaintId);
            rptTimeline.DataBind();
        }

        private enum AllowedAction { None, AdvanceReject, CEUpload, AdminVerify, Rate }

        /// <summary>
        /// Decides what the current user may do with this complaint right now.
        /// Used both to decide which panel to show AND re-checked inside every
        /// button handler, so a forged postback can't skip a stage or role.
        /// </summary>
        private AllowedAction GetAllowedAction()
        {
            bool sameDept = CurrentDepartmentId.HasValue && complaint.DepartmentId.HasValue
                             && CurrentDepartmentId.Value == complaint.DepartmentId.Value;

            if (CurrentRole == "Faculty" && complaint.Stage == "DeptInCharge" && sameDept) return AllowedAction.AdvanceReject;
            if (CurrentRole == "HOD" && complaint.Stage == "HOD" && sameDept) return AllowedAction.AdvanceReject;
            if (CurrentRole == "Principal" && complaint.Stage == "Principal") return AllowedAction.AdvanceReject;
            if (CurrentRole == "CE" && complaint.Stage == "CE") return AllowedAction.CEUpload;
            if (CurrentRole == "Admin" && complaint.Stage == "Admin") return AllowedAction.AdminVerify;
            if (CurrentRole == "Student" && complaint.UserId == CurrentUserId
                && complaint.Status == "Resolved" && complaint.Rating == null) return AllowedAction.Rate;
            return AllowedAction.None;
        }

        private bool Require(AllowedAction expected)
        {
            if (GetAllowedAction() == expected) return true;
            Response.Redirect(Request.RawUrl);   // stale page or tampered request: just reload
            return false;
        }

        private void BindActionPanel()
        {
            switch (GetAllowedAction())
            {
                case AllowedAction.AdvanceReject:
                    pnlAdvanceReject.Visible = true;
                    btnAdvance.Text = CurrentRole == "Faculty" ? "Forward to HOD"
                                    : CurrentRole == "HOD" ? "Forward to Principal"
                                    : "Forward to Chief Executor";
                    break;
                case AllowedAction.CEUpload: pnlCEUpload.Visible = true; break;
                case AllowedAction.AdminVerify: pnlAdminVerify.Visible = true; break;
                case AllowedAction.Rate: pnlRate.Visible = true; break;
                default:
                    litActionMessage.Text = "<p class='text-muted mb-0'>No action needed from you at this stage.</p>";
                    break;
            }
        }

        protected void btnAdvance_Click(object sender, EventArgs e)
        {
            if (!Require(AllowedAction.AdvanceReject)) return;
            ComplaintHelper.AdvanceStage(complaintId, complaint.Stage, CurrentUserId, txtRemarks.Text.Trim());
            Response.Redirect(Request.RawUrl);
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            if (!Require(AllowedAction.AdvanceReject)) return;
            ComplaintHelper.RejectComplaint(complaintId, CurrentUserId, txtRemarks.Text.Trim());
            Response.Redirect(Request.RawUrl);
        }

        protected void btnUploadAndForward_Click(object sender, EventArgs e)
        {
            if (!Require(AllowedAction.CEUpload)) return;

            string error;
            string workProofUrl = UploadHelper.SaveImage(fuWorkProof.PostedFile, Server, out error);
            if (workProofUrl == null)
            {
                litActionMessage.Text = "<div class='alert alert-danger'>" + H(error) + "</div>";
                return;
            }
            ComplaintHelper.UploadWorkProofAndAdvance(complaintId, workProofUrl, CurrentUserId, txtCERemarks.Text.Trim());
            Response.Redirect(Request.RawUrl);
        }

        protected void btnVerifyComplete_Click(object sender, EventArgs e)
        {
            if (!Require(AllowedAction.AdminVerify)) return;
            ComplaintHelper.VerifyAndComplete(complaintId, CurrentUserId, txtAdminRemarks.Text.Trim());
            Response.Redirect(Request.RawUrl);
        }

        protected void btnRate_Click(object sender, EventArgs e)
        {
            if (!Require(AllowedAction.Rate)) return;
            int rating;
            if (int.TryParse(ddlRating.SelectedValue, out rating) && rating >= 1 && rating <= 5)
            {
                ComplaintHelper.RateComplaint(complaintId, CurrentUserId, rating);
                Response.Redirect(Request.RawUrl);
            }
        }
    }
}
