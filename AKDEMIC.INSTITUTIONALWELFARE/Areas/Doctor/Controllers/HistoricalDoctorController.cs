using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareViewModels;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.HistorialDoctorViewModels;
using DinkToPdf.Contracts;
using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.ENTITIES.Models.Intranet;
using Bogus.Extensions;
using Bogus.DataSets;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.HistoricalDoctorViewModels;
using AKDEMIC.CORE.Extensions;
using System.Linq.Expressions;
using AKDEMIC.CORE.Structs;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY + "," + ConstantHelpers.ROLES.NUTRITION + "," + ConstantHelpers.ROLES.INFIRMARY + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Doctor")]
    [Route("doctor/historial-de-citas")]
    public class HistoricalDoctorController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IHostingEnvironment _hostingEnvironment;

        public HistoricalDoctorController(AkdemicContext context, UserManager<ApplicationUser> userManager,
            IConverter dinkConverter, IViewRenderService viewRenderService, IHostingEnvironment environment,
            IDataTablesService dataTablesService) : base(context, userManager)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Obtiene la vista inicial del historial de citas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de todas las citas que han sido atendidas a estudiantes
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("historial")]
        public async Task<IActionResult> GetHistoricalMedicalAppointmentDoctor()
        {

            var userId = _userManager.GetUserId(User);
            var result = await _context.MedicalAppointments.Where(x => x.DoctorId == userId && x.Attended).Select(x => new
            {
                id = x.Id,
                code = x.User.UserName,
                name = x.User.FullName,
                email = x.User.Email,
                date = x.StartTimeMedicalCare.ToLocalDateFormat(),
                reffered = x.Reffered
            }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la ficha de una cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <param name="toAdmin">Indicador del administrador</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha/{id}")]
        public async Task<IActionResult> HistoricalMedicalAppointmentDoctor(Guid id, bool? toAdmin = null)
        {
            if (id == null)
            {
                return Redirect("historial");
            }

            var medicalAppoitment = await _context.MedicalAppointments
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    PsychologicalRecordId = x.PsychologicalRecord.Id,
                    x.PsychologicalRecord.Isrehabilitated,
                    x.User.FullName,
                    x.User.BirthDate,
                    x.User.Sex,
                    x.User.Address,
                    x.User.Age,
                    x.User.PhoneNumber,
                    x.User.UserName,
                    x.User.Dni,
                    DepartamentName = x.User.District.Province.Department.Name,
                    UserType = x.User.Type,
                    AcademicDepartment = x.User.Teachers.Where(y => y.UserId == x.UserId).Select(y => y.AcademicDepartment.Name).FirstOrDefault(),
                    CareerName = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    CurrentAcademicYear = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.CurrentAcademicYear).FirstOrDefault(),
                    x.DoctorId,
                    DoctorRoles = x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name)
                        .ToList()
                })
                .FirstOrDefaultAsync();


            var listcurrentHistoricalDiagnostic = await _context.PsychologicRecordDiagnostics
                .Where(x => x.PsychologicalRecordId == medicalAppoitment.PsychologicalRecordId)
                .Select(x => new
                {
                    x.Id,
                    x.PsychologicalDiagnosticId,
                    x.DateHistorical
                })
                .ToListAsync();

            var currentHistoricalDiagnostic = Guid.Empty;
            if (listcurrentHistoricalDiagnostic.Count > 0)
            {
                currentHistoricalDiagnostic = listcurrentHistoricalDiagnostic.OrderByDescending(x => x.DateHistorical).FirstOrDefault().PsychologicalDiagnosticId;
            }


            var model = new PsychologicalRecordViewModel
            {
                Id = medicalAppoitment.PsychologicalRecordId,
                MedicalAppointmet = medicalAppoitment.Id,
                UserId = medicalAppoitment.UserId,
                UserType = medicalAppoitment.UserType,
                AcademicDepartment = medicalAppoitment.AcademicDepartment,
                DoctorView = "true",
                IsRehabilitaded = medicalAppoitment.Isrehabilitated,
                FullName = medicalAppoitment.FullName,
                Birthday = $"{medicalAppoitment.BirthDate:dd/MM/yyyy}",
                Sex = ConstantHelpers.SEX.VALUES.ContainsKey(medicalAppoitment.Sex) ?
                    ConstantHelpers.SEX.VALUES[medicalAppoitment.Sex] : "-",
                Address = string.IsNullOrEmpty(medicalAppoitment.Address) ? "" : medicalAppoitment.Address,
                Age = medicalAppoitment.Age,
                UserName = medicalAppoitment.UserName,
                DNI = medicalAppoitment.Dni,
                ComeFrom = medicalAppoitment.DepartamentName,
                CurrentAddress = medicalAppoitment.Address,
                CareerName = medicalAppoitment.CareerName,
                Cycle = medicalAppoitment.CurrentAcademicYear.ToString(),
                Phone = medicalAppoitment.PhoneNumber,
                currenthistoricaldiagnostic = currentHistoricalDiagnostic,
                ToAdmin = toAdmin.HasValue ? toAdmin.Value : false,
                SpeacialtyName = string.Join(", ", medicalAppoitment.DoctorRoles),
                DoctorId = medicalAppoitment.DoctorId
            };

            return View(model);
        }

        private string GetRoleSpecialty(string role)
        {
            switch (role)
            {
                case ConstantHelpers.ROLES.PSYCHOLOGY:
                    return "Psicología";

                case ConstantHelpers.ROLES.NUTRITION:
                    return "Nutrición";

                case ConstantHelpers.ROLES.INFIRMARY:
                    return "Salud";

                default:
                    return "-";
            }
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
            var userId = _userManager.GetUserId(User);
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var yearinformation = await _context.YearInformations.Where(x => x.Year == DateTime.Now.Year).Select(x => x.Name).FirstOrDefaultAsync() ?? "";

            var result = await _context.MedicalAppointments
                .Where(x => x.Id == id && x.DoctorId == userId && x.Attended == true)
                .Select(x => new HistoricalDoctorPdfViewModel
                {
                    YearInformation = yearinformation,
                    UserType = x.User.Type,
                    AcademicDepartment = x.User.Teachers.Where(y => y.UserId == x.UserId).Select(y => y.AcademicDepartment.Name).FirstOrDefault(),
                    Career = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    Term = term.Name,
                    UserFullName = $"{(string.IsNullOrEmpty(x.User.PaternalSurname) ? "" : $"{x.User.PaternalSurname} ")}{(String.IsNullOrEmpty(x.User.MaternalSurname) ? "" : $"{x.User.MaternalSurname}")}, {(String.IsNullOrEmpty(x.User.Name) ? "" : $"{x.User.Name}")}",
                    Doctor = x.Doctor.FullName,
                    Role = x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name).FirstOrDefault(),
                    Specialty = x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name).FirstOrDefault(),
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
            result.Specialty = GetRoleSpecialty(result.Role);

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

        /// <summary>
        /// Se refiere la cita a otro doctor
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros necesarios para referir al cita actual</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("referido/post")]
        public async Task<IActionResult> Set(AppointmentRefferedViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.Id == Guid.Empty)
                return BadRequest($"No se pudo encontrar la atención");
            var userId = _userManager.GetUserId(User);

            var result = await _context.MedicalAppointments
                .Where(x => x.DoctorId == userId && x.Id == model.Id && x.Attended)
                .FirstOrDefaultAsync();

            if (result == null)
                return BadRequest($"No se pudo encontrar la atención");
            result.Reffered = true;
            if (await _context.MedicalAppointments.AnyAsync(x => x.UserId == result.UserId && x.StartTimeMedicalCare == result.StartTimeMedicalCare && x.DoctorId == model.UserSpecialtiesId && x.Reffered))
                return BadRequest($"Esta cita ya fue referida");

            var medicalAppointment = new MedicalAppointment
            {
                DoctorId = model.UserSpecialtiesId,
                Observation = model.Observation,
                DateReffered = DateTime.UtcNow,
                UserId = result.UserId,
                Reffered = true

            };

            await _context.MedicalAppointments.AddAsync(medicalAppointment);

            var historicalReferred = new HistoricalReferredAppointment
            {
                DateReferred = DateTime.UtcNow,
                ReferredToDoctorId = model.UserSpecialtiesId,
                MedicalAppointmentId = result.Id,
                ReferredByDoctorId = userId
            };

            await _context.HistoricalReferredAppointments.AddAsync(historicalReferred);
            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Obtiene el historial referido de una cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("historial-referido/get/{id}")]
        public async Task<IActionResult> GetHistoricalReffered(Guid id)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);

            Expression<Func<HistoricalReferredAppointment, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                default:
                    orderByPredicate = ((x) => x.DateReferred);
                    break;
            }

            var query = _context.HistoricalReferredAppointments
                .Include(x => x.MedicalAppointment).Where(x => x.MedicalAppointmentId == id)
                   .AsNoTracking();


            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByDescendingCondition(sentParameters.OrderDirection == ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION, orderByPredicate)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw).Select(x => new
                {
                    id = x.Id,
                    referredBy = x.ReferredByDoctor.FullName,
                    referredTo = string.Join(", ", x.ReferredToDoctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name)),
                    dateReferred = x.DateReferred.ToLocalTime(),
                    observation = x.MedicalAppointment.Observation,
                }).ToListAsync();

            var recordsTotal = data.Count;

            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsTotal = recordsTotal,
                RecordsFiltered = recordsFiltered
            };
            return Ok(newResult);

        }

    }
}
