using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.FinancialExecutionViewModels
{
    public class DetailViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public IFormFile File { get; set; }
        public bool IsLink { get; set; }
        public string Url { get; set; }
    }
}
