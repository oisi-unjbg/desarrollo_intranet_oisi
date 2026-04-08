using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.FinancialStatementViewModels
{
    public class FileViewModel
    {
        public Guid Id { get; set; }
        [Display(Name = "Nombre del archivo")]
        public string Name { get; set; }

        public IFormFile File { get; set; }
        public bool IsLink { get; set; }
        public string Url { get; set; }
    }
}
