using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.RequirementViewModel
{
    public class ExecuteObservationViewModel
    {
        public Guid UserRequirementId { get; set; }
        public byte Type { get; set; }
        public string Description { get; set; }
        public string DaysTerm { get; set; }
        public string EndDatetime { get; set; }
        public string EndDatetimeSet { get; set; }
        public IFormFile File { get; set; }
        public string UrlPdf { get; set; }
    }
}
