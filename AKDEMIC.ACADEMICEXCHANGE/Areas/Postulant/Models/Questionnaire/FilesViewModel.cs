using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Questionnaire
{
    public class FilesViewModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public FormFileWrapper File { get; set; }
        public byte? ToDo { get; set; }
    }

    public class FormFileWrapper
    {
        public IFormFile FileWrapper { get; set; }
    }
}
