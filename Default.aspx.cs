using System;

namespace SmartCampusSystem
{
    // Landing point for the bare site URL (e.g. https://smartcampus.yourcollege.edu/).
    // Sends logged-in users straight to their dashboard, everyone else to Login.
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null && Session["RoleName"] != null)
                Response.Redirect(AuthHelper.GetDashboardUrl(Session["RoleName"].ToString()));
            else
                Response.Redirect("~/Login.aspx");
        }
    }
}
