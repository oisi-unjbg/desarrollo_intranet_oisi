using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("plana-docente")]
    [Area("Portal")]
    public class TeachingPlanController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ITeacherService _teachersService;
        private readonly IScaleExtraContractFieldService _scaleExtraContractFieldService;
        public TeachingPlanController(IDataTablesService dataTablesService,
            ITeacherService teachersService,
            IScaleExtraContractFieldService scaleExtraContractFieldService
            ) : base()
        {
            _dataTablesService = dataTablesService;
            _teachersService = teachersService;
            _scaleExtraContractFieldService = scaleExtraContractFieldService;
        }

        public IActionResult GetTeachingPlan()
        {
            return View();
        }


        [HttpGet("docente/lista")]
        public async Task<IActionResult> GetListTeaching(Guid termId, string search)
        {
            var paginationParameter = _dataTablesService.GetSentParameters();
            var result = await _teachersService.GetTeachingPlanDataTable(paginationParameter,termId, search);
            return Ok(result);
        }

        //Pasar el userid del teacher
        [HttpGet("docente/cargar/informacion-laboral/{userId}")]
        public async Task<IActionResult> GetTeacherLaborInformation(string userId)
        {
            var result = await _teachersService.GetTeacherLaborTransparencyInformation(userId);
            return Ok(result);
        }

        [HttpGet("docente/cargar/informacion-laboral/datatable")]
        public async Task<IActionResult> GetTeacherLaborInformationDatatable(string userId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleExtraContractFieldService.GetContractRecordByUser(sentParameters, userId);
            return Ok(result);
        }
    }
}
