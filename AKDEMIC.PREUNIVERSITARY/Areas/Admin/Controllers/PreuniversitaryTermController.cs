using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Preuniversitary;
using AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryTermViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/periodos")]
    public class PreuniversitaryTermController : BaseController
    {
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly IDataTablesService _dataTablesService;

        public PreuniversitaryTermController(
            IPreuniversitaryTermService preuniversitaryTermService,
            IDataTablesService dataTablesService
            )
        {
            _preuniversitaryTermService = preuniversitaryTermService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index() => View();


        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryTermService.GetTermDatatable(parameters);
            return Ok(result);
        }

        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Período con '{id}' no encontrado.");

            var data = await _preuniversitaryTermService.Get(id);
            var result = new PreuniversitaryTermViewModel
            {
                Id = data.Id,
                Year = data.Year,
                Order = data.Order,
                StartDate = data.StartDate.ToLocalDateFormat(),
                EndDate = data.EndDate.ToLocalDateFormat(),
                ClassStartDate = data.ClassStartDate.ToLocalDateFormat(),
                ClassEndDate = data.ClassEndDate.ToLocalDateFormat(),
                PostulantStartDate = data.PostulantStartDate.ToLocalDateFormat(),
                PostulantEndDate= data.PostulantEndDate.ToLocalDateFormat()
            };
            return Ok(result);
        }

        [HttpPost("crear/post")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")]PreuniversitaryTermViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = new PreuniversitaryTerm
            {
                Year = model.Year,
                Order = model.Order,
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate).AddDays(1).AddSeconds(-1),
                ClassStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.ClassStartDate),
                ClassEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.ClassEndDate).AddDays(1).AddSeconds(-1),
                PostulantStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.PostulantStartDate),
                PostulantEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.PostulantEndDate).AddDays(1).AddSeconds(-1),
            };

            if (term.StartDate >= term.EndDate)
                return BadRequest($"Fechas inválidas.");

            if (await _preuniversitaryTermService.AnyByDateTimeConflict(term.StartDate, term.EndDate))
                return BadRequest($"Las fechas ingresadas se cruzan con las de otro período.");

            if (term.ClassStartDate >= term.ClassEndDate)
                return BadRequest($"Fechas de clase inválidas.");

            //if (parsedClassStartDate < parsedStartDate || parsedClassEndDate > parsedEndDate)
            //    return BadRequest($"Fechas de clase inválidas.");

            await _preuniversitaryTermService.Insert(term);
            return Ok();
        }

        [HttpPost("{id}/editar/post")]
        public async Task<IActionResult> Update(Guid id, [Bind(Prefix = "Edit")]PreuniversitaryTermViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (id == Guid.Empty)
                return BadRequest($"Id de período '{id}' no encontrado.");
            var parsedStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            var parsedEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            if (parsedStartDate >= parsedEndDate)
                return BadRequest($"Fechas inválidas.");
            if (await _preuniversitaryTermService.AnyByDateTimeConflict(parsedStartDate, parsedEndDate, id))
                return BadRequest($"Las fechas ingresadas se cruzan con las de otro período.");
            var parsedClassStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.ClassStartDate);
            var parsedClassEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.ClassEndDate);
            if (parsedClassStartDate >= parsedClassEndDate)
                return BadRequest($"Fechas de clase inválidas.");
            if (parsedClassStartDate < parsedStartDate || parsedClassEndDate > parsedEndDate)
                return BadRequest($"Fechas de clase inválidas.");
            var term = await _preuniversitaryTermService.Get(id);
            term.Year = model.Year;
            term.Order = model.Order;
            term.StartDate = parsedStartDate;
            term.EndDate = parsedEndDate;
            term.ClassStartDate = parsedClassStartDate;
            term.ClassEndDate = parsedClassEndDate;
            term.PostulantStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.PostulantStartDate);
            term.PostulantEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.PostulantEndDate);
            await _preuniversitaryTermService.Update(term);
            return Ok();
        }

        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id de período '{id}' no encontrado.");
            var course = await _preuniversitaryTermService.Get(id);
            await _preuniversitaryTermService.Delete(course);
            return Ok();
        }
    }
}
