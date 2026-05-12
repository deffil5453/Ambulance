using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ambulance.Model
{
    public class Disease
    {
        [Key]
        [MaxLength(10)]
        public string InternationalClassificationCode { get; set; } = string.Empty; // Формат МКБ-10, например J06.9

        [Required]
        [MaxLength(250)]
        public string OfficialName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string DiseaseCategory { get; set; } = string.Empty; // Болезни органов дыхания, Кровообращения и т.д.

        public List<DiagnosisRecord> DiagnosisRecords { get; set; } = new List<DiagnosisRecord>();
    }
}
