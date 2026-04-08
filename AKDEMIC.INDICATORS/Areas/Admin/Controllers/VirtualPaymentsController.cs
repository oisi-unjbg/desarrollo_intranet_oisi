using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("/admin/pagos-virtuales")]
    public class VirtualPaymentsController : BaseController
    {
        public VirtualPaymentsController(AkdemicContext _context) : base(_context)
        {

        }

        public IActionResult Index() => View();

        [HttpGet("lista")]
        public async Task<IActionResult> GetList(int type, string datestart, string dateend, int? year, int? month)
        {
            var query = _context.Settlements.AsQueryable();
            if (type == 1)
            {
                query = query.Where(x =>
                    x.PaymentDate.Date >= ConvertHelpers.DatepickerToUtcDateTime(datestart) &&
                    x.PaymentDate.Date <= ConvertHelpers.DatepickerToUtcDateTime(dateend));
            }
            else if( type == 2)
            {
                if (year.HasValue)
                {
                    query = query.Where(x => x.PaymentDate.Year == year);
                    if(month.HasValue)
                        query = query.Where(x => x.PaymentDate.Month == month);
                }
                    
            }

            var listVirtualPayments = await query
                .Select(x => new 
                {
                    id = x.Id,
                    dni = x.CustomerDni,
                    student = x.CustomerName,
                    currencyCode = x.CurrencyCode,
                    totalAmount = x.TotalAmount,
                    quantityOfDocs = x.QuantityOfDocs,
                    paymentDate = x.PaymentDate.ToString("dd-MM-yyyy")
                })
                .ToListAsync();
            return Ok(new { data = listVirtualPayments });
        }

        [HttpGet("filtro")]
        public async Task<IActionResult> GetChart(int? type, string datestart, string dateend, int? year, int? month)
        {
            var query = _context.Settlements.AsQueryable();
            if (type == 1)
            {
                query = query.Where(x =>
                    x.PaymentDate.Date >= ConvertHelpers.DatepickerToUtcDateTime(datestart) &&
                    x.PaymentDate.Date <= ConvertHelpers.DatepickerToUtcDateTime(dateend));
            }
            else
            {
                query = query.Where(x => x.PaymentDate.Year == year && x.PaymentDate.Month == month + 1);
            }

            var listVirtualPayments = await query
                .GroupBy(x => x.QuantityOfDocs)
                .Select(x => new
                {
                    QuantityOfDocs = x.Key,
                    TotalAmount = x.Sum(t => t.TotalAmount) / x.Count(t => t.QuantityOfDocs == x.Key)
                })
                .ToListAsync();
            return Ok(listVirtualPayments);
        }
    }
}