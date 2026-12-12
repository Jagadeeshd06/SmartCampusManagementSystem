using System;
using System.Web.UI;

namespace SmartCampusSystem
{
    /// <summary>
    /// Base page for anything behind login. Every Dashboard/Complaints page
    /// inherits this instead of System.Web.UI.Page. Checks Session for a
    /// logged-in user and (optionally) that they hold the right role.
    /// </summary>
    public class SecurePage : Page
    {
        protected int CurrentUserId;
        protected string CurrentRole;
        protected int? CurrentDepartmentId;

        // Set this in the derived page's constructor to lock a dashboard to one role,
        // e.g. RequiredRole = "Student"; leave null to just require "any logged-in user".
        protected string RequiredRole = null;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Session["UserId"] == null || Session["RoleName"] == null)
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            CurrentUserId = (int)Session["UserId"];
            CurrentRole = Session["RoleName"].ToString();
            CurrentDepartmentId = Session["DepartmentId"] as int?;

            if (RequiredRole != null && CurrentRole != RequiredRole)
            {
                Response.Redirect(AuthHelper.GetDashboardUrl(CurrentRole), true);
            }
        }
    }
}
