using AKDEMIC.CORE.Helpers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION)]
    [Area("DocumentReception")]
    [Route("mesa-partes/tramites/externos")]
    public class ExternalProcedureController : BaseController
    {
        private readonly IExternalProcedureService _externalProcedureService;

        public ExternalProcedureController(IExternalProcedureService externalProcedureService)
        {
            _externalProcedureService = externalProcedureService;
        }

        /// <summary>
        /// Vista principal para la creación de trámites externos
        /// </summary>
        /// <returns>Vista principal</returns>
        public IActionResult Index()
        {
            return View();
        }
    }
}
