using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Gallery
{
    public class GalleryViewModel
    {
        public Guid ScholarshipId { get; set; }
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "URL Video")]
        public string VideoUrl { get; set; }

        //[Required(ErrorMessage = "{0} requerido")]
        [Display(Name = "Imágen")]
        public IFormFile File { get; set; }
        public string UrlFile { get; set; }
    }
    public class ItemGalleryViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public Guid ScholarshipId { get; set; }
    }
}
