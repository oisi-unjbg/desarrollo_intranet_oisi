using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ApplicationTermViewModels
{
    public class ManagerViewModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
    }
    public class PdfViewModel<T>
    {
        public string Title { get; set; }
        public string Img { get; set; }
        public List<T> Rows { get; set; }
    }
}
