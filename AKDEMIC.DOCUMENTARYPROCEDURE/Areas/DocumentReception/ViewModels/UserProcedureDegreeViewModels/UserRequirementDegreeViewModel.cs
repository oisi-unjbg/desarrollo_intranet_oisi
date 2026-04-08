using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureDegreeViewModels
{
    public class UserRequirementDegreeViewModel
    {
        public Guid Id { get; set; }
        public Guid UserProcedureDegreeId { get; set; }
        public Guid DegreeRequirementId { get; set; }
        public IFormFile File { get; set; } 
    } 
}
