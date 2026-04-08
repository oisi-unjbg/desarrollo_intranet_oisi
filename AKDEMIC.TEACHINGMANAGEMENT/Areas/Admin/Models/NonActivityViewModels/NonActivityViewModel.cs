using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.NonActivityViewModels
{
    public class NonActivityViewModel
    {
        public Guid Id { get; set; }
        public Guid ResolutionId { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public decimal MinHours { get; set; }
        public decimal MaxHours { get; set; }
        
        public bool CompleteWholeHours { get; set; }

        public IFormFile ResolutionFile { get; set; }
        
        public string Number { get; set; }

        public string IssueDate { get; set; }

        public string ResolutionPath { get; set; }
    }
}
