using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareViewModels;
using AKDEMIC.CORE.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.CORE.Helpers;
using System.Linq.Expressions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.Office2010.Excel;
using ClosedXML.Excel;
using System.IO;
using System.Data;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.INTRANET_ADMIN + "," +
        ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," +
        ConstantHelpers.ROLES.INFIRMARY + "," +
        ConstantHelpers.ROLES.PSYCHOLOGY + "," +
        ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
        ConstantHelpers.ROLES.ADMIN_SOCIAL_WORKER + "," +
        ConstantHelpers.ROLES.NUTRITION)]
    [Area("Admin")]
    [Route("admin/bienestar_institucional")]
    public class InstitutionalWelfareController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        public InstitutionalWelfareController(AkdemicContext context,
            IDataTablesService dataTablesService,
                        IConverter dinkConverter,
                                IWebHostEnvironment hostingEnvironment,
                                 IViewRenderService viewRenderService,
                                ITermService termService,
                                IStudentService studentService,
            UserManager<ApplicationUser> userManager) : base(context, userManager, termService, dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = dinkConverter;
            _studentService = studentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de bienestar institucional
        /// </summary>
        /// <returns></returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los estudiantes segun el filtro
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("students-datatable")]
        public async Task<IActionResult> GetStudents(Guid termId, Guid? facultyId = null, Guid? careerId = null, Guid? admissionTypeId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetInstitutionalWelfareStudentDatatable(sentParameters, termId, facultyId, careerId, admissionTypeId, searchValue);
            return Ok(result);
        }

        [HttpGet("constancia/{studentId}/periodo/{termId}")]
        public async Task<IActionResult> PrintSocioEconomicRecord(Guid studentId, Guid termId)
        {

            var data = await _studentService.GetStudentConstancy(studentId, termId);

            if (data == null)
                return BadRequest("No se ha encontrado una constancia");

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/InstitutionalWelfare/PDF/SocioEconomicConstancy.cshtml", data);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 9,
                    Line = false,
                    Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                    Center = "",
                    Right = "Pág: [page]/[toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename= {data.UserName}-constancia.pdf";
            return File(fileByte, "application/octet-stream");
        }

        [HttpGet("reporte-excel/get")]
        public async Task<IActionResult> GetExcelReport(Guid termId, Guid? facultyId = null, Guid? careerId = null, Guid? admissionTypeId = null, string searchValue = null)
        {
            var term = await _context.Terms
                .Where(x => x.Id == termId)
                .Select(x => new 
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            if (term == null)
                return BadRequest("Sucedio un error");

            var query = _context.Students
                            .Where(x => x.StudentSections.Any(y => y.Section.CourseTerm.TermId == termId))
                            .AsNoTracking();

            if (facultyId != null)
                query = query.Where(x => x.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.CareerId == careerId);

            if (admissionTypeId != null)
                query = query.Where(x => x.AdmissionTypeId == admissionTypeId);

            if (!string.IsNullOrEmpty(searchValue))
            {
                var trimSearch = searchValue.Trim();
                query = query.Where(x => x.User.UserName.ToUpper().Contains(trimSearch.ToUpper())
                        || x.User.FullName.ToUpper().Contains(trimSearch.ToUpper())
                        || x.User.PaternalSurname.ToUpper().Contains(trimSearch.ToUpper())
                        || x.User.MaternalSurname.ToUpper().Contains(trimSearch.ToUpper())
                        || x.User.Name.ToUpper().Contains(trimSearch.ToUpper()));
            }


            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Select(x => new
                {
                    id = x.Id,
                    names = x.User.Name,
                    paternalSurname = x.User.PaternalSurname,
                    maternalSurname = x.User.MaternalSurname,
                    userName = x.User.UserName,
                    fullname = x.User.FullName,
                    email = x.User.Email,
                    faculty = x.Career.Faculty.Name,
                    career = x.Career.Name,
                    phoneNumber = x.User.PhoneNumber,
                    hasStudentInformationTerm = x.StudentInformations.Any(y => y.TermId == termId && y.StudentId == x.Id),
                    hasOldStudentInformationTerm = x.StudentInformations.Any(y => y.TermId != termId && y.StudentId == x.Id),
                }).ToListAsync();

            var dt = new DataTable
            {
                TableName = $"ReporteDeFicha-{term.Name}"
            };

            dt.Columns.Add("CodigoEstudiante");
            dt.Columns.Add("Paterno");
            dt.Columns.Add("Materno");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Periodo Académico");
            dt.Columns.Add("Lleno la ficha este periodo");
            dt.Columns.Add("Lleno la ficha otro periodo");

            foreach (var item in data)
            {
                dt.Rows.Add(item.userName, item.paternalSurname, item.maternalSurname, item.names, item.email, item.career, term.Name , item.hasStudentInformationTerm ? "SI": "NO" , item.hasOldStudentInformationTerm? "SI" : "NO");
            }


            dt.AcceptChanges();

            var fileName = $"ReporteMatriculadosFichas-{term.Name}.xlsx";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("ficha-estudiante/{studentId}/periodo/{termId}")]
        public async Task<IActionResult> StudentInformationTerm(Guid studentId, Guid termId)
        {
            var student = await _studentService.Get(studentId);
            var term = await _termService.Get(termId);
            if (student == null || term == null)
                return RedirectToAction("Index");

            var model = new StudentInformationTermViewModel
            {
                StudentId = student.Id,
                TermId = term.Id
            };

            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == studentId && x.TermId == termId)
                .Select(x => new
                {

                    OriginDepartmentId = x.OriginDistrictId == null ? null : (Guid?)x.OriginDistrict.Province.DepartmentId,
                    OriginProvinceId = x.OriginDistrictId == null ? null : (Guid?)x.OriginDistrict.ProvinceId,
                    x.OriginDistrictId,
                    CurrentDepartmentId = x.Student.User.DepartmentId,
                    CurrentProvinceId = x.Student.User.ProvinceId,
                    CurrentDistrictId = x.Student.User.DistrictId
                })
                .FirstOrDefaultAsync();

            if (studentInformation != null)
            {
                model.OriginDistrictIdDefault = studentInformation.OriginDistrictId;
                model.OriginProvinceIdDefault = studentInformation.OriginProvinceId;
                model.OriginDepartmentIdDefault = studentInformation.OriginDepartmentId;

                model.CurrentDepartmentIdDefault = studentInformation.CurrentDepartmentId;
                model.CurrentProvinceIdDefault = studentInformation.CurrentProvinceId;
                model.CurrentDistrictIdDefault = studentInformation.CurrentDistrictId;
            }

            return View(model);
        }

        #region FichaEstudiante

        [HttpGet("ficha-estudiante/datos-personales/{studentId}/periodo/{termId}")]
        public async Task<IActionResult> PersonalInformationGet(Guid studentId, Guid termId)
        {
            var model = await _context.Students
                .Where(x => x.Id == studentId)
                .Select(x => new PersonalInformationViewModel
                {
                    StudentId = x.Id,
                    UserName = x.User.UserName,
                    PaternalSurname = x.User.PaternalSurname,
                    MaternalSurname = x.User.MaternalSurname,
                    Name = x.User.Name,
                    Dni = x.User.Dni,
                    CareerName = x.Career.Name,
                    FacultyName = x.Career.Faculty.Name,
                    BirthDate = x.User.BirthDate.ToLocalDateFormat(),
                    Age = DateTime.UtcNow.Year - x.User.BirthDate.Year,
                    Email = x.User.Email,
                    Sex = x.User.Sex,
                    CivilStatus = x.User.CivilStatus,
                    CurrentAcademicYear = x.CurrentAcademicYear,
                    CurrentAddress = x.User.Address,
                    CurrentPhoneNumber = x.User.PhoneNumber,
                })
                .FirstOrDefaultAsync();

            if (model == null)
                return BadRequest("No se pudo cargar la data del estudiante");

            var term = await _context.Terms
                .Where(x => x.Id == termId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            if (term == null)
                return BadRequest("El periodo indicado no existe");

            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == studentId && x.TermId == termId)
                .Select(x => new
                {
                    x.OriginAddress,
                    x.OriginPhoneNumber,
                    x.FullNameExternalPerson,
                    x.AddressExternalPerson,
                    x.EmailExternalPerson,
                    x.PhoneExternalPerson
                })
                .FirstOrDefaultAsync();

            model.TermId = term.Id;
            model.TermName = term.Name;

            if (studentInformation != null)
            {
                model.OriginAddress = studentInformation.OriginAddress;
                model.OriginPhoneNumber = studentInformation.OriginPhoneNumber;

                model.FullNameExternalPerson = studentInformation.FullNameExternalPerson;
                model.AddressExternalPerson = studentInformation.AddressExternalPerson;
                model.EmailExternalPerson = studentInformation.EmailExternalPerson;
                model.PhoneExternalPerson = studentInformation.PhoneExternalPerson;
            }

            return Ok(model);
        }

        /// <summary>
        /// Guarda los datos personales de la ficha del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion para modificar de la ficha del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("ficha-estudiante/datos-personales/post")]
        public async Task<IActionResult> PersonalInformationSave(PersonalInformationViewModel model)
        {
            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == model.StudentId && x.TermId == model.TermId)
                .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == model.TermId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            var student = await _context.Students
                .Include(x => x.User)
                .Where(x => x.Id == model.StudentId)
                .FirstOrDefaultAsync();

            if (student == null || term == null)
                return BadRequest("Sucedio un error");

            if (studentInformation == null)
            {
                studentInformation = new StudentInformation
                {
                    TermId = model.TermId,
                    StudentId = model.StudentId
                };
                await _context.StudentInformations.AddAsync(studentInformation);
            }

            student.User.Sex = model.Sex;
            student.User.CivilStatus = (byte)model.CivilStatus;
            student.User.DistrictId = model.CurrentDistrictId;
            student.User.ProvinceId = model.CurrentProvinceId;
            student.User.DepartmentId = model.CurrentDepartmentId;
            student.User.Address = model.CurrentAddress;
            student.User.PhoneNumber = model.CurrentPhoneNumber;



            studentInformation.CurrentPhoneNumber = model.CurrentPhoneNumber;
            studentInformation.OriginDistrictId = model.OriginDistrictId;
            studentInformation.OriginAddress = model.OriginAddress;
            studentInformation.OriginPhoneNumber = model.OriginPhoneNumber;
            studentInformation.FullNameExternalPerson = model.FullNameExternalPerson;
            studentInformation.AddressExternalPerson = model.AddressExternalPerson;
            studentInformation.EmailExternalPerson = model.EmailExternalPerson;
            studentInformation.PhoneExternalPerson = model.PhoneExternalPerson;

            if (student.StudentInformationId == null)
            {
                student.StudentInformationId = studentInformation.Id;
            }

            await _context.SaveChangesAsync();
            return Ok();

        }


        [HttpGet("ficha-estudiante/antecedentes-academicos/{studentId}/periodo/{termId}")]
        public async Task<IActionResult> AcademicBackgroundGet(Guid studentId, Guid termId)
        {
            var student = await _context.Students
                .Where(x => x.Id == studentId)
                .Select(x => new
                {
                    x.Id,
                    x.CareerId
                })
                .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == termId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            if (term == null || student == null)
                return BadRequest("Sucedio un error");

            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == studentId && x.TermId == termId)
                .Select(x => new
                {
                    x.OriginSchool,
                    x.OriginSchoolPlace,
                    x.SchoolType,
                    x.UniversityPreparationId,
                })
                .FirstOrDefaultAsync();
            var model = new AcademicBackgroundViewModel();

            if (studentInformation != null)
            {
                model.OriginSchool = studentInformation.OriginSchool;
                model.OriginSchoolPlace = studentInformation.OriginSchoolPlace;

                model.SchoolType = studentInformation.SchoolType;
                model.UniversityPreparationId = studentInformation.UniversityPreparationId;
            }

            return Ok(model);
        }

        /// <summary>
        /// Guarda los antecedentes academicos en la ficha del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene los antecedentes academicos del estudiante a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("ficha-estudiante/antecedentes-academicos/post")]
        public async Task<IActionResult> AcademicBackgroundSave(AcademicBackgroundViewModel model)
        {
            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == model.StudentId && x.TermId == model.TermId)
                .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == model.TermId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            var student = await _context.Students
                .Where(x => x.Id == model.StudentId)
                .FirstOrDefaultAsync();

            if (student == null || term == null)
                return BadRequest("Sucedio un error");

            if (studentInformation == null)
            {
                studentInformation = new StudentInformation
                {
                    TermId = model.TermId,
                    StudentId = model.StudentId
                };
                await _context.StudentInformations.AddAsync(studentInformation);
            }


            studentInformation.OriginSchool = model.OriginSchool;
            studentInformation.OriginSchoolPlace = model.OriginSchoolPlace;
            studentInformation.SchoolType = (byte)model.SchoolType;
            studentInformation.UniversityPreparationId = model.UniversityPreparationId;

            if (student.StudentInformationId == null)
            {
                student.StudentInformationId = studentInformation.Id;
            }

            await _context.SaveChangesAsync();

            return Ok();

        }

        [HttpGet("ficha-estudiante/economia/{studentId}/periodo/{termId}")]
        public async Task<IActionResult> EconomyGet(Guid studentId, Guid termId)
        {
            var student = await _context.Students
                .Where(x => x.Id == studentId)
                .Select(x => new
                {
                    x.Id,
                    x.CareerId
                })
                .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == termId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            if (term == null || student == null)
                return BadRequest("Sucedio un error");

            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == studentId && x.TermId == termId)
                .Select(x => new
                {
                    x.PrincipalPerson,
                    x.EconomicMethodFatherTutor,
                    x.DSectorFatherTutor,
                    x.DWorkConditionFatherTutor,
                    x.DEspecificActivityFatherTutor,
                    x.DBusyFatherTutor,
                    x.ISectorFatherTutor,
                    x.IWorkConditionFatherTutor,
                    x.IEspecificActivityFatherTutor,
                    x.EconomicMethodMother,
                    x.DSectorMother,
                    x.DWorkConditionMother,
                    x.DEspecificActivityMother,
                    x.DBusyMother,
                    x.ISectorMother,
                    x.IWorkConditionMother,
                    x.IEspecificActivityMother,
                    x.EconomicExpensesFeeding,
                    x.EconomicExpensesBasicServices,
                    x.EconomicExpensesEducation,
                    x.EconomicExpensesOthers,
                    x.FatherRemuneration,
                    x.MotherRemuneration,
                    x.StudentRemuneration,
                    x.OtherRemuneration,
                    x.TotalRemuneration,
                    x.StudentDependency,
                    x.StudentCoexistence,
                    x.FamilyRisk,
                    x.StudentWorkDedication,
                    x.StudentWorkDescription,
                    x.StudentWorkCondition,
                    x.AuthorizeCheck,
                    x.AuthorizedPersonFullName,
                    x.AuthorizedPersonAddress,
                    x.AuthorizedPersonPhone,
                })
                .FirstOrDefaultAsync();
            var model = new EconomyViewModel();

            if (studentInformation != null)
            {
                model.PrincipalPerson = studentInformation.PrincipalPerson;
                model.EconomicMethodFatherTutor = studentInformation.EconomicMethodFatherTutor;
                model.DSectorFatherTutor = studentInformation.DSectorFatherTutor;
                model.DWorkConditionFatherTutor = studentInformation.DWorkConditionFatherTutor;
                model.DEspecificActivityFatherTutor = studentInformation.DEspecificActivityFatherTutor;
                model.DBusyFatherTutor = studentInformation.DBusyFatherTutor;
                model.ISectorFatherTutor = studentInformation.ISectorFatherTutor;
                model.IWorkConditionFatherTutor = studentInformation.IWorkConditionFatherTutor;
                model.IEspecificActivityFatherTutor = studentInformation.IEspecificActivityFatherTutor;
                model.EconomicMethodMother = studentInformation.EconomicMethodMother;
                model.DSectorMother = studentInformation.DSectorMother;
                model.DWorkConditionMother = studentInformation.DWorkConditionMother;
                model.DEspecificActivityMother = studentInformation.DEspecificActivityMother;
                model.DBusyMother = studentInformation.DBusyMother;
                model.ISectorMother = studentInformation.ISectorMother;
                model.IWorkConditionMother = studentInformation.IWorkConditionMother;
                model.IEspecificActivityMother = studentInformation.IEspecificActivityMother;
                model.EconomicExpensesFeeding = studentInformation.EconomicExpensesFeeding;
                model.EconomicExpensesBasicServices = studentInformation.EconomicExpensesBasicServices;
                model.EconomicExpensesEducation = studentInformation.EconomicExpensesEducation;
                model.EconomicExpensesOthers = studentInformation.EconomicExpensesOthers;
                model.FatherRemuneration = studentInformation.FatherRemuneration;
                model.MotherRemuneration = studentInformation.MotherRemuneration;
                model.StudentRemuneration = studentInformation.StudentRemuneration;
                model.OtherRemuneration = studentInformation.OtherRemuneration;
                model.TotalRemuneration = studentInformation.TotalRemuneration;
                model.StudentDependency = studentInformation.StudentDependency;
                model.StudentCoexistence = studentInformation.StudentCoexistence;
                model.FamilyRisk = studentInformation.FamilyRisk;
                model.StudentWorkDedication = studentInformation.StudentWorkDedication;
                model.StudentWorkDescription = studentInformation.StudentWorkDescription;
                model.StudentWorkCondition = studentInformation.StudentWorkCondition;
                model.AuthorizeCheck = studentInformation.AuthorizeCheck;
                model.AuthorizedPersonFullName = studentInformation.AuthorizedPersonFullName;
                model.AuthorizedPersonAddress = studentInformation.AuthorizedPersonAddress;
                model.AuthorizedPersonPhone = studentInformation.AuthorizedPersonPhone;
            }

            return Ok(model);
        }

        /// <summary>
        /// Guarda la parte economica de la ficha del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la ficha del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("ficha-estudiante/economia/post")]
        public async Task<IActionResult> EconomySave(EconomyViewModel model)
        {
            var studentInformation = await _context.StudentInformations
                            .Where(x => x.StudentId == model.StudentId && x.TermId == model.TermId)
                            .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == model.TermId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            var student = await _context.Students
                .Where(x => x.Id == model.StudentId)
                .FirstOrDefaultAsync();

            if (student == null || term == null)
                return BadRequest("Sucedio un error");

            if (studentInformation == null)
            {
                studentInformation = new StudentInformation
                {
                    TermId = model.TermId,
                    StudentId = model.StudentId
                };
                await _context.StudentInformations.AddAsync(studentInformation);
            }

            studentInformation.PrincipalPerson = model.PrincipalPerson;
            studentInformation.EconomicMethodFatherTutor = model.EconomicMethodFatherTutor;
            studentInformation.DSectorFatherTutor = model.DSectorFatherTutor;
            studentInformation.DWorkConditionFatherTutor = model.DWorkConditionFatherTutor;
            studentInformation.DEspecificActivityFatherTutor = model.DEspecificActivityFatherTutor;
            studentInformation.DBusyFatherTutor = model.DBusyFatherTutor;
            studentInformation.ISectorFatherTutor = model.ISectorFatherTutor;
            studentInformation.IWorkConditionFatherTutor = model.IWorkConditionFatherTutor;
            studentInformation.IEspecificActivityFatherTutor = model.IEspecificActivityFatherTutor;
            studentInformation.EconomicMethodMother = model.EconomicMethodMother;
            studentInformation.DSectorMother = model.DSectorMother;
            studentInformation.DWorkConditionMother = model.DWorkConditionMother;
            studentInformation.DEspecificActivityMother = model.DEspecificActivityMother;
            studentInformation.DBusyMother = model.DBusyMother;
            studentInformation.ISectorMother = model.ISectorMother;
            studentInformation.IWorkConditionMother = model.IWorkConditionMother;
            studentInformation.IEspecificActivityMother = model.IEspecificActivityMother;
            studentInformation.EconomicExpensesFeeding = model.EconomicExpensesFeeding;
            studentInformation.EconomicExpensesBasicServices = model.EconomicExpensesBasicServices;
            studentInformation.EconomicExpensesEducation = model.EconomicExpensesEducation;
            studentInformation.EconomicExpensesOthers = model.EconomicExpensesOthers;
            studentInformation.FatherRemuneration = model.FatherRemuneration;
            studentInformation.MotherRemuneration = model.MotherRemuneration;
            studentInformation.StudentRemuneration = model.StudentRemuneration;
            studentInformation.OtherRemuneration = model.OtherRemuneration;
            studentInformation.TotalRemuneration = model.TotalRemuneration;
            studentInformation.StudentDependency = model.StudentDependency;
            studentInformation.StudentCoexistence = model.StudentCoexistence;
            studentInformation.FamilyRisk = model.FamilyRisk;
            studentInformation.StudentWorkDedication = model.StudentWorkDedication;
            studentInformation.StudentWorkDescription = model.StudentWorkDescription;
            studentInformation.StudentWorkCondition = model.StudentWorkCondition;
            studentInformation.AuthorizeCheck = model.AuthorizeCheck;
            studentInformation.AuthorizedPersonFullName = model.AuthorizedPersonFullName;
            studentInformation.AuthorizedPersonAddress = model.AuthorizedPersonAddress;
            studentInformation.AuthorizedPersonPhone = model.AuthorizedPersonPhone;

            if (student.StudentInformationId == null)
            {
                student.StudentInformationId = studentInformation.Id;
            }

            await _context.SaveChangesAsync();
            return Ok();

        }


        /// <summary>
        /// Obtiene la informacion familiar del estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("familiar/{studentId}/datatable")]
        public async Task<IActionResult> GetStudentFamilyDatatable(Guid studentId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var data = await _context.StudentFamilies
                .Where(x => x.StudentId == studentId)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    paternalName = x.PaternalName,
                    maternalName = x.MaternalName,
                    birthday = x.Birthday.ToLocalDateFormat(),
                    relationship = ConstantHelpers.STUDENT_FAMILY.RELATIONSHIPS.TYPE.ContainsKey(x.RelationshipInt) ?
                        ConstantHelpers.STUDENT_FAMILY.RELATIONSHIPS.TYPE[x.RelationshipInt] : "",
                    civilStatus = ConstantHelpers.CIVIL_STATUS.VALUES.ContainsKey(x.CivilStatusInt) ?
                        ConstantHelpers.CIVIL_STATUS.VALUES[x.CivilStatusInt] : "",
                    degreeInstruction = ConstantHelpers.STUDENT_FAMILY.CERTIFICATES.TYPE.ContainsKey(x.DegreeInstructionInt) ?
                        ConstantHelpers.STUDENT_FAMILY.CERTIFICATES.TYPE[x.DegreeInstructionInt] : "",
                    certificated = x.Certificated,
                    occupation = x.Occupation,
                    workcenter = x.WorkCenter,
                    location = x.Location,
                }).ToListAsync();

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = data.Count,
                RecordsTotal = data.Count
            });
        }

        /// <summary>
        /// Obtiene la informacion familiar del estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("familiar-salud/{studentId}/datatable")]
        public async Task<IActionResult> GetStudentFamilyHealthDatatable(Guid studentId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var data = await _context.StudentFamilies
                .Where(x => x.StudentId == studentId)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    paternalName = x.PaternalName,
                    maternalName = x.MaternalName,
                    relationship = ConstantHelpers.STUDENT_FAMILY.RELATIONSHIPS.TYPE.ContainsKey(x.RelationshipInt) ?
                        ConstantHelpers.STUDENT_FAMILY.RELATIONSHIPS.TYPE[x.RelationshipInt] : "",
                    x.IsSick,
                    x.DiseaseType,
                    x.SurgicalIntervention
                }).ToListAsync();

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = data.Count,
                RecordsTotal = data.Count
            });
        }

        /// <summary>
        /// Agrega una informacion familiar a un estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion familiar del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar/familiar")]
        public async Task<IActionResult> AddStudentFamily(StudentFamilyViewModel model)
        {
            var student = await _context.Students.Where(x => x.Id == model.StudentId).FirstOrDefaultAsync();

            if (!ModelState.IsValid) return BadRequest("Revise el formulario");

            if (student == null)
                return BadRequest("Sucedio un error");

            var studentFamily = new StudentFamily
            {
                StudentId = student.Id,
                Name = model.Name,
                PaternalName = model.PaternalName,
                MaternalName = model.MaternalName,
                Birthday = ConvertHelpers.DatepickerToUtcDateTime(model.Birthday),
                RelationshipInt = model.RelationshipInt,
                CivilStatusInt = model.CivilStatusInt,
                DegreeInstructionInt = model.DegreeInstructionInt,
                Certificated = model.Certificated,
                Occupation = model.Occupation,
                WorkCenter = model.WorkCenter,
                Location = model.Location
            };

            _context.StudentFamilies.Add(studentFamily);
            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Edita la informacion familiar del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene los campos de la informacion familiar del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/familiar")]
        public async Task<IActionResult> EditStudentFamily(StudentFamilyEditViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Revise el formulario");

            var studentFamily = await _context.StudentFamilies.Where(x => x.Id == model.StudentFamilyId).FirstOrDefaultAsync();

            if (studentFamily == null)
                return BadRequest("Sucedio un error");

            studentFamily.Name = model.Name;
            studentFamily.PaternalName = model.PaternalName;
            studentFamily.MaternalName = model.MaternalName;
            studentFamily.Birthday = ConvertHelpers.DatepickerToUtcDateTime(model.Birthday);
            studentFamily.RelationshipInt = model.RelationshipInt;
            studentFamily.CivilStatusInt = model.CivilStatusInt;
            studentFamily.DegreeInstructionInt = model.DegreeInstructionInt;
            studentFamily.Certificated = model.Certificated;
            studentFamily.Occupation = model.Occupation;
            studentFamily.WorkCenter = model.WorkCenter;
            studentFamily.Location = model.Location;

            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Obtiene la informacion familiar del estudiante
        /// </summary>
        /// <param name="Id">Identificador de la relacion estudiante-familia</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("familiar/get/{id}")]
        public async Task<IActionResult> GetStudentFamily(Guid id)
        {
            var result = await _context.StudentFamilies
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    paternalname = x.PaternalName,
                    maternalname = x.MaternalName,
                    birthday = x.Birthday.ToLocalDateFormat(),
                    relationship = x.RelationshipInt,
                    civilstatus = x.CivilStatusInt,
                    degreeinstruction = x.DegreeInstructionInt,
                    certificated = x.Certificated,
                    occupation = x.Occupation,
                    workcenter = x.WorkCenter,
                    location = x.Location,
                }).FirstOrDefaultAsync();

            return Ok(result);
        }

        /// <summary>
        /// Elimina la informacion familiar del estudiante
        /// </summary>
        /// <param name="Id">Identificador de la relacion familia-estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/familiar/{id}")]
        public async Task<IActionResult> DeleteStudentFamily(Guid id)
        {
            var studentFamily = await _context.StudentFamilies.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (studentFamily == null)
                return BadRequest("Sucedio un error");

            _context.StudentFamilies.Remove(studentFamily);
            await _context.SaveChangesAsync();
            return Ok();
        }


        /// <summary>
        /// Edita la informacion familiar del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion familiar del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/familiar-salud")]
        public async Task<IActionResult> EditStudentFamilyHealth(StudentFamilyHealEditViewModel model)
        {
            var studentFamily = await _context.StudentFamilies.Where(x => x.Id == model.StudentFamilyId).FirstOrDefaultAsync();

            if (studentFamily == null)
                return BadRequest("Sucedio un error");

            studentFamily.IsSick = model.IsSick;
            studentFamily.SurgicalIntervention = model.SurgicalIntervention;
            studentFamily.DiseaseType = model.DiseaseType;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("familiar-salud/get/{id}")]
        public async Task<IActionResult> GetStudentFamilyHealth(Guid id)
        {
            var result = await _context.StudentFamilies
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    paternalname = x.PaternalName,
                    maternalname = x.MaternalName,
                    diseaseType = x.DiseaseType,
                    isSick = x.IsSick,
                    surgicalIntervention = x.SurgicalIntervention
                }).FirstOrDefaultAsync();

            return Ok(result);
        }

        [HttpPost("ficha-estudiante/salud/post")]
        public async Task<IActionResult> HealthSave(HealthViewModel model)
        {
            var studentInformation = await _context.StudentInformations
                                        .Where(x => x.StudentId == model.StudentId && x.TermId == model.TermId)
                                        .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == model.TermId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            var student = await _context.Students
                .Where(x => x.Id == model.StudentId)
                .FirstOrDefaultAsync();

            if (student == null || term == null)
                return BadRequest("Sucedio un error");

            if (studentInformation == null)
            {
                studentInformation = new StudentInformation
                {
                    TermId = model.TermId,
                    StudentId = model.StudentId
                };
                await _context.StudentInformations.AddAsync(studentInformation);
            }

            studentInformation.IsSick = model.IsSick;
            studentInformation.TypeParentIllness = model.TypeParentIllness;
            studentInformation.HaveInsurance = model.HaveInsurance;
            studentInformation.InsuranceDescription = model.InsuranceDescription;

            if (student.StudentInformationId == null)
            {
                student.StudentInformationId = studentInformation.Id;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Guarda la parte de la salud de la ficha del estudiante
        /// </summary>
        /// <param name="model">Modelo que contieen los parametros de la salud a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ficha-estudiante/salud/{studentId}/periodo/{termId}")]
        public async Task<IActionResult> HealthGet(Guid studentId, Guid termId)
        {
            var student = await _context.Students
                            .Where(x => x.Id == studentId)
                            .Select(x => new
                            {
                                x.Id,
                                x.CareerId
                            })
                            .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == termId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            if (term == null || student == null)
                return BadRequest("Sucedio un error");

            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == studentId && x.TermId == termId)
                .Select(x => new
                {
                    x.IsSick,
                    x.TypeParentIllness,
                    x.HaveInsurance,
                    x.InsuranceDescription,
                })
                .FirstOrDefaultAsync();
            var model = new HealthViewModel();

            if (studentInformation != null)
            {
                model.IsSick = studentInformation.IsSick;
                model.TypeParentIllness = studentInformation.TypeParentIllness;
                model.HaveInsurance = studentInformation.HaveInsurance;
                model.InsuranceDescription = studentInformation.InsuranceDescription;
            }

            return Ok(model);
        }

        [HttpGet("ficha-estudiante/alimentacion/{studentId}/periodo/{termId}")]
        public async Task<IActionResult> FeedingGet(Guid studentId, Guid termId)
        {
            var student = await _context.Students
                            .Where(x => x.Id == studentId)
                            .Select(x => new
                            {
                                x.Id,
                                x.CareerId
                            })
                            .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == termId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            if (term == null || student == null)
                return BadRequest("Sucedio un error");

            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == studentId && x.TermId == termId)
                .Select(x => new
                {
                    x.BreakfastHome,
                    x.BreakfastPension,
                    x.BreakfastRelativeHome,
                    x.BreakfastOther,

                    x.LunchHome,
                    x.LunchPension,
                    x.LunchRelativeHome,
                    x.LunchOther,

                    x.DinnerHome,
                    x.DinnerPension,
                    x.DinnerRelativeHome,
                    x.DinnerOther,
                })
                .FirstOrDefaultAsync();
            var model = new FeedViewModel();

            if (studentInformation != null)
            {
                model.BreakfastHome = studentInformation.BreakfastHome;
                model.BreakfastPension = studentInformation.BreakfastPension;
                model.BreakfastRelativeHome = studentInformation.BreakfastRelativeHome;
                model.BreakfastOther = studentInformation.BreakfastOther;
                model.LunchHome = studentInformation.LunchHome;
                model.LunchPension = studentInformation.LunchPension;
                model.LunchRelativeHome = studentInformation.LunchRelativeHome;
                model.LunchOther = studentInformation.LunchOther;
                model.DinnerHome = studentInformation.DinnerHome;
                model.DinnerPension = studentInformation.DinnerPension;
                model.DinnerRelativeHome = studentInformation.DinnerRelativeHome;
                model.DinnerOther = studentInformation.DinnerOther;
            }

            return Ok(model);
        }


        /// <summary>
        /// Guarda la parte de la alimentacion de la ficha del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la ficha del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("ficha-estudiante/alimentacion/post")]
        public async Task<IActionResult> FeedingSave(FeedViewModel model)
        {
            var studentInformation = await _context.StudentInformations
                                                    .Where(x => x.StudentId == model.StudentId && x.TermId == model.TermId)
                                                    .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == model.TermId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            var student = await _context.Students
                .Where(x => x.Id == model.StudentId)
                .FirstOrDefaultAsync();

            if (student == null || term == null)
                return BadRequest("Sucedio un error");

            if (studentInformation == null)
            {
                studentInformation = new StudentInformation
                {
                    TermId = model.TermId,
                    StudentId = model.StudentId
                };
                await _context.StudentInformations.AddAsync(studentInformation);
            }

            studentInformation.BreakfastHome = model.BreakfastHome;
            studentInformation.BreakfastPension = model.BreakfastPension;
            studentInformation.BreakfastRelativeHome = model.BreakfastRelativeHome;
            studentInformation.BreakfastOther = model.BreakfastOther;
            studentInformation.LunchHome = model.LunchHome;
            studentInformation.LunchPension = model.LunchPension;
            studentInformation.LunchRelativeHome = model.LunchRelativeHome;
            studentInformation.LunchOther = model.LunchOther;
            studentInformation.DinnerHome = model.DinnerHome;
            studentInformation.DinnerPension = model.DinnerPension;
            studentInformation.DinnerRelativeHome = model.DinnerRelativeHome;
            studentInformation.DinnerOther = model.DinnerOther;

            if (student.StudentInformationId == null)
            {
                student.StudentInformationId = studentInformation.Id;
            }

            await SaveChangesAsync();
            return Ok();
        }

        [HttpGet("ficha-estudiante/vivienda/{studentId}/periodo/{termId}")]
        public async Task<IActionResult> LivingPlaceGet(Guid studentId, Guid termId)
        {
            var student = await _context.Students
                            .Where(x => x.Id == studentId)
                            .Select(x => new
                            {
                                x.Id,
                                x.CareerId
                            })
                            .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == termId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            if (term == null || student == null)
                return BadRequest("Sucedio un error");

            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == studentId && x.TermId == termId)
                .Select(x => new
                {
                    x.Tenure,
                    x.ContructionType,
                    x.ZoneType,
                    x.BuildType,
                    x.OtherTypeLivingPlace,
                    x.NumberFloors,
                    x.NumberRooms,
                    x.NumberKitchen,
                    x.NumberBathroom,
                    x.NumberLivingRoom,
                    x.NumberDinningRoom,
                    x.Water,
                    x.Drain,
                    x.LivingPlacePhone,
                    x.Light,
                    x.Internet,
                    x.TV,
                    x.HasPhone,
                    x.Radio,
                    x.Stereo,
                    x.Iron,
                    x.EquipPhone,
                    x.Laptop,
                    x.Closet,
                    x.Fridge,
                    x.PersonalLibrary,
                    x.EquipComputer
                })
                .FirstOrDefaultAsync();
            var model = new LivingPlaceViewModel();

            if (studentInformation != null)
            {
                model.Tenure = studentInformation.Tenure;
                model.ContructionType = studentInformation.ContructionType;
                model.ZoneType = studentInformation.ZoneType;
                model.BuildType = studentInformation.BuildType;
                model.OtherTypeLivingPlace = studentInformation.OtherTypeLivingPlace;
                model.NumberFloors = studentInformation.NumberFloors;
                model.NumberRooms = studentInformation.NumberRooms;
                model.NumberKitchen = studentInformation.NumberKitchen;
                model.NumberBathroom = studentInformation.NumberBathroom;
                model.NumberLivingRoom = studentInformation.NumberLivingRoom;
                model.NumberDinningRoom = studentInformation.NumberDinningRoom;
                model.Water = studentInformation.Water;
                model.Drain = studentInformation.Drain;
                model.LivingPlacePhone = studentInformation.LivingPlacePhone;
                model.Light = studentInformation.Light;
                model.Internet = studentInformation.Internet;
                model.TV = studentInformation.TV;
                model.HasPhone = studentInformation.HasPhone;
                model.Radio = studentInformation.Radio;
                model.Stereo = studentInformation.Stereo;
                model.Iron = studentInformation.Iron;
                model.EquipPhone = studentInformation.EquipPhone;
                model.Laptop = studentInformation.Laptop;
                model.Closet = studentInformation.Closet;
                model.Fridge = studentInformation.Fridge;
                model.PersonalLibrary = studentInformation.PersonalLibrary;
                model.EquipComputer = studentInformation.EquipComputer;
            }

            return Ok(model);
        }



        /// <summary>
        /// Guarda los datos de la vivienta de la ficha del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la parte de la vivienda de la ficha del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("ficha-estudiante/vivienda/post")]
        public async Task<IActionResult> LivingPlaceSave(LivingPlaceViewModel model)
        {
            var studentInformation = await _context.StudentInformations
                .Where(x => x.StudentId == model.StudentId && x.TermId == model.TermId)
                .FirstOrDefaultAsync();

            var term = await _context.Terms
                .Where(x => x.Id == model.TermId)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            var student = await _context.Students
                .Where(x => x.Id == model.StudentId)
                .FirstOrDefaultAsync();

            if (student == null || term == null)
                return BadRequest("Sucedio un error");

            if (studentInformation == null)
            {
                studentInformation = new StudentInformation
                {
                    TermId = model.TermId,
                    StudentId = model.StudentId
                };
                await _context.StudentInformations.AddAsync(studentInformation);
            }

            studentInformation.Tenure = model.Tenure;
            studentInformation.ContructionType = model.ContructionType;
            studentInformation.ZoneType = model.ZoneType;
            studentInformation.BuildType = model.BuildType;
            studentInformation.OtherTypeLivingPlace = model.OtherTypeLivingPlace;
            studentInformation.NumberFloors = model.NumberFloors;
            studentInformation.NumberRooms = model.NumberRooms;
            studentInformation.NumberKitchen = model.NumberKitchen;
            studentInformation.NumberBathroom = model.NumberBathroom;
            studentInformation.NumberLivingRoom = model.NumberLivingRoom;
            studentInformation.NumberDinningRoom = model.NumberDinningRoom;
            studentInformation.Water = model.Water;
            studentInformation.Drain = model.Drain;
            studentInformation.LivingPlacePhone = model.LivingPlacePhone;
            studentInformation.Light = model.Light;
            studentInformation.Internet = model.Internet;
            studentInformation.TV = model.TV;
            studentInformation.HasPhone = model.HasPhone;
            studentInformation.Radio = model.Radio;
            studentInformation.Stereo = model.Stereo;
            studentInformation.Iron = model.Iron;
            studentInformation.EquipPhone = model.EquipPhone;
            studentInformation.Laptop = model.Laptop;
            studentInformation.Closet = model.Closet;
            studentInformation.Fridge = model.Fridge;
            studentInformation.PersonalLibrary = model.PersonalLibrary;
            studentInformation.EquipComputer = model.EquipComputer;

            if (student.StudentInformationId == null)
            {
                student.StudentInformationId = studentInformation.Id;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        #endregion


        /// <summary>
        /// Obtiene la ficha psicologica del estudiante
        /// </summary>
        /// <param name="sid">Identificador del estudiante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha_psicologica/{sid}/get")]
        public async Task<IActionResult> PsychologicalRecord(Guid sid)
        {
            var student = await _context.Students.Where(x => x.Id == sid).Include(x => x.User.District.Province.Department).FirstOrDefaultAsync();

            if (student.PsychologicalRecordId == null)
            {
                var psychologicalRecord = new PsychologicalRecord
                {
                    CurrentDate = DateTime.UtcNow,
                };

                await _context.PsychologicalRecords.AddAsync(psychologicalRecord);
                student.PsychologicalRecordId = psychologicalRecord.Id;
                await _context.SaveChangesAsync();
            }
            var listCurrentHistoricalDiagnostic = await _context.PsychologicRecordDiagnostics.Where(x => x.PsychologicalRecordId == student.PsychologicalRecordId).ToListAsync();
            Guid currentHistoricalDiagnostic = Guid.Empty;
            if (listCurrentHistoricalDiagnostic.Count != 0)
            {
                currentHistoricalDiagnostic = listCurrentHistoricalDiagnostic.OrderByDescending(x => x.DateHistorical).FirstOrDefault().PsychologicalDiagnosticId;
            }

            var result = new PsychologicalRecordViewModel
            {
                Id = student.PsychologicalRecordId,
                DoctorView = "false",
                FullName = student.User.FullName,
                Birthday = $"{student.User.BirthDate:dd/MM/yyyy}",
                Sex = ConstantHelpers.SEX.VALUES.ContainsKey(student.User.Sex) ?
                        ConstantHelpers.SEX.VALUES[student.User.Sex] : "-",
                Address = string.IsNullOrEmpty(student.User.Address) == false ? "" : student.User.Address,
                Age = student.User.Age,
                UserName = student.User.UserName,
                DNI = student.User.Dni,
                ComeFrom = student.User.District.Province.Department.Name,
                CurrentAddress = student.User.Address,
                CareerName = student.Career.Name,
                Cycle = student.CurrentAcademicYear.ToString(),
                Phone = student.User.PhoneNumber,
                currenthistoricaldiagnostic = currentHistoricalDiagnostic
            };
            return View(result);

        }

        /// <summary>
        /// Obtiene la ficha nutricional del usuario
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha_nutricional/{userId}")]
        public async Task<IActionResult> NutritionalRecord(string userId)
        {
            var nutritionalRecord = await _context.NutritionalRecords
                .Where(x => x.MedicalAppointment.UserId == userId && x.MedicalAppointment.Attended)
                .OrderByDescending(x => x.MedicalAppointment.StartTimeMedicalCare)
                .Select(x => new NutritionalRecordViewModel
                {
                    Id = x.Id.Value,
                    MedicalAppointmentId = x.MedicalAppointment.Id,
                    UserId = x.MedicalAppointment.UserId,
                    FullName = x.MedicalAppointment.User.FullName,
                    CareerName = x.MedicalAppointment.User.Students.Where(y => y.UserId == x.MedicalAppointment.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    CurrentYearAcademy = x.MedicalAppointment.User.Students.Where(y => y.UserId == x.MedicalAppointment.UserId).Select(y => y.CurrentAcademicYear).FirstOrDefault(),
                    Age = x.MedicalAppointment.User.Age,
                    CurrentWeight = x.CurrentWeight,
                    UsualWeight = x.UsualWeight,
                    Size = x.Size,
                    BodyFatPercentage = x.BodyFatPercentage,
                    MediumArmCircumference = x.MediumArmCircumference,
                    WaistCircumference = x.WaistCircumference,
                    HipCircumference = x.HipCircumference,
                    IMC = x.IMC,
                    DiabetesAntecedent = x.DiabetesAntecedent,
                    TriglyceriesAntecedent = x.TriglyceriesAntecedent,
                    ThyroidAntecedent = x.ThyroidAntecedent,
                    HypertensionAntecedent = x.HypertensionAntecedent,
                    OtherAntecedent = x.OtherAntecedent,
                    PhysicalActivity = x.PhysicalActivity,
                    TypePhysicalActivity = x.TypePhysicalActivity,
                    FrequencyPhysicalActivity = x.FrequencyPhysicalActivity,
                    DurationPhysicalActivity = x.DurationPhysicalActivity,
                    TimeStartedPhysicalActivity = x.TimeStartedPhysicalActivity,

                    //FEEDING
                    /////////GENERAL
                    WholeMilk = x.WholeMilk,
                    SkimMilk = x.SkimMilk,
                    WholeYogurt = x.WholeYogurt,
                    SkimYogurt = x.SkimYogurt,
                    FreshCheese = x.FreshCheese,
                    PasteurizedCheese = x.PasteurizedCheese,
                    Egg = x.Egg,
                    Beef = x.Beef,
                    ChickenMeat = x.ChickenMeat,
                    SheepMeat = x.SheepMeat,
                    Fish = x.Fish,
                    SeaFood = x.SeaFood,
                    Sausage = x.Sausage,
                    Ham = x.Ham,
                    PorkCheese = x.PorkCheese,
                    Liver = x.Liver,
                    Tongue = x.Tongue,
                    Tripe = x.Tripe,

                    /////////VEGETABLES
                    Pea = x.Pea,
                    Vainite = x.Vainite,
                    Chard = x.Chard,
                    ChiliPepper = x.ChiliPepper,
                    Celery = x.Celery,
                    Aubergine = x.Aubergine,
                    Broccoli = x.Broccoli,
                    Onion = x.Onion,
                    Cauliflower = x.Cauliflower,
                    Corn = x.Corn,
                    Spinach = x.Spinach,
                    Lettuce = x.Lettuce,
                    Cabbage = x.Cabbage,
                    Beetraga = x.Beetraga,
                    Pumpkin = x.Pumpkin,
                    Tomato = x.Tomato,
                    Carrot = x.Carrot,

                    /////////FRUITS
                    Banana = x.Banana,
                    Plum = x.Plum,
                    Damascus = x.Damascus,
                    Peach = x.Peach,
                    Strawberry = x.Strawberry,
                    Grape = x.Grape,
                    Fig = x.Fig,
                    Kiwi = x.Kiwi,
                    Tangerine = x.Tangerine,
                    Orange = x.Orange,
                    Pear = x.Pear,
                    Watermelon = x.Watermelon,
                    Avocado = x.Avocado,
                    Coconut = x.Coconut,
                    Nuts = x.Nuts,


                    /////////CEREALS
                    TorataBread = x.TorataBread,
                    CrownBread = x.CrownBread,
                    FrenchBread = x.FrenchBread,
                    WholemealBread = x.WholemealBread,
                    Rice = x.Rice,
                    WhiteRice = x.WhiteRice,
                    IntegralRice = x.IntegralRice,
                    Paste = x.Paste,
                    Pizza = x.Pizza,
                    Quinoa = x.Quinoa,
                    Wheat = x.Wheat,
                    Cañihua = x.Cañihua,

                    /////////COOKIES
                    WaterCookie = x.WaterCookie,
                    SweetCookie = x.SweetCookie,
                    SaltyCookie = x.SaltyCookie,
                    SweetFillingCookie = x.SweetFillingCookie,

                    /////////PASTRIES_AND_DESSERTS
                    OrangeCake = x.OrangeCake,
                    ChocolateCake = x.ChocolateCake,
                    DecoratedCake = x.DecoratedCake,
                    ThreeMilkCake = x.ThreeMilkCake,
                    Pionono = x.Pionono,
                    Huarwero = x.Huarwero,
                    Strudel = x.Strudel,
                    RicePudding = x.RicePudding,
                    MazamorraEnvelope = x.MazamorraEnvelope,
                    Pudding = x.Pudding,
                    IceCream = x.IceCream,

                    /////////LEGUMBRES
                    Bean = x.Bean,
                    Pallar = x.Pallar,
                    Lentil = x.Lentil,
                    DriedPeas = x.DriedPeas,
                    DriedBeans = x.DriedBeans,
                    Chickpea = x.Chickpea,

                    /////////SUGAR
                    RefinedSugar = x.RefinedSugar,
                    Sweetener = x.Sweetener,
                    Jam = x.Jam,
                    Honey = x.Honey,
                    Chancaca = x.Chancaca,
                    Caramel = x.Caramel,
                    Jelly = x.Jelly,

                    /////////GRASAS
                    VegatableOil = x.VegatableOil,
                    OliveOil = x.OliveOil,
                    Butter = x.Butter,
                    Margarine = x.Margarine,
                    MilkCream = x.MilkCream,

                    /////////ADEREZO
                    Mayonnaise = x.Mayonnaise,
                    Mustard = x.Mustard,
                    Ketchup = x.Ketchup,
                    OtherSeasoning = x.OtherSeasoning,

                    /////////BEBIDAS
                    Soda = x.Soda,
                    LightSoda = x.LightSoda,
                    Juice = x.Juice,
                    LightJuice = x.LightJuice,
                    PureWater = x.PureWater,
                    Infusion = x.Infusion,
                    Te = x.Te,
                    Coffee = x.Coffee,

                    ///OTHERS
                    QuantityFood = x.QuantityFood,
                    IfCollation = x.IfCollation,
                    NumberCollation = x.NumberCollation,
                    DescriptionCollation = x.DescriptionCollation

                })
                .FirstOrDefaultAsync();
            return View(nutritionalRecord);
        }


        /// <summary>
        /// Guarda el registro nutricional del estudiante
        /// </summary>
        /// <param name="model">Identificador del registro institucional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("SaveNutritionalResponses/post")]
        public async Task<IActionResult> SaveNutritionalRecordResponses(NutritionalRecordViewModel model)
        {

            var nutritionalRecord = await _context.NutritionalRecords.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            if (nutritionalRecord == null)
                return BadRequest("Sucedio un error");

            var lstMedicalAppointments = await _context.NutritionalRecords
                .Where(x => x.MedicalAppointment.UserId == model.UserId)
                .ToListAsync();

            foreach (var item in lstMedicalAppointments)
            {
                item.CurrentStatus = false;
            }

            nutritionalRecord.CurrentStatus = true;


            nutritionalRecord.CurrentWeight = model.CurrentWeight;
            nutritionalRecord.UsualWeight = model.UsualWeight;
            nutritionalRecord.Size = model.Size;
            nutritionalRecord.BodyFatPercentage = model.BodyFatPercentage;
            nutritionalRecord.MediumArmCircumference = model.MediumArmCircumference;
            nutritionalRecord.WaistCircumference = model.WaistCircumference;
            nutritionalRecord.HipCircumference = model.HipCircumference;
            nutritionalRecord.IMC = model.IMC;
            nutritionalRecord.DiabetesAntecedent = model.DiabetesAntecedent;
            nutritionalRecord.TriglyceriesAntecedent = model.TriglyceriesAntecedent;
            nutritionalRecord.ThyroidAntecedent = model.ThyroidAntecedent;
            nutritionalRecord.HypertensionAntecedent = model.HypertensionAntecedent;
            nutritionalRecord.OtherAntecedent = model.OtherAntecedent;
            nutritionalRecord.PhysicalActivity = model.PhysicalActivity;
            nutritionalRecord.TypePhysicalActivity = model.TypePhysicalActivity;
            nutritionalRecord.FrequencyPhysicalActivity = model.FrequencyPhysicalActivity;
            nutritionalRecord.DurationPhysicalActivity = model.DurationPhysicalActivity;
            nutritionalRecord.TimeStartedPhysicalActivity = model.TimeStartedPhysicalActivity;

            //FEEDING
            /////////GENERAL
            nutritionalRecord.WholeMilk = model.WholeMilk;
            nutritionalRecord.SkimMilk = model.SkimMilk;
            nutritionalRecord.WholeYogurt = model.WholeYogurt;
            nutritionalRecord.SkimYogurt = model.SkimYogurt;
            nutritionalRecord.FreshCheese = model.FreshCheese;
            nutritionalRecord.PasteurizedCheese = model.PasteurizedCheese;
            nutritionalRecord.Egg = model.Egg;
            nutritionalRecord.Beef = model.Beef;
            nutritionalRecord.ChickenMeat = model.ChickenMeat;
            nutritionalRecord.SheepMeat = model.SheepMeat;
            nutritionalRecord.Fish = model.Fish;
            nutritionalRecord.SeaFood = model.SeaFood;
            nutritionalRecord.Sausage = model.Sausage;
            nutritionalRecord.Ham = model.Ham;
            nutritionalRecord.PorkCheese = model.PorkCheese;
            nutritionalRecord.Liver = model.Liver;
            nutritionalRecord.Tongue = model.Tongue;
            nutritionalRecord.Tripe = model.Tripe;

            /////////VEGETABLES
            nutritionalRecord.Pea = model.Pea;
            nutritionalRecord.Vainite = model.Vainite;
            nutritionalRecord.Chard = model.Chard;
            nutritionalRecord.ChiliPepper = model.ChiliPepper;
            nutritionalRecord.Celery = model.Celery;
            nutritionalRecord.Aubergine = model.Aubergine;
            nutritionalRecord.Broccoli = model.Broccoli;
            nutritionalRecord.Onion = model.Onion;
            nutritionalRecord.Cauliflower = model.Cauliflower;
            nutritionalRecord.Corn = model.Corn;
            nutritionalRecord.Spinach = model.Spinach;
            nutritionalRecord.Lettuce = model.Lettuce;
            nutritionalRecord.Cabbage = model.Cabbage;
            nutritionalRecord.Beetraga = model.Beetraga;
            nutritionalRecord.Pumpkin = model.Pumpkin;
            nutritionalRecord.Tomato = model.Tomato;
            nutritionalRecord.Carrot = model.Carrot;

            /////////FRUITS
            nutritionalRecord.Banana = model.Banana;
            nutritionalRecord.Plum = model.Plum;
            nutritionalRecord.Damascus = model.Damascus;
            nutritionalRecord.Peach = model.Peach;
            nutritionalRecord.Strawberry = model.Strawberry;
            nutritionalRecord.Grape = model.Grape;
            nutritionalRecord.Fig = model.Fig;
            nutritionalRecord.Kiwi = model.Kiwi;
            nutritionalRecord.Tangerine = model.Tangerine;
            nutritionalRecord.Orange = model.Orange;
            nutritionalRecord.Pear = model.Pear;
            nutritionalRecord.Watermelon = model.Watermelon;
            nutritionalRecord.Avocado = model.Avocado;
            nutritionalRecord.Coconut = model.Coconut;
            nutritionalRecord.Nuts = model.Nuts;


            /////////CEREALS
            nutritionalRecord.TorataBread = model.TorataBread;
            nutritionalRecord.CrownBread = model.CrownBread;
            nutritionalRecord.FrenchBread = model.FrenchBread;
            nutritionalRecord.WholemealBread = model.WholemealBread;
            nutritionalRecord.Rice = model.Rice;
            nutritionalRecord.WhiteRice = model.WhiteRice;
            nutritionalRecord.IntegralRice = model.IntegralRice;
            nutritionalRecord.Paste = model.Paste;
            nutritionalRecord.Pizza = model.Pizza;
            nutritionalRecord.Quinoa = model.Quinoa;
            nutritionalRecord.Wheat = model.Wheat;
            nutritionalRecord.Cañihua = model.Cañihua;

            /////////COOKIES
            nutritionalRecord.WaterCookie = model.WaterCookie;
            nutritionalRecord.SweetCookie = model.SweetCookie;
            nutritionalRecord.SaltyCookie = model.SaltyCookie;
            nutritionalRecord.SweetFillingCookie = model.SweetFillingCookie;

            /////////PASTRIES_AND_DESSERTS
            nutritionalRecord.OrangeCake = model.OrangeCake;
            nutritionalRecord.ChocolateCake = model.ChocolateCake;
            nutritionalRecord.DecoratedCake = model.DecoratedCake;
            nutritionalRecord.ThreeMilkCake = model.ThreeMilkCake;
            nutritionalRecord.Pionono = model.Pionono;
            nutritionalRecord.Huarwero = model.Huarwero;
            nutritionalRecord.Strudel = model.Strudel;
            nutritionalRecord.RicePudding = model.RicePudding;
            nutritionalRecord.MazamorraEnvelope = model.MazamorraEnvelope;
            nutritionalRecord.Pudding = model.Pudding;
            nutritionalRecord.IceCream = model.IceCream;

            /////////LEGUMBRES
            nutritionalRecord.Bean = model.Bean;
            nutritionalRecord.Pallar = model.Pallar;
            nutritionalRecord.Lentil = model.Lentil;
            nutritionalRecord.DriedPeas = model.DriedPeas;
            nutritionalRecord.DriedBeans = model.DriedBeans;
            nutritionalRecord.Chickpea = model.Chickpea;

            /////////SUGAR
            nutritionalRecord.RefinedSugar = model.RefinedSugar;
            nutritionalRecord.Sweetener = model.Sweetener;
            nutritionalRecord.Jam = model.Jam;
            nutritionalRecord.Honey = model.Honey;
            nutritionalRecord.Chancaca = model.Chancaca;
            nutritionalRecord.Caramel = model.Caramel;
            nutritionalRecord.Jelly = model.Jelly;

            /////////GRASAS
            nutritionalRecord.VegatableOil = model.VegatableOil;
            nutritionalRecord.OliveOil = model.OliveOil;
            nutritionalRecord.Butter = model.Butter;
            nutritionalRecord.Margarine = model.Margarine;
            nutritionalRecord.MilkCream = model.MilkCream;

            /////////ADEREZO
            nutritionalRecord.Mayonnaise = model.Mayonnaise;
            nutritionalRecord.Mustard = model.Mustard;
            nutritionalRecord.Ketchup = model.Ketchup;
            nutritionalRecord.OtherSeasoning = model.OtherSeasoning;

            /////////BEBIDAS
            nutritionalRecord.Soda = model.Soda;
            nutritionalRecord.LightSoda = model.LightSoda;
            nutritionalRecord.Juice = model.Juice;
            nutritionalRecord.LightJuice = model.LightJuice;
            nutritionalRecord.PureWater = model.PureWater;
            nutritionalRecord.Infusion = model.Infusion;
            nutritionalRecord.Te = model.Te;
            nutritionalRecord.Coffee = model.Coffee;

            ///OTHERS
            nutritionalRecord.QuantityFood = model.QuantityFood;
            nutritionalRecord.IfCollation = model.IfCollation;
            nutritionalRecord.NumberCollation = model.NumberCollation;
            nutritionalRecord.DescriptionCollation = model.DescriptionCollation;

            var medicalAppointment = await _context.MedicalAppointments.FindAsync(model.MedicalAppointmentId);
            medicalAppointment.Attended = true;
            medicalAppointment.EndTimeMedicalCare = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);
            return Ok();

        }

        /// <summary>
        /// Obtiene la informacion del motivo para la consulta posicologica
        /// </summary>
        /// <param name="pid">Identificador del registro psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{pid}/ficha_psicologica_motivo_consulta/get")]
        public async Task<IActionResult> GetMedicalConsultReason(Guid pid)
        {
            var result = await _context.MedicalConsultReasons.Where(x => x.PsychologicalRecordId == pid).OrderByDescending(x => x.DateHistorical).Select(x => new
            {
                description = x.Description,
                datehistorical = x.DateHistorical.ToLocalDateFormat(),
                editable = false

            }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el historial de la ficha psicologica del estudiante
        /// </summary>
        /// <param name="pid">Identificador del registro de la ficha psicologica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{pid}/ficha_psicologica_antecedentes_personales/get")]
        public async Task<IActionResult> GetMedicalPersonalHistories(Guid pid)
        {
            var result = await _context.MedicalPersonalHistories.Where(x => x.PsychologicalRecordId == pid).OrderByDescending(x => x.DateHistorical).Select(x => new
            {
                description = x.Description,
                datehistorical = x.DateHistorical.ToLocalDateFormat(),
                editable = false

            }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el historial de la ficha psicologica familiar
        /// </summary>
        /// <param name="pid">Identificador del registro psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{pid}/ficha_psicologica_historia_familiar/get")]
        public async Task<IActionResult> GetMedicalFamilyHistories(Guid pid)
        {
            var result = await _context.MedicalFamilyHistories.Where(x => x.PsychologicalRecordId == pid).OrderByDescending(x => x.DateHistorical).Select(x => new
            {
                description = x.Description,
                datehistorical = x.DateHistorical.ToLocalDateFormat(),
                editable = false

            }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene las observaciones de la ficha psicologica
        /// </summary>
        /// <param name="pid">Identificador del registro psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{pid}/ficha_psicologica_observaciones/get")]
        public async Task<IActionResult> GetMedicalObservations(Guid pid)
        {
            var result = await _context.MedicalObservations.Where(x => x.PsychologicalRecordId == pid).OrderByDescending(x => x.DateHistorical).Select(x => new
            {
                description = x.Description,
                datehistorical = x.DateHistorical.ToLocalDateFormat(),
                editable = false

            }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de las impresiones de diagnostico de la ficha psicologica
        /// </summary>
        /// <param name="pid">Identificador del registro psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{pid}/ficha_psicologica_impresiones_diagnosticas/get")]
        public async Task<IActionResult> GetMedicalDiagnosticImpressions(Guid pid)
        {
            var result = await _context.MedicalDiagnosticImpressions.Where(x => x.PsychologicalRecordId == pid).OrderByDescending(x => x.DateHistorical).Select(x => new
            {
                description = x.Description,
                datehistorical = x.DateHistorical.ToLocalDateFormat(),
                editable = false

            }).ToListAsync();


            return Ok(result);

        }

        /// <summary>
        /// Obtiene un historial de los diagnosticos psicologicos
        /// </summary>
        /// <param name="pid">Identificador del registro psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("diagnostico-historico/{pid}/get")]
        public async Task<IActionResult> GetDatesHistoricalDiagnostics(Guid pid)
        {
            var result = await _context.PsychologicRecordDiagnostics.Where(x => x.PsychologicalRecordId == pid).OrderByDescending(x => x.DateHistorical).Select(x => new
            {
                description = x.PsychologicalDiagnostic.Description,
                code = x.PsychologicalDiagnostic.Code,
                datehistorical = x.DateHistorical.ToLocalDateFormat()

            }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Guarda el recorda psicologico del estudiante
        /// </summary>
        /// <param name="model">Modelo que contieen los parametros para el registro psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("GuardarTodo")]
        public async Task<IActionResult> SaveAll(PsychologicalRecordViewModel model)
        {
            var dateUtcTimeNow = DateTime.UtcNow;

            try
            {
                var lstMedicalConsultReason = JsonConvert.DeserializeObject<IEnumerable<MedicalConsultReason>>(model.listmedicalconsultreason, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                var lstMedicalPersonalHistory = JsonConvert.DeserializeObject<IEnumerable<MedicalPersonalHistory>>(model.listmedicalpersonalhistory, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                var lstMedicalFamilyHistory = JsonConvert.DeserializeObject<IEnumerable<MedicalFamilyHistory>>(model.listmedicalfamilyhistory, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                var lstMedicalObservation = JsonConvert.DeserializeObject<IEnumerable<MedicalObservation>>(model.listmedicalobservation, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                var lstMedicalDiagnosticImpression = JsonConvert.DeserializeObject<IEnumerable<MedicalDiagnosticImpression>>(model.listmedicaldiagnosticimpression, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });


                var psychologicalRecord = await _context.PsychologicalRecords.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                psychologicalRecord.Isrehabilitated = model.IsRehabilitaded;

                if (model.DoctorView == "true")
                {
                    var doctorId = _userManager.GetUserId(User);
                    var medicalAppointment = await _context.MedicalAppointments.Where(x => x.DoctorId == doctorId && x.Id == model.MedicalAppointmet).FirstOrDefaultAsync();
                    medicalAppointment.Attended = true;
                    medicalAppointment.EndTimeMedicalCare = DateTime.UtcNow;
                }

                foreach (var temp in lstMedicalConsultReason.ToList())
                {
                    var medicalConsultReason = new MedicalConsultReason
                    {
                        PsychologicalRecordId = psychologicalRecord.Id,
                        Description = temp.Description,
                        DateHistorical = dateUtcTimeNow
                    };
                    await _context.MedicalConsultReasons.AddAsync(medicalConsultReason);
                }

                foreach (var temp in lstMedicalPersonalHistory.ToList())
                {
                    var medicalPersonalHistory = new MedicalPersonalHistory
                    {
                        PsychologicalRecordId = psychologicalRecord.Id,
                        Description = temp.Description,
                        DateHistorical = dateUtcTimeNow
                    };
                    await _context.MedicalPersonalHistories.AddAsync(medicalPersonalHistory);
                }

                foreach (var temp in lstMedicalFamilyHistory.ToList())
                {
                    var medicalFamilyHistory = new MedicalFamilyHistory
                    {
                        PsychologicalRecordId = psychologicalRecord.Id,
                        Description = temp.Description,
                        DateHistorical = dateUtcTimeNow
                    };
                    await _context.MedicalFamilyHistories.AddAsync(medicalFamilyHistory);
                }

                foreach (var temp in lstMedicalObservation.ToList())
                {
                    var medicalObservation = new MedicalObservation
                    {
                        PsychologicalRecordId = psychologicalRecord.Id,
                        Description = temp.Description,
                        DateHistorical = dateUtcTimeNow
                    };
                    await _context.MedicalObservations.AddAsync(medicalObservation);
                }

                foreach (var temp in lstMedicalDiagnosticImpression.ToList())
                {
                    var medicalDiagnosticImpression = new MedicalDiagnosticImpression
                    {
                        PsychologicalRecordId = psychologicalRecord.Id,
                        Description = temp.Description,
                        DateHistorical = dateUtcTimeNow
                    };
                    await _context.MedicalDiagnosticImpressions.AddAsync(medicalDiagnosticImpression);
                }

                var lstPyschologyDiagnostics = await _context.PsychologicRecordDiagnostics.Where(x => x.PsychologicalRecordId == psychologicalRecord.Id).ToListAsync();
                foreach (var item in lstPyschologyDiagnostics)
                {
                    item.IsCurrent = false;
                }

                var psychologyRecordDiagnostic = new PsychologicRecordDiagnostic
                {
                    PsychologicalDiagnosticId = model.currenthistoricaldiagnostic,
                    DateHistorical = dateUtcTimeNow,
                    PsychologicalRecordId = model.Id.Value,
                    IsCurrent = true

                };
                await _context.PsychologicRecordDiagnostics.AddAsync(psychologyRecordDiagnostic);

                await _context.SaveChangesAsync();
                SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);
                return Ok();

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Obtiene la ficha nutricional
        /// </summary>
        /// <param name="pid">Identificador del registro nutricional</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha-nutricional/{pid}")]
        public async Task<IActionResult> HistoricalNutritionRecord(Guid pid)
        {
            var result = await _context.NutritionalRecords
                .Where(x => x.Id == pid)
                .Select(x => new NutritionalRecordViewModel
                {
                    Id = x.Id.Value,
                    MedicalAppointmentId = x.MedicalAppointment.Id,
                    UserId = x.MedicalAppointment.UserId,
                    FullName = x.MedicalAppointment.User.FullName,
                    CareerName = x.MedicalAppointment.User.Students.Where(y => y.UserId == x.MedicalAppointment.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    CurrentYearAcademy = x.MedicalAppointment.User.Students.Where(y => y.UserId == x.MedicalAppointment.UserId).Select(y => y.CurrentAcademicYear).FirstOrDefault(),
                    Age = x.MedicalAppointment.User.Age,
                    CurrentWeight = x.CurrentWeight,
                    UsualWeight = x.UsualWeight,
                    Size = x.Size,
                    BodyFatPercentage = x.BodyFatPercentage,
                    MediumArmCircumference = x.MediumArmCircumference,
                    WaistCircumference = x.WaistCircumference,
                    HipCircumference = x.HipCircumference,
                    IMC = x.IMC,
                    DiabetesAntecedent = x.DiabetesAntecedent,
                    TriglyceriesAntecedent = x.TriglyceriesAntecedent,
                    ThyroidAntecedent = x.ThyroidAntecedent,
                    HypertensionAntecedent = x.HypertensionAntecedent,
                    OtherAntecedent = x.OtherAntecedent,
                    PhysicalActivity = x.PhysicalActivity,
                    TypePhysicalActivity = x.TypePhysicalActivity,
                    FrequencyPhysicalActivity = x.FrequencyPhysicalActivity,
                    DurationPhysicalActivity = x.DurationPhysicalActivity,
                    TimeStartedPhysicalActivity = x.TimeStartedPhysicalActivity,

                    //FEEDING
                    /////////GENERAL
                    WholeMilk = x.WholeMilk,
                    SkimMilk = x.SkimMilk,
                    WholeYogurt = x.WholeYogurt,
                    SkimYogurt = x.SkimYogurt,
                    FreshCheese = x.FreshCheese,
                    PasteurizedCheese = x.PasteurizedCheese,
                    Egg = x.Egg,
                    Beef = x.Beef,
                    ChickenMeat = x.ChickenMeat,
                    SheepMeat = x.SheepMeat,
                    Fish = x.Fish,
                    SeaFood = x.SeaFood,
                    Sausage = x.Sausage,
                    Ham = x.Ham,
                    PorkCheese = x.PorkCheese,
                    Liver = x.Liver,
                    Tongue = x.Tongue,
                    Tripe = x.Tripe,

                    /////////VEGETABLES
                    Pea = x.Pea,
                    Vainite = x.Vainite,
                    Chard = x.Chard,
                    ChiliPepper = x.ChiliPepper,
                    Celery = x.Celery,
                    Aubergine = x.Aubergine,
                    Broccoli = x.Broccoli,
                    Onion = x.Onion,
                    Cauliflower = x.Cauliflower,
                    Corn = x.Corn,
                    Spinach = x.Spinach,
                    Lettuce = x.Lettuce,
                    Cabbage = x.Cabbage,
                    Beetraga = x.Beetraga,
                    Pumpkin = x.Pumpkin,
                    Tomato = x.Tomato,
                    Carrot = x.Carrot,

                    /////////FRUITS
                    Banana = x.Banana,
                    Plum = x.Plum,
                    Damascus = x.Damascus,
                    Peach = x.Peach,
                    Strawberry = x.Strawberry,
                    Grape = x.Grape,
                    Fig = x.Fig,
                    Kiwi = x.Kiwi,
                    Tangerine = x.Tangerine,
                    Orange = x.Orange,
                    Pear = x.Pear,
                    Watermelon = x.Watermelon,
                    Avocado = x.Avocado,
                    Coconut = x.Coconut,
                    Nuts = x.Nuts,


                    /////////CEREALS
                    TorataBread = x.TorataBread,
                    CrownBread = x.CrownBread,
                    FrenchBread = x.FrenchBread,
                    WholemealBread = x.WholemealBread,
                    Rice = x.Rice,
                    WhiteRice = x.WhiteRice,
                    IntegralRice = x.IntegralRice,
                    Paste = x.Paste,
                    Pizza = x.Pizza,
                    Quinoa = x.Quinoa,
                    Wheat = x.Wheat,
                    Cañihua = x.Cañihua,

                    /////////COOKIES
                    WaterCookie = x.WaterCookie,
                    SweetCookie = x.SweetCookie,
                    SaltyCookie = x.SaltyCookie,
                    SweetFillingCookie = x.SweetFillingCookie,

                    /////////PASTRIES_AND_DESSERTS
                    OrangeCake = x.OrangeCake,
                    ChocolateCake = x.ChocolateCake,
                    DecoratedCake = x.DecoratedCake,
                    ThreeMilkCake = x.ThreeMilkCake,
                    Pionono = x.Pionono,
                    Huarwero = x.Huarwero,
                    Strudel = x.Strudel,
                    RicePudding = x.RicePudding,
                    MazamorraEnvelope = x.MazamorraEnvelope,
                    Pudding = x.Pudding,
                    IceCream = x.IceCream,

                    /////////LEGUMBRES
                    Bean = x.Bean,
                    Pallar = x.Pallar,
                    Lentil = x.Lentil,
                    DriedPeas = x.DriedPeas,
                    DriedBeans = x.DriedBeans,
                    Chickpea = x.Chickpea,

                    /////////SUGAR
                    RefinedSugar = x.RefinedSugar,
                    Sweetener = x.Sweetener,
                    Jam = x.Jam,
                    Honey = x.Honey,
                    Chancaca = x.Chancaca,
                    Caramel = x.Caramel,
                    Jelly = x.Jelly,

                    /////////GRASAS
                    VegatableOil = x.VegatableOil,
                    OliveOil = x.OliveOil,
                    Butter = x.Butter,
                    Margarine = x.Margarine,
                    MilkCream = x.MilkCream,

                    /////////ADEREZO
                    Mayonnaise = x.Mayonnaise,
                    Mustard = x.Mustard,
                    Ketchup = x.Ketchup,
                    OtherSeasoning = x.OtherSeasoning,

                    /////////BEBIDAS
                    Soda = x.Soda,
                    LightSoda = x.LightSoda,
                    Juice = x.Juice,
                    LightJuice = x.LightJuice,
                    PureWater = x.PureWater,
                    Infusion = x.Infusion,
                    Te = x.Te,
                    Coffee = x.Coffee,

                    ///OTHERS
                    QuantityFood = x.QuantityFood,
                    IfCollation = x.IfCollation,
                    NumberCollation = x.NumberCollation,
                    DescriptionCollation = x.DescriptionCollation
                }).FirstOrDefaultAsync();
            return View(result);
        }

        /// <summary>
        /// Descarga la ficha socioeconomica del estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna la ficha socioeconomica en formato PDF</returns>
        [HttpGet("pdf/{studentId}")]
        public async Task<IActionResult> DownloadPDF(Guid studentId)
        {
            try
            {
                var student = await _context.Students.Include(x => x.User.District.Province.Department)
                    .Include(x => x.StudentInformation)
                    .Include(x => x.StudentInformation.PlaceOriginDistrict.Province.Department)
                    .Include(x => x.Career.Faculty).Where(x => x.Id == studentId).FirstOrDefaultAsync();
                var LstStudentFamily = await _context.StudentFamilies.Where(x => x.StudentId == student.Id).ToListAsync();

                var model = new IndexViewModel()
                {
                    UserName = student.User.UserName,
                    Career = student.Career.Name,
                    CurrentAcademicYear = student.CurrentAcademicYear,
                    DNI = student.User.Dni,
                    Email = student.User.Email,
                    Name = student.User.FullName,
                    Sex = student.User.Sex,
                    Birthdate = student.User.BirthDate.ToLocalDateFormat(),
                    Age = student.StudentInformation.Age.ToString(),
                    CivilStatus = student.User.CivilStatus,
                    PlaceOriginDepartmentDescription = student.StudentInformation.PlaceOriginDistrict != null ? student.StudentInformation.PlaceOriginDistrict.Province.Department.Name : "--",
                    PlaceOriginProvinceDescription = student.StudentInformation.PlaceOriginDistrict != null ? student.StudentInformation.PlaceOriginDistrict.Province.Name : "--",
                    PlaceOriginDistrictDescription = student.StudentInformation.PlaceOriginDistrict != null ? student.StudentInformation.PlaceOriginDistrict.Name : "--",
                    CurrentAddress = student.User.Address,
                    CurrentPhoneNumber = student.User.PhoneNumber,
                    CurrentDistrictDescription = student.User.District != null ? student.User.District.Name : "--",
                    CurrentProvinceDescription = student.User.District != null ? student.User.District.Province.Name : "--",
                    CurrentDepartmentDescription = student.User.District != null ? student.User.District.Province.Department.Name : "--",
                    FullNameExternalPerson = student.StudentInformation.FullNameExternalPerson,
                    AddressExternalPerson = student.StudentInformation.AddressExternalPerson,
                    PhoneExternalPerson = student.StudentInformation.PhoneExternalPerson,
                    EmailExternalPerson = student.StudentInformation.EmailExternalPerson,
                    OriginSchool = student.StudentInformation.OriginSchool,
                    OriginSchoolPlace = student.StudentInformation.OriginSchoolPlace,
                    SchoolType = student.StudentInformation.SchoolType,
                    UniversityPreparationId = student.StudentInformation.UniversityPreparationId,
                    ListStudentFamilyOnlyRead = LstStudentFamily,

                    PrincipalPerson = student.StudentInformation.PrincipalPerson,
                    EconomicMethodFatherTutor = student.StudentInformation.EconomicMethodFatherTutor,
                    DSectorFatherTutor = student.StudentInformation.DSectorFatherTutor,
                    DWorkConditionFatherTutor = student.StudentInformation.DWorkConditionFatherTutor,
                    DEspecificActivityFatherTutor = student.StudentInformation.DEspecificActivityFatherTutor,
                    DBusyFatherTutor = student.StudentInformation.DBusyFatherTutor,
                    ISectorFatherTutor = student.StudentInformation.ISectorFatherTutor,
                    IWorkConditionFatherTutor = student.StudentInformation.IWorkConditionFatherTutor,
                    IEspecificActivityFatherTutor = student.StudentInformation.IEspecificActivityFatherTutor,
                    EconomicMethodMother = student.StudentInformation.EconomicMethodMother,
                    DSectorMother = student.StudentInformation.DSectorMother,
                    DWorkConditionMother = student.StudentInformation.DWorkConditionMother,
                    DEspecificActivityMother = student.StudentInformation.DEspecificActivityMother,
                    DBusyMother = student.StudentInformation.DBusyMother,
                    ISectorMother = student.StudentInformation.ISectorMother,
                    IWorkConditionMother = student.StudentInformation.IWorkConditionMother,
                    IEspecificActivityMother = student.StudentInformation.IEspecificActivityMother,
                    EconomicExpensesFeeding = student.StudentInformation.EconomicExpensesFeeding,
                    EconomicExpensesBasicServices = student.StudentInformation.EconomicExpensesBasicServices,
                    EconomicExpensesEducation = student.StudentInformation.EconomicExpensesEducation,
                    EconomicExpensesOthers = student.StudentInformation.EconomicExpensesOthers,
                    FatherRemuneration = student.StudentInformation.FatherRemuneration,
                    MotherRemuneration = student.StudentInformation.MotherRemuneration,
                    StudentRemuneration = student.StudentInformation.StudentRemuneration,
                    OtherRemuneration = student.StudentInformation.OtherRemuneration,
                    TotalRemuneration = student.StudentInformation.TotalRemuneration,
                    StudentDependency = student.StudentInformation.StudentDependency,
                    StudentCoexistence = student.StudentInformation.StudentCoexistence,
                    FamilyRisk = student.StudentInformation.FamilyRisk,
                    StudentWorkDedication = student.StudentInformation.StudentWorkDedication,
                    StudentWorkDescription = student.StudentInformation.StudentWorkDescription,
                    StudentWorkCondition = student.StudentInformation.StudentWorkCondition,
                    AuthorizeCheck = student.StudentInformation.AuthorizeCheck,
                    AuthorizedPersonFullName = student.StudentInformation.AuthorizedPersonFullName,
                    AuthorizedPersonAddress = student.StudentInformation.AuthorizedPersonAddress,
                    AuthorizedPersonPhone = student.StudentInformation.AuthorizedPersonPhone,
                    Tenure = student.StudentInformation.Tenure,
                    ContructionType = student.StudentInformation.ContructionType,
                    ZoneType = student.StudentInformation.ZoneType,
                    BuildType = student.StudentInformation.BuildType,
                    OtherTypeLivingPlace = student.StudentInformation.OtherTypeLivingPlace,
                    NumberFloors = student.StudentInformation.NumberFloors,
                    NumberRooms = student.StudentInformation.NumberRooms,
                    NumberKitchen = student.StudentInformation.NumberKitchen,
                    NumberBathroom = student.StudentInformation.NumberBathroom,
                    NumberLivingRoom = student.StudentInformation.NumberLivingRoom,
                    NumberDinningRoom = student.StudentInformation.NumberDinningRoom,
                    Water = student.StudentInformation.Water,
                    Drain = student.StudentInformation.Drain,
                    LivingPlacePhone = student.StudentInformation.LivingPlacePhone,
                    Light = student.StudentInformation.Light,
                    Internet = student.StudentInformation.Internet,
                    TV = student.StudentInformation.TV,
                    HasPhone = student.StudentInformation.HasPhone,
                    Radio = student.StudentInformation.Radio,
                    Stereo = student.StudentInformation.Stereo,
                    Iron = student.StudentInformation.Iron,
                    EquipPhone = student.StudentInformation.EquipPhone,
                    Laptop = student.StudentInformation.Laptop,
                    Closet = student.StudentInformation.Closet,
                    Fridge = student.StudentInformation.Fridge,
                    PersonalLibrary = student.StudentInformation.PersonalLibrary,
                    EquipComputer = student.StudentInformation.EquipComputer,

                    BreakfastHome = student.StudentInformation.BreakfastHome,
                    BreakfastPension = student.StudentInformation.BreakfastPension,
                    BreakfastRelativeHome = student.StudentInformation.BreakfastRelativeHome,
                    BreakfastOther = student.StudentInformation.BreakfastOther,
                    LunchHome = student.StudentInformation.LunchHome,
                    LunchPension = student.StudentInformation.LunchPension,
                    LunchRelativeHome = student.StudentInformation.LunchRelativeHome,
                    LunchOther = student.StudentInformation.LunchOther,
                    DinnerHome = student.StudentInformation.DinnerHome,
                    DinnerPension = student.StudentInformation.DinnerPension,
                    DinnerRelativeHome = student.StudentInformation.DinnerRelativeHome,
                    DinnerOther = student.StudentInformation.DinnerOther,

                    IsSick = student.StudentInformation.IsSick,
                    TypeParentIllness = student.StudentInformation.TypeParentIllness,
                    HaveInsurance = student.StudentInformation.HaveInsurance,
                    InsuranceDescription = student.StudentInformation.InsuranceDescription
                };

                var viewToString = await _viewRenderService.RenderToStringAsync($"/Areas/Admin/Views/InstitutionalWelfare/Report/InstitutionalRecordReport.cshtml", model);


                //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/diplomaReport.css");

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" }

                };

                var globalSettings = new DinkToPdf.GlobalSettings();


                globalSettings.ColorMode = DinkToPdf.ColorMode.Color;
                globalSettings.Orientation = DinkToPdf.Orientation.Portrait;
                globalSettings.PaperSize = DinkToPdf.PaperKind.A4;
                globalSettings.Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 };


                var pdf = new DinkToPdf.HtmlToPdfDocument
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", "ficha_socioeconomica.pdf");
            }
            catch (Exception e)
            {
                return BadRequest("No se pudo descargar el archivo");
            }
        }


        //private byte[] GenerarQv2(Guid studentId)
        //{
        //    QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
        //    var URLAbsolute = HttpContext.Request.Host + "/ficha-socioeconomica/ver/" + studentId;
        //    QRCoder.QRCodeData qrCodeData = qrGenerator.CreateQrCode(URLAbsolute, QRCoder.QRCodeGenerator.ECCLevel.Q);
        //    var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
        //    return qrCode.GetGraphic(5);
        //}

        //private string GetImageQR(Guid studentId)
        //{
        //    var bitMap = GenerarQv2(studentId);
        //    var finalQR = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitMap));
        //    return finalQR;
        //}
    }
}
