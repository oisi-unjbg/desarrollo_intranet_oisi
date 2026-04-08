using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicProgramViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN+ "," + 
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + 
        ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/especialidades")]
    public class AcademicProgramController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAcademicProgramService _academicProgramService;
        public AcademicProgramController(
             IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IAcademicProgramService academicProgramService
            ) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _academicProgramService = academicProgramService;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene los progamas académicos en base a los siguientes parámetros.
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Devuelve un objeto con la información de los programas académicos para ser usado en tablas.</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? facultyId, Guid? careerId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _academicProgramService.GetAllAsModelADataTable(sentParameters, facultyId: facultyId, careerId: careerId, search: search, user:User)) ;
        }

        /// <summary>
        /// Obtiene el detalle de un programa académico en base a los siguientes parámetros.
        /// </summary>
        /// <param name="id">Identificador del programa académico</param>
        /// <returns>Devuelve un objeto con los detalles del programa académico</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            return Ok(await _academicProgramService.GetAsModelB(id: id));
        }

        /// <summary>
        /// Crea un nuevo programa académico
        /// </summary>
        /// <param name="model">Objeto que contiene los campos para crear un programa académico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no insertar el programa académico.</returns>
        [HttpPost("nuevo")]
        public async Task<IActionResult> New(NewAcademicProgramViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _academicProgramService.AnyByName(model.Name))
                return BadRequest("El nombre ingresado ya se encuentra registrado.");

            var program = new AcademicProgram
            {
                Name = model.Name,
                Code = model.Code,
                CareerId = model.CareerId,
                IsProgram = model.IsProgram,
                Type = model.Type,
                SuneduCode = model.SuneduCode
            };
            await _academicProgramService.InsertAsync(program);

            return Ok("La especialidad ha sido creata satisfactoriamente.");
        }

        /// <summary>
        /// Edita un programa académico
        /// </summary>
        /// <param name="model">Objeto que contiene los campos para editar un programa académico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar el programa académico.</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Update(EditAcademicProgramViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _academicProgramService.AnyByName(model.Name, model.Id))
                return BadRequest("El nombre ingresado ya se encuentra registrado.");

            var program = await _academicProgramService.Get(model.Id);
            program.Name = model.Name;
            program.Code = model.Code;
            program.CareerId = model.CareerId;
            program.IsProgram = model.IsProgram;
            program.SuneduCode = model.SuneduCode;
            program.Type = model.Type;
            await _academicProgramService.UpdateAsync(program);

            return Ok("La especialidad ha sido actualizada satisfactoriamente.");
        }

        /// <summary>
        /// Eliminar un programa académico
        /// </summary>
        /// <param name="id">Identificador del programa académico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el programa académico.</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var program = await _academicProgramService.Get(id);
            await _academicProgramService.DeleteAsync(program);
            return Ok("La especialidad se ha eliminado satisfactoriamente.");
        }
    }
}
