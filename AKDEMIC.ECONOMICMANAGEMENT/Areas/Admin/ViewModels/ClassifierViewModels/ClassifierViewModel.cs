using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ClassifierViewModels
{
    public class ClassifierViewModel
    {
        public Guid Id { get; set; }
        public Guid ParentId { get; set; }

        [MaxLength(50)]
        public string Code { get; set; }

        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
    }
}
