using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ambulance.Model
{
    public class Visit
    {
        [Key]
        public int IdentificationNumber { get; set; }

        public DateTime VisitDate { get; set; }

        public int PatientIdentificationNumber { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorIdentificationNumber { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int MedicalFacilityIdentificationNumber { get; set; }
        public MedicalFacility MedicalFacility { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string VisitType { get; set; } = string.Empty; // Первичное, Повторное, Экстренное, Профилактическое

        [MaxLength(300)]
        public string PatientComplaints { get; set; } = string.Empty;

        public List<DiagnosisRecord> DiagnosisRecords { get; set; } = new List<DiagnosisRecord>();
    }
}
