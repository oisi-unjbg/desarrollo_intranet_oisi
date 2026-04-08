using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class PostulantCardAnswerViewModel
    {
        public Guid Id { get; set; }
        public int SectionId { get; set; }
        public int FieldId { get; set; }

        public Guid PostulantId { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("pdf,docx,doc,dotx,dot", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        public IFormFile DocumentFile { get; set; }
        public string Value { get; set; }
    }
    //public class PostulantCardFile
    //{
    //    [DataType(DataType.Upload)]
    //    [Extensions("pdf,docx,doc,dotx,dot", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
    //    public IFormFile DocumentFile { get; set; }
    //}
}
