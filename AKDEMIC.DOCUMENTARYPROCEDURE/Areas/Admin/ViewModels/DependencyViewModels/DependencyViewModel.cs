using AKDEMIC.CORE.Overrides;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.DependencyViewModels
{
    public class DependencyViewModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Acronym { get; set; }
        public string Signature { get; set; }

        public byte DependencyType { get; set; }
        public Guid? SuperiorDependencyId { get; set; }
        public Guid? FacultyId { get; set; }
        public Guid? CareerId { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.IMAGES)]
        public IFormFile SignatureFile { get; set; }
    }
}
