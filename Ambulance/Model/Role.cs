using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ambulance.Model
{
    public class Role
    {
        [Key]
        public int IdentificationNumber { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; } = string.Empty; // "Администратор", "Пользователь"

        public List<User> Users { get; set; } = new List<User>();
    }
}
