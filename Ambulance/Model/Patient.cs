using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ambulance.Model
{
    public class Patient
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

        public DateTime DateOfBirth { get; set; }

        [Required]
        [MaxLength(1)]
        public string Gender { get; set; } = "М"; // М или Ж

        [MaxLength(20)]
        public string HealthInsurancePolicyNumber { get; set; } = string.Empty;

        public int MunicipalityIdentificationNumber { get; set; }
        public Municipality Municipality { get; set; } = null!;

        public List<Visit> Visits { get; set; } = new List<Visit>();
    }
}
