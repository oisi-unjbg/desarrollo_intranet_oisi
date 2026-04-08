using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.RecordGenerationViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/generacion-constancias")]
    public class RecordGenerationController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IStudentService _studentService;
        //private readonly IAcademicYearService _academicYearService;
        private readonly ICareerService _careerService;
        private readonly ICampusService _campusService;
        private readonly IRecordHistoryService _recordHistoryService;
        public RecordGenerationController(AkdemicContext context, IConverter dinkConverter, ICampusService campusService, ICareerService careerService, IRecordHistoryService recordHistoryService, IStudentService studentService, IViewRenderService viewRenderService, IWebHostEnvironment environment) : base(context)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _studentService = studentService;
            _careerService = careerService;
            _campusService = campusService;
            //_academicYearService = academicYearService;
            _recordHistoryService = recordHistoryService;
        }

        /// <summary>
        /// Vista principal donde se generan las constancias de los alumnos
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el listado de estudiantes para ser usado en tablas en base a los siguientes parámetros
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetStudents(string searchValue, Guid? careerId, Guid? facultyId)
        {
            ENTITIES.Base.PaginationParameter paginationParameter = GetDataTablePaginationParameter();
            IQueryable<Student> query = _context.Students.Include(x => x.Career.Faculty).Include(x => x.User).AsQueryable().AsNoTracking();
            IQueryable<RecordGenerationInformationViewModel> querySortedByFaculty = Enumerable.Empty<RecordGenerationInformationViewModel>().AsQueryable();
            IQueryable<RecordGenerationInformationViewModel> querySortedByCareer = Enumerable.Empty<RecordGenerationInformationViewModel>().AsQueryable();
            IQueryable<RecordGenerationInformationViewModel> querySortedByCareerFaculty = Enumerable.Empty<RecordGenerationInformationViewModel>().AsQueryable();
            if (facultyId.HasValue && !careerId.HasValue)
            {
                querySortedByFaculty = query.Where(x => x.Career.FacultyId == facultyId).Select(x => new RecordGenerationInformationViewModel
                {
                    Id = x.Id,
                    FullName = x.User.FullName,
                    UserName = x.User.UserName,
                    CareerName = x.Career.Name,
                    FacultyName = x.Career.Faculty.Name,
                    CareerId = x.CareerId,
                    CurrentMeritOrder = x.CurrentMeritType,
                    IsGraduated = (x.GraduationTermId == null) ? false : true
                });
                if (!String.IsNullOrEmpty(searchValue))
                {
                    querySortedByFaculty = querySortedByFaculty.Where(x => x.FullName.Contains(searchValue) || x.UserName.Contains(searchValue));
                }
                Task<int> filterRecordsAsync = querySortedByFaculty.CountAsync();
                switch (paginationParameter.SortField)
                {
                    default:
                        querySortedByFaculty = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? querySortedByFaculty.OrderByDescending(q => q.CareerName) : querySortedByFaculty.OrderBy(q => q.FacultyName);
                        break;
                }
                List<RecordGenerationInformationViewModel> pagedList = await querySortedByFaculty.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage).ToListAsync();
                int filterRecords = await filterRecordsAsync;
                object result = GetDataTablePaginationObject(filterRecords, pagedList);
                return Ok(result);
            }
            if (careerId.HasValue && !facultyId.HasValue)
            {
                querySortedByCareer = query.Where(x => x.CareerId == careerId).Select(x => new RecordGenerationInformationViewModel
                {
                    Id = x.Id,
                    FullName = x.User.FullName,
                    UserName = x.User.UserName,
                    CareerName = x.Career.Name,
                    FacultyName = x.Career.Faculty.Name,
                    CurrentMeritOrder = x.CurrentMeritType,
                    IsGraduated = (x.GraduationTermId == null) ? false : true
                });
                if (!String.IsNullOrEmpty(searchValue))
                {
                    querySortedByCareer = querySortedByCareer.Where(x => x.FullName.Contains(searchValue) || x.UserName.Contains(searchValue));
                }
                int filterRecordsAsync = await querySortedByCareer.CountAsync();
                switch (paginationParameter.SortField)
                {
                    default:
                        querySortedByCareer = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? querySortedByCareer.OrderByDescending(q => q.CareerName) : querySortedByCareer.OrderBy(q => q.FacultyName);
                        break;
                }
                List<RecordGenerationInformationViewModel> pagedList = await querySortedByCareer.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage).ToListAsync();
                int filterRecords = filterRecordsAsync;
                object result = GetDataTablePaginationObject(filterRecords, pagedList);
                return Ok(result);
            }
            if (careerId.HasValue && facultyId.HasValue)
            {
                querySortedByCareerFaculty = query.Where(x => x.CareerId == careerId && x.Career.FacultyId == facultyId).Select(x => new RecordGenerationInformationViewModel
                {
                    Id = x.Id,
                    FullName = x.User.FullName,
                    UserName = x.User.UserName,
                    CareerName = x.Career.Name,
                    FacultyName = x.Career.Faculty.Name,
                    CareerId = x.CareerId,
                    CurrentMeritOrder = x.CurrentMeritType,
                    IsGraduated = (x.GraduationTermId == null) ? false : true
                });
                if (!String.IsNullOrEmpty(searchValue))
                {
                    querySortedByCareerFaculty = querySortedByCareerFaculty.Where(x => x.FullName.Contains(searchValue) || x.UserName.Contains(searchValue));
                }
                int filterRecordsAsync = await querySortedByCareerFaculty.CountAsync();
                switch (paginationParameter.SortField)
                {
                    default:
                        querySortedByCareer = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? querySortedByCareer.OrderByDescending(q => q.CareerName) : querySortedByCareer.OrderBy(q => q.FacultyName);
                        break;
                }
                List<RecordGenerationInformationViewModel> pagedList = await querySortedByCareerFaculty.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage).ToListAsync();
                int filterRecords = filterRecordsAsync;
                object result = GetDataTablePaginationObject(filterRecords, pagedList);
                return Ok(result);
            }
            else
            {
                IQueryable<RecordGenerationInformationViewModel> queryFinally = query.Select(x => new RecordGenerationInformationViewModel
                {
                    Id = x.Id,
                    FullName = x.User.FullName,
                    UserName = x.User.UserName,
                    CareerName = x.Career.Name,
                    FacultyName = x.Career.Faculty.Name,
                    CareerId = x.CareerId,
                    CurrentMeritOrder = x.CurrentMeritType,
                    IsGraduated = (x.GraduationTermId == null) ? false : true
                });
                if (!String.IsNullOrEmpty(searchValue))
                {
                    queryFinally = queryFinally.Where(x => x.FullName.Contains(searchValue) || x.UserName.Contains(searchValue));
                }
                int filterRecordsAsync = await queryFinally.CountAsync();
                List<RecordGenerationInformationViewModel> pagedList = await queryFinally.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage).ToListAsync();
                int filterRecords = filterRecordsAsync;
                object result = GetDataTablePaginationObject(filterRecords, pagedList);
                return Ok(result);
            }
        }

        /// <summary>
        /// Obtiene el listado de facultades para ser usado en select
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [HttpGet("listar-facultades")]
        public async Task<IActionResult> GetFaculties()
        {
            var result = await _context.Faculties.Select(x => new
            {
                id = x.Id,
                name = x.Name
            }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de constancias para ser usado en tablas
        /// </summary>
        /// <param name="uid">Url del reporte</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="currentMerit">Orden mérito</param>
        /// <param name="isGraduated">¿Graduado?</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("listar-constancias/{uid}/{currentMerit}/{isGraduated}")]
        public IActionResult GetRecords(string uid, string searchValue, string currentMerit, bool isGraduated)
        {
            ENTITIES.Base.PaginationParameter paginationParameter = GetDataTablePaginationParameter();
            List<GenerationRecordViewModel> recordList = new List<GenerationRecordViewModel>();
            foreach (KeyValuePair<int, Tuple<string, string, bool, int[]>> item in ConstantHelpers.PROCEDURE_RECORDS.VALUES)
            {
                if (item.Value.Item4.Length == 0)
                {
                    if (!item.Value.Item3)
                    {
                        GenerationRecordViewModel data = new GenerationRecordViewModel
                        {
                            Description = item.Value.Item1,
                            Url = $"{item.Value.Item2}{uid}"
                        };
                        recordList.Add(data);
                    }
                    else if (item.Value.Item3 == isGraduated)
                    {
                        GenerationRecordViewModel data = new GenerationRecordViewModel
                        {
                            Description = item.Value.Item1,
                            Url = $"{item.Value.Item2}{uid}"
                        };
                        recordList.Add(data);
                    }
                }
                else
                {
                    if (item.Value.Item4.Contains(Convert.ToInt32(currentMerit)))
                    {
                        GenerationRecordViewModel data = new GenerationRecordViewModel
                        {
                            Description = item.Value.Item1,
                            Url = $"{item.Value.Item2}{uid}"
                        };
                        recordList.Add(data);
                    }
                }
            };
            if (!String.IsNullOrEmpty(searchValue))
            {
                recordList = recordList.Where(x => x.Description.Contains(searchValue)).ToList();
            }
            int filterRecordsAsync = recordList.Count();
            List<GenerationRecordViewModel> pagedList = recordList.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage).ToList();
            int filterRecords = filterRecordsAsync;
            object result = GetDataTablePaginationObject(filterRecords, pagedList);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de escuelas profesionales para ser usado en select
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("listar-carreras")]
        public async Task<IActionResult> GetCareers()
        {
            var result = await _context.Careers.Select(x => new
            {
                id = x.Id,
                name = x.Name
            }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la constancia de la solicitud no adeudo sobre material bibliografico
        /// </summary>
        /// <param name="studentid">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("solicitud-de-constancia-de-no-adeudo-material-bibliografico/{studentid}")]
        public async Task<IActionResult> GetNoDebtBibliographic(Guid studentid)
        {
            DateTime datenow = DateTime.Now;
            Student student = await _context.Students
                          .Include(x => x.User)
                          .Include(x => x.Career)
                          .Include(x => x.Campus)
                          .Include(x => x.User.District.Province.Department)
                          .Include(x => x.Career.Faculty).Include(x => x.User)
                          .FirstOrDefaultAsync(x => x.Id == studentid);
            Campus campus = await _context.Campuses.FirstOrDefaultAsync(x => x.IsPrincipal);
            NoDebtBibliographic model = new NoDebtBibliographic
            {
                UniversityDepartment = GeneralHelpers.GetInstitutionLocation(),
                FullName = student.User.FullName,
                EnrollmentCode = student.User.UserName,
                Career = student.Career.Name,
                Dni = student.User.Dni,
                Rec = new Random().Next(1, 99999).ToString("000000"),
                District = student.User.DistrictId == null ? "<No asignado>" : student.User.District.Name,
                Province = student.User.ProvinceId == null ? "<No asignado>" : student.User.District.Province.Name,
                Department = student.User.DepartmentId == null ? "<No asignado>" : student.User.District.Province.Department.Name,
                Address = (String.IsNullOrEmpty(student.User.Address)) ? "<No asignado>" : student.User.Address,
                UniversityName = GeneralHelpers.GetInstitutionName(),
                AddressCampus = campus == null ? "<No asignado>" : campus.Address
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.PROCEDURE && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.PROCEDURE,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            DateTime date = DateTime.Now;
            model.CTNumber = $"CT-N° { recordHistory.Number.ToString("000")}";
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 },
                DocumentTitle = "Solicito: Constancia de no adeudo de material bibliográfico"
            };
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/GetNoDebtBibliographic.cshtml", model);
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new DinkToPdf.FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }


        /// <summary>
        /// Obtiene la constancia de la solicitud de grado bachiller
        /// </summary>
        /// <param name="studentid">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("solicitud-grado-bachiller/{studentid}")]
        public async Task<IActionResult> GetBachelor(Guid studentid)
        {
            DateTime datenow = DateTime.Now;
            Student student = await _context.Students
                          .Include(x => x.User)
                          .Include(x => x.Career)
                          .Include(x => x.Campus)
                          .Include(x => x.User.District.Province.Department)
                          .Include(x => x.Career.Faculty).Include(x => x.User)
                          .FirstOrDefaultAsync(x => x.Id == studentid);
            Campus campus = await _context.Campuses.FirstOrDefaultAsync(x => x.IsPrincipal);
            BachelorViewModel model = new BachelorViewModel
            {
                UniversityDepartment = GeneralHelpers.GetInstitutionLocation(),
                FullName = student.User.FullName,
                EnrollmentCode = student.User.UserName,
                Career = student.Career.Name,
                Dni = student.User.Dni,
                District = student.User.DistrictId == null ? "<No asignado>" : student.User.District.Name,
                Province = student.User.ProvinceId == null ? "<No asignado>" : student.User.District.Province.Name,
                Department = student.User.DepartmentId == null ? "<No asignado>" : student.User.District.Province.Department.Name,
                Address = (String.IsNullOrEmpty(student.User.Address)) ? "<No asignado>" : student.User.Address,
                UniversityName = GeneralHelpers.GetInstitutionName(),
                AddressCampus = campus == null ? "<No asignado>" : campus.Address,
                Rec = new Random().Next(1, 99999).ToString("000000")
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.PROCEDURE && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.PROCEDURE,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            DateTime date = DateTime.Now;
            model.CTNumber = $"CG-N° { recordHistory.Number.ToString("000")}";
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 },
                DocumentTitle = "Solicitud de grado bachiller"
            };
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/GetBachelor.cshtml", model);
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new DinkToPdf.FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de la solicitud de titulo profesional
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("solicitud-titulo-profesional/{studentId}")]
        public async Task<IActionResult> ProfessionalTitle(Guid studentId)
        {
            Campus campus = await _context.Campuses.Where(x => x.IsPrincipal == true).FirstOrDefaultAsync();
            Student student = await _context.Students.Include(x => x.Career).Include(x => x.User.District.Province.Department).Include(x => x.GraduationTerm).Where(x => x.Id == studentId)
                .FirstOrDefaultAsync();
            ProfessionalTitleViewModel model = new ProfessionalTitleViewModel
            {
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                DNI = student.User.Dni,
                DepartmentReference = GeneralHelpers.GetInstitutionLocation(),
                Department = (student.User.DepartmentId == null) ? "<No asignado>" : student.User.Department.Name,
                Province = (student.User.ProvinceId == null) ? "<No asignado>" : student.User.Province.Name,
                District = (student.User.DistrictId == null) ? "<No asignado>" : student.User.District.Name,
                Direction = (String.IsNullOrEmpty(student.User.Address)) ? "<No asignado>" : student.User.Address,
                FullName = student.User.FullName.ToUpper(),
                UserName = student.User.UserName,
                Career = student.Career.Name,
                PrincipalCampus = campus == null ? "<No asignado>" : campus.Address
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.PROCEDURE && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.PROCEDURE,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            model.CTNumber = $"CT-N° { recordHistory.Number.ToString("D3")}";
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/ProfessionalTitle.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de la solicitud de no adeudo sobre bienes de la universidad
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("solicitud-constancia-no-adeudo-bienes-universidad/{studentId}")]
        public async Task<IActionResult> NoDebtRecordRequestPdf(Guid studentId)
        {
            Student student = await _context.Students.Include(x => x.User.District.Province.Department).Include(x => x.Career).Where(x => x.Id == studentId).FirstOrDefaultAsync();
            if (student == null)
                return BadRequest($"No se ha encontrado estudiante con Id {studentId}.");
            else if (student.Status != ConstantHelpers.Student.States.GRADUATED)
                return BadRequest($"El alumno con Id {studentId} no se encuentra graduado.");
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORD_HISTORY.GENERAL
            };
            await _recordHistoryService.Insert(recordHistory);
            RequestPdfViewModel model = new RequestPdfViewModel
            {
                RecordTypeNumber = recordHistory.Number.ToString("D3"),
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                StudentName = student.User?.FullName ?? "<No asignado>",
                StudentCode = student.User?.UserName ?? "<No asignado>",
                StudentDni = student.User?.Dni ?? "<No asignado>",
                CareerName = student.Career?.Name ?? "<No asignado>",
                DistrictName = student.User.DistrictId == null ? "<No asignado>" : student.User.District.Name,
                ProvinceName = student.User.ProvinceId == null ? "<No asignado>" : student.User.Province.Name,
                DepartmentName = student.User.DepartmentId == null ? "<No asignado>" : student.User.Department.Name,
                Address = (String.IsNullOrEmpty(student.User.Address)) ? "<No asignado>" : student.User.Address,
                IsBachellor = student.User.HasBachellor
            };
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/NoDebtRecordRequestPdf.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de la solicitud de la constancia de actividad cocurricular
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("solicitud-constancia-actividad-cocurricular/{studentId}")]
        public async Task<IActionResult> CocurricularActivitiesRecordRequestPdf(Guid studentId)
        {
            Student student = await _context.Students.Include(x => x.User.District.Province.Department).Include(x => x.Career).Where(x => x.Id == studentId).FirstOrDefaultAsync();
            if (student == null)
                return BadRequest($"No se ha encontrado estudiante con Id {studentId}.");
            else if (student.Status != ConstantHelpers.Student.States.GRADUATED)
                return BadRequest($"El alumno con Id {studentId} no se encuentra graduado.");
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORD_HISTORY.GENERAL
            };
            await _recordHistoryService.Insert(recordHistory);
            RequestPdfViewModel model = new RequestPdfViewModel
            {
                RecordTypeNumber = recordHistory.Number.ToString("D3"),
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                StudentName = student.User?.FullName ?? "<No asignado>",
                StudentCode = student.User?.UserName ?? "<No asignado>",
                StudentDni = student.User?.Dni ?? "<No asignado>",
                CareerName = student.Career?.Name ?? "<No asignado>",
                DistrictName = student.User.DistrictId == null ? "<No asignado>" : student.User.District.Name,
                ProvinceName = student.User.ProvinceId == null ? "<No asignado>" : student.User.Province.Name,
                DepartmentName = student.User.DepartmentId == null ? "<No asignado>" : student.User.Department.Name,
                Address = (String.IsNullOrEmpty(student.User.Address)) ? "<No asignado>" : student.User.Address,
                IsBachellor = student.User.HasBachellor
            };
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/CocurricularActivitiesRecordRequestPdf.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new DinkToPdf.FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de estudio
        /// </summary>
        /// <param name="studentid">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-de-estudios/{studentid}")]
        public async Task<IActionResult> GetStudyRecord(Guid studentid)
        {
            try
            {
                DateTime datenow = DateTime.Now;
                int day = (((int)DateTime.Now.DayOfWeek) - 1);
                int month = DateTime.Now.Month;
                Student student = await _context.Students
                              .Include(x => x.User)
                              .Include(x => x.Career)
                              .Include(x => x.Campus)
                              .Include(x => x.Career.Faculty).Include(x => x.User)
                              .FirstOrDefaultAsync(x => x.Id == studentid);
                Curriculum curriculum = await _context.Curriculums.FirstOrDefaultAsync(x => x.Id == student.CurriculumId);
                List<byte> academicYears = await _context.AcademicYearCourses.Where(x => x.CurriculumId == curriculum.Id).OrderBy(x => x.AcademicYear).Select(x => x.AcademicYear).Distinct().ToListAsync();
                int studentAcademicYear = 0;
                string lastTerm = "<No asignado>";
                foreach (var academicYear in academicYears)
                {
                    int total = 0;
                    List<AcademicYearCourse> academicYearCourses = await _context.AcademicYearCourses
                                   .Where(x => x.CurriculumId == curriculum.Id && x.AcademicYear == academicYear).OrderBy(x => x.AcademicYear).ToListAsync();
                    foreach (AcademicYearCourse academicYearCourse in academicYearCourses)
                    {
                        ENTITIES.Models.Intranet.AcademicHistory academicHistory = await _context.AcademicHistories
                            .Include(x => x.Course)
                            .Include(x => x.Term)
                            .FirstOrDefaultAsync(x => x.Approved == true && x.CourseId == academicYearCourse.CourseId && x.StudentId == studentid);
                        if (academicHistory != null)
                        {
                            lastTerm = $"{academicHistory.Term.Name.Substring(0, 4)}-{academicHistory.Term.Name.Substring(4, 1)}";
                            total += Convert.ToInt32(academicHistory.Course.Credits);
                        }
                    }
                    if (total != 0)
                    {
                        studentAcademicYear = academicYear;
                    }
                }
                if (studentAcademicYear == 0)
                {
                    studentAcademicYear = 1;
                }
                Campus campus = _context.Campuses.FirstOrDefault(x => x.IsPrincipal);
                StudyRecord model = new StudyRecord();
                model.Department = GeneralHelpers.GetInstitutionLocation();
                model.FullName = student.User.FullName;
                model.EnrollmentCode = student.User.UserName;
                model.Career = student.Career.Name;
                model.Campus = (student.Campus == null) ? "<No asignado>" : student.Campus.Name;
                model.AcademicYearStudent = ConstantHelpers.ACADEMIC_YEAR.TEXT[studentAcademicYear];
                model.CurrentAcademicYear = !String.IsNullOrEmpty(lastTerm) ? lastTerm : "2018-2";
                model.AddressCampus = campus != null ? $"{campus.Address} - {campus.Name}" : "<No asignado>";
                model.ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png");
                model.UniversityName = GeneralHelpers.GetInstitutionName();
                model.Date = $"{model.Department}, {ConstantHelpers.WEEKDAY.VALUES[day]} {datenow.ToString("dd")} de {ConstantHelpers.MONTHS.VALUES[month]} del {datenow.ToString("yyyy")}";
                int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.STUDYRECORD && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
                RecordHistory recordHistory = new RecordHistory
                {
                    StudentId = student.Id,
                    Type = ConstantHelpers.RECORDS.STUDYRECORD,
                    Date = DateTime.UtcNow,
                    Number = currentNumber + 1
                };
                await _context.RecordHistories.AddAsync(recordHistory);
                await _context.SaveChangesAsync();
                DateTime date = DateTime.Now;
                model.CTNumber = $"C.EST-N°{ recordHistory.Number.ToString("00000")} -  {date.ToString("yyyy")}";
                GlobalSettings globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 },
                    DocumentTitle = $"Constancia de Estudios - { student.User.FullName.Normalize()}"
                };
                string viewToString = await _viewRenderService.RenderToStringAsync(ConstantHelpers.RECORDS.ROUTES[8], model);
                ObjectSettings objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                };
                HtmlToPdfDocument pdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };
                byte[] fileByte = _dinkConverter.Convert(pdf);
                return File(fileByte, "application/pdf");
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Obtiene la constancia de no adeudo sobre bienes de la universidad
        /// </summary>
        /// <param name="studentid">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-no-adeudo-bienes-universidad/{studentid}")]
        public async Task<IActionResult> NoDebt(Guid studentid)
        {
            DateTime datenow = DateTime.Now;
            Student student = await _context.Students
                          .Include(x => x.User)
                          .Include(x => x.Career)
                          .Include(x => x.Campus)
                          .Include(x => x.Career.Faculty)
                          .Include(x => x.User)
                          .FirstOrDefaultAsync(x => x.Id == studentid);
            Campus campus = await _context.Campuses.FirstOrDefaultAsync(x => x.IsPrincipal);
            NoDebtViewModel model = new NoDebtViewModel
            {
                Department = GeneralHelpers.GetInstitutionLocation(),
                FullName = student.User.FullName,
                EnrollmentCode = student.User.UserName,
                Career = student.Career.Name,
                Dni = student.User.Dni,
                UniversityName = GeneralHelpers.GetInstitutionName(),
                AddressCampus = campus == null ? "<No asignado>" : campus.Address,
                Rec = new Random().Next(1, 99999).ToString("000000")
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.PROCEDURE && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            #region SAVE
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.PROCEDURE,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            #endregion
            model.CTNumber = recordHistory.Number.ToString("000");
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 },
                DocumentTitle = "Constancia de no adeudo de bienes a la universidad"
            };
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/NoDebt.cshtml", model);
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new DinkToPdf.FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de no adeudo de bienes labortarios
        /// </summary>
        /// <param name="studentid">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-de-no-adeudo-bienes-laboratorio/{studentid}")]
        public async Task<IActionResult> GetNoDebtLaboratory(Guid studentid)
        {
            DateTime datenow = DateTime.Now;
            Student student = await _context.Students
                          .Include(x => x.User)
                          .Include(x => x.Career)
                          .Include(x => x.Campus)
                          .Include(x => x.User.District.Province.Department)
                          .Include(x => x.Career.Faculty).Include(x => x.User)
                          .FirstOrDefaultAsync(x => x.Id == studentid);
            Campus campus = await _context.Campuses.FirstOrDefaultAsync(x => x.IsPrincipal);
            NoDebtLaboratoryViewModel model = new NoDebtLaboratoryViewModel
            {
                Department = GeneralHelpers.GetInstitutionLocation(),
                FullName = student.User.FullName,
                EnrollmentCode = student.User.UserName,
                Career = student.Career.Name,
                Dni = student.User.Dni,
                UniversityName = GeneralHelpers.GetInstitutionName(),
                AddressCampus = campus == null ? "<No asignado>" : campus.Address,
                Rec = new Random().Next(1, 99999).ToString("000000")
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.PROCEDURE && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.PROCEDURE,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            DateTime date = DateTime.Now;
            model.CTNumber = $"{recordHistory.Number.ToString("000")}";
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 },
                DocumentTitle = "Constancia de no adeudo de bienes a laboratorios"
            };
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/GetNoDebtLaboratory.cshtml", model);
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de tercio superior sobre un estudiante
        /// </summary>
        /// <param name="studentid">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-tercio-superior/{studentid}")]
        public async Task<IActionResult> GetUpperThird(Guid studentid)
        {
            DateTime datenow = DateTime.Now;
            int day = (((int)DateTime.Now.DayOfWeek) - 1);
            int month = DateTime.Now.Month;
            Student student = await _context.Students
                          .Include(x => x.User)
                          .Include(x => x.Career)
                          .Include(x => x.Campus)
                          .Include(x => x.Career.Faculty).Include(x => x.User)
                          .FirstOrDefaultAsync(x => x.Id == studentid);
            Curriculum curriculum = await _context.Curriculums.FirstOrDefaultAsync(x => x.Id == student.CurriculumId);
            List<byte> academicYears = await _context.AcademicYearCourses.Where(x => x.CurriculumId == curriculum.Id).OrderBy(x => x.AcademicYear).Select(x => x.AcademicYear).Distinct().ToListAsync();
            int studentAcademicYear = 0;
            string lastTerm = "<No asignado>";
            foreach (var academicYear in academicYears)
            {
                int total = 0;
                List<AcademicYearCourse> academicYearCourses = await _context.AcademicYearCourses
                               .Where(x => x.CurriculumId == curriculum.Id && x.AcademicYear == academicYear).OrderBy(x => x.AcademicYear).ToListAsync();
                foreach (AcademicYearCourse academicYearCourse in academicYearCourses)
                {
                    ENTITIES.Models.Intranet.AcademicHistory academicHistory = await _context.AcademicHistories
                        .Include(x => x.Course)
                        .Include(x => x.Term)
                        .FirstOrDefaultAsync(x => x.Approved == true && x.CourseId == academicYearCourse.CourseId && x.StudentId == studentid);
                    if (academicHistory != null)
                    {
                        lastTerm = academicHistory.Term.Name;
                        total += Convert.ToInt32(academicHistory.Course.Credits);
                    }
                }
                if (total != 0)
                {
                    studentAcademicYear = academicYear;
                }
            }
            HtmlToPdfDocument pdf = new HtmlToPdfDocument();
            Campus campus = _context.Campuses.FirstOrDefault(x => x.IsPrincipal);
            UpperThirdViewModel model = new UpperThirdViewModel();
            model.Department = GeneralHelpers.GetInstitutionLocation();
            model.FullName = student.User.FullName;
            model.Career = student.Career.Name;
            model.StudentCode = student.User.UserName;
            model.Date = $"{model.Department}, {ConstantHelpers.WEEKDAY.VALUES[day]} {datenow.ToString("dd")} de {ConstantHelpers.MONTHS.VALUES[month]} del {datenow.ToString("yyyy")}";
            model.UniversityName = GeneralHelpers.GetInstitutionName();
            model.AddressCampus = campus != null ? $"{campus.Address} - {campus.Name}" : "<No asignado>";
            model.AcademicYear = studentAcademicYear;
            model.ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png");
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.UPPERTHIRD && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.UPPERTHIRD,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            DateTime date = DateTime.Now;
            model.CTNumber = $"C.TS. N°{ recordHistory.Number.ToString("00000")} -  {date.ToString("yyyy")}";
            string viewToString = await _viewRenderService.RenderToStringAsync(ConstantHelpers.RECORDS.ROUTES[11], model);
            pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 },
                },
                Objects = {
                            new ObjectSettings()
                            {
                                HtmlContent = viewToString,
                                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                            }
                    }
            };
            string filename = ConstantHelpers.RECORDS.VALUES[11];
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de quinto superior sobre un estudiante
        /// </summary>
        /// <param name="studentid">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-quinto-superior/{studentid}")]
        public async Task<IActionResult> GetUpperFifth(Guid studentid)
        {
            DateTime datenow = DateTime.Now;
            int day = (((int)DateTime.Now.DayOfWeek) - 1);
            int month = DateTime.Now.Month;
            Student student = await _context.Students
                          .Include(x => x.User)
                          .Include(x => x.Career)
                          .Include(x => x.Campus)
                          .Include(x => x.Career.Faculty).Include(x => x.User)
                          .FirstOrDefaultAsync(x => x.Id == studentid);
            Curriculum curriculum = await _context.Curriculums.FirstOrDefaultAsync(x => x.Id == student.CurriculumId);
            List<byte> academicYears = await _context.AcademicYearCourses.Where(x => x.CurriculumId == curriculum.Id).OrderBy(x => x.AcademicYear).Select(x => x.AcademicYear).ToListAsync();
            int studentAcademicYear = 0;
            string lastTerm = "<No asignado>";
            foreach (var academicYear in academicYears)
            {
                int total = 0;
                List<AcademicYearCourse> academicYearCourses = await _context.AcademicYearCourses
                               .Where(x => x.CurriculumId == curriculum.Id && x.AcademicYear == academicYear).OrderBy(x => x.AcademicYear).ToListAsync();
                foreach (AcademicYearCourse academicYearCourse in academicYearCourses)
                {
                    ENTITIES.Models.Intranet.AcademicHistory academicHistory = await _context.AcademicHistories
                        .Include(x => x.Course)
                        .Include(x => x.Term)
                        .FirstOrDefaultAsync(x => x.Approved == true && x.CourseId == academicYearCourse.CourseId && x.StudentId == studentid);
                    if (academicHistory != null)
                    {
                        lastTerm = academicHistory.Term.Name;
                        total += Convert.ToInt32(academicHistory.Course.Credits);
                    }
                }
                if (total != 0)
                {
                    studentAcademicYear = academicYear;
                }
            }
            Campus campus = _context.Campuses.FirstOrDefault(x => x.IsPrincipal);
            UpperFifthViewModel model = new UpperFifthViewModel();
            model.Department = GeneralHelpers.GetInstitutionLocation();
            model.FullName = student.User.FullName;
            model.Career = student.Career.Name;
            model.StudentCode = student.User.UserName;
            model.Date = $"{model.Department}, {ConstantHelpers.WEEKDAY.VALUES[day]} {datenow.ToString("dd")} de {ConstantHelpers.MONTHS.VALUES[month]} del {datenow.ToString("yyyy")}";
            model.UniversityName = GeneralHelpers.GetInstitutionName();
            model.AcademicYear = studentAcademicYear;
            model.ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png");
            model.AddressCampus = campus != null ? $"{campus.Address} - {campus.Name}" : "<No asignado>";
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.UPPERTHIRD && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.UPPERTHIRD,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            DateTime date = DateTime.Now;
            model.CTNumber = $"C.TS. N°{ recordHistory.Number.ToString("00000")} -  {date.ToString("yyyy")}";
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 },
                DocumentTitle = $"Constancia de Estudios - { student.User.FullName.Normalize()}"
            };
            string viewToString = await _viewRenderService.RenderToStringAsync(ConstantHelpers.RECORDS.ROUTES[13], model);
            ObjectSettings objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
            };
            HtmlToPdfDocument pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de tercio superior - promocion de ingresantes sobre un estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-tercio-superior-promocion-ingresantes/{studentId}")]
        public async Task<IActionResult> SuperiorThridConstancy(Guid studentId)
        {
            int day = (((int)DateTime.Now.DayOfWeek) - 1);
            Student student = await _context.Students.Include(x => x.Career).Include(x => x.User).Where(x => x.Id == studentId).FirstOrDefaultAsync();
            Term term = await _context.Terms.Where(x => x.Id == student.AdmissionTermId).FirstOrDefaultAsync(); //206
            Term currentTerm = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            string EnrollmenturnAcademicYearCurrent = await _context.EnrollmentTurns.Include(x => x.Term).Where(x => x.StudentId == studentId).OrderBy(x => x.Term.Year).ThenBy(x => x.Term.Number).Select(x => x.Term.Name).FirstOrDefaultAsync(); //2016
            ENTITIES.Models.Intranet.AcademicSummary AcademicSumary = await _context.AcademicSummaries.Where(x => x.StudentId == studentId && x.CareerId == student.CareerId && x.TermId == term.Id).FirstOrDefaultAsync();
            int AcademicSumaryCount = await _context.AcademicSummaries.Where(x => x.CareerId == student.CareerId && x.TermId == term.Id).CountAsync();
            Campus campus = await _context.Campuses.FirstOrDefaultAsync(x => x.IsPrincipal);
            SuperiorThridConstancyViewModel model = new SuperiorThridConstancyViewModel
            {
                AcademicYearParameter = $"{term.Year}-{term.Number}",
                DayWeekend = day,
                WeightedFinalGrade = (AcademicSumary != null) ? $"{AcademicSumary.WeightedAverageGrade:0.0000}" : "<No asignado>",
                AcademicYearCurrent = EnrollmenturnAcademicYearCurrent == null ? $"{currentTerm.Year}-{currentTerm.Number}" : EnrollmenturnAcademicYearCurrent,
                TotalStudent = AcademicSumaryCount.ToString(),
                CurrentOrder = (AcademicSumary != null) ? AcademicSumary.MeritOrder.ToString() : "<No asignado>",
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                Career = student.Career.Name,
                PrincipalCampus = campus == null ? "<No asignado>" : campus.Address,
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png"),
                AddressCampus = campus == null ? "<No asignado>" : campus.Address
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.UPPERTHIRD && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.UPPERTHIRD,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            model.CTNumber = $"C.TS.P.IGR.M N° { recordHistory.Number.ToString("D5")}-{DateTime.UtcNow.Year}";
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/SuperiorThridConstancy.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
            };
            HtmlToPdfDocument pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de quinto superior - promocion de ingresantes sobre un estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-quinto-superior-promocion-ingresantes/{studentId}")]
        public async Task<IActionResult> SuperiorFifthConstancy(Guid studentId)
        {
            int day = (((int)DateTime.Now.DayOfWeek) - 1);
            Student student = await _context.Students.Include(x => x.Career).Include(x => x.User).Where(x => x.Id == studentId).FirstOrDefaultAsync();
            Campus campus = await _context.Campuses.FirstOrDefaultAsync(x => x.IsPrincipal);
            Term term = await _context.Terms.Where(x => x.Id == student.AdmissionTermId).FirstOrDefaultAsync(); //206
            Term currentTerm = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            string EnrollmenturnAcademicYearCurrent = await _context.EnrollmentTurns.Include(x => x.Term).Where(x => x.StudentId == studentId).OrderBy(x => x.Term.Year).ThenBy(x => x.Term.Number).Select(x => x.Term.Name).FirstOrDefaultAsync(); //2016
            ENTITIES.Models.Intranet.AcademicSummary AcademicSumary = await _context.AcademicSummaries.Where(x => x.StudentId == studentId && x.CareerId == student.CareerId && x.TermId == term.Id).FirstOrDefaultAsync();
            int AcademicSumaryCount = await _context.AcademicSummaries.Where(x => x.CareerId == student.CareerId && x.TermId == term.Id).CountAsync();
            SuperiorFifthConstancyViewModel model = new SuperiorFifthConstancyViewModel
            {
                AcademicYearParameter = $"{term.Year}-{term.Number}",
                DayWeekend = day,
                WeightedFinalGrade = (AcademicSumary != null) ? $"{AcademicSumary.WeightedAverageGrade:0.0000}" : "<No asignado>",
                AcademicYearCurrent = EnrollmenturnAcademicYearCurrent == null ? $"{currentTerm.Year}-{currentTerm.Number}" : EnrollmenturnAcademicYearCurrent,
                TotalStudent = AcademicSumaryCount.ToString(),
                CurrentOrder = (AcademicSumary != null) ? AcademicSumary.MeritOrder.ToString() : "<No asignado>",
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                Career = student.Career.Name,
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png"),
                PrincipalCampus = campus == null ? "<No asignado>" : campus.Address,
                AddressCampus = campus == null ? "<No asignado>" : campus.Address
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.UPPERTHIRD && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.UPPERTHIRD,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            model.CTNumber = $"C.TS.P.IGR.M N° { recordHistory.Number.ToString("D5")}-{DateTime.UtcNow.Year}";
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/SuperiorFifthConstancy.cshtml", model);
            GlobalSettings globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
            };
            HtmlToPdfDocument pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
            //return View(model);
        }

        /// <summary>
        /// Obtiene la constancia de no adeudo sobre material bibliografico
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-de-no-adeudo-material-bibliografico/{studentId}")]
        public async Task<IActionResult> NoDebtMaterial(Guid studentId)
        {
            Campus campus = await _context.Campuses.Where(x => x.IsPrincipal == true).FirstOrDefaultAsync();
            Student student = await _studentService.GetStudentWithCareerAndUser(studentId);
            NoDebtMaterialViewModel model = new NoDebtMaterialViewModel
            {
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                Department = GeneralHelpers.GetInstitutionLocation(),
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                DNI = student.User.Dni,
                Career = student.Career.Name,
                PrincipalCampus = campus == null ? "<No asignado>" : campus.Address
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.PROCEDURE && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.PROCEDURE,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            model.CTNumber = $"CT-N° { recordHistory.Number.ToString("D3")}";
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/NoDebtMaterial.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 },
            };
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de no actividades curriculares
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-de-actividades-curriculares/{studentId}")]
        public async Task<IActionResult> Curricularctivities(Guid studentId)
        {
            Campus campus = await _context.Campuses.Where(x => x.IsPrincipal == true).FirstOrDefaultAsync();
            Student student = await _studentService.GetStudentWithCareerAndUser(studentId);
            CurricularActivityViewModel model = new CurricularActivityViewModel
            {
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                Department = GeneralHelpers.GetInstitutionLocation(),
                Career = student.Career.Name,
                PrincipalCampus = campus == null ? "<No asignado>" : campus.Address
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.GRADE && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.GRADE,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            model.CTNumber = $"CG-N° { recordHistory.Number.ToString("D3")}";
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/Curricularctivities.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de inicio de matricula
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-de-inicio-de-matricula/{studentId}")]
        public async Task<IActionResult> StartEnrollment(Guid studentId)
        {
            Campus campus = await _context.Campuses.Where(x => x.IsPrincipal == true).FirstOrDefaultAsync();
            Student student = await _context.Students.Include(x => x.Career).Include(x => x.User).Include(x => x.AdmissionTerm).Where(x => x.Id == studentId).FirstOrDefaultAsync();
            Term term = await _context.Terms.Where(x => x.Id == student.AdmissionTermId).FirstOrDefaultAsync();
            EnrollmentTurn enrollmentTurn = await _context.EnrollmentTurns.Where(x => x.StudentId == student.Id && x.TermId == term.Id).FirstOrDefaultAsync();
            StartEnrollmentViewModel model = new StartEnrollmentViewModel
            {
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                Department = GeneralHelpers.GetInstitutionLocation(),
                AcademicYearName = $"{term.Year}-{term.Number}",
                ConfirmationDate = enrollmentTurn != null ? enrollmentTurn.ConfirmationDate == null ? term.EnrollmentEndDate.ToString("dd/MM/yyyy") : enrollmentTurn.ConfirmationDate.Value.ToString("dd/MM/yyyy") : term.EnrollmentEndDate.ToString("dd/MM/yyyy"),
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                Career = student.Career.Name,
                PrincipalCampus = campus == null ? "<No asignado>" : campus.Address
            };
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.PROCEDURE && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.PROCEDURE,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            model.CTNumber = $"CG-N° {recordHistory.Number.ToString("D3")}";
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/StartEnrollment.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
                FooterSettings = new FooterSettings
                {
                    FontSize = 8,
                    HtmUrl = Path.Combine(_hostingEnvironment.WebRootPath, @"html\pdffooter1.html")
                }
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de conformidad de documentos
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-de-conformidad-de-documentos/{studentId}")]
        public async Task<IActionResult> DocumentCompliance(Guid studentId)
        {
            int day = (((int)DateTime.Now.DayOfWeek) - 1);
            Campus campus = await _context.Campuses.Where(x => x.IsPrincipal == true).FirstOrDefaultAsync();
            Student student = await _context.Students.Include(x => x.Career).Include(x => x.User).Include(x => x.AdmissionTerm).Where(x => x.Id == studentId).FirstOrDefaultAsync();
            DocumentComplianceViewModel model = new DocumentComplianceViewModel
            {
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                DNI = student.User.Dni,
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                Career = student.Career.Name,
                PrincipalCampus = campus == null ? "<No asignado>" : campus.Address,
                AddressCampus = campus == null ? "<No asignado>" : campus.Address,
                DayWeekend = day
            };
            model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png");
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.CONFORMITY && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.CONFORMITY,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            model.CTNumber = $"C.CONF.DOC N° { recordHistory.Number.ToString("D4")}-{DateTime.UtcNow.Year}";
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/DocumentCompliance.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la constancia de egreso
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("constancia-de-egreso/{studentId}")]
        public async Task<IActionResult> RecordEgress(Guid studentId)
        {
            int day = (((int)DateTime.Now.DayOfWeek) - 1);
            Campus campus = await _context.Campuses.Where(x => x.IsPrincipal == true).FirstOrDefaultAsync();
            Student student = await _context.Students.Include(x => x.Career).Include(x => x.User).Include(x => x.GraduationTerm).Include(x => x.Campus).Where(x => x.Id == studentId).FirstOrDefaultAsync();
            Term term = await _context.Terms.Where(x => x.Id == student.GraduationTermId).FirstOrDefaultAsync();
            RecordEgressViewModel model = new RecordEgressViewModel
            {
                RecNumber = new Random().Next(1, 999999).ToString("D6"),
                DNI = student.User.Dni,
                GraduationYearName = (term == null) ? "<No asignado>" : term.Name,
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                Career = student.Career.Name,
                CampusName = (student.CampusId == null) ? "<No asignado>" : student.Campus.Name,
                PrincipalCampus = campus == null ? "<No asignado>" : campus.Address,
                DayWeekend = day,
                AddressCampus = campus == null ? "<No asignado>" : campus.Address
            };
            model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png");
            int currentNumber = await _context.RecordHistories.Where(x => x.Type == ConstantHelpers.RECORDS.EGRESS && x.Date.Year == DateTime.UtcNow.Year).CountAsync();
            RecordHistory recordHistory = new RecordHistory
            {
                StudentId = student.Id,
                Type = ConstantHelpers.RECORDS.EGRESS,
                Date = DateTime.UtcNow,
                Number = currentNumber + 1
            };
            await _context.RecordHistories.AddAsync(recordHistory);
            await _context.SaveChangesAsync();
            model.CTNumber = $"C.EGR. N° { recordHistory.Number.ToString("D5")}-{DateTime.UtcNow.Year}";
            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/RecordGeneration/RecordEgress.cshtml", model);
            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\admin\record\shared.css"), },
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
    }
}
