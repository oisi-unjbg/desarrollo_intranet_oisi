using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.AcademicDepartmentViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/departamentos-academicos")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class AcademicDepartmentController : BaseController
    {
        private readonly IStringLocalizer<AcademicDepartmentController> _localizer;
        private readonly IAcademicDepartmentService _academicDepartmentService;

        public AcademicDepartmentController(IStringLocalizer<AcademicDepartmentController> localizer, 
            IAcademicDepartmentService academicDepartmentService,
            IDataTablesService dataTablesService,
            IStringLocalizer<SharedResource> sharedLocalizer) :
            base(sharedLocalizer, dataTablesService)
        {
            _localizer = localizer;
            _academicDepartmentService = academicDepartmentService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los Departamentos Academicos de la base de datos filtrados por los siguientes parametros.
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="status">Estado del departamento academico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Devuelve una objeto con la data de los departamentos academicos</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetAcademicDepartments(string search, int? status, Guid? facultyId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _academicDepartmentService.GetAcademicDeparmentDataTable(parameters, status, facultyId, search);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo Departamento Academico
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los campos para crear un departamento academico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro insertar o no el departamento academico</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(AcademicDepartmentViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(GetValidationMessage(ModelState));

                if(await _academicDepartmentService.AnyByNameAndFacultyId(viewModel.Name,viewModel.Faculty))
                    return BadRequest(GetNameRegisteredInfoMessage());

                var entity = new AcademicDepartment
                {
                    FacultyId = viewModel.Faculty,
                    Name = viewModel.Name,
                    CareerId = viewModel.Career,
                    Status = viewModel.Status
                };

                await _academicDepartmentService.Insert(entity);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }

        /// <summary>
        /// Edita el Departamento Academico
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los parametros que se editaran respecto al DepartamentoAcadeico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro editar o no el departamento academico</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(AcademicDepartmentViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(GetValidationMessage(ModelState));

                if (await _academicDepartmentService.AnyByNameAndFacultyId(viewModel.Name, viewModel.Faculty, viewModel.Id)) 
                    return BadRequest(GetNameRegisteredInfoMessage());

                var entity = await _academicDepartmentService.Get(viewModel.Id);

                if (entity == null)
                    return BadRequest(GetRecordNotFoundMessage());

                entity.FacultyId = viewModel.Faculty;
                entity.Name = viewModel.Name;
                entity.Status = viewModel.Status;
                entity.CareerId = viewModel.Career;

                await _academicDepartmentService.Update(entity);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }

        /// <summary>
        /// Obtiene el detalle de un Departamento Academico, basado en su Identificador (id)
        /// </summary>
        /// <param name="id">Identificador del Departamento Academico</param>
        /// <returns>Un Objeto con los parametros a mostrar del departamento Academico</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            try
            {
                var entity = await _academicDepartmentService.Get(id);

                if (entity == null)
                    return BadRequest(GetRecordNotFoundMessage());

                var viewModel = new AcademicDepartmentViewModel
                {
                    Id = entity.Id,
                    Faculty = entity.FacultyId,
                    Name = entity.Name,
                    Status = entity.Status,
                    Career = entity.CareerId
                };

                return Ok(viewModel);
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }

        /// <summary>
        /// Elimina un departamento Academico segun su identificador (id)
        /// </summary>
        /// <param name="id">identificador del Departamento Academico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro eliminar o no el departamento academico</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var entity = await _academicDepartmentService.Get(id);

                if (entity == null)
                    return BadRequest(GetRecordNotFoundMessage());

                await _academicDepartmentService.Delete(entity);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest(GetRelatedInfoMessage());
            }
        }
    }
}
