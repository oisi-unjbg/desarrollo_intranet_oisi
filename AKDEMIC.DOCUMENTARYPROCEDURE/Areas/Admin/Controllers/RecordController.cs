using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.RecordViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.RecordViewModels.TemplateRecordsViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/constancias")]
    public class RecordController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IRecordService _recordService;
        private readonly IStudentService _studentService;
        private readonly ICurriculumService _curriculumService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IAcademicSummariesService _academicSummariesService;

        public RecordController(IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IRecordService recordService,
            IStudentService studentService,
            ICurriculumService curriculumService,
            IAcademicYearCourseService academicYearCourseService,
            IAcademicHistoryService academicHistoryService,
            IAcademicSummariesService academicSummariesService
            ) : base()
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _recordService = recordService;
            _studentService = studentService;
            _curriculumService = curriculumService;
            _academicYearCourseService = academicYearCourseService;
            _academicHistoryService = academicHistoryService;
            _academicSummariesService = academicSummariesService;
        }

        /// <summary>
        /// Vista principal de la gestión de constancias
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Método para agregar o eliminar una constancia
        /// </summary>
        /// <param name="name">Nombre</param>
        /// <param name="relationship">¿Nuevo registro?</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("accion-constancia")]
        public async Task<IActionResult> AddDeleteRecord(string name, bool relationship)
        {
            if (relationship == true)
            {
                var key = 0;
                foreach (var item in AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.VALUES)
                {
                    if (item.Value == name)
                    {
                        key = item.Key;
                        break;
                    }
                }
                var record = new Record
                {
                    Index = key,
                    Name = name
                };
                await _recordService.Insert(record);
            }
            else
            {
                await _recordService.DeleteByName(name);
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene el listado de constancias
        /// </summary>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpGet("getrecords")]
        public async Task<IActionResult> GetRecords()
        {

            List<RecordViewModel> result = new List<RecordViewModel>();
            foreach (var item in AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.VALUES)
            {
                var data = new RecordViewModel
                {
                    Index = item.Key,
                    Name = item.Value,
                    Relationship = false
                };
                var exist = await _recordService.AnyByName(item.Value);
                if (exist)
                {
                    data.Relationship = true;
                }
                result.Add(data);
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de estudiantes para ser usado en select
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("getstudents")]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _studentService.GetStudentJson();
            return Ok(new { students });
        }

        /// <summary>
        /// Obtiene el reporte de conducta
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del estudiante</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [Route("template-poc")]
        public async Task<IActionResult> GetTemplatePoC(TemplateViewModel model)
        {
            try
            {
                var date = DateTime.UtcNow;
                var day = date.ToString("dd");
                var month = date.ToString("MMMM", CultureInfo.CreateSpecificCulture("es"));
                var year = date.Year.ToString();
                model.UniversityName = GeneralHelpers.GetInstitutionName();
                model.Date = $"{day} de {month} del {year}";
                var route = AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.ROUTES[4];
                var viewToString = await _viewRenderService.RenderToStringAsync(AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.ROUTES[4], model);
                var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"" + AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.CSSROUTES[4] + "");

                var pdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = new DinkToPdf.GlobalSettings
                    {
                        ColorMode = DinkToPdf.ColorMode.Color,
                        Orientation = DinkToPdf.Orientation.Portrait,
                        PaperSize = DinkToPdf.PaperKind.A4,
                        Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 },
                    },
                    Objects =
                {
                    new DinkToPdf.ObjectSettings()
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings =
                        {
                            DefaultEncoding = "utf-8",
                            UserStyleSheet = cssPath
                        }
                    }
                }
                };
                var filename = AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.VALUES[4];
                var fileByte = _dinkConverter.Convert(pdf);
                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                return File(fileByte, "application/pdf", "" + filename + ".pdf");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Método para genera la plantilla del reporte
        /// </summary>
        /// <param name="index">Indice</param>
        /// <param name="studentid">Identificador del estudiante</param>
        /// <returns>Retorna una archivo en formato PDF</returns>
        [Route("template/{index}/{studentid}")]
        public async Task<IActionResult> GetTemplate(int index, Guid studentid)
        {

            var route = AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.ROUTES[index];
            var datenow = DateTime.Now;
            var student = await _studentService.GetWithData(studentid);
            var pdf = new HtmlToPdfDocument();

            switch (index)
            {
                case CORE.Helpers.ConstantHelpers.RECORDS.CREDIT:

                    var model = new CreditViewModel();
                    model.Faculty = student.Career.Faculty.Name;
                    model.Code = student.User.UserName;
                    model.StudentName = student.User.FullName;
                    model.Date = datenow.ToString("dd/MM/yyyy");
                    model.UniversityName = GeneralHelpers.GetInstitutionName();

                    var curriculum = await _curriculumService.Get(student.CurriculumId);
                    var academicYears = await _academicYearCourseService.GetAcademicYearsByCurriculumId(student.CurriculumId);

                    var creditRecords = new List<CreditRecordViewModel>();
                    var totalcredits = 0;
                    foreach (var academicYear in academicYears)
                    {
                        var total = 0;

                        var academicYearCourses = await _academicYearCourseService.GetAcademicYearsByCurriculumIdAndAcademicYear(curriculum.Id, academicYear);
                        foreach (var academicYearCourse in academicYearCourses)
                        {
                         var academicHistory= await  _academicHistoryService.GetApprovedsNyCourseIdAndStudentId(academicYearCourse.CourseId, studentid);
                            if (academicHistory != null)
                            {
                                total += Convert.ToInt32(academicHistory.Course.Credits);
                            }
                        }

                        if (total != 0)
                        {
                            totalcredits += total;
                            var temp = new CreditRecordViewModel()
                            {
                                AcademicYear = AKDEMIC.DOCUMENTARYPROCEDURE.Helpers.ConstantHelpers.ACADEMIC_YEARS.VALUES[academicYear],
                                Credit = total.ToString()
                            };
                            creditRecords.Add(temp);
                        }
                    }
                    var totalcreditrecord = new CreditRecordViewModel()
                    {
                        AcademicYear = "TOTAL DE CREDITAJE",
                        Credit = totalcredits.ToString()
                    };
                    creditRecords.Add(totalcreditrecord);
                    model.CreditRecords = creditRecords;
                    var viewToString = await _viewRenderService.RenderToStringAsync(CORE.Helpers.ConstantHelpers.RECORDS.ROUTES[index], model);
                    var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"" + CORE.Helpers.ConstantHelpers.RECORDS.CSSROUTES[index] + "");

                    pdf = new HtmlToPdfDocument()
                    {
                        GlobalSettings = new GlobalSettings
                        {
                            ColorMode = ColorMode.Color,
                            Orientation = Orientation.Portrait,
                            PaperSize = PaperKind.A4,
                            Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 },
                        },
                        Objects = {
                                        new ObjectSettings()
                                        {
                                            PagesCount = true,
                                            HtmlContent = viewToString,
                                            WebSettings =
                                {
                                    DefaultEncoding = "utf-8",
                                    UserStyleSheet = cssPath
                                }
                                        }
                            }
                    };
                    break;

                case AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.ENROLLMENT:

                    var model5 = new EnrollmentViewModels();
                    model5.Faculty = student.Career.Faculty.Name;
                    model5.Code = student.User.UserName;
                    model5.StudentName = student.User.FullName;
                    model5.Date = datenow.ToString("dd/MM/yyyy");
                    model5.UniversityName = GeneralHelpers.GetInstitutionName();

                    var academicSummarys = await _academicSummariesService.GetAllByStudent(student.Id);
                    var number = 0;
                    var enrollmentRecords = new List<EnrollmentRecordViewModel>();
                    foreach (var academicSummary in academicSummarys)
                    {
                        number++;
                        var temp = new EnrollmentRecordViewModel()
                        {
                            Number = number.ToString(),
                            AcademicYear = "AÑO ACADÉMICO " + academicSummary.Term.Name,
                            Date = academicSummary.Term.StartDate.ToString("dd/MM/yyyy")
                        };
                        enrollmentRecords.Add(temp);
                    }

                    model5.enrollmentRecords = enrollmentRecords;

                    var viewToString5 = await _viewRenderService.RenderToStringAsync(AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.ROUTES[index], model5);
                    var cssPath5 = Path.Combine(_hostingEnvironment.WebRootPath, @"" + AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.CSSROUTES[index] + "");

                    pdf = new HtmlToPdfDocument()
                    {
                        GlobalSettings = new GlobalSettings
                        {
                            ColorMode = ColorMode.Color,
                            Orientation = Orientation.Portrait,
                            PaperSize = PaperKind.A4,
                            Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 },
                        },
                        Objects = {
                                        new ObjectSettings()
                                        {
                                            PagesCount = true,
                                            HtmlContent = viewToString5,
                                            WebSettings =
                                {
                                    DefaultEncoding = "utf-8",
                                    UserStyleSheet = cssPath5
                                }
                                        }
                            }
                    };
                    break;
                default:
                    var model2 = new TemplateViewModel()
                    {
                        Faculty = "..............",
                        Code = "..........",
                        Date = "......... de ................ del ..................",
                        EndDate = "..............",
                        InitDate = "..............",
                        StudentName = "....................",
                        AcademicYear = "........",
                        GraduateSchool = "......."
                    };

                    model2.Faculty = student.Career.Faculty.Name;
                    model2.Code = student.User.UserName;
                    model2.StudentName = student.User.FullName;
                    model2.Date = datenow.ToString("dd/MM/yyyy");
                    model2.UniversityName = GeneralHelpers.GetInstitutionName();

                    var viewToString2 = await _viewRenderService.RenderToStringAsync(CORE.Helpers.ConstantHelpers.RECORDS.ROUTES[index], model2);
                    var cssPath2 = Path.Combine(_hostingEnvironment.WebRootPath, @"" + CORE.Helpers.ConstantHelpers.RECORDS.CSSROUTES[index] + "");

                    pdf = new HtmlToPdfDocument()
                    {
                        GlobalSettings = new GlobalSettings
                        {
                            ColorMode = ColorMode.Color,
                            Orientation = Orientation.Portrait,
                            PaperSize = PaperKind.A4,
                            Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 },
                        },
                        Objects = {
                                        new ObjectSettings()
                                        {
                                            PagesCount = true,
                                            HtmlContent = viewToString2,
                                            WebSettings =
                                {
                                    DefaultEncoding = "utf-8",
                                    UserStyleSheet = cssPath2
                                }
                                        }
                            }
                    };
                    break;

            }

            var filename = AKDEMIC.CORE.Helpers.ConstantHelpers.RECORDS.VALUES[index];
            var fileByte = _dinkConverter.Convert(pdf);
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", "" + filename + ".pdf");

        }
    }
}
