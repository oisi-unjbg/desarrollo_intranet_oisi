using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.SessionRecordViewModels
{
    public class FileViewModel
    {
        //El id hace referencia al SessionRecordId
        public Guid Id { get; set; }
        [Display(Name = "Nombre del archivo")]
        public string Name { get; set; }
        public string Date { get; set; }
        public IFormFile File { get; set; }
        public bool IsLink { get; set; }
        public string Url { get; set; }
        public Guid? FacultyId { get; set; }
    }

    public class SessionRecordFileViewModel
    {
        public Guid Id { get; set; }
        //public Guid SessionRecordId { get; set; }
        [Display(Name = "Nombre del archivo")]
        public string Name { get; set; }
        public string Date { get; set; }
        public IFormFile File { get; set; }
        public bool IsLink { get; set; }
        public string Url { get; set; }
        public Guid? FacultyId { get; set; }
    }
}
