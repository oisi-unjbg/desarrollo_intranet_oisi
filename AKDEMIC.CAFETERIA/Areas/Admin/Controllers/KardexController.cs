using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/kardex")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    public class KardexController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IKardexService _kardexService;
        private readonly IProviderService _providerService;
        private readonly AkdemicContext _context;
        public KardexController(
            IDataTablesService dataTablesService,
            IProviderService providerService,
            IKardexService kardexService,
            AkdemicContext context
            )
        {
            _dataTablesService = dataTablesService;
            _kardexService = kardexService;
            _providerService = providerService;
            _context = context;
        }


        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetKardexTable(string startdate, string enddate, int type, Guid? ProviderId, string search = "")
        {
            DateTime startDate = DateTime.MinValue;
            DateTime endDate = DateTime.MinValue;

            if (!string.IsNullOrEmpty(startdate))
                startDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startdate);
            if (!string.IsNullOrEmpty(enddate))
                endDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(enddate);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _kardexService.GetKardexDataTable(sentParameters, type, startDate, endDate, ProviderId, search);

            return Ok(result);
        }

        [HttpGet("tipos/get")]
        public IActionResult GetTypes()
        {
            var result = ConstantHelpers.CAFETERIA_KARDEX
                             .VALUES.Select(x => new
                             {
                                 id = x.Key,
                                 text = x.Value
                             }).ToList();

            return Ok(new { items = result });
        }
        [HttpGet("obtener-proveedores")]
        public async Task<IActionResult> GetProviders()
        {
            return Ok(await _providerService.GetSelectProviders());

        }

        [HttpGet("excel")]
        public async Task<IActionResult> GetExcelReport(string startdate, string enddate, int type, Guid? ProviderId)
        {
            var query = _context.CafeteriaKardexes.AsNoTracking();

            DateTime startDate = DateTime.MinValue;
            DateTime endDate = DateTime.MinValue;

            if (!string.IsNullOrEmpty(startdate))
                startDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startdate);
            if (!string.IsNullOrEmpty(enddate))
                endDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(enddate);

            if (startDate != DateTime.MinValue && endDate != DateTime.MinValue)
                query = query.Where(x => x.CreatedAt.Value.Date >= startDate.Date && x.CreatedAt.Value.Date <= endDate.Date);
            if (startDate != DateTime.MinValue && endDate == DateTime.MinValue)
                query = query.Where(x => startDate.Date == x.CreatedAt.Value.Date);
            if (startDate == DateTime.MinValue && endDate != DateTime.MinValue)
                query = query.Where(x => endDate.Date == x.CreatedAt.Value.Date);

            if (type != 0)
                query = query.Where(x => x.Type == type);

            if (ProviderId.HasValue)
                query = query.Where(x => x.ProviderSupplyId == ProviderId.Value);

            var kardex = await query
                .Select(x => new
                {
                    ClassifierCode = x.ProviderSupply.Supply.ClassifierCode,
                    SupplyName = x.ProviderSupply.Supply.Name,
                    UnitMeasurement = x.ProviderSupply.Supply.UnitMeasurement.Description,
                    x.FormmatedType,
                    CreatedAt = x.CreatedAt.ToLocalDateFormat(),
                    x.Quantity,
                    x.Type
                })
                .ToListAsync();

            var dt = new DataTable
            {
                TableName = "Kardex"
            };
            dt.Columns.Add("Cod. Classificador");
            dt.Columns.Add("Nombre Insumo");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Movimiento");
            dt.Columns.Add("Unidad de Medida");
            dt.Columns.Add("Fecha");
            dt.Columns.Add("Cantidad");

            foreach (var item in kardex)
                dt.Rows.Add(item.ClassifierCode, item.SupplyName, item.FormmatedType, item.UnitMeasurement, item.CreatedAt, item.Quantity, item.FormmatedType);

            dt.AcceptChanges();

            //var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte Kardex.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de registros de Kardex", null);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

    }
}
