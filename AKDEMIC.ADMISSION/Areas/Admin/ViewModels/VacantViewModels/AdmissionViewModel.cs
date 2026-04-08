using AKDEMIC.ENTITIES.Models.Admission;
using System;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VacantViewModels
{
    public class AdmissionViewModel
    {
        public Guid Id { get; set; }
        public AdmissionType AdmissionType { get; set; }
        public Guid AdmissionTypeId { get; set; }
        public Guid CareerTermId { get; set; }
        public string Name { get; set; }
        public int Number { get; set; }
    }
}
