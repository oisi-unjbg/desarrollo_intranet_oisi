using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.PostulantCardViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/ficha")]
    public class PostulantCardController : BaseController
    {
        private readonly IApplicationTermAdmissionTypeService _applicationTermAdmissionTypeService;
        private readonly IPostulantCardSectionService _postulantCardSectionService;
        private readonly IViewRenderService _viewRenderService;
        public PostulantCardController(IViewRenderService viewRenderService,
            IApplicationTermAdmissionTypeService applicationTermAdmissionTypeService,
            IPostulantCardSectionService postulantCardSectionService)
        {
            _applicationTermAdmissionTypeService = applicationTermAdmissionTypeService;
            _postulantCardSectionService = postulantCardSectionService;
            _viewRenderService = viewRenderService;
        }
        /// <summary>
        /// Obtiene la vista inicial de la ficha de la modalidad de admisión
        /// </summary>
        /// <param name="id">Identificador de la modalidad de admisión</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}")]
        public IActionResult Index(Guid id)
        {//id modalidad admision
            return View(id);
        }

        /// <summary>
        /// Obtiene las secciones por tipo de admisión
        /// </summary>
        /// <param name="id">Identificador del tipo de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetConfiguration(Guid id)
        {
            //buscar todas las secciones 
            //con sus preguntas
            var list = await _postulantCardSectionService.GetConfiguration(id);
            var model = new List<PostulantCardSectionViewModel>();
            foreach (var item in ConstantHelpers.POSTULANT_CARD.SECTION.VALUES)
            {
                var sect = list.FirstOrDefault(x => x.AdmissionTypeId == id && x.SectionId == item.Key);

                if (sect != null)
                {
                    model.Add(new PostulantCardSectionViewModel
                    {
                        Name = item.Value,
                        AdmissionTypeId = sect.AdmissionTypeId,
                        SectionId = item.Key,
                        IsRequired = sect.IsRequired,
                        IsVisible = sect.IsVisible,
                    });
                }
                else
                {
                    model.Add(new PostulantCardSectionViewModel
                    {
                        Name = item.Value,
                        SectionId = item.Key,
                        IsRequired = true,
                        IsVisible = true
                    });
                }
            }

            var partialView = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PostulantCard/_PostulantCardSections.cshtml", model);
            return Ok(partialView);
        }

        /// <summary>
        /// Obtiene todas las secciones con sus preguntas
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetConfiguration()
        {
            //buscar todas las secciones 
            //con sus preguntas
            var model = new List<PostulantCardSectionViewModel>();
            foreach (var item in ConstantHelpers.POSTULANT_CARD.SECTION.VALUES)
            {
                model.Add(new PostulantCardSectionViewModel
                {
                    Name = item.Value,
                    SectionId = item.Key,
                    IsRequired = true,
                    IsVisible = true
                });
            }

            var partialView = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PostulantCard/_PostulantCardSections.cshtml", model);
            return Ok(partialView);
        }
    }
}
