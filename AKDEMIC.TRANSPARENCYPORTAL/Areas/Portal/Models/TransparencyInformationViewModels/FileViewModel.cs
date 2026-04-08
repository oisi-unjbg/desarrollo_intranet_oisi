using System;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.TransparencyInformationViewModels
{
    public class FileViewModel
    {
        public Guid Id { get; set; }

        public string FileName { get; set; }

        public string Url { get; set; }
        public bool IsLink { get; set; }
    }
}
