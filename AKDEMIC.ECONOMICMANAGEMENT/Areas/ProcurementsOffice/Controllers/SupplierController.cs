using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT+","+CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("ProcurementsOffice")]
    [Route("oficinaadquisicion/proveedores")]
    public class SupplierController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISupplierService _supplierService;

        public SupplierController(
            IDataTablesService dataTablesService,
            ISupplierService supplierService
        )
        {
            _dataTablesService = dataTablesService;
            _supplierService = supplierService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("datatable/get")]
        public async Task<IActionResult> GetSuppliersDatatable(string searchValue, string userId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            DataTablesStructs.ReturnedData<Supplier> result;

            if (userId != null)
            {
                result = await _supplierService.GetSuppliersDatatableByUser(sentParameters, userId, searchValue);
            }
            else
            {
                result = await _supplierService.GetSuppliersDatatable(sentParameters, searchValue);
            }

            return Ok(result);
        }
    }
}