using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TermInformViewModels
{
    public class AddInformTermSolicitudeViewModel
    {
        public Guid? Id { get; set; }
        public String Start { get; set; }
        public String End { get; set; }
        public int Type { get; set; }

        public Guid SectionId { get; set; }
    }
}
