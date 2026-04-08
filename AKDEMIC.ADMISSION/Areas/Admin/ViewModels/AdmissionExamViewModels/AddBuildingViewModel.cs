using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels
{
    public class AddBuildingViewModel
    {
        public Guid BuildingId { get; set; }

        public int Vacancies { get; set; }

        public List<Guid> Careers { get; set; }
    }
}
