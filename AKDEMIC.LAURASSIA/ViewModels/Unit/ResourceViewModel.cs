using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.ViewModels.Unit
{
    public class ResourceViewModel
    {
        public Guid? Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid SectionId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Activity { get; set; }
        public byte Type { get; set; }
        public byte Integration { get; set; }
        public string Url { get; set; }
        //public IFormFile File { get; set; }
        public string Start { get; set; }
        public string GoogleId { get; set; }
        public string Hangout { get; set; }
        public Guid? ClassId { get; set; }
        public int? Minutes { get; set; }
    }
}
