using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ambulance.Model
{
    public class Municipality
    {
        [Key]
        public int IdentificationNumber { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public List<Patient> Patients { get; set; } = new List<Patient>();
        public List<MedicalFacility> MedicalFacilities { get; set; } = new List<MedicalFacility>();
    }
}
