using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.UserProcedureSearchViewModels
{
    public class UserProcedureSearchViewModel
    {
        public Dictionary<string, string> UserExternalProcedureStatusValues { get; set; }
        public Dictionary<string, string> UserProcedureStatusValues { get; set; }
        public Dictionary<string, string> UserInternalProcedureStatusValues { get; set; }
    }
}
