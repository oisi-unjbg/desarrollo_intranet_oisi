using AKDEMIC.PREUNIVERSITARY.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Teacher.ViewModels.PreuniversitaryAssistanceViewModels
{
    public class PreuniversitaryUserGroupViewModel
    {
        public string Name { get; set; }

        public string UserName { get; set; }

        public string Dni { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public Guid Id { get; set; }

        //public bool IsAbsent { get; set; }
        public byte Status { get; set; }
    }
}
