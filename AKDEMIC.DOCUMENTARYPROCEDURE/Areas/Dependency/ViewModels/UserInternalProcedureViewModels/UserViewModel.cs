using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserInternalProcedureViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }

        [NotMapped]
        public string FullName { get; set; }
    }
}
