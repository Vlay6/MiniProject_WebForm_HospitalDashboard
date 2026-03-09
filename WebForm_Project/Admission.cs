namespace WebForm_Project
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Admission
    {
        public Guid ID { get; set; }

        public Guid PatientID { get; set; }

        public Guid DoctorID { get; set; }

        public DateTimeOffset? AdmissionDate { get; set; }

        [StringLength(50)]
        public string AdmissionType { get; set; }

        [StringLength(50)]
        public string RoomType { get; set; }

        [StringLength(50)]
        public string RoomNumber { get; set; }

        public virtual Doctor Doctor { get; set; }

        public virtual Patient Patient { get; set; }
    }
}
