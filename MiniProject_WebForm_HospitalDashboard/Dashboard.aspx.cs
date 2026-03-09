using System;
using System.Linq;
using WebForm_Project; // Connects to your Data Access Layer!

namespace MiniProject_WebForm_HospitalDashboard
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Set the Welcome Message
            if (Session["User"] != null)
            {
                lblUsername.Text = Session["User"].ToString();
            }

            // 2. Load the counters only on the first page visit
            if (!IsPostBack)
            {
                LoadDashboardStats();
            }
        }

        private void LoadDashboardStats()
        {
            // Open a quick connection to the database
            using (var db = new HospitalDatabase())
            {
                // .Count() literally counts the number of rows in the SQL table
                int patientCount = db.Patients.Count();
                int admissionCount = db.Admissions.Count();
                int appointmentCount = db.Appointments.Count();

                // Inject the numbers into your HTML labels
                lblPatientCount.Text = patientCount.ToString();
                lblAdmissionCount.Text = admissionCount.ToString();
                lblAppointmentCount.Text = appointmentCount.ToString();
            }
        }
    }
}