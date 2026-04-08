using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.AdmissionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.MissionVisionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("admision")]
    [Area("Portal")]
    public class AdmissionController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;
        private readonly ITransparencyPortalGeneralFileService _transparencyPortalGeneralFileService;
        private readonly ICurriculumAreaService _curriculumAreaService;
        private readonly ITermService _termService;
        private readonly IAcademicCalendarDateService _academicCalendarDateService;
        private readonly IFacultyCurriculumAreaService _facultyCurriculumAreaService;

        public AdmissionController(ITransparencyPortalGeneralService transparencyPortalGeneralService,
            ITransparencyPortalGeneralFileService transparencyPortalGeneralFileService,
            ICurriculumAreaService curriculumAreaService,
            ITermService termService,
            IAcademicCalendarDateService academicCalendarDateService,
            IFacultyCurriculumAreaService facultyCurriculumAreaService) : base()
        {
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
            _transparencyPortalGeneralFileService = transparencyPortalGeneralFileService;
            _curriculumAreaService = curriculumAreaService;
            _termService = termService;
            _academicCalendarDateService = academicCalendarDateService;
            _facultyCurriculumAreaService = facultyCurriculumAreaService;
        }

        [HttpGet("reglamento")]
        public async Task<IActionResult> Regulation()
        {
            var result = new MissionVisionViewModel();
            var entity = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.REGULATION);
            var files = await _transparencyPortalGeneralFileService.GetAll(entity.Id);
            var regulation =
                new MissionVisionViewModel
                {
                    Title = entity.Title,
                    Content = entity.Content,
                    Url = entity.Url,
                    UrlFile = files.Select(y => y.Path).FirstOrDefault()
                };


            if (regulation != null)
                result = regulation;

            return View(result);
        }

        [HttpGet("calendario")]
        public async Task<IActionResult> Calendar()
        {
            var result = new MissionVisionViewModel();
            var entity = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.CALENDAR);
            var files = await _transparencyPortalGeneralFileService.GetAll(entity.Id);

            var calendar = new MissionVisionViewModel
            {
                Title = entity.Title,
                Content = entity.Content,
                Url = entity.Url,
                UrlFile = files.Select(y => y.Path).FirstOrDefault()
            };

            if (calendar != null)
                result = calendar;

            return View(result);
        }

        [HttpGet("temario")]
        public async Task<IActionResult> Temary()
        {
            var listAreas = (await _curriculumAreaService.GetCurriculumsForTemary())
                .Select(x => new CurriculumAreaViewModel
                {
                    Name = x.Name,
                    //AdmissionExam = x.AdmissionExam.Select(y => new AdmissionExamViewModel
                    //{
                    //    CurriculumId = y.CurriculumId,
                    //    Name = y.Name,
                    //    Id = y.Id
                    //}).ToList()
                }).ToList();

            var temary = new MissionVisionViewModel();
            var entity = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.TEMARY);
            var files = await _transparencyPortalGeneralFileService.GetAll(entity.Id);

            var termaryData = new MissionVisionViewModel
            {
                Title = entity.Title,
                Content = entity.Content,
                UrlFile = files.Select(y => y.Path).FirstOrDefault()
            };

            if (termaryData != null)
                temary = termaryData;

            var model = new TemaryGlobalViewModel
            {
                MissionVision = temary,
                CurriculumArea = listAreas
            };

            return View(model);
        }

        [HttpGet("lista/calendario")]
        public async Task<IActionResult> GetListCalendar()
        {
            var activeTerm = await _termService.GetActiveTerm();
            var listCalendar = await _academicCalendarDateService.GetAcademicCalendarDates(activeTerm.Id, activeTerm);
            return Ok(new
            {
                data = listCalendar
            });
        }

        [HttpGet("lista/temario/{id}")]
        public IActionResult GetListTemary(Guid id)
        {
            var listTemary = new string[] { };

            return Ok(new
            {
                data = listTemary
            });
        }

        [HttpGet("lista/facultades/{id}")]
        public async Task<IActionResult> GetListFaculties(Guid id)
        {
            var listFaculties = await _facultyCurriculumAreaService.GetByCurriculumAreaId(id);

            return Ok(new
            {
                data = listFaculties
            });
        }

        [HttpGet("informacion-ingresantes")]
        public async Task<IActionResult> EntrantInformation()
        {
            var information = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.ENTRANT_INFORMATION);
            var files = await _transparencyPortalGeneralFileService.GetAll(information.Id);

            var model = new EntrantInformationViewModel
            {
                Title = information.Title,
                Content = information.Content,
                Files = files
                .Select(x => new FileViewModel
                {
                    Title = x.Name,
                    IsLink = x.IsLink,
                    Path = x.Path
                }).ToList()
            };

            return View(model);
        }
    }
}
