using System.Collections.Generic;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.TransparencyInformationViewModels
{
    public class TransparencyInformationViewModel
    {
        public string Title { get; set; }

        public string Content { get; set; }
        public bool WithHyperlink { get; set; }
        public string Hyperlink { get; set; }

        public List<FileViewModel> Files { get; set; }
    }
}
