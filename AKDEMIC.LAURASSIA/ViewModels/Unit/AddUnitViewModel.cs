using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Extensions;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.ViewModels.Unit
{
    public class AddUnitViewModel
    {
        public Guid? UnitId { get; set; }

        public Guid? ParentUnitId { get; set; }

        public Guid SectionId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MaxLength(100, ErrorMessage = "FieldMaxLength")]
        public String Name { get; set; }

        public String Hyperlink { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public DateTime DateBegin { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public DateTime DateEnd { get; set; }

        public IFormFile File { get; set; }

        public String Type { get; set; }

        public String State { get; set; }

        public AddUnitViewModel()
        {
            DateBegin = DateTime.UtcNow.ToDefaultTimeZone();
            DateEnd = DateTime.UtcNow.ToDefaultTimeZone();
        }
    }
}
