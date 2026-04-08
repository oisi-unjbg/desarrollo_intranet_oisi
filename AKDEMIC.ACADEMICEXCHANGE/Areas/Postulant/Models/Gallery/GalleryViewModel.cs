using System;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Gallery
{
    public class ItemGalleryViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public Guid ScholarshipId { get; set; }
    }
}
