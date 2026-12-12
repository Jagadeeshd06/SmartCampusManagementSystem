using System;

namespace SmartCampusSystem
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["FullName"] != null && Session["RoleName"] != null)
            {
                string role = Session["RoleName"].ToString();
                litUserInfo.Text = $"{Server.HtmlEncode(Convert.ToString(Session["FullName"]))} &middot; {AuthHelper.GetRoleDisplayName(role)}";

                lnkManageDept.Visible = (role == "Faculty" || role == "HOD");
                lnkPlacements.Visible = (role == "Student" || role == "Admin" || role == "Principal");
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}
