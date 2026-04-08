using System;
using System.Collections.Generic;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.DigitalDocumentViewModel
{
    public class IndexViewModel
    {
        public Guid? Id { get; set; }

        public string Title { get; set; }
        public int Year { get; set; }
        public int Type { get; set; }
        public int Class { get; set; }
        public string NResolution { get; set; }

        public IFormFile File { get; set; }
        public IFormFile Resolution { get; set; }

        public Guid CareerId { get; set; }

        public int TypeCreate { get; set; }
        public int ClassCreate { get; set; }

        public int TypeEdit { get; set; }
        public int ClassEdit { get; set; }

        public Dictionary<int, string> ListTypeCreate { get; set; } = ConstantHelpers.DIGITAL_DOCUMENTS.TYPES.VALUES;
        public Dictionary<int, string> ListTypeEdit { get; set; } = ConstantHelpers.DIGITAL_DOCUMENTS.TYPES.VALUES;
        public Dictionary<int, string> ListClassesCreate { get; set; } = ConstantHelpers.DIGITAL_DOCUMENTS.CLASS.VALUES;
        public Dictionary<int, string> ListClassesEdit { get; set; } = ConstantHelpers.DIGITAL_DOCUMENTS.CLASS.VALUES;

    }
}