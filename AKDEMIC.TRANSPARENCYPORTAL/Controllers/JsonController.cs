using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TRANSPARENCYPORTAL.Controllers
{
    public class JsonController : BaseController
    {
        private readonly ITermService _termService;
        private readonly IFacultyService _facultyService;
        private readonly AkdemicContext _context;
        private readonly ICareerService _careerService;

        public JsonController(
            ITermService termService,
            IFacultyService facultyService,
            AkdemicContext context,
            ICareerService careerService
            ) : base()
        {
            _termService = termService;
            _facultyService = facultyService;
            _context = context;
            _careerService = careerService;
        }

        [HttpGet("get-clasificadores-actas")]
        public async Task<IActionResult> GetActsSorter()
        {
            var result = await _context.Sorters
                .Select(x => new
                {
                    x.Id,
                    Text = x.Name
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("tipo-concursos/get")]
        public IActionResult GetCompetitionTypes()
        {
            var result = ConstantHelpers.COMPETITION.Type.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            return Ok(result);
        }

        [HttpGet("estado-concursos/get")]
        public IActionResult GetCompetitionStates()
        {
            var result = ConstantHelpers.COMPETITION.State.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            return Ok(result);
        }


        [HttpGet("tipo-archivos-concursos/get")]
        public IActionResult GetCompetitionFileTypes()
        {
            var result = ConstantHelpers.COMPETITION.FileType.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("temporal-convocatoria-year/get")]
        public IActionResult GetCompetitionYear()
        {
            var nowyear = DateTime.Now.Year;
            var minyear = 2017;
            var result = new[] { new { id = nowyear, text = nowyear } }.ToList();

            for (int i = nowyear - 1; i >= minyear; i--)
            {
                result.Add(new { id = i, text = i });
            }
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetLastTerms(int? yearDifference = 1)
        {
            var result = await _termService.GetLastTermsSelect2ClientSide(yearDifference);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers()
        {
            var result = await _careerService.GetAllAsSelect2ClientSide();
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties()
        {
            var result = await _facultyService.GetFacultiesSelect2ClientSide();
            return Ok(result);
        }
    }
}
