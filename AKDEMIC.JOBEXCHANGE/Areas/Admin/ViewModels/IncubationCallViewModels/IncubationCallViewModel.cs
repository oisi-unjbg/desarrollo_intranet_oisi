using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.IncubationCallViewModels
{
    public class IncubationCallViewModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
        //[DataType(DataType.Upload)]
        //[Extensions("pdf,docx,doc,dotx,dot", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        //public IFormFile DocumentFile { get; set; }
        public IncubationFileWrapper DocumentFile { get; set; }
        public string ArchiveNameDisplay { get; set; }
        public string DocumentFileString { get; set; }
        public bool HasDocument { get; set; }
        public List<Guid> LstDeleteds { get; set; }
    }

    public class IncubationCallListViewModel
    {
        public List<IncubationCallViewModel> IncubationList { get; set; }
    }

    public class IncubationFileWrapper
    {
        [DataType(DataType.Upload)]
        [Extensions("pdf,docx,doc,dotx,dot", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        public IFormFile DocumentFile { get; set; }
    }
}
