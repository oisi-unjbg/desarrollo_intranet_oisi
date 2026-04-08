using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseSyllabusViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.TEACHERS + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.OTI_SUPPORT + "," +
        ConstantHelpers.ROLES.SYLLABUS_MANAGER+ "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL
        )]
    [Area("Admin")]
    [Route("admin/curso-silabo")]
    public class CourseSyllabusController : BaseController
    {
        private readonly ICourseSyllabusService _courseSyllabusService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly AkdemicContext _context;
        private readonly ICompetenceEvaluationService _competenceEvaluationService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IFacultyService _facultyService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ICourseSyllabusObservationService _courseSyllabusObservationService;
        private readonly ICourseUnitService _courseUnitService;
        private readonly ICourseSyllabusTeacherService _courseSyllabusTeacherService;
        private readonly IAcademicYearCoursePreRequisiteService _academicYearCoursePreRequisiteService;
        private readonly ITermService _termService;
        private readonly IConfigurationService _configurationService;
        private readonly IViewRenderService _viewRenderService;
        private readonly ICareerService _careerService;
        private readonly IDirectedCourseService _directedCourseService;
        public IConverter _dinkConverter { get; }
        private readonly IDataTablesService _dataTablesService;
        private readonly ICourseTermService _courseTermService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IUserService _userService;
        private readonly ITeacherService _teacherService;
        private readonly ICourseService _courseService;
        private readonly ISectionService _sectionService;
        private readonly IEvaluationService _evaluationService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly ISyllabusTeacherService _syllabusTeacherService;
        private readonly ICourseSyllabusWeekService _courseSyllabusWeekService;
        private readonly ISyllabusRequestService _syllabusRequestService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly ICurriculumService _curriculumService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IUnitActivityService _unitActivityService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public CourseSyllabusController(
            ICourseSyllabusService courseSyllabusService,
            ITeacherSectionService teacherSectionService,
            AkdemicContext context,
            ICompetenceEvaluationService competenceEvaluationService,
            IClassScheduleService classScheduleService,
            IFacultyService facultyService,
            IStudentSectionService studentSectionService,
            IAcademicProgramService academicProgramService,
            ICourseSyllabusObservationService courseSyllabusObservationService,
            ICourseUnitService courseUnitService,
            ICourseSyllabusTeacherService courseSyllabusTeacherService,
            IConverter dinkConverter,
            IAcademicYearCoursePreRequisiteService academicYearCoursePreRequisiteService,
            ITermService termService,
            IConfigurationService configurationService,
            IViewRenderService viewRenderService,
            ICareerService careerService,
            IDirectedCourseService directedCourseService,
            IDataTablesService dataTablesService,
            ICourseTermService courseTermService,
            IAcademicYearCourseService academicYearCourseService,
            IUserService userService,
            ITeacherService teacherService,
            ICourseService courseService,
            ISectionService sectionService,
            IEvaluationService evaluationService,
            ICourseComponentService courseComponentService,
            ISyllabusTeacherService syllabusTeacherService,
            ICourseSyllabusWeekService courseSyllabusWeekService,
            ISyllabusRequestService syllabusRequestService,
            ICloudStorageService cloudStorageService,
            ICurriculumService curriculumService,
            IWebHostEnvironment webHostEnvironment,
            IUnitActivityService unitActivityService,
            IOptions<CloudStorageCredentials> storageCredentials
            )
        {
            _courseSyllabusService = courseSyllabusService;
            _teacherSectionService = teacherSectionService;
            _context = context;
            _competenceEvaluationService = competenceEvaluationService;
            _classScheduleService = classScheduleService;
            _facultyService = facultyService;
            _studentSectionService = studentSectionService;
            _academicProgramService = academicProgramService;
            _courseSyllabusObservationService = courseSyllabusObservationService;
            _courseUnitService = courseUnitService;
            _courseSyllabusTeacherService = courseSyllabusTeacherService;
            _dinkConverter = dinkConverter;
            _academicYearCoursePreRequisiteService = academicYearCoursePreRequisiteService;
            _termService = termService;
            _configurationService = configurationService;
            _viewRenderService = viewRenderService;
            _careerService = careerService;
            _directedCourseService = directedCourseService;
            _dataTablesService = dataTablesService;
            _courseTermService = courseTermService;
            _academicYearCourseService = academicYearCourseService;
            _userService = userService;
            _teacherService = teacherService;
            _courseService = courseService;
            _sectionService = sectionService;
            _evaluationService = evaluationService;
            _courseComponentService = courseComponentService;
            _syllabusTeacherService = syllabusTeacherService;
            _courseSyllabusWeekService = courseSyllabusWeekService;
            _syllabusRequestService = syllabusRequestService;
            _cloudStorageService = cloudStorageService;
            _curriculumService = curriculumService;
            _webHostEnvironment = webHostEnvironment;
            _unitActivityService = unitActivityService;
            _storageCredentials = storageCredentials;
        }

        public IActionResult Index()
            => View();

        #region -- Reporte de Cumplimiento --
        [HttpGet("cumplimiento")]
        [HttpGet("cumplimiento/{termId}")]
        public async Task<IActionResult> ReportCompliance(Guid? termId)
        {
            var model = new ReportComplianceViewModel();

            if (!termId.HasValue || termId == Guid.Empty)
            {
                var lastSyllabusRequest = await _syllabusRequestService.GetLastSyllabusRequestOpened();

                if (lastSyllabusRequest is null)
                {
                    model.TermHasSyllabusRequest = false;
                    return View(model);
                }

                termId = lastSyllabusRequest.TermId;
            }

            var confiValidation = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION);

            if (confiValidation is null)
            {
                confiValidation = new Configuration
                {
                    Key = ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION,
                    Value = ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION]
                };

                await _configurationService.Insert(confiValidation);
            }

            var term = await _termService.Get(termId.Value);
            var request = await _syllabusRequestService.GetByTerm(termId.Value);

            model.RequestType = request.Type;
            model.SyllabusRequestId = request.Id;
            model.TermId = term.Id;
            model.TermName = term.Name;
            model.EndDateTime = request.End.ToLocalDateFormat();
            model.StartDateTime = request.Start.ToLocalDateFormat();
            model.RequestName = request.Name;
            model.TermHasSyllabusRequest = true;
            model.ReportByTeacherAvailable = true;
            model.EnabledSyllabusValidation = bool.Parse(confiValidation.Value);

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                var user = await _userService.GetUserByClaim(User);
                var hasAcademicDepartment = await _careerService.AnyAcademicDepartmentByCareerDirector(user.Id);
                model.ReportByTeacherAvailable = hasAcademicDepartment;
            }

            return View(model);
        }

        /// <summary>
        /// Listado de silaboas en base a los siguientes parametros.
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la Escuela profeisonal</param>
        /// <param name="academicProgramId">Identificador de la especialidad</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="cycle">Ciclo</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="status">Estado del avance del silabo</param>
        /// <returns>Retorna el objeto para ser usado en tablas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? termId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, int? cycle, string searchValue, byte? status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCoursesToManageSyllabus(parameters, termId.Value, careerId, academicProgramId, curriculumId, cycle, User, searchValue, status);

            return Ok(result);
        }

        /// <summary>
        /// Reporte del estado de entrega de los silabos en base a los siguientes parametros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la Escuela profeisonal</param>
        /// <param name="academicProgramId">Identificador de la especialidad</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="cycle">Ciclo</param>
        /// <param name="status">Estado del avance del silabo</param>
        /// <returns>Retorna un archivo en formato EXCEL.</returns>
        [HttpGet("exportar-excel-cumplimiento")]
        public async Task<IActionResult> GetReportExcelCompliance(Guid termId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, int? cycle, byte? status)
        {
            var result = await _academicYearCourseService.GetCoursesToManageSyllabusCompliance(termId, careerId, academicProgramId, curriculumId, cycle, User, status);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Cod.");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Plan");
            dt.Columns.Add("Escuela");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Estado");

            foreach (var item in result)
            {
                var statusTxt = ConstantHelpers.SYLLABUS_TEACHER.STATUS.VALUES.ContainsKey(item.Status) ? ConstantHelpers.SYLLABUS_TEACHER.STATUS.VALUES[item.Status] : "Pendiente";

                if (item.Status == ConstantHelpers.SYLLABUS_TEACHER.STATUS.PRESENTED && item.OutOfDate)
                    statusTxt += "(Fuera de fecha)";

                dt.Rows.Add(item.CourseCode, item.Course, item.Curriculum, item.Career, item.AcademicYear, statusTxt);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_webHostEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            string fileName = $"Reporte de Cumplimiento de Sílabos.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Reporte de Cumplimiento de Sílabos", null /*img*/);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Listado de los silabos asignados al docente en base a los siguientes parmetros
        /// </summary>
        /// <param name="teacherSearch">Texto de busqueda de docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna el objeto para ser usado en tablas</returns>
        [HttpGet("get-profesores-cumplimiento")]
        public async Task<IActionResult> GetTeacherCompliance(string teacherSearch, Guid academicDepartmentId, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _syllabusTeacherService.GetSyllabusTeacherDatatable(parameters, termId, academicDepartmentId, teacherSearch, User);
            return Ok(result);
        }

        /// <summary>
        /// Genera el registro de silabo - docente
        /// </summary>
        /// <param name="model">Datos del registro de silabo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no insertar el registro de sílabo - docente.</returns>
        [HttpPost("subir-silabo")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> AttachSyllabus(UploadSolicitudeViewModel model)
        {
            try
            {
                var confiValidation = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION);

                var user = await _userService.GetUserByClaim(User);
                var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);

                var syllabusRequest = await _syllabusRequestService.GetAsync(model.SyllabusRequestId);

                if (syllabusRequest.Start.Date > DateTime.UtcNow)
                    return BadRequest($"Se podrá subir sílabos a partir del {syllabusRequest.Start.ToLocalDateFormat()}.");

                if (courseTerm == null)
                    return BadRequest("No se encontró el 'CourseTerm' del curso seleccionado.");

                var entity = new SyllabusTeacher
                {
                    TeacherId = user.Id,
                    CourseTermId = courseTerm.Id,
                    SyllabusRequestId = model.SyllabusRequestId
                };

                if (model.File != null)
                {
                    string extension = Path.GetExtension(model.File.FileName);
                    string filename = $"{Guid.NewGuid().ToString()}{extension}";

                    if (model.File.Length <= ConstantHelpers.FILES.MAX_CONTENTLENGTH)
                    {
                        string path = await _cloudStorageService.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SYLLABUS, filename, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);
                        entity.Url = path;

                        if (bool.Parse(confiValidation))
                        {
                            entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_VALIDATION;
                        }
                        else
                        {
                            entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.PRESENTED;
                        }

                        entity.PresentationDate = DateTime.UtcNow;
                    }
                }

                await _syllabusTeacherService.InsertAsync(entity);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Elimina el registro de solicitud de silabo
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el registro.</returns>
        [HttpGet("rehacer")]
        public async Task<IActionResult> Remake(Guid courseId, Guid termId)
        {
            var courseTerm = await _courseTermService.GetFirstByCourseAndeTermId(courseId, termId);
            var syllabusTeacherRequest = await _syllabusTeacherService.GetByCourseTermId(courseTerm.Id);
            var courseSyllabus = await _courseSyllabusService.GetByCourseIdAndTermId(courseId, termId);

            var syllabusRequest = await _syllabusRequestService.GetAsync(syllabusTeacherRequest.SyllabusRequestId);

            if (syllabusRequest.Start.Date > DateTime.UtcNow)
                return BadRequest($"No se encuentra dentro del rango de fechas para la solicitud seleccionada.");

            if (courseSyllabus != null)
            {
                var observations = await _courseSyllabusObservationService.GetCourseSyllabusObservations(courseSyllabus.Id);

                if (observations.Any())
                    return BadRequest("El sílabo tiene observaciones.");
            }

            if (!string.IsNullOrEmpty(syllabusTeacherRequest.Url))
                await _cloudStorageService.TryDelete(syllabusTeacherRequest.Url, ConstantHelpers.CONTAINER_NAMES.SYLLABUS);

            await _syllabusTeacherService.Delete(syllabusTeacherRequest);
            return Ok();
        }

        /// <summary>
        /// Descarga el silabo
        /// </summary>
        /// <param name="id">Identificador de la solicitud de silabo</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar/silabo/{id}")]
        public async Task DownloadSyllabus(Guid id)
        {
            var entity = await _syllabusTeacherService.Get(id);
            var file = entity.Url;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.SYLLABUS, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Reporte grafico del cumplimiento de silabo en base a los siguientes parametros
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto para el su uso con highchart</returns>
        [HttpGet("reporte-cumplimiento-grafica")]
        public async Task<IActionResult> ChartReportCompliance(Guid? facultyId, Guid termId)
        {
            var result = await _syllabusRequestService.GetChartJsReport(termId, facultyId, User);
            return Ok(result);
        }

        /// <summary>
        /// Reporte grafico del cumplimiento de silabo en base a los siguientes parametros
        /// </summary>
        /// <param name="academicDepartmentId">Identificador del departamento académico <param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto para el su uso con highchart</returns>
        [HttpGet("reporte-cumplimiento-grafica-v2")]
        public async Task<IActionResult> ChartReportComplianceByAcademicDepartment(Guid? academicDepartmentId, Guid termId)
        {
            var result = await _syllabusRequestService.GetChartJsReportByAcademicDepartment(termId, academicDepartmentId, User);
            return Ok(result);
        }

        /// <summary>
        /// Listado de los silabos completados en base a los siguientes parametros
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Retorna un zip que contiene todos los silabos en formato pdf</returns>
        [HttpGet("exportar-silabos-zip")]
        public async Task<IActionResult> ExportSyllabusToRar(Guid termId, Guid careerId, Guid curriculumId)
        {
            var teacherSyllabus = await _syllabusTeacherService.GetSyllabusTeacherCourses(termId, careerId, curriculumId);
            var curriculum = await _curriculumService.Get(curriculumId);

            byte[] fileBytesOutPut = null;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (ZipArchive zip = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var ts in teacherSyllabus)
                    {
                        byte[] fileByte = null;
                        var fileName = string.Empty;

                        if (string.IsNullOrEmpty(ts.Url))
                        {
                            var model = await GetModel(ts.CourseTerm.CourseId, ts.CourseTerm.TermId, curriculumId);

                            var settings = new GlobalSettings
                            {
                                ColorMode = ColorMode.Color,
                                Orientation = Orientation.Portrait,
                                PaperSize = PaperKind.A4,
                                Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                            };

                            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/CourseSyllabus/CourseTermSyllabusPdf.cshtml", model);

                            var objectSettings = new ObjectSettings()
                            {
                                PagesCount = true,
                                HtmlContent = viewToString,
                                WebSettings =
                            {
                                DefaultEncoding = "utf-8"
                            }
                            };

                            var pdf = new HtmlToPdfDocument()
                            {
                                GlobalSettings = settings,
                                Objects = { objectSettings }
                            };

                            fileByte = _dinkConverter.Convert(pdf);
                            fileName = $"{model.GeneralInformation.CourseCode.Trim()}-{model.GeneralInformation.CourseName.Trim()}.pdf";
                        }
                        else
                        {
                            var storage = new CloudStorageService(_storageCredentials);

                            using (var mem = new MemoryStream())
                            {
                                await storage.TryDownload(mem, "", ts.Url);
                                fileByte = mem.ToArray();
                            }

                            fileName = $"{ts.CourseTerm.Course.Code.Trim()}-{ts.CourseTerm.Course.Name.Trim()}{Path.GetExtension(ts.Url)}";
                        }

                        System.IO.Compression.ZipArchiveEntry zipItem = zip.CreateEntry(fileName);

                        using (System.IO.MemoryStream originalFileMemoryStream = new System.IO.MemoryStream(fileByte))
                        {
                            using (System.IO.Stream entryStream = zipItem.Open())
                            {
                                originalFileMemoryStream.CopyTo(entryStream);
                            }
                        }
                    }
                }
                fileBytesOutPut = memoryStream.ToArray();
            }

            return File(fileBytesOutPut, "application/zip", $"sílabos-{curriculum.Code}.zip");
        }

        /// <summary>
        /// Listado del cumplimiento de los silabos en base a los siguientes parametros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna un archivo en formato excel</returns>
        [HttpGet("reporte-docente-cumplimiento-excel")]
        public async Task<IActionResult> GetReportComplianceTeacherExcel(Guid termId, Guid academicDepartmentId)
        {
            var data = await _syllabusTeacherService.GetSyllabusTeacherReport(termId, academicDepartmentId, User);

            var dt = new DataTable
            {
                TableName = "Reporte de Cumplimiento"
            };

            dt.Columns.Add("Docente Encargado");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Plan de Estudio");
            dt.Columns.Add("Estado");
            dt.Columns.Add("Fec. Entrega");

            foreach (var item in data)
                dt.Rows.Add(item.Coordinator, item.Course, item.Curriculum, item.Status, item.UploadDate);

            dt.AcceptChanges();

            var img = Path.Combine(_webHostEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            string fileName = $"Reporte de Cumplimiento.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Reporte de Cumplimiento de Sílabos", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene los detalles de la entrega del silabo 
        /// </summary>
        /// <param name="syllabyusTeacherId">Identificador de la entrega del silabo-docente</param>
        /// <returns>Retorna un objeto con los datos</returns>
        [HttpGet("get-profesor-solicitud-detalle")]
        public async Task<IActionResult> GetSyllabusTeacherRequestDetail(Guid syllabyusTeacherId)
        {
            var entity = await _syllabusTeacherService.Get(syllabyusTeacherId);
            var request = await _syllabusRequestService.GetAsync(entity.SyllabusRequestId);
            var user = await _userService.Get(entity.TeacherId);
            var result = new
            {
                teacher = user.FullName,
                status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.VALUES[entity.Status],
                presentationDate = entity.PresentationDate.ToLocalDateTimeFormat() ?? "-",
                InsideRange = entity.PresentationDate.HasValue ? entity.PresentationDate.Value.ToDefaultTimeZone().Date <= request.End.Date : true
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las entregas de sílabo fuera de fecha en base a los siguientes parámetros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Retorna un objeto para su uso en una tabla</returns>
        [HttpGet("get-silabos-fuera-fecha")]
        public async Task<IActionResult> GetSyllabusOutOfDate(Guid termId, Guid? careerId, Guid? curriculumId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _syllabusTeacherService.GetSyllabusTeacherOutOfDateDatatable(parameters, termId, careerId, curriculumId);
            return Ok(result);
        }

        #endregion

        /// <summary>
        /// Actualizar la presentacion del silabo a confirmada
        /// </summary>
        /// <param name="syllabusTeacherId">Identificador de la presentacion del silabo - docente</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no confirmar el silabo.</returns>
        [HttpPost("confirmar-silabo")]
        public async Task<IActionResult> ConfirmSyllabus(Guid syllabusTeacherId)
        {
            var confiValidation = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION);

            var needValidation = bool.Parse(confiValidation);

            var entity = await _syllabusTeacherService.Get(syllabusTeacherId);

            var courseTerm = await _courseTermService.GetAsync(entity.CourseTermId);
            var courseSyllabus = await _courseSyllabusService.GetByCourseIdAndTermId(courseTerm.CourseId, courseTerm.TermId);

            if (entity is null)
                return BadRequest("No se encontró una solicitud para este silabo");

            entity.PresentationDate = DateTime.UtcNow;

            if (needValidation)
            {
                if (entity.Status == ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_PROCESS)
                {
                    entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_VALIDATION;
                }
                else
                {
                    if(courseSyllabus != null)
                    {
                        if (await _courseSyllabusObservationService.AnyPendingObservation(courseSyllabus.Id))
                            return BadRequest("El sílabo tiene observaciones pendientes.");
                    }

                    entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.PRESENTED;
                }
            }
            else
            {
                entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.PRESENTED;
            }

            await _syllabusTeacherService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Método para obtener el listado de observaciones del sílabo
        /// </summary>
        /// <param name="courseSyllabusId">Identificador del curso-silabo</param>
        /// <returns>Estado HTTP</returns>
        [HttpGet("get-observaciones-silabo")]
        public async Task<IActionResult> GetCourseSyllabusObservationsDatatable(Guid courseSyllabusId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _courseSyllabusObservationService.GetCourseSyllabusObservationDatatable(parameters, courseSyllabusId);
            return Ok(result);
        }

        /// <summary>
        /// Método para agregar una observación al sílabo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la observación</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("agregar-observacion-silabo")]
        public async Task<IActionResult> AddCourseSyllabusObservation(CourseSyllabusObservationViewModel model)
        {
            var user = await _userService.GetUserByClaim(User);
            var request = await _syllabusTeacherService.Get(model.SyllabusTeacherRequestId);

            var entity = new CourseSyllabusObservation
            {
                CourseSyllabusId = model.CourseSyllabusId,
                Description = model.Description,
                UserId = user.Id
            };

            request.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.OBSERVED;
            await _courseSyllabusObservationService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Método para solicitar revalidación del sílabo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la observación</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("solicitar-revalidacion-silabo")]
        public async Task<IActionResult> RevalidationCourseSyllabus(Guid syllabusTeacherRequestId)
        {
            var request = await _syllabusTeacherService.Get(syllabusTeacherRequestId);

            var courseTerm = await _courseTermService.GetAsync(request.CourseTermId);
            var courseSyllabus = await _courseSyllabusService.GetByCourseIdAndTermId(courseTerm.CourseId, courseTerm.TermId);

            request.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_VALIDATION;

            var observations = await _courseSyllabusObservationService.GetCourseSyllabusObservations(courseSyllabus.Id);
            observations.ForEach(x =>
            {
                x.Completed = true;
            });

            await _courseSyllabusService.UpdateAsync(courseSyllabus);
            return Ok();
        }

        /// <summary>
        /// Vista de los detalles del curso en base a los siguientes parametros
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Retorna la vista principal</returns>
        [HttpGet("curso/{courseId}/periodo/{termId}/plan/{curriculumId}/silabo")]
        public async Task<IActionResult> CourseTermSyllabus(Guid courseId, Guid termId, Guid curriculumId)
        {
            var model = await GetModel(courseId, termId, curriculumId);
            return View(model);
        }

        /// <summary>
        /// Edita la informacion del silabo
        /// </summary>
        /// <param name="model">objeto que contiene los campos para editar el silabo</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar el silabo.</returns>
        [HttpPost("curso/{courseId}/periodo/{termId}/plan/{curriculumId}/silabo/actualizar")]
        public async Task<IActionResult> CourseTermSyllabusUpdate(CourseTermSyllabusViewModel model)
        {
            var entity = await _courseSyllabusService.GetByCourseIdAndTermId(model.CourseId, model.TermId);

            entity.Summary = model.Summary;
            entity.GraduateProfile = model.GraduateProfile;
            entity.Competences = model.Competences;
            entity.LearningAchievement = model.LearningAchievement;
            entity.TeachingMethodologicalStrategies = model.MethodologicalStrategies.Teaching;
            entity.MethodologicalLearningStrategies = model.MethodologicalStrategies.Learning;
            entity.MethodologicalResearchStrategies = model.MethodologicalStrategies.Research;
            entity.MethodologicalStrategiesOfSocialResponsability = model.MethodologicalStrategies.SocialResponsability;
            entity.VirtualTeachingMethodologicalStrategies = model.MethodologicalStrategies.VirtualTeaching;
            entity.LearningProductPresentationDate = model.LearningProduct.PresentationDate;
            entity.LearningProductEntity = model.LearningProduct.Product;
            entity.DidacticMaterials = model.DidacticMaterials;
            entity.BasicBibliographicReferences = model.BibliographicReferences.Basic;
            entity.ComplementaryBibliographicReferences = model.BibliographicReferences.Complementary;
            entity.ElectronicBibliographicReferences = model.BibliographicReferences.Electronic;
            entity.IntellectualProductionBibliographicReferences = model.BibliographicReferences.IntellectualProduction;
            entity.Raiting = model.Raiting;
            entity.Features = model.GeneralInformation.Features;

            //TpmData
            if (model.GeneralInformation.AreaId.HasValue)
            {
                var course = await _courseService.GetAsync(model.CourseId);
                course.AreaId = model.GeneralInformation.AreaId;
            }

            entity.LearningEnvironment = model.GeneralInformation.LearningEnvironment;

            var teacherTempData = await _courseSyllabusTeacherService.GetByCourseSyllabusId(entity.Id);

            foreach (var teacher in model.GeneralInformation.Teachers)
            {
                if (teacher.TeacherId != null)
                {
                    var tempdata = teacherTempData.Where(x => x.TeacherId == teacher.TeacherId).FirstOrDefault();

                    if (tempdata is null)
                    {
                        var newTeacherTempData = new CourseSyllabusTeacher
                        {
                            CourseSyllabusId = entity.Id,
                            TeacherId = teacher.TeacherId,
                            Speciality = teacher.TeacherSpeciality,
                            Condition = teacher.TeacherCondition
                        };

                        await _courseSyllabusTeacherService.Add(newTeacherTempData);
                    }
                    else
                    {
                        tempdata.Condition = teacher.TeacherCondition;
                        tempdata.Speciality = teacher.TeacherSpeciality;
                    }
                }
                else
                {
                    var tempdataWithOutTeacher = teacherTempData.Where(x => string.IsNullOrEmpty(x.TeacherId)).FirstOrDefault();

                    if (tempdataWithOutTeacher is null)
                    {
                        var newTeacherTempData = new CourseSyllabusTeacher
                        {
                            CourseSyllabusId = entity.Id,
                            Speciality = teacher.TeacherSpeciality,
                            Condition = teacher.TeacherCondition,
                            TempTeacherName = teacher.Name
                        };

                        await _courseSyllabusTeacherService.Add(newTeacherTempData);
                    }
                    else
                    {
                        tempdataWithOutTeacher.TempTeacherName = teacher.Name;
                        tempdataWithOutTeacher.Condition = teacher.TeacherCondition;
                        tempdataWithOutTeacher.Speciality = teacher.TeacherSpeciality;
                    }
                }
            }

            var courseSyllabusWeeks = await _courseSyllabusWeekService.GetAllByCourseSyllabusId(entity.Id);
            if (model.CourseSyllabusWeek != null)
            {
                foreach (var syllabusWeek in model.CourseSyllabusWeek)
                {
                    var courseSyllabusWeek = courseSyllabusWeeks.Where(x => x.Week == syllabusWeek.Week).FirstOrDefault();

                    if (courseSyllabusWeek == null)
                    {
                        courseSyllabusWeek = new CourseSyllabusWeek
                        {
                            Week = syllabusWeek.Week,
                            CourseSyllabusId = entity.Id,
                            PerformanceCriterion = syllabusWeek.PerformanceCriterion,
                            EssentialKnowledge = syllabusWeek.EssentialKnowledge
                        };

                        await _courseSyllabusWeekService.Insert(courseSyllabusWeek);
                    }
                    else
                    {
                        courseSyllabusWeek.Week = syllabusWeek.Week;
                        courseSyllabusWeek.CourseSyllabusId = entity.Id;
                        courseSyllabusWeek.PerformanceCriterion = syllabusWeek.PerformanceCriterion;
                        courseSyllabusWeek.EssentialKnowledge = syllabusWeek.EssentialKnowledge;
                    }
                }
            }
            await _courseSyllabusService.UpdateAsync(entity);
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de la unidad del curso
        /// </summary>
        /// <param name="id">Identificador de la unidad</param>
        /// <returns>Devuelve el objeto con los datos de la unidad</returns>
        [HttpGet("curso/{courseId}/periodo/{termId}/plan/{curriculumId}/silabo/unidad/get")]
        public async Task<IActionResult> CourseTermSyllabusCourseUnitGet(Guid id)
        {
            var entity = await _courseUnitService.GetAsync(id);

            var units = await _courseUnitService.GetAllBySyllabusId(entity.CourseSyllabusId);

            bool equivalentUnits = false;

            if (units.All(y => y.AcademicProgressPercentage == 0))
                equivalentUnits = true;

            var result = new
            {
                entity.LearningAchievements,
                gradeEntryDate = entity.GradeEntryDate.ToLocalDateFormat(),
                entity.PerformanceCriterion,
                entity.EssentialKnowledge,
                entity.AcademicProgressPercentage,

                entity.Tools,
                entity.PerformanceEvidence,
                entity.Techniques,
                entity.Weighing,

                entity.WeekNumberStart,
                entity.WeekNumberEnd,
                equivalentUnits
            };

            return Ok(result);
        }

        /// <summary>
        /// Edita la unidad del curso
        /// </summary>
        /// <param name="model">objeto que contiene los campos para editar la unidad del curso</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la unidad del curso.</returns>
        [HttpPost("curso/{courseId}/periodo/{termId}/plan/{curriculumId}/silabo/unidad/actualizar")]
        public async Task<IActionResult> CourseTermSyllabusCourseUnitUpdate(CourseUnitViewModel model)
        {
            var entity = await _courseUnitService.GetAsync(model.Id);

            entity.LearningAchievements = model.LearningAchievements;

            if (!string.IsNullOrEmpty(model.GradeEntryDate))
                entity.GradeEntryDate = ConvertHelpers.DatepickerToUtcDateTime(model.GradeEntryDate);

            entity.PerformanceCriterion = model.PerformanceCriterion;
            entity.EssentialKnowledge = model.EssentialKnowledge;
            entity.Weighing = model.Weighing;
            entity.VirtualHours = Convert.ToDecimal(model.VirtualHours);

            var needUpdated = false;

            if (entity.WeekNumberStart != model.WeekNumberStart || entity.WeekNumberEnd != model.WeekNumberEnd)
            {
                needUpdated = true;
            }

            entity.WeekNumberStart = model.WeekNumberStart;
            entity.WeekNumberEnd = model.WeekNumberEnd;

            await _courseUnitService.UpdateAsync(entity);

            var data = new
            {
                entity.Id,
                entity.LearningAchievements,
                entity.GradeEntryDateFormatted,
                entity.PerformanceCriterion,
                entity.EssentialKnowledge,
                entity.Weighing,
                needUpdated,
                entity.VirtualHours
            };

            return Ok(data);
        }

        /// <summary>
        /// Edita la unidad del curso
        /// </summary>
        /// <param name="model">objeto que contiene los campos para editar la unidad del curso</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la unidad del curso.</returns>
        [HttpPost("curso/{courseId}/periodo/{termId}/plan/{curriculumId}/silabo/unidad/actualizar/v2")]
        public async Task<IActionResult> CourseTermSyllabusCourseUnitUpdateV2(CourseUnitViewModel model)
        {
            var entity = await _courseUnitService.GetAsync(model.Id);
            entity.Tools = model.Tools;
            entity.PerformanceEvidence = model.PerformanceEvidence;
            entity.Techniques = model.Techniques;
            entity.AcademicProgressPercentage = model.AcademicProgressPercentage;

            if (model.EquivalentUnits)
            {
                var units = await _context.CourseUnits.Where(x => x.CourseSyllabusId == entity.CourseSyllabusId && x.Id != entity.Id).ToListAsync();
                units.ForEach(x => x.AcademicProgressPercentage = 0);
                entity.AcademicProgressPercentage = 0;
            }
            else
            {
                var currentAcademicProgesPercentage = await _courseUnitService.GetTotalAcademicProgressPercentage(entity.CourseSyllabusId, entity.Id);
                if (model.AcademicProgressPercentage > (100 - currentAcademicProgesPercentage))
                    return BadRequest("El porcentaje total de las unidades no debe pasar el 100%");

                entity.AcademicProgressPercentage = model.AcademicProgressPercentage;
            }

            var anotherUnit = await _courseUnitService.GetInDateRangeBySyllabus(model.WeekNumberStart, model.WeekNumberEnd, entity.CourseSyllabusId, model.Id);
            if (anotherUnit != null)
                return BadRequest($"La unidad se cruza con la unidad \"{anotherUnit.Name}\".");

            await _courseUnitService.UpdateAsync(entity);
            await _studentSectionService.RecalculateFinalGradeByCourseSyllabusId(entity.CourseSyllabusId);

            var data = new
            {
                entity.Id,
                entity.PerformanceEvidence,
                entity.AcademicProgressPercentage,
                entity.Techniques,
                entity.Tools,
                entity.VirtualHours,
                entity.Weighing
            };

            return Ok(data);
        }

        /// <summary>
        /// Generar el pdf del silabo 
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Devuelve un archivo con formato PDF</returns>
        [HttpGet("curso/{courseId}/periodo/{termId}/plan/{curriculumId}/silabo/pdf")]
        public async Task<IActionResult> CourseTermSyllabusPdf(Guid courseId, Guid termId, Guid curriculumId)
        {
            var model = await GetModel(courseId, termId, curriculumId);

            var settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/CourseSyllabus/CourseTermSyllabusPdf.cshtml", model);
            //return View("/Areas/Admin/Views/CourseSyllabus/CourseTermSyllabusPdf.cshtml", model);

            var objectSettings = new ObjectSettings()
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8"
                }
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = settings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Actualizar la cantidad de componentes del curso
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="courseComponentId">Identificador de la cantidad de componentes</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar la cantidad de componentes.</returns>
        [HttpPost("curso/{courseId}/periodo/{termId}/cambiar-cantidad-unidades")]
        public async Task<IActionResult> UpdateCourseComponent(Guid courseId, Guid termId, Guid courseComponentId)
        {
            var course = await _courseService.GetAsync(courseId);
            course.CourseComponentId = courseComponentId;
            var courseComponents = await _courseComponentService.GetAsync(courseComponentId);
            var courseTerm = await _courseTermService.GetByFilters(courseId: course.Id, termId: termId);
            var syllabus = await _courseSyllabusService.GetByCourseIdAndTermId(course.Id, termId);
            if (syllabus != null)
            {
                var currentCourseUnits = await _courseUnitService.GetAllBySyllabusId2(syllabus.Id);
                if (currentCourseUnits.Count() != courseComponents.QuantityOfUnits)
                {

                    if (currentCourseUnits.Count() < courseComponents.QuantityOfUnits)
                    {
                        for (int i = currentCourseUnits.Count() + 1; i <= courseComponents.QuantityOfUnits; i++)
                        {
                            var unit = new CourseUnit
                            {
                                Name = $"UNIDAD {i}",
                                Number = (byte)i,
                                WeekNumberStart = 0,
                                WeekNumberEnd = 0,
                                CourseSyllabusId = syllabus.Id
                            };

                            await _courseUnitService.InsertAsync(unit);

                            var value = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_COMPETENCE);

                            if (!bool.Parse(value)) continue;

                            var templates = await _competenceEvaluationService.GetAll();

                            if (courseTerm != null)
                            {
                                foreach (var item in templates)
                                {
                                    var exam = new Evaluation
                                    {
                                        CourseTermId = courseTerm.Id,
                                        Name = $"{unit.Name} {item.Name}",
                                        Percentage = item.Percentage,
                                        Retrievable = false,
                                        CourseUnitId = unit.Id,
                                        EvaluationTypeId = item.EvaluationTypeId
                                    };

                                    await _evaluationService.InsertAsync(exam);

                                    var activity = new UnitActivity
                                    {
                                        Name = $"{unit.Name} {item.Name}",
                                        Week = unit.WeekNumberStart,
                                        CourseUnitId = unit.Id,
                                        Order = 1
                                    };

                                    await _unitActivityService.InsertAsync(activity);
                                }
                            }
                        }
                    }
                    else
                    {
                        var numberUnitsTodelete = currentCourseUnits.Count() - courseComponents.QuantityOfUnits;
                        var unitToDelete = currentCourseUnits.OrderByDescending(x => x.Number).ToArray();

                        for (int i = 0; i < numberUnitsTodelete; i++)
                        {
                            var unit = unitToDelete[i];

                            var anyEvaluation = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id && x.Id == unit.Id).AnyAsync(x => x.Evaluations.Count() > 0);
                            var anyActivity = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id && x.Id == unit.Id).AnyAsync(x => x.UnitActivities.Count() > 0);
                            var anyUnitResource = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id && x.Id == unit.Id).AnyAsync(x => x.UnitResources.Count() > 0);
                            var anyContent = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id && x.Id == unit.Id).AnyAsync(x => x.Contents.Count() > 0);

                            if (anyEvaluation)
                                return BadRequest("No se puede cambiar la cantidad de unidades porque existen evaluaciones asociadas.");

                            if (anyActivity)
                                return BadRequest("No se puede cambiar la cantidad de unidades porque existen actividades asociadas.");

                            if (anyUnitResource)
                                return BadRequest("No se puede cambiar la cantidad de unidades porque existen recursos asociados.");

                            if (anyContent)
                                return BadRequest("No se puede cambiar la cantidad de unidades porque existen contenidos en aula asociados.");

                            _context.CourseUnits.Remove(unit);
                        }

                        await _context.SaveChangesAsync();
                    }
                }

                //Correguir numero de unidad
                await UpdateUnitNumbers(syllabus.Id);

            }

            await _courseService.UpdateAsync(course);

            return Ok();
        }

        /// <summary>
        /// Obtiene el modelo del silabo para su uso en la vista y en el pdf
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Devuelve el objeto con los detalles del silabo</returns>
        private async Task<CourseTermSyllabusViewModel> GetModel(Guid courseId, Guid termId, Guid curriculumId)
        {
            var courseSyllabus = await _courseSyllabusService.GetIncludingTermAndCourse(courseId, termId);
            var confiSyllabusValidation = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION);
            if (courseSyllabus is null)
            {
                await CreateCourseTerm(courseId, termId, curriculumId);
                courseSyllabus = await _courseSyllabusService.GetIncludingTermAndCourse(courseId, termId);
            }

            var course = courseSyllabus.Course;
            var term = courseSyllabus.Term;

            var teacherSections = await _teacherSectionService.GetTeacherSectionsByTermIdAndCourseId(term.Id, course.Id);
            var classrooms = await _classScheduleService.GetAllBySections(teacherSections.Select(x => x.SectionId).ToList());
            var academicYearCourse = await _academicYearCourseService.GetWithCourseAndCurriculum(courseId, curriculumId);
            var prerequisites = await _academicYearCoursePreRequisiteService.GetAllByFilter(null, academicYearCourse?.Id, null);
            var courseTerm = await _courseTermService.GetByFilters(courseId, termId);
            var courseSyllabusWeeks = await _courseSyllabusWeekService.GetAllByCourseSyllabusId(courseSyllabus.Id);

            //Rango de semanas en base al periodo
            var termClassesRange = new List<DateTime[]>();
            var init = term.ClassStartDate.ToDefaultTimeZone().Date;
            while (init <= term.ClassEndDate.ToDefaultTimeZone().Date)
            {
                var final = init.AddDays(7).Date > term.ClassEndDate.ToDefaultTimeZone().Date ? term.ClassEndDate.ToDefaultTimeZone().Date : init.AddDays(7);
                termClassesRange.Add(new DateTime[]
                {
                    init,final
                });
                init = init.AddDays(7);
            };

            var currentUser = await _userService.GetUserByClaim(User);

            var model = new CourseTermSyllabusViewModel
            {
                CanEdit = User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN)
                        || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)
                        || User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR)
                        || User.IsInRole(ConstantHelpers.ROLES.SYLLABUS_MANAGER)
                        || courseTerm?.CoordinatorId == currentUser.Id,
                CanValidate = User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN)
                        || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)
                        || User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR)
                        || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR)
                        || User.IsInRole(ConstantHelpers.ROLES.SYLLABUS_MANAGER),
                IsCoordinator = courseTerm?.CoordinatorId == currentUser.Id,
                CourseSyllabusId = courseSyllabus.Id,
                EnabledSyllabusValidation = bool.Parse(confiSyllabusValidation),
                CourseId = course.Id,
                TermId = term.Id,
                CourseComponentId = course.CourseComponentId,
                CurriculumId = curriculumId,
                GeneralInformation = new CourseTermSyllabusGeneralInformationViewModel
                {
                    Teachers = new List<CourseTermSyllabusTeacherViewModel>(),
                    CourseName = course.Name,
                    CourseCode = course.Code,
                    PracticalHours = $"{course.PracticalHours:00}",
                    TheoreticalHours = $"{course.TheoreticalHours:00}",
                    SeminarHours = $"{course.SeminarHours:00}",
                    //VirtualHours = $"{course.VirtualHours:00}",
                    VirtualHours = $"{courseSyllabus.ListCourseUnit.Sum(y => y.VirtualHours):00}",
                    TotalHours = $"{course.TotalHours:00}",
                    Credits = $"{course.Credits:00}",
                    TermName = term.Name,
                    TermClassEnd = term.ClassEndDate.ToDefaultTimeZone(),
                    TermClassStart = term.ClassStartDate.ToDefaultTimeZone(),
                    TermYear = term.Year,
                    Area = course?.Area?.Name,
                    AreaId = course?.Area?.Id,
                    Cycle = academicYearCourse.AcademicYear,
                    Features = courseSyllabus.Features,
                    Prerequisites = (prerequisites != null && prerequisites.Any()) ? string.Join(", ",
                    prerequisites.Select(x => $"{(x.Course.Code)} - {x.Course.Name}").ToList()) : "Ninguno",
                    TotalWeeks = (int)Math.Floor((term.ClassEndDate - term.ClassStartDate).TotalDays / 7) + 1,
                    //Classroom
                    LearningEnvironment = courseSyllabus.LearningEnvironment,
                    Classrooms = classrooms.GroupBy(x => new { building = x.Classroom.Building.Name, campus = x.Classroom.Building.Campus.Name, classroom = x.Classroom.Description }).Select(x => new CourseTermSyllabusClassroomViewModel
                    {
                        Building = x.Key.classroom == "Sin Asignar" ? x.Key.classroom : x.Key.building,
                        Campus = x.Key.classroom == "Sin Asignar" ? x.Key.classroom : x.Key.campus,
                        Classroom = x.Key.classroom
                    }).ToList()
                },
                Raiting = courseSyllabus.Raiting,
                Summary = courseSyllabus.Summary,
                Competences = courseSyllabus.Competences,
                GraduateProfile = courseSyllabus.GraduateProfile,
                LearningAchievement = courseSyllabus.LearningAchievement,
                CourseSyllabusWeek = courseSyllabusWeeks.Select(x => new CourseSyllabusWeekViewModel
                {
                    EssentialKnowledge = x.EssentialKnowledge,
                    PerformanceCriterion = x.PerformanceCriterion,
                    Id = x.Id,
                    Week = x.Week
                }).ToList(),
                CourseUnits = courseSyllabus.ListCourseUnit.Select(x => new CourseUnitViewModel
                {
                    Id = x.Id,
                    DevelopmentTime = GetDevelopmentTimeString(termClassesRange, x.WeekNumberStart, x.WeekNumberEnd, course.TotalHours),
                    EssentialKnowledge = x.EssentialKnowledge,
                    GradeEntryDate = x.GradeEntryDate.HasValue ? x.GradeEntryDate.ToLocalDateFormat() : "Sin Asignar",
                    LearningAchievements = x.LearningAchievements,
                    Name = x.Name,
                    AcademicProgressPercentage = x.AcademicProgressPercentage,
                    Number = x.Number,
                    PerformanceCriterion = x.PerformanceCriterion,
                    VirtualHours = $"{x.VirtualHours:00}",
                    PerformanceEvidence = x.PerformanceEvidence,
                    Techniques = x.Techniques,
                    Tools = x.Tools,
                    Weighing = x.Weighing,
                    WeekNumberStart = x.WeekNumberStart,
                    WeekNumberEnd = x.WeekNumberEnd
                }).OrderBy(x => x.Number).ToList(),
                MethodologicalStrategies = new MethodologicalStrategiesViewModel
                {
                    Learning = courseSyllabus.MethodologicalLearningStrategies,
                    Research = courseSyllabus.MethodologicalResearchStrategies,
                    SocialResponsability = courseSyllabus.MethodologicalStrategiesOfSocialResponsability,
                    Teaching = courseSyllabus.TeachingMethodologicalStrategies,
                    VirtualTeaching = courseSyllabus.VirtualTeachingMethodologicalStrategies
                },
                DidacticMaterials = courseSyllabus.DidacticMaterials,
                LearningProduct = new LearningProductViewModel
                {
                    PresentationDate = courseSyllabus.LearningProductPresentationDate,
                    Product = courseSyllabus.LearningProductEntity
                },
                BibliographicReferences = new BibliographicReferencesViewModel
                {
                    Basic = courseSyllabus.BasicBibliographicReferences,
                    Complementary = courseSyllabus.ComplementaryBibliographicReferences,
                    Electronic = courseSyllabus.ElectronicBibliographicReferences,
                    IntellectualProduction = courseSyllabus.IntellectualProductionBibliographicReferences
                }
            };

            var directedCourse = await _directedCourseService.GetByFilters(term.Id, null, course.Id);
            if (directedCourse != null)
            {
                var practicalHours = (decimal)course.PracticalHours / 2;
                var seminarHours = (decimal)course.SeminarHours / 2;
                var virtualHours = (decimal)course.VirtualHours / 2;
                var theoreticalHours = (decimal)course.TheoreticalHours / 2;

                model.GeneralInformation.PracticalHours = practicalHours % 1 != 0 ? $"{practicalHours:0.0}" : $"{practicalHours:00}";
                model.GeneralInformation.SeminarHours = virtualHours % 1 != 0 ? $"{virtualHours:0.0}" : $"{virtualHours:00}";
                model.GeneralInformation.VirtualHours = virtualHours % 1 != 0 ? $"{virtualHours:0.0}" : $"{virtualHours:00}";
                model.GeneralInformation.TheoreticalHours = theoreticalHours % 1 != 0 ? $"{theoreticalHours:0.0}" : $"{theoreticalHours:00}";
            }

            if (courseTerm != null)
            {

                var syllabusTeacherRequest = await _syllabusTeacherService.GetByCourseTermId(courseTerm.Id);

                if (syllabusTeacherRequest != null)
                {
                    if(
                        courseTerm?.CoordinatorId == currentUser.Id && 
                        (syllabusTeacherRequest.Status == ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_VALIDATION || syllabusTeacherRequest.Status == ConstantHelpers.SYLLABUS_TEACHER.STATUS.PRESENTED)
                        )
                    {
                        model.CanEdit = false;
                    }

                    model.SyllabusTeacherRequest = new SyllabusTeacherRequest
                    {
                        Id = syllabusTeacherRequest.Id,
                        Status = syllabusTeacherRequest.Status,
                        PresentationDate = syllabusTeacherRequest.PresentationDate.ToLocalDateTimeFormat()
                    };
                }
            }

            if (course.CareerId.HasValue)
            {
                var career = await _careerService.Get(course.CareerId.Value);
                var faculty = await _facultyService.Get(career.FacultyId);

                model.GeneralInformation.Career = career?.Name;
                model.GeneralInformation.Faculty = faculty?.Name;

                if (course.AcademicProgramId.HasValue)
                {
                    var academicProgram = await _academicProgramService.Get(course.AcademicProgramId.Value);

                    model.GeneralInformation.AcademicProgram = academicProgram.Name;
                }
            }

            #region -- Asignación Docente --

            var teacherTempDataBySyllabus = await _courseSyllabusTeacherService.GetByCourseSyllabusId(courseSyllabus.Id);

            if (teacherSections.Any())
            {
                //Otros docentes
                var teacherSectionFilter = teacherSections.GroupBy(x => x.TeacherId).Select(x => new
                {
                    teacherId = x.Key
                }).ToList();

                foreach (var teacherSection in teacherSectionFilter)
                {
                    var teacherDetail = await _teacherService.GetTeacherWithData(teacherSection.teacherId);
                    var teacherTempData = teacherTempDataBySyllabus.Where(x => x.TeacherId == teacherSection.teacherId).FirstOrDefault();

                    if (teacherDetail != null)
                    {
                        var teacherModel = new CourseTermSyllabusTeacherViewModel
                        {
                            TeacherId = teacherDetail.UserId,

                            Name = teacherDetail.User?.FullName,
                            IsTemporalName = false,

                            //TeacherCondition = teacherDetail.User?.WorkerLaborInformation?.WorkerLaborCondition?.Name,
                            TeacherCondition = string.Empty,
                            IsTemporalCondition = false,

                            //TeacherSpeciality = string.Join("-", teacherDetail.User?.WorkerProfessionalTitles.Select(y => y.Specialty).ToArray()),
                            TeacherSpeciality = string.Empty,
                            IsTemporalSpeciality = false,

                            IsCoordinator = teacherDetail.UserId == courseTerm?.CoordinatorId
                        };

                        if (string.IsNullOrEmpty(teacherModel.TeacherCondition))
                        {
                            teacherModel.TeacherCondition = teacherTempData?.Condition;

                            if (string.IsNullOrEmpty(teacherTempData?.Condition))
                                teacherModel.TeacherCondition = teacherDetail.User?.WorkerLaborInformation?.WorkerLaborCondition?.Name;

                            teacherModel.IsTemporalCondition = true;
                        }

                        if (string.IsNullOrEmpty(teacherModel.TeacherSpeciality))
                        {
                            teacherModel.TeacherSpeciality = teacherTempData?.Speciality;

                            if (string.IsNullOrEmpty(teacherTempData?.Speciality))
                                teacherModel.TeacherSpeciality = string.Join("-", teacherDetail.User?.WorkerProfessionalTitles.Select(y => y.Specialty).ToArray());

                            teacherModel.IsTemporalSpeciality = true;
                        }

                        model.GeneralInformation.Teachers.Add(teacherModel);
                    }
                }

                model.GeneralInformation.Teachers = model.GeneralInformation.Teachers.OrderByDescending(x => x.IsCoordinator).ToList();

            }
            else
            {
                var tempData = teacherTempDataBySyllabus.Where(x => string.IsNullOrEmpty(x.TeacherId)).FirstOrDefault();

                var teacherModel = new CourseTermSyllabusTeacherViewModel
                {
                    Name = tempData?.TempTeacherName,
                    IsTemporalName = true,

                    TeacherCondition = tempData?.Condition,
                    IsTemporalCondition = true,

                    TeacherSpeciality = tempData?.Speciality,
                    IsTemporalSpeciality = true,
                };

                model.GeneralInformation.Teachers.Add(teacherModel);
            }

            #endregion

            return model;
        }

        /// <summary>
        /// Creacion de la entidad COURSETERM
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns></returns>
        private async Task CreateCourseTerm(Guid courseId, Guid termId, Guid curriculumId)
        {
            #region course controller 
            var termTpm = await _termService.Get(termId);
            //if (termTpm.Status == ConstantHelpers.TERM_STATES.FINISHED)
                //throw new ApplicationException("Attemp to modify a course that belongs to a finished term");

            var courseTpm = await _courseService.GetAsync(courseId);
            var sections = await _sectionService.GetAllByCourseAndTerm(courseId, termTpm.Id);
            var hasEval = false;
            foreach (var item in sections)
            {
                var count = (await _evaluationService.GetAllByCourseAndTermWithTaken(courseId, termTpm.Id, item.Id)).Count();
                hasEval = (count > 0);
            }

            var resultCS = await _courseSyllabusService.GetAsModelAByFilter(courseId: courseId, termId: termId);
            if (resultCS != null)
            {
                if (!await _courseUnitService.AnyByCourseSyllabusId(resultCS.Id))
                {
                    var courseCompononet2 = await _courseComponentService.GetAsync(courseTpm.CourseComponentId);

                    for (int i = 1; i <= courseCompononet2.QuantityOfUnits; i++)
                    {
                        var unit = new CourseUnit
                        {
                            Name = $"UNIDAD {i}",
                            Number = (byte)i,
                            CourseSyllabusId = resultCS.Id
                        };

                        await _courseUnitService.InsertAsync(unit);
                    }
                }

                return;
            }

            var courseSylabus = new CourseSyllabus
            {
                CourseId = courseTpm.Id,
                TermId = termTpm.Id
            };

            await _courseSyllabusService.InsertAsync(courseSylabus);

            var courseCompononet1 = await _courseComponentService.GetAsync(courseTpm.CourseComponentId);

            for (int i = 1; i <= courseCompononet1.QuantityOfUnits; i++)
            {
                var unit = new CourseUnit
                {
                    Name = $"UNIDAD {i}",
                    Number = (byte)i,
                    CourseSyllabusId = courseSylabus.Id
                };

                await _courseUnitService.InsertAsync(unit);
            }

            return;

            #endregion
        }

        /// <summary>
        /// Obtiene el tiempo de duracion en base a los siguientes parametros
        /// </summary>
        /// <param name="termClassesRange">Rango de fechas del periodo</param>
        /// <param name="weekNumberStart">Numero de semana de inicio</param>
        /// <param name="weekNumberEnd">Numero de semana fin</param>
        /// <param name="totalHoursByWeek">Cantidad de horas/semana</param>
        /// <returns>Devuelve un texto.</returns>
        private string GetDevelopmentTimeString(List<DateTime[]> termClassesRange, int weekNumberStart, int weekNumberEnd, int totalHoursByWeek)
        {
            var weekNumberStartTpm = weekNumberStart == 0 ? 0 : weekNumberStart - 1;
            var weekNumberEndTpm = weekNumberEnd == 0 ? 0 : weekNumberEnd - 1;

            if (weekNumberStart == 0 && weekNumberEnd == 0)
                return $"Tiempo de desarrollo no especificado";


            var startDate = termClassesRange.ElementAtOrDefault(weekNumberStartTpm)?[0];
            var endDate = termClassesRange.ElementAtOrDefault(weekNumberEndTpm)?[1];
            var totalWeeks = weekNumberEnd - (weekNumberStart == 0 ? 0 : (weekNumberStart - 1));

            if (startDate == null || endDate == null)
                return $"De la semana {weekNumberStart} a la semana {weekNumberStart}";

            var result = $"Del {startDate.Value.Day} de {ConstantHelpers.MONTHS.VALUES[startDate.Value.Month]} al {endDate.Value.Day} de {ConstantHelpers.MONTHS.VALUES[endDate.Value.Month]} del {endDate.Value.Year} (Total {totalWeeks * totalHoursByWeek} horas)";
            return result;
        }

        /// <summary>
        /// Actualiza el campo Number de las unidades del curso
        /// </summary>
        /// <param name="courseSyllabusId">Identificador del Curso-Silabo</param>
        /// <returns></returns>
        private async Task UpdateUnitNumbers(Guid courseSyllabusId)
        {
            //Correguir numero de unidad
            var currentCourseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabusId);
            var courseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabusId);
            var totalUnits = currentCourseUnits.Count();

            var indexUnit = 1;

            var unitsOrder = courseUnits.ToList();

            if (courseUnits.All(x => x.WeekNumberStart != 0))
            {
                unitsOrder = unitsOrder.OrderBy(x => x.WeekNumberStart).ToList();
            }
            else
            {
                unitsOrder = unitsOrder.OrderBy(x => x.Name).ToList();
            }


            foreach (var item in unitsOrder)
            {
                if (item.Number != indexUnit)
                    item.Number = (byte)indexUnit;

                indexUnit++;
            }

            await _courseUnitService.UpdateRangeAsync(unitsOrder);
        }

        /// <summary>
        /// Obtiene los datos de la configuracion
        /// </summary>
        /// <param name="key">Identificador de la configuracion</param>
        /// <returns>Devuelve el valor de la configuracion</returns>
        protected async Task<string> GetConfigurationValue(string key)
        {
            var configuration = await _configurationService.GetByKey(key);

            if (configuration == null)
            {
                configuration = new Configuration
                {
                    Key = key,
                    Value = CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key]
                };

                await _configurationService.Insert(configuration);
            }

            return configuration.Value;
        }

    }
}
