using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels
{
    public class AdmissionExamSubjectAreaViewModel
    {
        public Guid Id { get; set; }
        public Guid AdmissionExamId { get; set; }
        public Guid AdmissionSubjectAreaId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Questions { get; set; }
    }
}
