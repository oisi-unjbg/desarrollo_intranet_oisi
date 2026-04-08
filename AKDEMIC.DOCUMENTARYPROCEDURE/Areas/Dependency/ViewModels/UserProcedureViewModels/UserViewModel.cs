using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }

        [NotMapped]
        public string FullName { get; set; }
        [NotMapped]
        public string FullNameCode { get; set; }
        [NotMapped]
        public int Type { get; set; }
        [NotMapped]
        public string Phone { get; set; }
        [NotMapped]
        public string Email { get; set; }
        [NotMapped]
        public string Dni { get; set; }
        [NotMapped]
        public string DepartmentAcademic { get; set; }
        [NotMapped]
        public string Faculty { get; set; }
        [NotMapped]
        public string Career { get; set; }
        public string Username { get; set; }
        [NotMapped]
        public string Dependency { get; set; }
    }
}
