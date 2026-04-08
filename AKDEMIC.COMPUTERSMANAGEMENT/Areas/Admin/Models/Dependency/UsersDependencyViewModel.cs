using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models
{
    public class UsersDependencyViewModel
    {
        public String UserId { get; set; }

        [Required]
        public string Names { get; set; }

        [Required]
        public string PaternalSurname { get; set; }

        [Required]
        public string MaternalSurname { get; set; }

        public string IntitutionalEmail { get; set; }
        
        public string PersonalEmail { get; set; }

        public string Phone { get; set; }

        public string DependencyName { get; set; }
    }
}
