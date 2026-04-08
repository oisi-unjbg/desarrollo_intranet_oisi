using AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaServiceSchedule;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.MenuPlate;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/horario-semanal")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    public class CafeteriaServiceScheduleController : BaseController
    {
        private readonly ISelect2Service _select2Service;
        private readonly IDataTablesService _dataTablesService;

        private readonly IMenuPlateService _menuPlateService;
        private readonly IProviderService _providerService;
        private readonly ICafeteriaStockService _cafeteriastockService;


        public CafeteriaServiceScheduleController(
            ISelect2Service select2Service,
            IDataTablesService dataTablesService,
            IMenuPlateService menuPlateService,

            ICafeteriaStockService cafeteriastockService,

            IProviderService providerService
            )
        {
            _select2Service = select2Service;
            _dataTablesService = dataTablesService;
            _menuPlateService = menuPlateService;

            _providerService = providerService;
            _cafeteriastockService = cafeteriastockService;
        }

        //public async Task<IActionResult> Index()
        //{
        //    var active = await _cafeteriaServiceTermService.GetActiveCafeteriaServiceTerm();

        //    if (active != null)
        //        return View();
        //    else
        //    {
        //        WarningToastMessage("No existe un periodo activo");
        //        return RedirectToAction("Index", "Home", new { Area = "", errormessage = "No existe un periodo activo" });
        //    }
        //}

        //[HttpGet("get")]
        //public async Task<IActionResult> GetWeeks(string search)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    //buscar todos las semanas que pertenezcan a ese periodo
        //    var result = await _cafeteriaServiceScheduleService.GetCafeteriaServiceTermScheduleDataTable(sentParameters, search);
        //    return Ok(result);
        //}

        //[HttpGet("semana/{id}")]
        //public async Task<IActionResult> EditWeek(Guid id)
        //{
        //    var week = await _cafeteriaServiceScheduleService.Get(id);
        //    //SuccessToastMessage("Test");
        //    var model = new WeekViewModel
        //    {
        //        StartDate = week.DateBegin.ToString("dd/MM/yyyy"),//fecha inicio  del periodo o la fecha fin de la ultima semana registrada
        //        EndDate = week.DateEnd.ToString("dd/MM/yyyy"),//fecha inicio mas una semana
        //        Description = week.Description,
        //        Id = week.Id,
        //    };
        //    return View(model);
        //}

        //[HttpGet("obtener-fechas")]
        //public async Task<IActionResult> GetDates()
        //{
        //    var dates = await _cafeteriaServiceScheduleService.GetDates();
        //    if (dates != null)
        //        return Ok(new { isValid = true, weekNumber = dates.WeekNumber, startDate = dates.DateBegin.ToString("dd/MM/yyyy"), endDate = dates.DateEnd.ToString("dd/MM/yyyy") });

        //    return Ok(new { isValid = false });
        //}

        //[HttpPost("guardar-fechas")]
        //public async Task<IActionResult> SaveDates(WeekViewModel model)
        //{
        //    var week = await _cafeteriaServiceScheduleService.Get(model.Id);

        //    week.DateBegin = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
        //    week.DateEnd = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
        //    week.Description = model.Description;

        //    await _cafeteriaServiceScheduleService.Update(week);
        //    return Ok();
        //}

        //[HttpGet("getdaystable/{id}")]
        //public async Task<IActionResult> GetDaysTable(Guid id)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    //buscar todos las semanas que pertenezcan a ese periodo
        //    var result = await _cafeteriaServiceScheduleService.GetDaysDataTable(sentParameters, id);
        //    return Ok(result);
        //}

        //[HttpGet("obtener-datos/{id}")]
        //public async Task<IActionResult> GetDayData(Guid id)
        //{
        //    var cafDay = await _cafeteriaServiceScheduleService.GetDayData(id);

        //    var caf = new DaysViewModel
        //    {
        //        Id = cafDay.Id,
        //        Day = cafDay.DayOfWeek
        //    };

        //    return Ok(caf);
        //}

        //[HttpPost("agregarSemana")]
        //public async Task<IActionResult> AddWeek(WeekViewModel model)
        //{
        //    var week = new CafeteriaServiceTermSchedule();
        //    week.DateBegin = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
        //    week.DateEnd = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
        //    week.Description = model.Description;
        //    if (await _cafeteriaServiceScheduleService.ValidateWeekByTerm(week.DateBegin, week.DateEnd))
        //    {
        //        var newid = await _cafeteriaServiceScheduleService.InsertWeek(week);
        //        return Ok(new { id = newid.Id });
        //    }
        //    else
        //    {
        //        return BadRequest("Las fechas puestas sobrepasan el limite del periodo actual");
        //    }
        //}

        //[HttpPost("editarDia")]
        //public async Task<IActionResult> EditDayTable(DaysViewModel model)
        //{
        //    if (await _cafeteriaServiceScheduleService.ValidateDayByWeek(model.WeekId, model.Day, model.Id))
        //    {
        //        return BadRequest("El día a editar ya existe en la semana actual");
        //    }

        //    bool hasThisDay = await _cafeteriaServiceScheduleService.ValidateDayOfWeek(model.WeekId, model.Day);
        //    if (!hasThisDay)
        //        return BadRequest("Esta semana no incluye el día " + AKDEMIC.CORE.Helpers.ConstantHelpers.WEEKDAY.VALUES[model.Day]);

        //    var data = await _cafeteriaServiceScheduleService.GetDayData(model.Id);
        //    data.DayOfWeek = model.Day;

        //    await _cafeteriaServiceScheduleService.UpdateDays(data);
        //    return Ok();
        //}

        //[HttpPost("agregarDia")]
        //public async Task<IActionResult> AddDayTable(DaysViewModel model)
        //{

        //    if (await _cafeteriaServiceScheduleService.ValidateDayByWeek(model.WeekId, model.Day))
        //    {
        //        return BadRequest("El día a agregar ya existe en la semana actual");
        //    }

        //    bool hasThisDay = await _cafeteriaServiceScheduleService.ValidateDayOfWeek(model.WeekId, model.Day);
        //    if (!hasThisDay)
        //        return BadRequest("Esta semana no incluye el día " + AKDEMIC.CORE.Helpers.ConstantHelpers.WEEKDAY.VALUES[model.Day]);


        //    var dayofweek = new CafeteriaWeeklySchedule
        //    {
        //        CafeteriaServiceTermScheduleId = model.WeekId,
        //        DayOfWeek = model.Day
        //    };

        //    await _cafeteriaServiceScheduleService.InsertDays(dayofweek);
        //    return Ok();
        //}

        //[HttpPost("eliminar-dia/{id}")]
        //public async Task<IActionResult> DeleteDay(Guid id)
        //{
        //    await _cafeteriaServiceScheduleService.DeleteDayById(id);
        //    return Ok();
        //}

        [HttpGet("obtener-menus")]
        public async Task<IActionResult> GetSelectMenus()
        {
            var result = await _menuPlateService.GetMenusSelect2ClientSide();
            return Ok(new { items = result });
        }

        [HttpGet("gestion-de-turnos/{weekId}/{cafeteriaweeklyscheduleId}")]
        public IActionResult TurnManagement(Guid weekId, Guid cafeteriaweeklyscheduleId)
        {
            ViewData["weekId"] = weekId;
            ViewData["cafeteriaweeklyscheduleId"] = cafeteriaweeklyscheduleId;
            return View();
        }

        //[HttpGet("obtener-turnos")]
        //public async Task<IActionResult> TurnManagementAsync(Guid weeklyScheduleId, string searchValue)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _cafeteriaWeeklyScheduleTurnDetailService.GetCafeteriaWeeklyScheduleTurnDetailDatatable(sentParameters, searchValue, weeklyScheduleId);
        //    return Ok(result);
        //}

        //[HttpPost("creacion-de-turnos")]
        //public async Task<IActionResult> TurnCreation(CafeteriaWeeklyScheduleTurnDetailViewModel model)
        //{
        //    var datetimeStart = CORE.Helpers.ConvertHelpers.TimepickerToTimeSpan(model.StartTime);
        //    var datetimeEnd = CORE.Helpers.ConvertHelpers.TimepickerToTimeSpan(model.EndTime);

        //    var boolState = await _cafeteriaWeeklyScheduleTurnDetailService.ValidateTurnAndHour(model.Type, model.CafeteriaWeeklyScheduleId, datetimeStart, datetimeEnd);

        //    if (boolState.Item1)
        //    {
        //        return BadRequest(boolState.Item2);
        //    }

        //    var entity = new CafeteriaWeeklyScheduleTurnDetail() {
        //        CafeteriaWeeklyScheduleId = model.CafeteriaWeeklyScheduleId,
        //        Type = model.Type,
        //        StartTime = ConvertHelpers.TimepickerToUtcTimeSpan(model.StartTime),
        //        EndTime = ConvertHelpers.TimepickerToUtcTimeSpan(model.EndTime)
        //    };
        //    await _cafeteriaWeeklyScheduleTurnDetailService.Insert(entity);
        //    return Ok();
        //}

        //[HttpPost("eliminar-turno")]
        //public async Task<IActionResult> DeleteTurn(CafeteriaWeeklyScheduleTurnDetailViewModel model)
        //{
        //    var result = await _cafeteriaWeeklyScheduleTurnDetailService.Get(model.Id);
        //    await _cafeteriaWeeklyScheduleTurnDetailService.Delete(result);
        //    return Ok();

        //}

        //[HttpGet("obtener-turno/{id}")]
        //public async Task<IActionResult> GetTurn(Guid id)
        //{
        //    var result = await _cafeteriaWeeklyScheduleTurnDetailService.Get(id);

        //    return Ok(result);
        //}

        //[HttpPost("editar-turno")]
        //public async Task<IActionResult> EditTurn(CafeteriaWeeklyScheduleTurnDetailViewModel model)
        //{
        //    var datetimeStart = CORE.Helpers.ConvertHelpers.TimepickerToTimeSpan(model.StartTime);
        //    var datetimeEnd = CORE.Helpers.ConvertHelpers.TimepickerToTimeSpan(model.EndTime);

        //    var boolState = await _cafeteriaWeeklyScheduleTurnDetailService.ValidateTurnAndHour(model.Type, model.CafeteriaWeeklyScheduleId, datetimeStart, datetimeEnd, model.Id);            

        //    if (boolState.Item1)
        //    {
        //        return BadRequest(boolState.Item2);
        //    }
        //    var result = await _cafeteriaWeeklyScheduleTurnDetailService.Get(model.Id);
        //    result.Type = model.Type;
        //    result.StartTime = ConvertHelpers.TimepickerToUtcTimeSpan(model.StartTime);
        //    result.EndTime = ConvertHelpers.TimepickerToUtcTimeSpan(model.EndTime);
        //    await _cafeteriaWeeklyScheduleTurnDetailService.Update(result);
        //    return Ok();
        //}

        [HttpGet("obtener-proveedores")]
        public async Task<IActionResult> GetProviders()
        {
            return Ok(await _providerService.GetSelectProviders());

        }

        [HttpGet("obtener-insumos-proveedor/{id}/{turnType}")]
        public async Task<IActionResult> GetProviders(Guid id, byte turnType)
        {
            return Ok(await _cafeteriastockService.GetSupplyByProvider(id, turnType));
        }

        //[HttpPost("creacion-del-menu")]
        //public async Task<IActionResult> MenuCreation(MenuCreationViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest("No se pudo crear el menú");
        //    }
        //    var menuEntity = new MenuPlate() {
        //        Name = model.Description
        //    };
        //    await _menuPlateService.Insert(menuEntity);

        //    var turnDetailEntity = await _cafeteriaWeeklyScheduleTurnDetailService.Get(model.TurnDetailId);
        //    turnDetailEntity.MenuPlateId = menuEntity.Id;


        //    await _cafeteriaWeeklyScheduleTurnDetailService.Update(turnDetailEntity);
        //    return Ok(menuEntity.Id);

        //}

        //[HttpGet("obtener-menu-insumos/{menuPlateId}")]
        //public async Task<IActionResult> GetMenuuSuppliesByTurn(string searchValue, Guid menuPlateId)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _menuPlateService.GetMenuPlatesDatatable(sentParameters, menuPlateId, searchValue);
        //    return Ok(result);
        //}

        //[HttpPost("creacion-insumo-proveedor")]
        //public async Task<IActionResult> GetMenuSupplyByProvider(MenuPlateSupplyCreationViewModel model)
        //{

        //    var TupleResult = await _menuPlateService.AddMenuPlateSupply(model.MenuPlateId, model.ProviderSupplyId, model.CafeteriaWeeklyScheduleId, model.Quantity, model.TurnId);

        //    if (TupleResult.Item1)
        //    {
        //        return Ok(TupleResult.Item2);
        //    }
        //    else
        //    {
        //        return BadRequest(TupleResult.Item2);
        //    }
        //}

        [HttpPost("eliminar-insumo-proveedor")]
        public async Task<IActionResult> DeleteMenuSupplyByProvider(Guid id)
        {
            await _menuPlateService.DeleteMenuSupplyById(id);
            return Ok();
        }

        [HttpPost("editar-insumo-proveedor/{menuPlateId}")]
        public async Task<IActionResult> GetToEditMenuSupplyByProvider(Guid menuPlateId, string name)
        {
            var result = await _menuPlateService.Get(menuPlateId);
            result.Name = name;
            await _menuPlateService.Update(result);

            return Ok();
        }

        [HttpGet("agregar-insumos-del-menu/{weekId}/{cafeteriaweeklyscheduleId}/{turnDetailId}/{turnId}")]
        public ActionResult MenuSupplyManagementAdd(Guid weekId, Guid cafeteriaweeklyscheduleId, Guid turnDetailId, byte turnId)
        {
            ViewData["weekId"] = weekId;
            ViewData["cafeteriaweeklyscheduleId"] = cafeteriaweeklyscheduleId;
            ViewData["turnDetailId"] = turnDetailId;
            ViewData["turnId"] = turnId;
            return View();
        }
        [HttpGet("editar-insumos-del-menu/{weekId}/{cafeteriaweeklyscheduleId}/{menuPlateId}/{turnId}")]
        public async Task<IActionResult> MenuSupplyManagementeDIT(Guid weekId, Guid cafeteriaweeklyscheduleId, Guid menuPlateId, byte turnId)
        {
            ViewData["weekId"] = weekId;
            ViewData["cafeteriaweeklyscheduleId"] = cafeteriaweeklyscheduleId;
            ViewData["menuPlateId"] = menuPlateId;
            ViewData["turnId"] = turnId;
            var menuplate = await _menuPlateService.Get(menuPlateId);
            return View(menuplate);
        }
    }
}
