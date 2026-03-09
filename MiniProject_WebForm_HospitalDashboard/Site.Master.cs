using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProject_WebForm_HospitalDashboard
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // If the Session is empty, it means they never logged in. Kick them out!
            if (Session["User"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // Wipe the session memory clean and kick them to the login screen
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}