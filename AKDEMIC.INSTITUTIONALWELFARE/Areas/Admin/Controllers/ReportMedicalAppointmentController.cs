using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.HistorialDoctorViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles =
    ConstantHelpers.ROLES.SUPERADMIN + "," +
    ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
    ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE
    )]
    [Area("Admin")]
    [Route("reporte/citas-medicas")]
    public class ReportMedicalAppointmentController : BaseController
    {
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _dinkConverter;

        public ReportMedicalAppointmentController(
            IDataTablesService dataTablesService,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            AkdemicContext context
            ) : base(context, dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.MedicalAppointments.Where(y => y.Attended).AsNoTracking();


            if (!string.IsNullOrEmpty(startDate))
            {
                var dateStart = ConvertHelpers.DatepickerToUtcDateTime(startDate);
                query = query.Where(x => x.StartTimeMedicalCare >= dateStart);
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                var dateEnd = ConvertHelpers.DatepickerToUtcDateTime(endDate);
                query = query.Where(x => x.EndTimeMedicalCare <= dateEnd);
            }

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x =>
                    x.User.Name.ToLower().Contains(search) ||
                    x.User.PaternalSurname.ToLower().Contains(search) ||
                    x.User.MaternalSurname.ToLower().Contains(search) ||
                    x.User.UserName.ToLower().Contains(search) ||
                    x.User.FullName.ToLower().Contains(search));

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.StartTimeMedicalCare)
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                  .Select(x => new
                  {
                      x.Id,
                      x.User.UserName,
                      x.User.FullName,
                      start = x.StartTimeMedicalCare.ToLocalDateFormat(),
                      end = x.EndTimeMedicalCare.ToLocalDateFormat(),
                      doctor = x.Doctor.FullName
                  })
                  .ToListAsync();

            int recordsTotal = data.Count;

            var result = new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);

        }

        private string GetPersonSpecialty(string role)
        {
            switch (role)
            {
                case ConstantHelpers.ROLES.PSYCHOLOGY:
                    return "Psicólogo";

                case ConstantHelpers.ROLES.NUTRITION:
                    return "Nutricionista";

                case ConstantHelpers.ROLES.INFIRMARY:
                    return "Tópico";

                default:
                    return "-";
            }
        }

        private string GetAttendSpecialty(string role)
        {
            switch (role)
            {
                case ConstantHelpers.ROLES.PSYCHOLOGY:
                    return "Psicológica";

                case ConstantHelpers.ROLES.NUTRITION:
                    return "Nutricional";

                case ConstantHelpers.ROLES.INFIRMARY:
                    return "Tópica";

                default:
                    return "-";
            }
        }


        /// <summary>
        /// Genera la constancia de atencion, segun la cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("constancia")]
        public async Task<IActionResult> GenerateConstancy(Guid id)
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var yearinformation = await _context.YearInformations.Where(x => x.Year == DateTime.Now.Year).Select(x => x.Name).FirstOrDefaultAsync() ?? "";

            var result = await _context.MedicalAppointments.Where(x => x.Id == id)
                .Select(x => new HistoricalDoctorPdfViewModel
                {
                    YearInformation = yearinformation,
                    UserType = x.User.Type,
                    AcademicDepartment = x.User.Teachers.Where(y => y.UserId == x.UserId).Select(y => y.AcademicDepartment.Name).FirstOrDefault(),
                    Career = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    Term = term.Name,
                    UserFullName = $"{(string.IsNullOrEmpty(x.User.PaternalSurname) ? "" : $"{x.User.PaternalSurname} ")}{(String.IsNullOrEmpty(x.User.MaternalSurname) ? "" : $"{x.User.MaternalSurname}")}, {(String.IsNullOrEmpty(x.User.Name) ? "" : $"{x.User.Name}")}",
                    Doctor = x.Doctor.FullName,
                    Specialty = string.Join(", ", x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name).ToList()),
                    Date = x.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    AttendSpecialty = x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name).FirstOrDefault(),
                    PersonSpecialty = x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name).FirstOrDefault()
                }).FirstOrDefaultAsync();

            result.AttendSpecialty = GetAttendSpecialty(result.AttendSpecialty);
            result.PersonSpecialty = GetPersonSpecialty(result.PersonSpecialty);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Doctor/Views/HistoricalDoctor/Pdf/HistoricalDoctorPdf.cshtml", result);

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
            return File(fileByte, "application/pdf", "Constancia de Atención.pdf");
        }

    }
}
