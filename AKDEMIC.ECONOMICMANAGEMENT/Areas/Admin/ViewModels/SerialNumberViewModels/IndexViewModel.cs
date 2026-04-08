using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.SerialNumberViewModels
{
    public class IndexViewModel : SerialNumberViewModel
    {
        public SelectList DocumentTypes { get; set; }
    }
}
