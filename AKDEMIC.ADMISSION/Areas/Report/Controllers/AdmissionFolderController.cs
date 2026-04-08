using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.ADMISSION.Models;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Report")]
    [Route("reporte/carpetas-admision")]
    public class AdmissionFolderController : BaseController
    {
        private readonly IPostulantService _postulantService;
        private readonly ICareerService _careerService;
        private readonly ITermService _termService;
        private readonly IProspectService _prospectService;

        public AdmissionFolderController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IPostulantService postulantService,
            ICareerService careerService,
            ITermService termService,
            IProspectService prospectService
            ) : base(userManager, dataTablesService)
        {
            _postulantService = postulantService;
            _careerService = careerService;
            _termService = termService;
            _prospectService = prospectService;
        }

        /// <summary>
        /// Obtiene la vista del reporte de carpetas de admision
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el reporte para el grafico de las carpetas vendidas validadas a los postulantes
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("vendidas-validadas/get")]
        public async Task<IActionResult> GetPostulantsResult()//(Guid? facultyId, Guid termId, Guid? applicationtermId)
        {
            var model = new ChartJsModel();
            var dataset = new Dataset();

            var postulants = await _postulantService.GetAllPostulantsWithFolders();
            var prospects = await _prospectService.GetActiveProspects();

            var prospectsolds = (prospects.Sum(x => x.End - x.Start)) - postulants.Count();
            dataset.Label = "Modalidades de Ingreso";

            model.Labels.Add("Sin Validar");
            dataset.Data.Add(prospectsolds);

            model.Labels.Add("Validadas");
            dataset.Data.Add(postulants.Count());

            model.Datasets.Add(dataset);

            return Ok(model);
        }
    }
}
