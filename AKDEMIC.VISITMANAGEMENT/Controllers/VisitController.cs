using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.VisitManagement.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.VISITMANAGEMENT.Controllers
{
    [Route("transparencia")]
    public class VisitController : BaseController
    {
        private readonly IVisitService _visitService;

        public VisitController(IDataTablesService dataTablesService, IVisitService visitService) : base(dataTablesService)
        {
            _visitService = visitService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string dateTime)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _visitService.GetVisitDatatableToPublic(parameters, dateTime);
            return Ok(result);
        }
    }
}
