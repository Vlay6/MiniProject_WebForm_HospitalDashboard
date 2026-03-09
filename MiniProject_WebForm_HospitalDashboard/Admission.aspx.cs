using System;
using System.Linq;
using System.Web.UI.WebControls;
using WebForm_Project;

namespace MiniProject_WebForm_HospitalDashboard
{
    public partial class Admission : System.Web.UI.Page
    {
        private HospitalDatabase db = new HospitalDatabase();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                LoadGrid();
            }
        }

        private void LoadDropdowns()
        {
            // Load Patients
            var patients = db.Patients.OrderBy(p => p.Name).ToList();
            ddlPatient.DataSource = patients;
            ddlPatient.DataTextField = "Name";
            ddlPatient.DataValueField = "ID";
            ddlPatient.DataBind();
            ddlPatient.Items.Insert(0, new ListItem("-- Select a Patient --", ""));

            // Load Doctors
            var doctors = db.Doctors.OrderBy(d => d.Name).ToList();
            ddlDoctor.DataSource = doctors;
            ddlDoctor.DataTextField = "Name";
            ddlDoctor.DataValueField = "ID";
            ddlDoctor.DataBind();
            ddlDoctor.Items.Insert(0, new ListItem("-- Select a Doctor --", ""));
        }

        private void LoadGrid()
        {
            // We use LINQ to join the tables so the GridView gets actual names instead of IDs
            var admissions = (from a in db.Admissions
                              join p in db.Patients on a.PatientID equals p.ID
                              join d in db.Doctors on a.DoctorID equals d.ID
                              select new
                              {
                                  a.ID,
                                  a.AdmissionDate,
                                  PatientName = p.Name,
                                  DoctorName = d.Name,
                                  a.AdmissionType,
                                  a.RoomType,
                                  a.RoomNumber
                              }).OrderByDescending(x => x.AdmissionDate).ToList();

            gvAdmissions.DataSource = admissions;
            gvAdmissions.DataBind();
        }

        // --- DYNAMIC UI HANDLERS ---

        protected void ddlAdmissionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Show room section only for Inpatients
            if (ddlAdmissionType.SelectedValue == "Inpatient")
            {
                pnlRoomSection.Visible = true;
            }
            else
            {
                pnlRoomSection.Visible = false;
                ddlRoomType.SelectedIndex = 0;
                ddlRoomNumber.Items.Clear();
                ddlRoomNumber.Items.Insert(0, new ListItem("-- Choose a Room --", ""));
            }
        }

        protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Replaces your old JS loop with clean C#
            ddlRoomNumber.Items.Clear();
            ddlRoomNumber.Items.Add(new ListItem("-- Choose a Room --", ""));

            string selectedType = ddlRoomType.SelectedValue;
            int roomCount = 0;

            if (selectedType == "ICU") roomCount = 20;
            else if (selectedType == "General") roomCount = 50;
            else if (selectedType == "VIP") roomCount = 30;

            for (int i = 1; i <= roomCount; i++)
            {
                ddlRoomNumber.Items.Add(new ListItem($"{selectedType} {i}", $"{selectedType} {i}"));
            }
        }

        // --- CRUD OPERATIONS ---

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string roomType = null;
            string roomNum = null;

            if (ddlAdmissionType.SelectedValue == "Inpatient")
            {
                roomType = ddlRoomType.SelectedValue;
                roomNum = ddlRoomNumber.SelectedValue;

                // Validation: Check for duplicate room
                Guid? excludeId = string.IsNullOrEmpty(hfAdmissionId.Value) ? (Guid?)null : Guid.Parse(hfAdmissionId.Value);
                bool isOccupied = db.Admissions.Any(a => a.RoomNumber == roomNum && a.ID != excludeId);

                if (isOccupied)
                {
                    lblMessage.Text = $"Error: Room {roomNum} is already occupied!";
                    lblMessage.CssClass = "ms-3 text-danger fw-bold";
                    return;
                }
            }

            if (string.IsNullOrEmpty(hfAdmissionId.Value))
            {
                // CREATE NEW
                var newAdm = new WebForm_Project.Admission
                {
                    ID = Guid.NewGuid(),
                    PatientID = Guid.Parse(ddlPatient.SelectedValue),
                    DoctorID = Guid.Parse(ddlDoctor.SelectedValue),
                    AdmissionDate = DateTime.Parse(txtAdmissionDate.Text),
                    AdmissionType = ddlAdmissionType.SelectedValue,
                    RoomType = roomType,
                    RoomNumber = roomNum
                };
                db.Admissions.Add(newAdm);
                lblMessage.Text = "Admission scheduled successfully!";
            }
            else
            {
                // UPDATE EXISTING
                Guid editId = Guid.Parse(hfAdmissionId.Value);
                var existingAdm = db.Admissions.Find(editId);

                if (existingAdm != null)
                {
                    existingAdm.PatientID = Guid.Parse(ddlPatient.SelectedValue);
                    existingAdm.DoctorID = Guid.Parse(ddlDoctor.SelectedValue);
                    existingAdm.AdmissionDate = DateTime.Parse(txtAdmissionDate.Text);
                    existingAdm.AdmissionType = ddlAdmissionType.SelectedValue;
                    existingAdm.RoomType = roomType;
                    existingAdm.RoomNumber = roomNum;
                }
                lblMessage.Text = "Admission updated successfully!";
            }

            lblMessage.CssClass = "ms-3 text-success fw-bold";
            db.SaveChanges();
            ClearForm();
            LoadGrid();
        }

        protected void gvAdmissions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Guid admId = Guid.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "EditAction")
            {
                var adm = db.Admissions.Find(admId);
                if (adm != null)
                {
                    hfAdmissionId.Value = adm.ID.ToString();
                    ddlPatient.SelectedValue = adm.PatientID.ToString();
                    ddlDoctor.SelectedValue = adm.DoctorID.ToString();
                    txtAdmissionDate.Text = adm.AdmissionDate?.ToString("yyyy-MM-dd");
                    ddlAdmissionType.SelectedValue = adm.AdmissionType;

                    // Manually trigger the UI toggles
                    ddlAdmissionType_SelectedIndexChanged(null, null);

                    if (adm.AdmissionType == "Inpatient")
                    {
                        ddlRoomType.SelectedValue = adm.RoomType;
                        ddlRoomType_SelectedIndexChanged(null, null);
                        ddlRoomNumber.SelectedValue = adm.RoomNumber;
                    }

                    btnSave.Text = "Update Admission";
                    btnSave.CssClass = "btn btn-primary px-4 py-2";
                    lblMessage.Text = "";
                }
            }
            else if (e.CommandName == "DeleteAction")
            {
                var adm = db.Admissions.Find(admId);
                if (adm != null)
                {
                    db.Admissions.Remove(adm);
                    db.SaveChanges();

                    LoadGrid();
                    lblMessage.Text = "Record deleted successfully.";
                    lblMessage.CssClass = "ms-3 text-danger fw-bold";
                    if (hfAdmissionId.Value == admId.ToString()) ClearForm();
                }
            }
        }

        private void ClearForm()
        {
            hfAdmissionId.Value = "";
            ddlPatient.SelectedIndex = 0;
            ddlDoctor.SelectedIndex = 0;
            txtAdmissionDate.Text = "";
            ddlAdmissionType.SelectedIndex = 0;

            pnlRoomSection.Visible = false;
            ddlRoomType.SelectedIndex = 0;
            ddlRoomNumber.Items.Clear();

            btnSave.Text = "Schedule Admission";
            btnSave.CssClass = "btn btn-success px-4 py-2";
        }
    }
}