using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ambulance.Model
{
    public class DiagnosisRecord
    {
        [Key]
        public int IdentificationNumber { get; set; }

        public int VisitIdentificationNumber { get; set; }
        public Visit Visit { get; set; } = null!;

        [MaxLength(10)]
        public string DiseaseInternationalClassificationCode { get; set; } = string.Empty;
        public Disease Disease { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string DiagnosisType { get; set; } = string.Empty; // Основной, Сопутствующий, Осложнение

        public bool IsFirstTimeDetected { get; set; } // Впервые установленный диагноз или нет
    }
}
