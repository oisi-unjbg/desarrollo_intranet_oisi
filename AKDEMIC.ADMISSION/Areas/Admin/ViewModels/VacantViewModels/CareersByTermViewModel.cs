using System;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.VacantViewModels
{
    public class CareersByTermViewModel
    {
        public Guid Id { get; set; }
        public string Career { get; set; }
        public int Total { get; set; }
        public int Status { get; set; }
    }
}
