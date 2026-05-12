using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ambulance.Model
{
    public class MedicalFacility
    {
        [Key]
        public int IdentificationNumber { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string FacilityType { get; set; } = string.Empty; // Поликлиника, Стационар, ФАП, Амбулатория

        public int MunicipalityIdentificationNumber { get; set; }
        public Municipality Municipality { get; set; } = null!;

        public List<Doctor> Doctors { get; set; } = new List<Doctor>();
        public List<Visit> Visits { get; set; } = new List<Visit>();
    }
}
