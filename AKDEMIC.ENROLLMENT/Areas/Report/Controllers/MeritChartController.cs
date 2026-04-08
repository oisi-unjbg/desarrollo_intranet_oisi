using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.ViewModels.JobViewModels;
using AKDEMIC.REPOSITORY.Data;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Report")]
    [Route("reporte/cuadro-merito")]
    public class MeritChartController : BaseController
    {
        private readonly AkdemicContext _context;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITextSharpService _pdfSharpService;

        public MeritChartController(AkdemicContext context, IWebHostEnvironment hostingEnvironment, IConverter dinkConverter, IViewRenderService viewRenderService, ITextSharpService pdfSharpService)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _pdfSharpService = pdfSharpService;
        }
        /// <summary>
        /// Retorna la vista inicial de la vista de administrador para generar los cuadros de merito
        /// </summary>
        /// <returns>Vista inicial del reporte de cuadro de merito</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Método para generar el cuadro de merito de una escuela y ciclo específicos en un periodo académico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicYear">Ciclo académico</param>
        /// <param name="type">Tipo de cuadro (General, Tercio, Quinto, Décimo)</param>
        /// <returns></returns>
        [HttpGet("calcular-orden-merito")]
        public async Task<IActionResult> CalculateMeritOrder(Guid termId, Guid careerId, int academicYear, int type = 0)
        {
            if (termId == Guid.Empty || careerId == Guid.Empty)
                return BadRequest("Debe seleccionar todos los campos");

            //var curriculum = await _context.Curriculums.FirstOrDefaultAsync(x => x.Career.Code == careerCode && x.Code == curriculumCode);
            var career = await _context.Careers
                .Where(x => x.Id == careerId)
                .Include(x => x.Faculty)
                .FirstOrDefaultAsync();
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Id == termId);

            var studentMerits = new List<StudentMeritViewModel>();

            var academicYearCreditsList = await _context.AcademicYearCredits
                .Where(x => x.Curriculum.CareerId == career.Id && x.AcademicYear == academicYear)
                //.Select(x => x.Credits)
                .ToListAsync();

            var academicSummaries = await _context.AcademicSummaries
                .Where(x => x.CareerId == career.Id
                && x.StudentAcademicYear == academicYear
                && x.TermId == term.Id
                && x.TermHasFinished)
                .Include(x => x.Student)
                .ThenInclude(x => x.User)
                .Include(x => x.Student.AcademicProgram)
                .Include(x => x.Student.Curriculum)
                .ToListAsync();

            if (academicSummaries.Any(x => !x.TermHasFinished))
                return BadRequest("Alumnos presentan notas pendientes");

            if (academicSummaries.Count == 0)
                return BadRequest("No se encontraron alumnos con notas completas");

            var academicHistories = await _context.AcademicHistories
                .Where(x => x.Student.AcademicSummaries.Any(y => y.CareerId == career.Id) && x.TermId == term.Id && ((x.Type == ConstantHelpers.AcademicHistory.Types.REGULAR && !x.Validated) || x.Type == ConstantHelpers.AcademicHistory.Types.DIRECTED))
                .Select(x => new
                {
                    x.Id,
                    x.StudentId,
                    x.Grade,
                    x.Course.Credits,
                    x.Withdraw,
                    x.CourseId,
                    x.Approved,
                    x.SectionId,
                    x.Try
                })
                .ToListAsync();

            var approvedCreditsWeight = new int[] {
                100,
                99,
                98,
                97,
                96,
                95,
                94,
                93,
                92,
                91,
                90,
                89,
                88,
                87,
                86,
                85,
                84,
                83,
                82,
                81,
                80,
                79,
                78,
                77,
                76,
                75,
                74,
                73,
                72,
                71,
                70,
                69,
                68,
                67,
                66,
                65,
                64,
                63,
                62,
                61,
                60,
                59,
                58,
                57,
                56,
                55,
                54,
                53,
                52,
                51,
                50
            };

            foreach (var academicSummary in academicSummaries)
            {
                var academicYearCredits = academicYearCreditsList.Where(x => x.CurriculumId == academicSummary.CurriculumId).Select(x => x.Credits).FirstOrDefault();

                var studentAcademicHistories = academicHistories.Where(x => x.StudentId == academicSummary.StudentId).ToList();
                if (studentAcademicHistories.Count == 0)
                    continue;

                var averageGrade = studentAcademicHistories.Sum(x => x.Grade * x.Credits) / studentAcademicHistories.Sum(x => x.Credits);
                averageGrade = Math.Round(averageGrade, 2, MidpointRounding.AwayFromZero);

                var text = "";

                var studentMerit = new StudentMeritViewModel
                {
                    StudentId = academicSummary.StudentId,
                    Code = academicSummary.Student.User.UserName,
                    Name = academicSummary.Student.User.FullName,
                    AcademicProgram = academicSummary.Student.AcademicProgram.Code,
                    //Grade = academicSummary.WeightedAverageGrade,
                    Grade = averageGrade,
                    ApprovedCredits = academicSummary.ApprovedCredits,
                    DisapprovedCredits = academicSummary.TotalCredits - academicSummary.ApprovedCredits,
                    ApprovedAllCredits = academicSummary.TotalCredits == academicSummary.ApprovedCredits ? 1 : 0,
                    ApprovedCreditsIsGreater = academicSummary.ApprovedCredits >= academicYearCredits ? 1 : 0,
                    //EnrolledCreditsIsGreater = academicSummary.TotalCredits >= academicYearCredits ? 1 : 0,
                    EnrolledCreditsIsGreaterThanTwelve = academicSummary.TotalCredits >= 12 ? 1 : 0,
                    AcademicYearCredits = academicYearCredits,
                    CurriculumCode = academicSummary.Student.Curriculum.Code
                };

                /***********************************************************************************************
                 ***********************************************************************************************
                 * 2 -XX- aprobados > 0 y promedio > 0
                 ***********************************************************************************************
                 ***********************************************************************************************/

                if (studentMerit.ApprovedCredits > 0) text = text + "0";
                else text = text + "1";

                if (studentMerit.Grade > 0) text = text + "0";
                else text = text + "1";

                /***********************************************************************************************
                 ***********************************************************************************************
                 * 3 -X- CONTROL DEL 100% DE CREDITO SEMESTRAL APROBADO
                 ***********************************************************************************************
                 ***********************************************************************************************/

                if (academicSummary.ApprovedCredits >= academicYearCredits) text = text + "0";
                else text = text + "1";

                text = text + "--";

                /***********************************************************************************************
                 ***********************************************************************************************
                 * 4 -X- 2018-I Para priorizar por cantidad de creditos en caso de que no tenga el creditaje minimo del semestre (2018-09-26)
                 ***********************************************************************************************
                 ***********************************************************************************************/

                if (academicSummary.ApprovedCredits >= academicYearCredits) text = text + "000";
                else if (academicSummary.ApprovedCredits >= 12) text = text + "001";
                else text = text + approvedCreditsWeight[int.Parse(Math.Round(academicSummary.ApprovedCredits, 0, MidpointRounding.AwayFromZero).ToString())].ToString().PadLeft(3, '0');

                text = text + "....";

                /***********************************************************************************************
                 ***********************************************************************************************
                 * 5 -XX-  Crd des = Crd. Mat - Crd. Aprb
                 ***********************************************************************************************
                 ***********************************************************************************************/

                text = text + studentMerit.DisapprovedCredits.ToString().PadLeft(5, '0');

                text = text + "-";

                /***********************************************************************************************
                 ***********************************************************************************************
                 * 6 -XXX-  MODALIDAD DE MATRICULA
                 ***********************************************************************************************
                 ***********************************************************************************************/

                //PESO DE LAS MODALIDADES
                int canmat = 99;


                if (studentAcademicHistories.Any()) canmat = studentAcademicHistories.OrderByDescending(x => x.Try).FirstOrDefault().Try;

                if (canmat == 2) canmat = 1;

                if (canmat == 99)
                {
                }

                studentMerit.MaxTry = canmat;

                text = text + canmat.ToString().PadLeft(2, '0');
                //text = text + "01";

                text = text + "...";


                studentMerit.OrderPosition = text;

                studentMerit.PriorityLevel = studentMerit.ApprovedAllCredits
                    + studentMerit.ApprovedCreditsIsGreater
                    + studentMerit.EnrolledCreditsIsGreater
                    + studentMerit.EnrolledCreditsIsGreaterThanTwelve;
                studentMerits.Add(studentMerit);
            }

            /***********************************************************************************************
            ***********************************************************************************************
            * 6 -XXX- Orden de Nota
            ***********************************************************************************************
            ***********************************************************************************************/

            int orderGrade = 1;

            studentMerits = studentMerits
               .OrderByDescending(x => x.Grade)
               .ThenBy(x => x.Name)
               .ToList();

            foreach (var item in studentMerits)
            {
                item.OrderPosition = item.OrderPosition + orderGrade.ToString().PadLeft(3, '0');
                orderGrade++;
            }

            studentMerits = studentMerits
             .OrderBy(x => x.OrderPosition)
             .ToList();

            var meritOrder = 1;
            var total = 1;
            var previousGrade = 0.00M;

            var studentTotal = studentMerits.Count;

            var thirdQty = Math.Round(1.0 * studentTotal / 3.0, 0, MidpointRounding.AwayFromZero);
            var FifthQty = Math.Round(1.0 * studentTotal / 5.0, 0, MidpointRounding.AwayFromZero);
            var tenthQty = Math.Round(1.0 * studentTotal / 10.0, 0, MidpointRounding.AwayFromZero);

            foreach (var item in studentMerits)
            {
                if (total != 1 && previousGrade != item.Grade)
                    meritOrder++;

                item.MeritOrder = meritOrder;
                item.TotalOrder = total;

                item.MeritType = meritOrder <= tenthQty || meritOrder == 1 ? CORE.Helpers.ConstantHelpers.ACADEMIC_ORDER.UPPER_TENTH
                 : meritOrder <= FifthQty ? CORE.Helpers.ConstantHelpers.ACADEMIC_ORDER.UPPER_FIFTH
                 : meritOrder <= thirdQty ? CORE.Helpers.ConstantHelpers.ACADEMIC_ORDER.UPPER_THIRD
                 : CORE.Helpers.ConstantHelpers.ACADEMIC_ORDER.NONE;

                previousGrade = item.Grade;
                total++;
            }

            //foreach (var academicSummary in academicSummaries)
            //{
            //    var merit = studentMerits.Where(x => x.StudentId == academicSummary.StudentId).FirstOrDefault();
            //    if (merit == null) continue;

            //    academicSummary.MeritOrder = merit.MeritOrder;
            //    academicSummary.TotalOrder = merit.TotalOrder;
            //    academicSummary.MeritType = merit.MeritType;
            //}

            //await _context.SaveChangesAsync();

            var chartName = "CUADRO DE MÉRITOS";
            var additionalText = "";
            switch (type)
            {
                case 1:
                    studentMerits = studentMerits.Where(x => x.MeritType >= ConstantHelpers.ACADEMIC_ORDER.UPPER_THIRD).ToList();
                    chartName = "TERCIO SUPERIOR";
                    additionalText = "Art. 15 inciso d): El Tercio Superior lo constituirán la tercera parte superior de los estudiantes del Cuadro de Mérito Semestral o Promocional de cada Escuela Profesional.";
                    break;
                case 2:
                    studentMerits = studentMerits.Where(x => x.MeritType >= ConstantHelpers.ACADEMIC_ORDER.UPPER_FIFTH).ToList();
                    chartName = "QUINTO SUPERIOR";
                    additionalText = "Art. 15 inciso d): El Quinto Superior lo constituirán la quinta parte superior de los estudiantes del Cuadro de Mérito Semestral o Promocional de cada Escuela Profesional.";
                    break;
                case 3:
                    studentMerits = studentMerits.Where(x => x.MeritType >= ConstantHelpers.ACADEMIC_ORDER.UPPER_TENTH).ToList();
                    chartName = "DÉCIMO SUPERIOR";
                    additionalText = "Art. 15 inciso d): El Décimo Superior lo constituirán la décima parte superior de los estudiantes del Cuadro de Mérito Semestral o Promocional de cada Escuela Profesional.";
                    break;
                default:
                    break;
            }

            var model = new MeritChartPdfViewModel
            {
                ChartName = chartName,
                ChartAdditionalText = additionalText,
                Image1 = System.IO.Path.Combine(_hostingEnvironment.WebRootPath, @"images/peru-report.png"),
                Image2 = System.IO.Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png"),
                AcademicYear = ConstantHelpers.ACADEMIC_YEAR.TEXT[academicYear],
                Career = career.Name,
                Faculty = career.Faculty.Name,
                Term = term.Name,
                Students = studentMerits
                    .Select(x => new MeritChartPdfStudentViewModel
                    {
                        Number = x.TotalOrder,
                        MeritOrder = x.MeritOrder,
                        Code = x.Code,
                        Name = x.Name,
                        AcademicProgram = x.AcademicProgram,
                        AverageGrade = x.Grade,
                        Curriculum = x.CurriculumCode,
                        CurriculumCredits = x.AcademicYearCredits,
                        EnrolledCredits = x.ApprovedCredits + x.DisapprovedCredits,
                        ApprovedCredits = x.ApprovedCredits,
                        DisapprovedCredits = x.DisapprovedCredits,
                        Modality = ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.MaxTry],
                        Condition = x.DisapprovedCredits == 0 ? "INVICTO" : $"{x.DisapprovedCredits} CRD. DESAP."
                    }).ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 8, Bottom = 8, Left = 8, Right = 8 },
                DocumentTitle = $"CUADRO DE MERITOS {term.Name} {career.Code} {academicYear}",
                DPI = 380
            };

            if (type != 0)
            {
                globalSettings.DocumentTitle = globalSettings.DocumentTitle + $" {chartName}";
            }

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/MeritChartPdf.cshtml", model);
            var cssPath = @"file:///" + System.IO.Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/arial-family.css");

            var printTime = DateTime.UtcNow.ToDefaultTimeZone();

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 8,
                    Line = true,
                    Left = $"Fecha : {printTime.Day} de {ConstantHelpers.MONTHS.VALUES[printTime.Month]} del {printTime.Year} - Hora: {printTime:H:mm:ss} hrs.",
                    Center = "",
                    Right = "Pag: [page]/[toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            var fileByte = _dinkConverter.Convert(pdf);

            _pdfSharpService.AddWatermarkToAllPages(ref fileByte, "NO OFICIAL", 120);

            return File(fileByte, "application/pdf", globalSettings.DocumentTitle + ".pdf");
        }
        /// <summary>
        /// Retorna la lista de periodos donde existe un cuadro de mérito previamente generado en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto en formato Select2 con los periodos</returns>
        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            var terms = await _context.Terms
                .Where(x => x.AcademicSummaries.Any(y => y.MeritOrder > 0))
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            var active = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            return Ok(new { items = terms, selected = (active?.Id.ToString()) });
        }
        /// <summary>
        /// Retorna la lista de escuelas que tengan cuadro de mérito en el periodo indicado en formato para elementos Select2
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Objeto con las escuelas</returns>
        [HttpGet("periodos/{termId}/carreras/get")]
        public async Task<IActionResult> GetCareers(Guid termId)
        {
            var careers = await _context.Careers
                .Where(x => x.AcademicSummaries.Any(y => y.TermId == termId && y.MeritOrder > 0))
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToListAsync();

            return Ok(new { items = careers.OrderBy(x => x.text).ToList() });
        }
        /// <summary>
        /// Retorna la lista de ciclos académicos de una escuela en los cuales existe cuadro de mérito
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de ciclos</returns>
        [HttpGet("periodos/{termId}/carrera/{careerId}/ciclos/get")]
        public async Task<IActionResult> GetCareerAcademicYears(Guid termId, Guid careerId)
        {
            var academicSummaries = await _context.AcademicSummaries
                .Where(x => x.TermId == termId && x.CareerId == careerId && x.MeritOrder > 0)
                .Select(x => x.StudentAcademicYear)
                .ToListAsync();

            var academicYears = academicSummaries
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return Ok(new { items = academicYears });
        }
    }
}
