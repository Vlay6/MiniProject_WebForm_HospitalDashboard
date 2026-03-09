using System;
using System.Linq;
using WebForm_Project;

namespace MiniProject_WebForm_HospitalDashboard
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // If they are already logged in, skip the login page and send them to the dashboard
            if (Session["User"] != null)
            {
                Response.Redirect("Dashboard.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            using (var db = new HospitalDatabase())
            {
                // NOTE: If your Login.cs properties are named differently (e.g., Email instead of Username),
                // just change u.Username and u.Password to perfectly match your database column names!
                var user = db.Logins.FirstOrDefault(u => u.Username == txtUsername.Text && u.Password == txtPassword.Text);

                if (user != null)
                {
                    // Credentials match! Save the user info into a Session variable.
                    Session["User"] = user.Username;

                    // Redirect to the main dashboard
                    Response.Redirect("Dashboard.aspx");
                }
                else
                {
                    // Credentials failed
                    lblMessage.Text = "Invalid username or password.";
                }
            }
        }
    }
}