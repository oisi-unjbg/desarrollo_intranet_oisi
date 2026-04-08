using System;

namespace AKDEMIC.ADMISSION.Areas.Teacher.ViewModels.AssistanceViewModels
{
    public class PostulantViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Picture { get; set; }

        public string Career { get; set; }

        public string Document { get; set; }

        public bool Attended { get; set; }
    }
}
