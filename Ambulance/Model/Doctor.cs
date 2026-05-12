using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ambulance.Model
{
    public class Doctor
    {
        [Key]
        public int IdentificationNumber { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string MiddleName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Specialty { get; set; } = string.Empty; // Терапевт, Хирург, Педиатр и т.д.

        public int MedicalFacilityIdentificationNumber { get; set; }
        public MedicalFacility MedicalFacility { get; set; } = null!;

        public List<Visit> Visits { get; set; } = new List<Visit>();
    }
}
