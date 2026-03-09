namespace WebForm_Project
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Appointment
    {
        public Guid ID { get; set; }

        public Guid PatientID { get; set; }

        public Guid DoctorID { get; set; }

        [Column(TypeName = "date")]
        public DateTime? AppointmentDate { get; set; }

        [StringLength(50)]
        public string TimeSlot { get; set; }

        public virtual Doctor Doctor { get; set; }

        public virtual Patient Patient { get; set; }
    }
}
