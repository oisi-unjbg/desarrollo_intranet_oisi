// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.JOBEXCHANGE.ViewModels.StudentGraduatedStaticSurveyViewModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Generals.Templates.Student;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Route("encuesta-laboral-egresados")]
    public class StudentGraduatedStaticSurveyController : BaseController
    {
        protected readonly AkdemicContext _context;
        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IRandomPasswordService _randomPasswordService;

        public StudentGraduatedStaticSurveyController(
            UserManager<ApplicationUser> userManager,
            IRandomPasswordService randomPasswordService,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IUserService userService,
            AkdemicContext context
        ) : base(userManager, userService)
        {
            _context = context;
            _randomPasswordService = randomPasswordService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var viewModel = await _context.Students
                .Where(x => x.UserId == user.Id)
                .Select(x => new StudentGraduatedSurveyInformation
                {
                    FullName = x.User.FullName,
                    Faculty = x.Career.Faculty.Name,
                    Career = x.Career.Name,
                    StudentPhoneNumber = x.User.PhoneNumber,
                    Dni = x.User.Dni,
                    GraduatedTerm = x.GraduationTermId == null ? "" : x.GraduationTerm.Name,
                    StudentAddressUbigeo = "",
                    StudentCurrentAddress = x.User.Address,
                    StudentEmail = x.User.Email,
                })
                .FirstOrDefaultAsync();

            return View(viewModel);
        }

        [HttpPost("guardar")]
        public async Task<IActionResult> Save(StudentGraduatedSurveyInformation viewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            var student = await _context.Students
                .Where(x => x.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (student == null)
                return BadRequest("Sucedio un error");

            var term = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .FirstOrDefaultAsync();

            if (term == null)
                return BadRequest("No se ha encontrado un periodo activo");

            var studentGraduatedSurvey = await _context.StudentGraduatedSurveys
                .Where(x => x.Student.UserId == user.Id && x.TermId == term.Id &&
                (x.Student.Status == ConstantHelpers.Student.States.GRADUATED || x.Student.Status == ConstantHelpers.Student.States.BACHELOR || x.Student.Status == ConstantHelpers.Student.States.QUALIFIED))
                .FirstOrDefaultAsync();

            if (studentGraduatedSurvey != null)
                return BadRequest("El estudiante ya ha completado la encuesta laboral de egresado");


            user.PhoneNumber = viewModel.StudentPhoneNumber;
            user.Address = viewModel.StudentCurrentAddress;
            user.Email = viewModel.StudentEmail;
            user.NormalizedEmail = viewModel.StudentEmail.ToUpper();
            //UBIGEO
            //Lugar de trabajo 

            //No tiene experiencia laboral
            if (!viewModel.HasWorkingExperience)
            {
                studentGraduatedSurvey = new StudentGraduatedSurvey
                {
                    StudentId = student.Id,
                    TermId = term.Id,
                    HasWorkingExperience = viewModel.HasWorkingExperience
                };

                await _context.StudentGraduatedSurveys.AddAsync(studentGraduatedSurvey);
                await _context.SaveChangesAsync();
                return Ok(studentGraduatedSurvey.Id);
            }

            //Tiene experiencia laboral
            if (string.IsNullOrEmpty(viewModel.WorkerStartDate))
                return BadRequest("Debe especificar una fecha de inicio de sus labores");

            var startDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.WorkerStartDate);
            DateTime? endDate = null;

            if (!string.IsNullOrEmpty(viewModel.WorkerEndDate))
            {
                endDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.WorkerEndDate);
            }
            string trimRuc = "";
            if (string.IsNullOrEmpty(viewModel.CompanyRuc))
                return BadRequest("Debe especificar el ruc de la empresa");

            var district = await _context.Districts
                .Where(x => x.Id == viewModel.DistrictId.Value)
                .FirstOrDefaultAsync();

            trimRuc = viewModel.CompanyRuc.Trim();

            //Existe una empresa con este ruc?
            var company = await _context.Companies
                .Where(x => x.RUC == trimRuc)
                .FirstOrDefaultAsync();

            var companyUser = await _context.Users
                .IgnoreQueryFilters()
                .Where(x => x.UserName == trimRuc)
                .FirstOrDefaultAsync();

            var role = await _context.Roles.Where(x => x.Name == ConstantHelpers.ROLES.ENTERPRISE).FirstOrDefaultAsync();

            string dummyEmail = $"{trimRuc}@correotemporal.com";


            //Si no existe la empresa , se hara el flujo para crear una empresa
            if (company == null)
            {
                //Si existe el usuario, validar que no se haya borrado
                if (companyUser != null)
                {
                    return BadRequest("Existe un usuario con el ruc de esta empresa, comunicarse con la oficina de tecnología de la información");
                }
                //Si no existe el usuario creamos primero el usuario

                companyUser = new ApplicationUser
                {
                    UserName = trimRuc,
                    NormalizedUserName = trimRuc.ToUpper(),
                    Email = dummyEmail,
                    NormalizedEmail = dummyEmail.ToUpper(),
                    FullName = viewModel.CompanyName,
                    Name = viewModel.CompanyName,
                    Address = viewModel.StudentCurrentAddress,
                    IsLockedOut = true,
                    BirthDate = DateTime.UtcNow,
                };

                var randomPassword = _randomPasswordService.GeneratePassword();
                var hashedPassword = _userManager.PasswordHasher.HashPassword(companyUser, randomPassword);

                companyUser.PasswordHash = hashedPassword;

                await _context.Users.AddAsync(companyUser);
                if (role != null)
                {
                    await _context.UserRoles.AddAsync(new ApplicationUserRole
                    {
                        RoleId = role.Id,
                        UserId = companyUser.Id
                    });
                }

                company = new Company
                {
                    CompanySizeId = viewModel.CompanySizeId.Value,
                    CompanyTypeId = viewModel.CompanyTypeId.Value,
                    EconomicActivityId = viewModel.EconomicActivityId.Value,
                    Description = viewModel.CompanyName,
                    RUC = trimRuc,
                    UserId = companyUser.Id,
                    FormationTime = DateTime.UtcNow,
                    IsExternalRequest = false,
                    IsFromSystem = true
                };

                await _context.Companies.AddAsync(company);
            }


            studentGraduatedSurvey = new StudentGraduatedSurvey
            {
                StudentId = student.Id,
                TermId = term.Id,
                HasWorkingExperience = viewModel.HasWorkingExperience,

                CompanyId = company.Id,
                EmploymentSituation = viewModel.EmploymentSituation,
                StartDate = startDate,
                EndDate = endDate,
                MainFunctions = viewModel.MainFunctions,
                Area = viewModel.WorkerArea,
                Position = viewModel.WorkerPosition,
                CurrentWork = viewModel.CurrentWork,
                AverageSalary = viewModel.AverageSalary,
                BossName = viewModel.BossName,
                BossEmail = viewModel.BossEmail,
                BossPhoneNumber = viewModel.BossPhoneNumber,
            };

            if (district != null)
                studentGraduatedSurvey.DistrictId = district.Id;

            await _context.StudentGraduatedSurveys.AddAsync(studentGraduatedSurvey);


            var studentExperience = new StudentExperience
            {
                Area = viewModel.WorkerArea,
                Position = viewModel.WorkerPosition,
                CurrentWork = viewModel.CurrentWork,
                CompanyName = viewModel.CompanyName,
                ContactName = viewModel.BossName,
                ContactNumber = viewModel.BossPhoneNumber,
                StudentId = student.Id,
                Description = viewModel.MainFunctions,
                StartDate = startDate,
                EndDate = endDate,
                CompanyId = company.Id,
                AverageSalary = viewModel.AverageSalary,
                BossName = viewModel.BossName,
                BossEmail = viewModel.BossEmail,
                BossPhoneNumber = viewModel.BossPhoneNumber,
                EmploymentSituation = viewModel.EmploymentSituation,
            };

            if (district != null)
                studentExperience.DistrictId = district.Id;

            await _context.StudentExperiences.AddAsync(studentExperience);
            await _context.SaveChangesAsync();
            return Ok(studentGraduatedSurvey.Id);
        }

        [HttpGet("{id}/constancia")]
        public async Task<IActionResult> Confirmation(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);

            var student = await _context.Students
                .Where(x => x.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (student == null)
                return Redirect("/");

            var studentGraduatedSurvey = await _context.StudentGraduatedSurveys
                .Where(x => x.StudentId == student.Id && x.Id == id)
                .FirstOrDefaultAsync();

            if (studentGraduatedSurvey == null)
                return Redirect("/");



            return View(studentGraduatedSurvey.Id);
        }

        [HttpGet("{id}/imprimir-pdf")]
        public async Task<IActionResult> PrintConstancyPDF(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);

            var student = await _context.Students
                .Where(x => x.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (student == null)
                return BadRequest("Sucedio un error");

            var studentGraduatedSurvey = await _context.StudentGraduatedSurveys
                .Where(x => x.StudentId == student.Id && x.Id == id)
                .Select(x => new StudentGraduatedStaticSurveyInformationTemplate
                {
                    Id = x.Id,
                    StudentId = x.StudentId,
                    TermId = x.TermId,
                    TermName = x.Term.Name,
                    PaternalSurname = x.Student.User.PaternalSurname,
                    MaternalSurname = x.Student.User.MaternalSurname,
                    Name = x.Student.User.Name,
                    CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES.ContainsKey(x.Student.User.CivilStatus)
                        ? ConstantHelpers.CIVIL_STATUS.VALUES[x.Student.User.CivilStatus] : "",
                    DocumentType = ConstantHelpers.DOCUMENT_TYPES.VALUES.ContainsKey(x.Student.User.DocumentType)
                        ? ConstantHelpers.DOCUMENT_TYPES.VALUES[x.Student.User.DocumentType] : "",
                    Document = x.Student.User.Document,
                    Sex = ConstantHelpers.SEX.VALUES.ContainsKey(x.Student.User.Sex)
                        ? ConstantHelpers.SEX.VALUES[x.Student.User.Sex] : "",
                    BirthDay = x.Student.User.BirthDate.Day.ToString(),
                    BirthMonth = x.Student.User.BirthDate.Month.ToString(),
                    BirthYear = x.Student.User.BirthDate.Year.ToString(),
                    StudentDepartmentName = x.Student.User.Department == null ? "" : x.Student.User.Department.Name,
                    StudentProvinceName = x.Student.User.Province == null ? "" : x.Student.User.Province.Name,
                    StudentDistrictName = x.Student.User.District == null ? "" : x.Student.User.District.Name,
                    StudentPhoneNumber = x.Student.User.PhoneNumber,
                    StudentEmail = x.Student.User.Email,
                    UserName = x.Student.User.UserName,
                    CareerName = x.Student.Career.Name,
                    FacultyName = x.Student.Career.Faculty.Name,
                    AdmissionTermName = x.Student.AdmissionTerm.Name,
                    GraduationTermName = x.Student.GraduationTerm == null ? "" : x.Student.GraduationTerm.Name,
                    CompanyName = x.Company == null ? "" : x.Company.User.Name,
                    CompanyType = x.Company == null ? "" : x.Company.CompanyType.Name,
                    BirthDate = x.Student.User.BirthDate,
                    Age = "-",
                    StartDate = x.StartDate.ToDateFormat(),
                    Area = x.Area,
                    MainFunctions = x.MainFunctions,
                    CurrentWork = x.CurrentWork
                })
                .FirstOrDefaultAsync();

            if (studentGraduatedSurvey == null)
                return BadRequest("Sucedio un error");

            var dateTimeNow = DateTime.UtcNow.AddHours(-5);

            if (studentGraduatedSurvey.BirthDate.Year > 1000)
            {
                var difference = dateTimeNow - studentGraduatedSurvey.BirthDate;
                double doubleAge = Math.Floor((double)difference.TotalDays / 365.25);
                int numberAge = (int)Math.Ceiling(doubleAge);
                studentGraduatedSurvey.Age = numberAge.ToString();
            }

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/StudentGraduatedStaticSurvey/PDF/_ConstancyPDF.cshtml", studentGraduatedSurvey);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", $"encuesta_egresado_{user.UserName}.pdf");
        }
    }
}
