using System;
using System.Linq;
using System.Web.UI.WebControls;
using WebForm_Project; // Connects to your Data Models

namespace MiniProject_WebForm_HospitalDashboard
{
    public partial class Appointment : System.Web.UI.Page
    {
        private HospitalDatabase db = new HospitalDatabase();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["Offset"] = 0;
                LoadDropdowns();
            }
            BuildCalendarGrid();
        }

        private void LoadDropdowns()
        {
            var patients = db.Patients.OrderBy(p => p.Name).ToList();
            ddlPatient.DataSource = patients;
            ddlPatient.DataTextField = "Name";
            ddlPatient.DataValueField = "ID";
            ddlPatient.DataBind();
            ddlPatient.Items.Insert(0, new ListItem("-- Select Patient --", ""));

            var doctors = db.Doctors.OrderBy(d => d.Name).ToList();
            ddlDoctor.DataSource = doctors;
            ddlDoctor.DataTextField = "Name";
            ddlDoctor.DataValueField = "ID";
            ddlDoctor.DataBind();
            ddlDoctor.Items.Insert(0, new ListItem("-- Select Doctor --", ""));
        }

        private void BuildCalendarGrid()
        {
            tblCalendar.Rows.Clear();

            int offset = (int)(ViewState["Offset"] ?? 0);
            DateTime today = DateTime.Today;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime startOfWeek = today.AddDays(-1 * diff).AddDays(offset * 7);
            DateTime endOfWeek = startOfWeek.AddDays(7);

            lblWeekRange.Text = $"{startOfWeek:MMM d} - {endOfWeek.AddDays(-1):MMM d, yyyy}";

            var appts = db.Appointments.Where(a => a.AppointmentDate >= startOfWeek && a.AppointmentDate < endOfWeek).ToList();
            var patients = db.Patients.ToList();

            TableHeaderRow headerRow = new TableHeaderRow();
            headerRow.Cells.Add(new TableHeaderCell { Text = "Time" });

            for (int d = 0; d < 7; d++)
            {
                headerRow.Cells.Add(new TableHeaderCell { Text = startOfWeek.AddDays(d).ToString("ddd<br>MMM d") });
            }
            tblCalendar.Rows.Add(headerRow);

            for (int hour = 9; hour <= 16; hour++)
            {
                foreach (string min in new[] { "00", "30" })
                {
                    string timeStr = $"{hour:D2}{min}";
                    TableRow row = new TableRow();

                    row.Cells.Add(new TableCell { Text = $"{hour:D2}:{min}", CssClass = "text-center fw-bold text-muted bg-light" });

                    for (int d = 0; d < 7; d++)
                    {
                        DateTime cellDate = startOfWeek.AddDays(d);
                        var existingAppt = appts.FirstOrDefault(a => a.AppointmentDate == cellDate && a.TimeSlot == timeStr);

                        TableCell cell = new TableCell();
                        LinkButton btnSlot = new LinkButton { CssClass = "btn w-100 slot-btn d-block text-center", CausesValidation = false };

                        if (existingAppt != null)
                        {
                            string patName = patients.FirstOrDefault(p => p.ID == existingAppt.PatientID)?.Name ?? "Booked";
                            btnSlot.Text = patName;
                            btnSlot.CssClass += " btn-primary slot-booked";
                            btnSlot.CommandArgument = existingAppt.ID.ToString();
                            btnSlot.CommandName = "EditAppt";
                        }
                        else
                        {
                            btnSlot.Text = "+";
                            btnSlot.CssClass += " slot-free";
                            btnSlot.CommandArgument = $"{cellDate:yyyy-MM-dd}|{timeStr}";
                            btnSlot.CommandName = "BookAppt";
                        }

                        btnSlot.Command += Slot_Command;
                        cell.Controls.Add(btnSlot);
                        row.Cells.Add(cell);
                    }
                    tblCalendar.Rows.Add(row);
                }
            }
        }

        protected void btnPrevWeek_Click(object sender, EventArgs e)
        {
            ViewState["Offset"] = (int)ViewState["Offset"] - 1;
            ResetForm();
        }

        protected void btnNextWeek_Click(object sender, EventArgs e)
        {
            ViewState["Offset"] = (int)ViewState["Offset"] + 1;
            ResetForm();
        }

        protected void Slot_Command(object sender, CommandEventArgs e)
        {
            pnlPlaceholder.Visible = false;
            pnlActionForm.Visible = true;
            lblMessage.Text = "";

            if (e.CommandName == "BookAppt")
            {
                string[] data = e.CommandArgument.ToString().Split('|');
                hfSelectedDate.Value = data[0];
                hfSelectedTime.Value = data[1];
                hfApptID.Value = "";

                lblFormTitle.Text = "Book Appointment";
                lblSelectedDateTime.Text = $"{DateTime.Parse(data[0]):dddd, MMM d, yyyy} at {data[1].Insert(2, ":")}";

                ddlPatient.SelectedIndex = 0;
                ddlDoctor.SelectedIndex = 0;

                btnSave.Text = "Confirm Booking";
                btnDelete.Visible = false;
            }
            else if (e.CommandName == "EditAppt")
            {
                Guid apptId = Guid.Parse(e.CommandArgument.ToString());
                var appt = db.Appointments.Find(apptId);

                if (appt != null)
                {
                    hfApptID.Value = appt.ID.ToString();

                    // FIXED: Safe formatting that handles both DateTime and DateTime? cleanly
                    hfSelectedDate.Value = string.Format("{0:yyyy-MM-dd}", appt.AppointmentDate);
                    hfSelectedTime.Value = appt.TimeSlot;

                    lblFormTitle.Text = "Manage Appointment";
                    lblSelectedDateTime.Text = string.Format("{0:dddd, MMM d, yyyy}", appt.AppointmentDate) + " at " + appt.TimeSlot.Insert(2, ":");

                    ddlPatient.SelectedValue = appt.PatientID.ToString();

                    // FIXED: Safely parsing the required Guid without the ?. operator
                    ddlDoctor.SelectedValue = appt.DoctorID.ToString();

                    btnSave.Text = "Update Booking";
                    btnDelete.Visible = true;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Guid patientId = Guid.Parse(ddlPatient.SelectedValue);

            // FIXED: Parse as standard Guid instead of Guid? to match your SQL DB
            Guid doctorId = Guid.Parse(ddlDoctor.SelectedValue);

            DateTime apptDate = DateTime.Parse(hfSelectedDate.Value);
            string timeSlot = hfSelectedTime.Value;

            Guid? currentApptId = string.IsNullOrEmpty(hfApptID.Value) ? (Guid?)null : Guid.Parse(hfApptID.Value);

            // Validation 1: Doctor Double Booking
            bool doctorOccupied = db.Appointments.Any(a => a.DoctorID == doctorId && a.AppointmentDate == apptDate && a.TimeSlot == timeSlot && a.ID != currentApptId);
            if (doctorOccupied)
            {
                lblMessage.Text = "Booking Failed: This doctor is already booked at this time.";
                lblMessage.CssClass = "text-danger fw-bold";
                return;
            }

            // Validation 2: Patient Double Booking
            bool patientOccupied = db.Appointments.Any(a => a.PatientID == patientId && a.AppointmentDate == apptDate && a.TimeSlot == timeSlot && a.ID != currentApptId);
            if (patientOccupied)
            {
                lblMessage.Text = "Booking Failed: Patient already has an appointment at this time.";
                lblMessage.CssClass = "text-danger fw-bold";
                return;
            }

            if (currentApptId == null)
            {
                // CREATE - Notice the "WebForm_Project." prefix to tell C# we mean the Database Table, not the Web Page!
                var newAppt = new WebForm_Project.Appointment
                {
                    ID = Guid.NewGuid(),
                    PatientID = patientId,
                    DoctorID = doctorId,
                    AppointmentDate = apptDate,
                    TimeSlot = timeSlot
                };
                db.Appointments.Add(newAppt);
            }
            else
            {
                // UPDATE
                var existingAppt = db.Appointments.Find(currentApptId);
                if (existingAppt != null)
                {
                    existingAppt.PatientID = patientId;
                    existingAppt.DoctorID = doctorId;
                }
            }

            db.SaveChanges();
            ResetForm();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Guid apptId = Guid.Parse(hfApptID.Value);
            var appt = db.Appointments.Find(apptId);

            if (appt != null)
            {
                db.Appointments.Remove(appt);
                db.SaveChanges();
            }
            ResetForm();
        }

        protected void btnCancelForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            pnlActionForm.Visible = false;
            pnlPlaceholder.Visible = true;
            lblMessage.Text = "";
            hfApptID.Value = "";
            BuildCalendarGrid();
        }
    }
}