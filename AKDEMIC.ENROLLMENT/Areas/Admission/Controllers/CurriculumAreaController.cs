using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CurriculumAreaViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Controllers
{
    [Route("admision/areas-curriculares")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admission")]
    public class CurriculumAreaController : BaseController
    {
        private readonly ICurriculumAreaService _curriculumAreaService;
        private readonly IFacultyCurriculumAreaService _facultyCurriculumAreaService;

        public CurriculumAreaController(ICurriculumAreaService curriculumAreaService,
            IFacultyCurriculumAreaService facultyCurriculumAreaService)
        {
            _curriculumAreaService = curriculumAreaService;
            _facultyCurriculumAreaService = facultyCurriculumAreaService;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestion de areas curriculares
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de areas curriculares
        /// </summary>
        /// <returns>Objeto con la lista de areas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetCurriculumAreas()
        {
            var result = await _curriculumAreaService.GetAll();
            return Ok(new { data = result });
        }
        /// <summary>
        /// Retorna la información detallada de un area curricular
        /// </summary>
        /// <param name="id">Id del area curricular</param>
        /// <returns>Objeto con la información del area</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetCurriculumArea(Guid id)
        {
            var result = await _curriculumAreaService.GetWithFacultiesId(id);
            return Ok(result);
        }
        /// <summary>
        /// Método para registrar una nueva area curricular
        /// </summary>
        /// <param name="model">Parámetros del area curricular a insertar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateCurriculumArea([Bind(Prefix = "Add")]CurriculumAreaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var curriculumArea = new CurriculumArea
            {
                Name = model.Name
            };
            await _curriculumAreaService.Insert(curriculumArea);
            await _facultyCurriculumAreaService.InsertRange(model.FacultiesId.Select(x => new FacultyCurriculumArea
            {
                FacultyId = x,
                CurriculumAreaId = curriculumArea.Id
            }));
            return Ok();
        }
        /// <summary>
        /// Método para editar un area curricular y actualizarla con los parámetros ingresados por el usuario
        /// </summary>
        /// <param name="model">Objeto con parámetros actualizados</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditCurriculumArea([Bind(Prefix = "Edit")]CurriculumAreaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var curriculumArea = await _curriculumAreaService.Get(model.Id.Value);
            curriculumArea.Name = model.Name;
            await _curriculumAreaService.Update(curriculumArea);
            await _facultyCurriculumAreaService.DeleteByCurriculumAreaId(curriculumArea.Id);
            await _facultyCurriculumAreaService.InsertRange(model.FacultiesId.Select(x => new FacultyCurriculumArea
            {
                FacultyId = x,
                CurriculumAreaId = curriculumArea.Id
            }));
            return Ok();
        }
        /// <summary>
        /// Método para eliminar un area curricular con su Id
        /// </summary>
        /// <param name="id">Id del area</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteCurriculumArea(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest($"No se pudo encontrar una área curricular con el id {id}.");
            }

            await _facultyCurriculumAreaService.DeleteByCurriculumAreaId(id);
            await _curriculumAreaService.DeleteById(id);
            return Ok();
        }
    }
}
