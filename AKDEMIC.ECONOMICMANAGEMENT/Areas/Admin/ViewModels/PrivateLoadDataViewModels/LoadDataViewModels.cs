using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.PrivateLoadDataViewModels
{
    public class LoadDataViewModels
    {
        public int Option { get; set; }

        [Extensions("xls,xlsx", ErrorMessage = "Debe seleccionar un archivo xls o xlsx")]
        public IFormFile File { get; set; }
    }

    public class AccountingPlanExcel
    {
        public string Name { get; set; }
    }

    public class CurrentAccountExcel
    {
        public string Name { get; set; }
    }

    public class ClassifierExcel
    {
        public string Code { get; set; }
    }

    public class DependencyExcel
    {
        public string Acronym { get; set; }
        public string Name { get; set; }
    }

    public class ConceptExcel
    {
        public string Description { get; set; }
        public string AccountingPlanName { get; set; }
        public string ClassifierCode { get; set; }
        public string CurrentAccountName { get; set; }
        public string DependencyName { get; set; }
    }
}
