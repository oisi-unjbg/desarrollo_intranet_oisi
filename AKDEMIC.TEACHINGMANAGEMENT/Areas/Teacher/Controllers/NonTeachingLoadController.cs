using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.NonTeachingLoadViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.NonTeachingLoadViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TEACHERS)]
    [Area("Teacher")]
    [Route("profesor/carga-no-lectiva")]
    public class NonTeachingLoadController : BaseController
    {
        private readonly ITeacherAcademicChargeService _teacherAcademicChargeService;
        private readonly INonTeachingLoadService _nonTeachingLoadService;
        private readonly INonTeachingLoadActivityService _nonTeachingLoadActivityService;
        private readonly INonTeachingLoadDeliverableService _nonTeachingLoadDeliverableService;
        private readonly ITeachingLoadTypeService _teachingLoadTypeService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly ITeachingLoadSubTypeService _teachingLoadSubTypeService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly ITermService _termService;
        private readonly IConfigurationService _configurationService;
        private readonly IUserService _userService;
        private readonly AkdemicContext _context;
        private readonly INonTeachingLoadScheduleService _nonTeachingLoadScheduleService;

        public NonTeachingLoadController(
            UserManager<ApplicationUser> userManager,
            ITeacherAcademicChargeService teacherAcademicChargeService,
            INonTeachingLoadService nonTeachingLoadService,
            INonTeachingLoadActivityService nonTeachingLoadActivityService,
            INonTeachingLoadDeliverableService nonTeachingLoadDeliverableService,
            ITeachingLoadTypeService teachingLoadTypeService,
            IDataTablesService dataTablesService,
            ICloudStorageService cloudStorageService,
            ITeachingLoadSubTypeService teachingLoadSubTypeService,
            ITeacherScheduleService teacherScheduleService,
            ITermService termService,
            IConfigurationService configurationService,
            IUserService userService,
            AkdemicContext context,
            INonTeachingLoadScheduleService nonTeachingLoadScheduleService) : base(userManager)
        {
            _teacherAcademicChargeService = teacherAcademicChargeService;
            _nonTeachingLoadService = nonTeachingLoadService;
            _nonTeachingLoadActivityService = nonTeachingLoadActivityService;
            _nonTeachingLoadDeliverableService = nonTeachingLoadDeliverableService;
            _teachingLoadTypeService = teachingLoadTypeService;
            _dataTablesService = dataTablesService;
            _cloudStorageService = cloudStorageService;
            _teachingLoadSubTypeService = teachingLoadSubTypeService;
            _teacherScheduleService = teacherScheduleService;
            _termService = termService;
            _configurationService = configurationService;
            _userService = userService;
            _context = context;
            _nonTeachingLoadScheduleService = nonTeachingLoadScheduleService;
        }

        /// <summary>
        /// Vista principal de las actividades
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("actividades")]
        public async Task<IActionResult> Activities()
        {
            var enableTeacherUploadNonteachingLoad = await _configurationService.GetValueByKey(AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.ENABLE_TEACHER_UPLOAD_NON_TEACHING_LOAD);

            if (!Convert.ToBoolean(enableTeacherUploadNonteachingLoad))
            {
                InfoToastMessage("Esta opción no se encuentra habilitada", "Información");
                return Redirect("/");
            }

            var userId = _userManager.GetUserId(User);
            var activeTerm = await _termService.GetActiveTerm();
            var teacherAcademicChargue = await _context.TeacherAcademicCharges.Where(x => x.TeacherId == userId && x.TermId == (activeTerm == null ? null : activeTerm.Id)).FirstOrDefaultAsync();

            ViewBag.TeacherId = userId;
            ViewBag.Observation = teacherAcademicChargue != null ? teacherAcademicChargue.Observation : string.Empty;

            return View();
        }

        /// <summary>
        /// Obtiene el listado de actividades en base al docente logueado
        /// </summary>
        /// <param name="teachingLoadTypeId">Identificador del tipo de carga no lectiva</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("actividades/get")]
        public async Task<IActionResult> GetActivities(Guid? teachingLoadTypeId = null)
        {
            var userId = _userManager.GetUserId(User);
            var activeTerm = await _termService.GetActiveTerm();
            //var data = await _nonTeachingLoadService.GetAll(userId, ConstantHelpers.TEACHING_LOAD.CATEGORY.ACTIVITIES, null, null, teachingLoadTypeId);
            var data = await _nonTeachingLoadService.GetAll(userId, null, null, null, teachingLoadTypeId, activeTerm?.Id);
            var result = data.Select(x => new
            {
                teachingLoadType = x.TeachingLoadType.Name,
                x.Name,
                x.Hours,
                x.Id
            });

            return Ok(new
            {
                data = result
            });
        }

        /// <summary>
        /// Obtiene el detalle de la carga no lectiva asignada
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _nonTeachingLoadService.Get(id);
            return Ok(result);
        }

        /// <summary>
        /// Método para crear carga no lectiva de tipo actividad
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva carga no lectiva</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [HttpPost("actividades/crear/post")]
        public async Task<IActionResult> CreateActivity([Bind(Prefix = "Add")] NonTeachingLoadViewModel model)
        {
            var activeTerm = await _termService.GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            if (activeTerm is null)
                return BadRequest("No se encontró un periodo activo");

            var teachingLoadType = await _teachingLoadTypeService.Get(model.TeachingLoadTypeId);

            if (!teachingLoadType.Enabled)
                return BadRequest("El tipo de carga no se encuentra habilitado para el periodo actual.");

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(activeTerm.Id, userId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var eStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            var eEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            if (eStartDate > eEndDate)
                return BadRequest("El rango de fechas especificado no es válido.");

            var nonTeachingLoad = new NonTeachingLoad
            {
                TeacherId = userId,
                Name = model.Name,
                TeachingLoadSubTypeId = model.TeachingLoadSubTypeId,
                Location = model.Location,
                Resolution = model.Resolution,
                TermId = activeTerm.Id,
                Minutes = model.Minutes,
                TeachingLoadTypeId = model.TeachingLoadTypeId,
                StartDate = eStartDate,
                EndDate = eEndDate
            };


            if (model.TeachingLoadSubTypeId.HasValue)
            {
                var teachingLoadSubType = await _teachingLoadSubTypeService.Get(model.TeachingLoadSubTypeId.Value);

                if (teachingLoadSubType.FixedTime)
                {
                    nonTeachingLoad.Minutes = teachingLoadSubType.MaxHours * 60;
                }
                else
                {
                    if (teachingLoadSubType.MinHours * 60M > nonTeachingLoad.Minutes || teachingLoadSubType.MaxHours * 60M < nonTeachingLoad.Minutes)
                        return BadRequest($"El tipo de subcarga requiere como mínimo {teachingLoadSubType.MinHours} y como máximo {teachingLoadSubType.MaxHours}.");
                }
            }

            if (model.HasRelatedCourse)
            {
                nonTeachingLoad.RelatedCourseId = model.RelatedCourseId;
            }

            await _nonTeachingLoadService.Insert(nonTeachingLoad);
            return Ok();
        }

        /// <summary>
        /// Método para editar la carga no lectiva de tipo actividad
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la carga no lectiva</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [HttpPost("actividades/editar/post")]
        public async Task<IActionResult> UpdateActivity([Bind(Prefix = "Edit")] NonTeachingLoadViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var activeTerm = await _termService.GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(activeTerm.Id, userId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            var eStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            var eEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            if (eStartDate > eEndDate)
                return BadRequest("El rango de fechas especificado no es válido.");

            var nonTeachingLoad = await _nonTeachingLoadService.Get(model.Id.Value);

            var currentMinutes = await _nonTeachingLoadScheduleService.GetCurrentMinutesByNonteachingLoadId(model.Id.Value);

            nonTeachingLoad.Name = model.Name;
            nonTeachingLoad.Location = model.Location;
            nonTeachingLoad.Resolution = model.Resolution;
            nonTeachingLoad.TeachingLoadTypeId = model.TeachingLoadTypeId;
            nonTeachingLoad.StartDate = eStartDate;
            nonTeachingLoad.EndDate = eEndDate;
            nonTeachingLoad.RelatedCourseId = model.RelatedCourseId;
            nonTeachingLoad.TeachingLoadSubTypeId = model.TeachingLoadSubTypeId;
            nonTeachingLoad.Minutes = model.Minutes;

            if (model.TeachingLoadSubTypeId.HasValue)
            {
                var teachingLoadSubType = await _teachingLoadSubTypeService.Get(model.TeachingLoadSubTypeId.Value);

                if (teachingLoadSubType.FixedTime)
                {
                    nonTeachingLoad.Minutes = teachingLoadSubType.MaxHours * 60;
                }
                else
                {
                    if (teachingLoadSubType.MinHours * 60M > nonTeachingLoad.Minutes || teachingLoadSubType.MaxHours * 60M < nonTeachingLoad.Minutes)
                        return BadRequest($"El tipo de subcarga requiere como mínimo {teachingLoadSubType.MinHours} y como máximo {teachingLoadSubType.MaxHours}.");
                }
            }

            if (currentMinutes > nonTeachingLoad.Minutes)
                return BadRequest($"Actualmente el horario tiene asignado {currentMinutes} minutos, debe modificar el horario para poder asignar menos.");

            await _nonTeachingLoadService.Update(nonTeachingLoad);
            return Ok();
        }

        /// <summary>
        /// Mëtodo para eliminar la carga no lectiva
        /// </summary>
        /// <param name="id">Identificador de la carga no lectiva</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var activeTerm = await _termService.GetActiveTerm();
                var userId = _userManager.GetUserId(User);

                if (await _teacherAcademicChargeService.HasAcademicChargeValidated(activeTerm.Id, userId))
                    return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                if (id == Guid.Empty)
                    return BadRequest($"No se encontró una carga no lectiva con el Id '{id}'");

                var entity = await _nonTeachingLoadService.Get(id);

                var activities = await _nonTeachingLoadActivityService.AnyByNonTeachingLoad(entity.Id);
                var deliverables = await _nonTeachingLoadDeliverableService.AnyByNonTeachingLoad(entity.Id);

                if (activities)
                    return BadRequest("La carga académica tiene actividades asociadas.");

                if (deliverables)
                    return BadRequest("La carga académica tiene entregables asociados.");

                await _nonTeachingLoadService.DeleteById(id);
            }
            catch (Exception)
            {
                return BadRequest("La carga no lectiva tiene horarios asignados.");
            }
            return Ok();
        }

        /// <summary>
        /// Vista de horario de la carga no lectiva
        /// </summary>
        /// <returns>retorna la vista</returns>
        [HttpGet("actividades/horario")]
        public IActionResult Schedule()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la información para usar en el horario
        /// </summary>
        /// <param name="start">Fec. Inicio</param>
        /// <param name="end">Fec. Fin</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("actividades/horario/esquema/get")]
        public async Task<IActionResult> GetSchedule(DateTime start, DateTime end)
        {
            var dateStart = start.ToUniversalTime();
            var dateEnd = end.ToUniversalTime();
            var user = await _userService.GetUserByClaim(User);
            var result = await _nonTeachingLoadScheduleService.GetScheduleObject(user.Id, dateStart, dateEnd);
            return Ok(result);
        }

        /// <summary>
        /// Mëtodo para agregar horario a la carga no lectiva
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("actividades/horarios/agregar")]
        public async Task<IActionResult> AddActivitySchedule(NonTeachingLoadScheduleViewModel model)
        {
            var activeTerm = await _termService.GetActiveTerm();
            var std = ConvertHelpers.TimepickerToUtcDateTime(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcDateTime(model.EndTime);

            var userId = _userManager.GetUserId(User);

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(activeTerm.Id, userId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            if (std >= etd)
                return BadRequest("Rango de tiempo no válido");

            var st = std.TimeOfDay;
            var et = etd.TimeOfDay;

            var user = await _userService.GetUserByClaim(User);

            var hasConflict = await _nonTeachingLoadScheduleService.HasConflict(user.Id, model.WeekDay, st, et);

            if (hasConflict.Item2)
                return BadRequest($"El rango de horas seleccionado está ocupado por la carga con denominación {hasConflict.Item1}.");

            var conflictedClass = await _teacherScheduleService.GetConflictedClass(user.Id, model.WeekDay, st, et, activeTerm.Id);

            if (conflictedClass != null)
                return BadRequest(
                    $"Ese rango de horas está ocupado por una clase en la sección {conflictedClass.ClassSchedule.Section.Code} del curso {conflictedClass.ClassSchedule.Section.CourseTerm.Course.FullName}.");

            var minutesToAdd = et.ToLocalTimeSpanUtc().Subtract(st.ToLocalTimeSpanUtc()).TotalMinutes;
            var remainingMinutes = await _nonTeachingLoadScheduleService.GetRemainingMinutesByNonteachingLoadId(model.NonTeachingLoadId);

            if (remainingMinutes <= 0)
                return BadRequest("Ya no quedan minutos disponibles para asignar a la carga no lectiva");

            if (remainingMinutes < minutesToAdd)
                return BadRequest($"Quedan {remainingMinutes} minutos disponibles para asignar a la carga no lectiva.");

            var entity = new NonTeachingLoadSchedule
            {
                EndTime = et,
                StartTime = st,
                NonTeachingLoadId = model.NonTeachingLoadId,
                WeekDay = model.WeekDay
            };

            await _nonTeachingLoadScheduleService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Méotod para editar horarios
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("actividades/horarios/editar")]
        public async Task<IActionResult> EditActivitySchedule(NonTeachingLoadScheduleViewModel model)
        {
            var activeTerm = await _termService.GetActiveTerm();
            var user = await _userService.GetUserByClaim(User);

            var userId = _userManager.GetUserId(User);

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(activeTerm.Id, userId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            var std = ConvertHelpers.TimepickerToUtcDateTime(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcDateTime(model.EndTime);

            var entity = await _nonTeachingLoadScheduleService.Get(model.Id.Value);

            var st = std.TimeOfDay;
            var et = etd.TimeOfDay;

            if (std >= etd)
                return BadRequest("Rango de tiempo no válido");

            var hasConflict = await _nonTeachingLoadScheduleService.HasConflict(user.Id, model.WeekDay, st, et, entity.Id);

            if (hasConflict.Item2)
                return BadRequest($"El rango de horas seleccionado está ocupado por la carga con denominación {hasConflict.Item1}.");

            var conflictedClass = await _teacherScheduleService.GetConflictedClass(user.Id, model.WeekDay, st, et, activeTerm.Id);

            if (conflictedClass != null)
                return BadRequest(
                    $"Ese rango de horas está ocupado por una clase en la sección {conflictedClass.ClassSchedule.Section.Code} del curso {conflictedClass.ClassSchedule.Section.CourseTerm.Course.FullName}.");

            entity.EndTime = et;
            entity.StartTime = st;
            entity.WeekDay = model.WeekDay;
            await _nonTeachingLoadScheduleService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Obtiene los detalles del horario
        /// </summary>
        /// <param name="id">Identificador del horario</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("actividades/horarios/get")]
        public async Task<IActionResult> GetActivitySchedule(Guid id)
        {
            var entity = await _nonTeachingLoadScheduleService.Get(id);
            var result = new
            {
                entity.Id,
                startTime = entity.StartTime.ToLocalDateTimeFormatUtc(),
                endTime = entity.EndTime.ToLocalDateTimeFormatUtc(),
                entity.WeekDay
            };

            return Ok(result);
        }

        /// <summary>
        /// Método para eliminar el horario
        /// </summary>
        /// <param name="id">Identificador del horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("actividades/horarios/eliminar")]
        public async Task<IActionResult> DeleteActivitySchedule(Guid id)
        {
            var activeTerm = await _termService.GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(activeTerm.Id, userId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            var entity = await _nonTeachingLoadScheduleService.Get(id);
            await _nonTeachingLoadScheduleService.Delete(entity);
            return Ok();
        }

        /// <summary>
        /// Obtiene el los horarios asignados a la carga no lectiva
        /// </summary>
        /// <param name="nonTeachginLoadId">Identificador de la carga no lectiva</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("actividades/get-horario-datatable")]
        public async Task<IActionResult> GetSchedule(Guid nonTeachginLoadId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadScheduleService.GetNonTeachingLoadScheduleDatatable(parameters, nonTeachginLoadId);
            return Ok(result);
        }

        [HttpGet("{nonTeachingLoadId}/actividades-entregables")]
        public async Task<IActionResult> ActivitiesAndDeliverables(Guid nonTeachingLoadId)
        {
            var entity = await _nonTeachingLoadService.Get(nonTeachingLoadId);
            var teachingLoadType = await _teachingLoadTypeService.Get(entity.TeachingLoadTypeId);
            var model = new NonTeachingLoadViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Location = entity.Location,
                Minutes = entity.Minutes,
                Resolution = entity.Resolution,
                TeachingLoadType = teachingLoadType.Name,
                StartDate = entity.StartDate.ToDateFormat(),
                EndDate = entity.EndDate.ToDateFormat()
            };

            return View(model);
        }

        [HttpGet("{nonTeachingLoadId}/actividades-entregables/actividades/datatable")]
        public async Task<IActionResult> NonTeachingLoadActivityDatatable(Guid nonTeachingLoadId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadActivityService.GetNonTeachingLoadActivitiesDatatable(parameters, nonTeachingLoadId);
            return Ok(result);
        }

        [HttpPost("actividades-entregables/actividades/agregar")]
        public async Task<IActionResult> AddNonTeachingLoadActivity(NonTeachingLoadActivityViewModel model)
        {
            var entity = new NonTeachingLoadActivity
            {
                Name = model.Name,
                NonTeachingLoadId = model.NonTeachingLoadId
            };

            await _nonTeachingLoadActivityService.Insert(entity);
            return Ok();
        }

        [HttpPost("actividades-entregables/actividades/editar")]
        public async Task<IActionResult> EditNonTeachingLoadActivity(NonTeachingLoadActivityViewModel model)
        {
            var entity = await _nonTeachingLoadActivityService.Get(model.Id.Value);
            entity.Name = model.Name;
            await _nonTeachingLoadActivityService.Update(entity);
            return Ok();
        }

        [HttpPost("actividades-entregables/actividades/eliminar")]
        public async Task<IActionResult> DeleteNonTeachingLoadActivity(Guid id)
        {
            var entity = await _nonTeachingLoadActivityService.Get(id);
            await _nonTeachingLoadActivityService.Delete(entity);
            return Ok();
        }

        [HttpPost("actividades-entregables/actividades/completar")]
        public async Task<IActionResult> CheckNonTeachingLoadActivity(Guid id)
        {
            var entity = await _nonTeachingLoadActivityService.Get(id);
            entity.Completed = !entity.Completed;
            await _nonTeachingLoadActivityService.Update(entity);
            return Ok();
        }


        [HttpGet("{nonTeachingLoadId}/actividades-entregables/entregables/datatable")]
        public async Task<IActionResult> GetNonTeachingLoadDeliverablesDatatable(Guid nonTeachingLoadId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadDeliverableService.GetNonTeachingLoadDeliverablesDatatable(parameters, nonTeachingLoadId);
            return Ok(result);
        }

        [HttpPost("actividades-entregables/entregables/agregar")]
        public async Task<IActionResult> AddNonTeachingLoadDeliverable(NonTeachingLoadDeliverableViewModel model)
        {
            var entity = new NonTeachingLoadDeliverable
            {
                Name = model.Name,
                NonTeachingLoadId = model.NonTeachingLoadId
            };

            if (model.File != null)
            {
                entity.FileUrl = await _cloudStorageService.UploadFile(
                    model.File.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.NON_TEACHING_LOAD_DELIVERABLE_FILES,
                    Path.GetExtension(model.File.FileName),
                    ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT
                    );
            }

            await _nonTeachingLoadDeliverableService.Insert(entity);
            return Ok();
        }

        [HttpPost("actividades-entregables/entregables/eliminar")]
        public async Task<IActionResult> DeleteNonTeachingLoadDeliverable(Guid id)
        {
            var entity = await _nonTeachingLoadDeliverableService.Get(id);

            if (entity.Status != ConstantHelpers.NON_TEACHING_LOAD_DELIVERABLE.STATUS.PENDING)
                return BadRequest("No se puede eliminar un entregable validado.");

            if (!string.IsNullOrEmpty(entity.FileUrl))
            {
                await _cloudStorageService.TryDelete(entity.FileUrl, ConstantHelpers.CONTAINER_NAMES.NON_TEACHING_LOAD_DELIVERABLE_FILES);
            }

            await _nonTeachingLoadDeliverableService.Delete(entity);
            return Ok();
        }

        [HttpPost("cambiar-observacion")]
        public async Task<IActionResult> ChangeObservation(string observation)
        {
            var activeTerm = await _termService.GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            var teacherAcademicChargue = await _context.TeacherAcademicCharges.Where(x => x.TeacherId == userId && x.TermId == activeTerm.Id).FirstOrDefaultAsync();

            if (teacherAcademicChargue is null)
            {
                teacherAcademicChargue = new TeacherAcademicCharge
                {
                    TeacherId = userId,
                    TermId = activeTerm.Id,
                    IsValidated = false,
                    Observation = observation,
                };

                await _context.TeacherAcademicCharges.AddAsync(teacherAcademicChargue);
            }
            else
            {
                teacherAcademicChargue.Observation = observation;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
