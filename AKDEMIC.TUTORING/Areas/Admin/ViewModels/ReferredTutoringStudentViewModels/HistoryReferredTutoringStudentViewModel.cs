using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.ReferredTutoringStudentViewModels
{
    public class HistoryReferredTutoringStudentViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Horario de Sesión")]
        public string Session { get; set; }

        [Display(Name = "Referido por")]
        public string NameAttend { get; set; }

        [Display(Name = "Referido el")]
        public DateTime? SendTime { get; set; }

        [Display(Name = "Referido a")]
        public string SupportOfficeName { get; set; }

        [Display(Name = "Observación")]
        public string Observation { get; set; }

        [Display(Name = "Problemas")]
        public string Problems { get; set; }
    }
}
