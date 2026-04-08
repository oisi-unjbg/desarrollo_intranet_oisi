using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.TutoringStudent.ViewModels.TutoringConstancyViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.TutoringStudent.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_STUDENT)]
    [Area("TutoringStudent")]
    [Route("tutorado/constancias")]
    public class TutoringConstancyController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        private readonly ITutorService _tutorService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringSessionService _tutoringSessionService;

        public TutoringConstancyController(
            ITutoringStudentService tutoringStudentService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            ITutoringSessionService tutoringSessionService,
            ITutorService tutorService,
            IConverter dinkConverter, IViewRenderService viewRenderService, IHostingEnvironment environment,
            ITutorTutoringStudentService tutorTutoringStudentService,
            IUserService userService,
            ITermService termService) : base(termService, userService)
        {
            _tutoringStudentService = tutoringStudentService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _tutorTutoringStudentService = tutorTutoringStudentService;
            _tutorService = tutorService;
            _tutoringSessionService = tutoringSessionService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de constancias
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Genera un reporte de constancia de tutoria para el estudiante logeado según los filtros
        /// </summary>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna el reporte en formato PDF</returns>
        [HttpGet("constancia")]
        public async Task<IActionResult> GeneratePdf(string tutorId, Guid termId)
        {
            var user = await GetCurrentUserAsync();
            var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);
            var exists = await _tutorTutoringStudentService.AnyByTutorIdAndTutoringStudentId(tutorId, tutoringStudent.StudentId, termId);
            if (!exists)
                return BadRequest($"No existe la relación entre tutor y tutorado.");
            var tutor = await _tutorService.GetWithData(tutorId);
            var term = await _termService.Get(termId);
            if (!await _tutoringSessionStudentService.AnyByTutorIdAndTutoringStudentId(tutoringStudent.StudentId, tutor.UserId, false, termId))
                return BadRequest("No cumple los requisitos mínimos para generar la constancia.");
            var model = new TutoringSessionPdfViewModel
            {
                CareerName = tutoringStudent.Student.Career.Name,
                TermName = term.Name,
                TutorName = tutor.User.FullName,
                TutoringStudentName = tutoringStudent.Student.User.FullName
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/TutoringStudent/Views/TutoringConstancy/TutoringSessionPdf.cshtml", model);

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Landscape,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 },
                },
                Objects =
                {
                    new DinkToPdf.ObjectSettings()
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings =
                        {
                            DefaultEncoding = "utf-8"
                        }
                    }
                }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", "Constancia de Tutoría.pdf");
        }
    }
}
