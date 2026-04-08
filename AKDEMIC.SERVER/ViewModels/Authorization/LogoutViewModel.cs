using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AKDEMIC.SERVER.ViewModels.Authorization
{
    public class LogoutViewModel
    {
        [BindNever]
        public string RequestId { get; set; }

        public string ApplicationImage { get; set; }
    }
}
