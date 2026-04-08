using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.ScaleReportProfileDetailViewModel;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.ScaleReportProfileViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spire.Xls;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/detalle-perfil-escalafonario")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class ScaleReportProfileDetailController : BaseController
    {
        private readonly IScaleReportProfileDetailService _scaleReportProfileDetailService;
        private readonly IScaleReportProfileService _scaleReportProfileService;

        public ScaleReportProfileDetailController(
            IScaleReportProfileDetailService scaleReportProfileDetailService,
            IScaleReportProfileService scaleReportProfileService,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _scaleReportProfileDetailService = scaleReportProfileDetailService;
            _scaleReportProfileService = scaleReportProfileService;
        }

        /// <summary>
        /// Carga un detalle del perfil de reporte escalafonario
        /// </summary>
        /// <param name="profileId">Identificador del perfil</param>
        /// <returns></returns>
        [HttpGet("{profileId}")]
        public async Task<IActionResult> Index(Guid profileId)
        {
            var profile = await _scaleReportProfileService.Get(profileId);
            var model = new ScaleReportProfileViewModel
            {
                Id = profile.Id,
                Name = profile.Name
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene la tablal de la secciones que pertenecen al perfil escalafonario
        /// </summary>
        /// <param name="profileId">Identificador de Perfil</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Devuele un objeto con los datos de las secciones del perfil escalafonario</returns>
        [HttpGet("{profileId}/datatable/get")]
        public async Task<IActionResult> GetDatatable(Guid profileId,string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleReportProfileDetailService.GetReportProfileDetailDataTable(sentParameters, profileId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega una seccion al perfil escalafonario
        /// </summary>
        /// <param name="viewModel">Model que contiene la seccion y el identificador del perfil escalafonario a agregar</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ScaleReportProfileDetailViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            if (await _scaleReportProfileDetailService.AnyBySectionNumber(viewModel.SectionNumber, viewModel.ScaleReportProfileId)) return BadRequest("Ya existe esta sección en este perfil");

            var scaleReportProfile = new ScaleReportProfileDetail
            {
                ScalePdfSectionNumber = viewModel.SectionNumber,
                ScaleReportProfileId = viewModel.ScaleReportProfileId
            };

            await _scaleReportProfileDetailService.Insert(scaleReportProfile);

            return Ok();
        }

        /// <summary>
        /// Obtiene la información de un detalle del perfil para el reporte escalafonario
        /// </summary>
        /// <param name="id">Identificador del detalle del perfil de reporte escalafonario</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var scaleReportProfileDetail = await _scaleReportProfileDetailService.Get(id);
            if (scaleReportProfileDetail == null) return BadRequest("No se encontró el detalle del perfil de reporte escalafonario");
            var result = new
            {
                scaleReportProfileDetail.Id,
                scaleReportProfileDetail.ScalePdfSectionNumber,
                scaleReportProfileDetail.SectionString,
                scaleReportProfileDetail.ScaleReportProfileId
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza un detalle del perfil para el reporte escalafonario
        /// </summary>
        /// <param name="viewModel">Modelo con los datos para actualizar el detalle del perfil de reporte escalafonario</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(ScaleReportProfileDetailViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            if (await _scaleReportProfileDetailService.AnyBySectionNumber(viewModel.SectionNumber, viewModel.ScaleReportProfileId, viewModel.Id)) return BadRequest("Ya existe un Perfil con este Nombre");

            var scaleReportProfileDetail = await _scaleReportProfileDetailService.Get(viewModel.Id);

            scaleReportProfileDetail.ScalePdfSectionNumber = viewModel.SectionNumber;

            await _scaleReportProfileDetailService.Update(scaleReportProfileDetail);

            return Ok();
        }

        /// <summary>
        /// Elimina un detalle del perfil de reporte escalafonario
        /// </summary>
        /// <param name="id">Identificador del detalle de perfil de reporte escalafonario</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var scaleReportProfileDetail = await _scaleReportProfileDetailService.Get(id);
            if (scaleReportProfileDetail == null) return BadRequest("No se encontró el detalle del perfil de reporte escalafonario");
            await _scaleReportProfileDetailService.Delete(scaleReportProfileDetail);
            return Ok();
        }

    }
}
