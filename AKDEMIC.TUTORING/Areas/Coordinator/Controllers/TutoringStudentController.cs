using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutoringStudentViewModels;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels;
using AKDEMIC.TUTORING.Controllers;
using AutoMapper;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Coordinator.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_COORDINATOR)]
    [Area("Coordinator")]
    [Route("coordinador/tutorados")]
    public class TutoringStudentController : BaseController
    {
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly IStudentService _studentService;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IMapper _mapper;
        private readonly IConverter _dinkConverter;

        public TutoringStudentController(ITutoringStudentService tutoringStudentService,
            ITutoringCoordinatorService tutoringCoordinatorService,
            IUserService userService, ITermService term,
            IDataTablesService dataTablesService,
            IStudentService studentService,
            IHostingEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IMapper mapper) : base(term, userService, dataTablesService)
        {
            _tutoringStudentService = tutoringStudentService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _studentService = studentService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _mapper = mapper;
        }

        /// <summary>
        /// Obtiene la vista inicial de los tutorados
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            var term = await _termService.GetActiveTerm();
            var coordinator = await _tutoringCoordinatorService.GetWithData(user.Id);

            ViewBag.TermName = term.Name;

            ViewBag.CareerName = coordinator.Career.Name;
            return View();
        }
        /// <summary>
        /// Obtiene una vista del detalle del tutorado segun los filtros
        /// </summary>
        /// <param name="id">Identificador del tutorado</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id, Guid termId)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id {id} inválido.");
            var tutoringStudent = await _tutoringStudentService.GetWithData(id, termId);
            if (tutoringStudent == null)
                return BadRequest($"Tutorado con id '{id}' no encontrado.");
            var model = await _studentService.GetStudentinformationById(id);
            var result = _mapper.Map<StudentViewModel>(model);
            return View(result);
        }

        /// <summary>
        /// Obtiene una lista de los tutorados segun la escuela profesional del coordiandor de tutoría
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutoringStudents(Guid term, string search)
        {
            var sentParameters = GetDatatableSentParameters();
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            var result = await _tutoringStudentService.GetTutoringStudentsAdminViewDatatable(sentParameters, term, search, coordinator.CareerId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte de los tutorados segun los filtros y la escuela profesional del coordiandor de tutoría logeado
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("pdf-student/{termId}")]
        public async Task<IActionResult> ExportPdfStudent(Guid termId, string search = null)
        {
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var sentParameters = GetDatatableSentParameters();
            var user = await GetCurrentUserAsync();
            var term = await _termService.Get(termId);
            var coordinator = await _tutoringCoordinatorService.GetWithData(user.Id);

            var result = await _tutoringStudentService.GetTutoringStudentsPdf(termId, search, coordinator.CareerId, null);

            var model = new ExportPdfTutoringStudentSchoolViewModel()
            {
                Career = coordinator.Career.Name,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month],
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                TermName = term.Name,
                Result = result.Select(x => new TutoringStudentSchoolPdfViewModel
                {
                    Name = x.Student.User.FullName,
                    Dni = x.Student.User.Dni,
                    Tutor = x.TutorTutoringStudents.Count != 0 ? x.TutorTutoringStudents.FirstOrDefault().Tutor.User.FullName : "",
                    Username = x.Student.User.UserName,
                    Sede = x.Student.Campus.Name,
                    CurrentAcademicYear = x.Student.CurrentAcademicYear.ToString(),
                    Career = x.Student.Career.Name,
                    AdmissionTerm = x.Student.AdmissionTerm.Name
                }).OrderBy(x => x.Tutor).ThenBy(x => x.Name).ToList()

            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/TutoringStudentSchool.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }
    }
}
