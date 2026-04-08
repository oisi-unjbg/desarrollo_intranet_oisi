using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.PDF.Models;
using AKDEMIC.PDF.Services.CreditConstancyGenerator.Models;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.PDF.Services.CreditConstancyGenerator
{
    public class CreditConstancyGeneratorService : ICreditConstancyGeneratorService
    {
        private readonly AkdemicContext _context;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserService _userService;
        private readonly IConverter _converter;

        public CreditConstancyGeneratorService(
            AkdemicContext context,
            IViewRenderService viewRenderService,
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor,
            IUserService userService,
            IConverter converter
            )
        {
            _context = context;
            _viewRenderService = viewRenderService;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _userService = userService;
            _converter = converter;
        }

        public async Task<Result> GeneratePdf(Guid recordHistoryId)
        {
            var recordHistory = await _context.RecordHistories.Where(x => x.Id == recordHistoryId).FirstOrDefaultAsync();
            var userLoggedIn = await _userService.GetUserByClaim(_httpContextAccessor.HttpContext.User);

            var student = await _context.Students.Where(x => x.Id == recordHistory.StudentId)
             .Select(x => new
             {
                 x.Id,
                 x.User.UserName,
                 x.User.Document,
                 x.User.FullName,
                 Career = x.Career.Name,
                 Faculty = x.Career.Faculty.Name,
                 x.CurriculumId,
                 CoursesId = x.AcademicHistories.Where(x => x.Approved).Select(x => x.CourseId).ToList()
             })
             .AsNoTracking()
             .FirstOrDefaultAsync();

            var academicYearCourses = await _context.AcademicYearCourses.Where(x => x.CurriculumId == student.CurriculumId)
                .Select(x => new
                {
                    x.AcademicYear,
                    x.CourseId,
                    x.IsElective,
                    x.Course.Credits
                })
                .AsNoTracking()
                .ToListAsync();


            var model = new CreditConstancyModel
            {
                LogoImgPath = Path.Combine(_webHostEnvironment.WebRootPath, @"images\themes\" + GeneralHelpers.GetTheme() + "/logo-report.png"),
                GeneratedBy = _httpContextAccessor.HttpContext.User.IsInRole(ConstantHelpers.ROLES.STUDENTS) ? null : userLoggedIn.FullName,
                Student = new StudentModel
                {
                    Career = student.Career,
                    Faculty = student.Faculty,
                    FullName = student.FullName,
                    UserName = student.UserName
                },
                AcademicYears = academicYearCourses
                .GroupBy(x => x.AcademicYear)
                .Select(x => new AcademicYearModel
                {
                    AcademicYear = x.Key,
                    Credits = x.Where(y => student.CoursesId.Contains(y.CourseId)).Sum(y => y.Credits)
                })
                .OrderBy(x => x.AcademicYear)
                .ToList()
            };

            #region PDF

            var htmlContent = await _viewRenderService.RenderToStringAsync("/Services/CreditConstancyGenerator/Pdf/Default/CreditConstancy.cshtml", model); //UNICA
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 15, Right = 15 },
                    DocumentTitle = "Constancia de Creditaje"
                },
                Objects = {
                    new DinkToPdf.ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = htmlContent,
                        WebSettings = {
                            DefaultEncoding = "utf-8"
                        }
                    }
                }
            };

            var fileByte = _converter.Convert(pdf);

            #endregion

            var result = new Result
            {
                PdfName = pdf.GlobalSettings.DocumentTitle,
                Pdf = fileByte
            };

            return result;
        }
    }
}
