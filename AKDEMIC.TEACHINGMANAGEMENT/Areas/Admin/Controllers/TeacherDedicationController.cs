using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherDedicationViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/dedicationteacher")]
    public class TeacherDedicationController : BaseController
    {
        private readonly ITeacherDedicationService _teacherDedicationService;

        public TeacherDedicationController(ITeacherDedicationService teacherDedicationService)
        {
            _teacherDedicationService = teacherDedicationService;
        }

        /// <summary>
        /// Retorna la vista inicial de Dedicación de docente.
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Retorna la lista completa de Dedicación de docentes.
        /// </summary>
        /// <returns></returns>
        [Route("get")]
        public async Task<IActionResult> GetTeacherDedications()
            => Ok(await _teacherDedicationService.GetAll());

        /// <summary>
        /// Retorna la lista completa de Dedicación de docentes con formato para select2.
        /// </summary>
        /// <returns></returns>
        [Route("select/get")]
        public async Task<IActionResult> GetTeacherDedicationsSlect2()
            => Ok(new { items = await _teacherDedicationService.GetAllAsSelect2ClientSideAsync() });

        /// <summary>
        /// Retorna el detalle de una dedicación de docente en base a su Id.
        /// </summary>
        /// <param name="id">Id de la dedicación de docente.</param>
        /// <returns></returns>
        [Route("get/{id}")]
        public async Task<IActionResult> GetTeacherDedication(Guid id)
            => Ok(await _teacherDedicationService.GetByIdAsync(id));

        /// <summary>
        /// Método para registrar una dedicación de docente.
        /// </summary>
        /// <param name="model">Objeto con los datos de la dedicación de docente.</param>
        /// <returns></returns>
        [Route("registrar/post")]
        [HttpPost]
        public async Task<IActionResult> AddTeacherDedication(TeacherDedicationViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (model.MaxNoLessonsHours < model.MinNoLessonsHours || model.MaxLessonsHours < model.MinLessonsHours)
                return BadRequest("Las horas minimas no deben exceder las máximas");

            var td = new TeacherDedication
            {
                Name = model.Name,
                MaxLessonHours = model.MaxLessonsHours,
                MaxNoLessonHours = model.MaxNoLessonsHours,
                MinLessonHours = model.MinLessonsHours,
                MinNoLessonHours = model.MinNoLessonsHours,
                Status = (model.Status) ? 1 : 0
            };

            await _teacherDedicationService.InsertAsync(td);

            return Ok();
        }

        /// <summary>
        /// Método para editar una dedicación de docente.
        /// </summary>
        /// <param name="model">Objeto con los datos de la dedicación de docente.</param>
        /// <returns></returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditTeacherDedication(TeacherDedicationViewModel model)
        {
            if (model.MaxNoLessonsHours < model.MinNoLessonsHours || model.MaxLessonsHours < model.MinLessonsHours)
            {
                return BadRequest("Las horas minimas no deben exceder las máximas");
            }

            var td = await _teacherDedicationService.GetByIdAsync(model.Id);
            td.Name = model.Name;
            td.MaxLessonHours = model.MaxLessonsHours;
            td.MaxNoLessonHours = model.MaxNoLessonsHours;
            td.MinLessonHours = model.MinLessonsHours;
            td.MinNoLessonHours = model.MinNoLessonsHours;
            td.Status = model.Status ? 1 : 0;
            await _teacherDedicationService.UpdateAsync(td);
            return Ok();
        }
        /// <summary>
        /// Método para eliminar una dedicación de docente.
        /// </summary>
        /// <param name="id">Id de la dedicación de docente a eliminar.</param>
        /// <returns></returns>
        [Route("eliminar")]
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var td = await _teacherDedicationService.GetByIdAsync(id);
            await _teacherDedicationService.UpdateAsync(td);
            return Ok();
        }
    }
}