using System;
using System.Linq;
using System.Web.UI.WebControls; // Required for GridViewCommandEventArgs
using WebForm_Project;

namespace MiniProject_WebForm_HospitalDashboard
{
    public partial class PatientRegister : System.Web.UI.Page
    {
        private HospitalDatabase db = new HospitalDatabase();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPatientGrid();
            }
        }

        private void LoadPatientGrid()
        {
            gvPatients.DataSource = db.Patients.OrderByDescending(p => p.Name).ToList();
            gvPatients.DataBind();
        }

        // --- Grid View Edit/Delete Listener ---
        protected void gvPatients_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // 1. Get the ID immediately
            Guid patientId = Guid.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "EditAction")
            {
                Patient p = db.Patients.Find(patientId);
                if (p != null)
                {
                    // Populate form logic...
                    hfPatientId.Value = p.ID.ToString();
                    txtName.Text = p.Name;
                    txtIC.Text = p.Identification;
                    ddlGender.SelectedValue = p.Gender;
                    txtDOB.Text = p.DOB.HasValue ? p.DOB.Value.ToString("yyyy-MM-dd") : "";
                    txtAge.Text = p.Age.ToString();
                    txtHeight.Text = p.Height.ToString();
                    txtWeight.Text = p.Weight.ToString();
                    txtPhone.Text = p.PhoneNumber;
                    txtEmail.Text = p.Email;
                    txtAddress.Text = p.Address;
                    txtPostcode.Text = p.Postcode;

                    btnSave.Text = "Update Patient";
                    btnSave.CssClass = "btn btn-primary px-4 py-2";
                    lblMessage.Text = "";
                }
            }
            else if (e.CommandName == "DeleteAction")
            {
                using (var freshDb = new HospitalDatabase())
                {
                        try
                        {
                            // 1. Find the patient in this fresh connection
                            var patientToDelete = freshDb.Patients.Find(patientId);

                            if (patientToDelete != null)
                            {
                                // 2. Explicitly find and kill all related records first
                                // This prevents the "Foreign Key" error from earlier
                                var relatedAppts = freshDb.Appointments.Where(a => a.PatientID == patientId).ToList();
                                var relatedAdms = freshDb.Admissions.Where(a => a.PatientID == patientId).ToList();

                                freshDb.Appointments.RemoveRange(relatedAppts);
                                freshDb.Admissions.RemoveRange(relatedAdms);

                                // 3. Delete the patient
                                freshDb.Patients.Remove(patientToDelete);

                                // 4. THE MOST IMPORTANT PART: Push to SQL
                                freshDb.SaveChanges();

                                // 5. Success UI Update
                                lblMessage.Text = "DELETED PERMANENTLY: Patient and all records removed.";
                                lblMessage.CssClass = "ms-3 text-danger fw-bold";

                                // Clear form if we were editing this person
                                if (hfPatientId.Value == patientId.ToString()) ClearForm();
                            }
                        }
                        catch (Exception ex)
                        {
                            // If it fails, this will tell you EXACTLY why (e.g. permission denied)
                            lblMessage.Text = "SQL Error: " + ex.InnerException?.Message ?? ex.Message;
                            lblMessage.CssClass = "ms-3 text-warning fw-bold";
                        }
                    }

                // 6. Refresh the table with the actual data currently in SQL
                LoadPatientGrid();
            }
        }

        // --- Universal Save/Update Method ---
        protected void btnSave_Click(object sender, EventArgs e)
        {
            // If the Hidden Field is empty, we CREATE a new record
            if (string.IsNullOrEmpty(hfPatientId.Value))
            {
                Patient newPatient = new Patient
                {
                    ID = Guid.NewGuid(),
                    Name = txtName.Text,
                    Identification = txtIC.Text,
                    Gender = ddlGender.SelectedValue,
                    DOB = string.IsNullOrEmpty(txtDOB.Text) ? (DateTimeOffset?)null : DateTimeOffset.Parse(txtDOB.Text),
                    Age = string.IsNullOrEmpty(txtAge.Text) ? (int?)null : int.Parse(txtAge.Text),
                    Height = string.IsNullOrEmpty(txtHeight.Text) ? (int?)null : int.Parse(txtHeight.Text),
                    Weight = string.IsNullOrEmpty(txtWeight.Text) ? (int?)null : int.Parse(txtWeight.Text),
                    PhoneNumber = txtPhone.Text,
                    Email = txtEmail.Text,
                    Address = txtAddress.Text,
                    Postcode = txtPostcode.Text
                };

                db.Patients.Add(newPatient);
                lblMessage.Text = "Patient registered successfully!";
                lblMessage.CssClass = "ms-3 text-success fw-bold";
            }
            else
            {
                // If it has an ID, we UPDATE the existing record
                Guid updateId = Guid.Parse(hfPatientId.Value);
                Patient existingPatient = db.Patients.Find(updateId);

                if (existingPatient != null)
                {
                    existingPatient.Name = txtName.Text;
                    existingPatient.Identification = txtIC.Text;
                    existingPatient.Gender = ddlGender.SelectedValue;
                    existingPatient.DOB = string.IsNullOrEmpty(txtDOB.Text) ? (DateTimeOffset?)null : DateTimeOffset.Parse(txtDOB.Text);
                    existingPatient.Age = string.IsNullOrEmpty(txtAge.Text) ? (int?)null : int.Parse(txtAge.Text);
                    existingPatient.Height = string.IsNullOrEmpty(txtHeight.Text) ? (int?)null : int.Parse(txtHeight.Text);
                    existingPatient.Weight = string.IsNullOrEmpty(txtWeight.Text) ? (int?)null : int.Parse(txtWeight.Text);
                    existingPatient.PhoneNumber = txtPhone.Text;
                    existingPatient.Email = txtEmail.Text;
                    existingPatient.Address = txtAddress.Text;
                    existingPatient.Postcode = txtPostcode.Text;
                }
                lblMessage.Text = "Patient updated successfully!";
                lblMessage.CssClass = "ms-3 text-primary fw-bold";
            }

            db.SaveChanges();
            ClearForm();
            LoadPatientGrid();
        }

        // --- Helper to Reset the Form ---
        private void ClearForm()
        {
            hfPatientId.Value = "";
            txtName.Text = "";
            txtIC.Text = "";
            txtDOB.Text = "";
            txtAge.Text = "";
            txtHeight.Text = "";
            txtWeight.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtPostcode.Text = "";

            // Revert button back to Registration Mode
            btnSave.Text = "Register Patient";
            btnSave.CssClass = "btn btn-success px-4 py-2";
        }
    }
}