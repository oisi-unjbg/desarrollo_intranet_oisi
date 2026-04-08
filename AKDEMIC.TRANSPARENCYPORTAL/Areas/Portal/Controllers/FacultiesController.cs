using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.FacultiesViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Student.Models.FacultiesViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("facultades")]
    [Area("Portal")]
    public class FacultiesController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly AkdemicContext _context;
        private readonly ICurriculumService _curriculumService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITermService _termService;
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;
        private readonly ITransparencyPortalGeneralFileService _transparencyPortalGeneralFileService;

        public FacultiesController(ICareerService careerService,
            IAcademicYearCourseService academicYearCourseService,
            IAcademicProgramService academicProgramService,
            AkdemicContext context,
            IDataTablesService dataTablesService,
            ITermService termService,
            ICurriculumService curriculumService,
            ITransparencyPortalGeneralService transparencyPortalGeneralService,
            ITransparencyPortalGeneralFileService transparencyPortalGeneralFileService) : base()
        {
            _dataTablesService = dataTablesService;
            _careerService = careerService;
            _curriculumService = curriculumService;
            _academicYearCourseService = academicYearCourseService;
            _academicProgramService = academicProgramService;
            _context = context;
            _termService = termService;
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
            _transparencyPortalGeneralFileService = transparencyPortalGeneralFileService;
        }

        public IActionResult Index() => View();

        [HttpGet("alumnado")]
        public IActionResult Faculties() => View();

        public class TpmDatatableResult
        {
            public string Faculty { get; set; }
            public string Career { get; set; }
            public string AcademicProgram { get; set; }
            public int Total { get; set; }
        }

        [HttpGet("listado/alumnado")]
        public async Task<IActionResult> ListFaculties(Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var studentSections = await _context.Students.Where(x => x.StudentSections.Any(y => y.Section.CourseTerm.TermId == termId))
                .Select(x => new
                {
                    x.CareerId,
                    x.AcademicProgramId
                })
                .ToListAsync();

            var careers = await _context.Careers
                .Select(x => new
                {
                    Faculty = x.Faculty.Name,
                    AcademicPrograms = x.AcademicPrograms.Select(y => new
                    {
                        y.Id,
                        y.Name
                    }).ToList(),
                    x.Name,
                    x.Id
                })
                .ToListAsync();

            var data = new List<TpmDatatableResult>();

            foreach (var item in careers)
            {
                if (item.AcademicPrograms.Any())
                {
                    foreach (var ap in item.AcademicPrograms)
                    {
                        data.Add(new TpmDatatableResult
                        {
                            Faculty = item.Faculty,
                            Career = item.Name,
                            AcademicProgram = ap.Name,
                            Total = studentSections.Where(x => x.CareerId == item.Id && x.AcademicProgramId == ap.Id).Count()
                        });
                    }
                }
                else
                {
                    data.Add(new TpmDatatableResult
                    {
                        Faculty = item.Faculty,
                        Career = item.Name,
                        AcademicProgram = "-",
                        Total = studentSections.Where(x => x.CareerId == item.Id).Count()
                    });
                }
            }

            data = data.OrderBy(x => x.Faculty).ThenBy(x => x.Career).ToList();

            int recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsTotal,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetLastTerms()
        {
            var terms = await _termService.GetAll();
            terms = terms.Where(x => x.Number == "1" || x.Number == "2").ToList();

            var term = terms.FirstOrDefault(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null)
            {
                term = terms
                    .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED)
                    .OrderByDescending(x => x.Year)
                    .ThenByDescending(x => x.Number)
                    .FirstOrDefault();
            }

            var query = terms.Where(x => x.Status != ConstantHelpers.TERM_STATES.INACTIVE).AsQueryable();
            if (term != null) query = query.Where(x => x.Year >= term.Year - 2);

            var result = query
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(new { items = result, selected = (term?.Id.ToString()) });
        }

        [HttpGet("plan-estudio")]
        public IActionResult Curriculum() => View();

        [HttpGet("listado/curriculum")]
        public async Task<IActionResult> ListCurriculum(Guid? careerId)
        {
            var curriculums = await _curriculumService.GetCurriculumsWithCareer();

            if (careerId.HasValue)
                curriculums = curriculums.Where(x => x.CareerId == careerId).ToList();

            if (curriculums.All(x => int.TryParse(x.Code, out int result)))
                curriculums = curriculums.Where(x => Convert.ToInt32(x.Code) < 80).ToList();

            var validCurriculums = new List<Curriculum>();

            foreach (var career in curriculums.GroupBy(x => x.CareerId).ToList())
            {
                var curriculumsByCareer = curriculums.Where(x => x.CareerId == career.Key).ToList();
                var currentCurriculum = curriculumsByCareer.OrderByDescending(x => x.Code).FirstOrDefault();
                var prevCurriculum = curriculumsByCareer.OrderByDescending(x => x.Code).Skip(1).FirstOrDefault();

                validCurriculums.Add(currentCurriculum);
                validCurriculums.Add(prevCurriculum);
            }

            var result = validCurriculums.Where(x => x != null).Select(x => new
            {
                x.Id,
                career = x.Career.Name,
                curriculum = x.Code,
                academicProgram = x.AcademicProgram?.Name,
                x.CurricularDesignFile
            }).OrderBy(x => x.career).ThenBy(x => x.curriculum).ToList();

            return Ok(new
            {
                data = result
            });

        }

        [HttpGet("plan-estudio/detalle/{id}")]
        public async Task<IActionResult> GetCurriculum(Guid id)
        {
            var curriculum = await _curriculumService.Get(id);
            var academicYearCourse = await _academicYearCourseService.GetCurriculumDetail(id);

            var result = academicYearCourse
                .Select(x => new CurriculumViewModel
                {
                    Cycle = x.Cycle,
                    CodeCourse = x.CodeCourse,
                    Credits = x.Credits,
                    PracticalHours = x.PracticalHours,
                    SeminarHours = x.SeminarHours,
                    TheoreticalHours = x.TheoreticalHours,
                    VirtualHours = x.VirtualHours,
                    NameCourse = x.NameCourse,
                    Requisites = x.Requisites.Select(y => new PreRequisiteViewModel { Name = y.Name }).ToList()
                }).ToList();

            var career = await _careerService.Get(curriculum.CareerId);

            return View(new DetailCurriculumViewModel
            {
                List = result,
                Career = career
            });
        }

        [HttpGet("posgrado")]
        public async Task<IActionResult> Postgraduate()
        {
            var information = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.POSTGRADUATE);
            var files = await _transparencyPortalGeneralFileService.GetAll(information.Id);

            var model = new PostgraduateViewModel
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

        [HttpGet("malla")]
        public IActionResult CurricularDesign()
            => View();
    }
}
