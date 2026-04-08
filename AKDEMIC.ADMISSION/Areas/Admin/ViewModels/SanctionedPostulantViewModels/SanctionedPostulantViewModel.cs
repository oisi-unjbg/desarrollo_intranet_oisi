using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.SanctionedPostulantViewModels
{
    public class SanctionedPostulantViewModel
    {
        public Guid? Id { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Name { get; set; }
        public string DNI { get; set; }
        public Guid? ApplicationTermId { get; set; }
        public string Reason { get; set; }
    }
}
