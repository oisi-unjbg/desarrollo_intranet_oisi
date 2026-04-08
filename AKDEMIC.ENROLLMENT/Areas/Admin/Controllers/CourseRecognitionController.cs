using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
//using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Intranet;
using System.Text;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/convalidaciones")]
    public class CourseRecognitionController : BaseController
    {
        private readonly IRecognitionService _recognitionService;
        private readonly ITermService _termService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly IUserService _userService;
        private readonly IStudentObservationService _studentObservationService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ICareerService _careerService;
        private readonly IEvaluationReportService _evaluationReportService;
        private readonly ICourseRecognitionService _courseRecognitionService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public CourseRecognitionController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IRecognitionService recognitionService,
            ITermService termService,
            IAcademicHistoryService academicHistoryService,
            IStudentService studentService,
            ICourseService courseService,
            IUserService userService,
            IStudentObservationService studentObservationService,
            IAcademicYearCourseService academicYearCourseService,
            ICareerService careerService,
            IEvaluationReportService evaluationReportService,
            ICourseRecognitionService courseRecognitionService,
            IOptions<CloudStorageCredentials> storageCredentials
            ) : base(dataTablesService, userManager)
        {
            _storageCredentials = storageCredentials;
            _termService = termService;
            _academicHistoryService = academicHistoryService;
            _studentService = studentService;
            _courseService = courseService;
            _userService = userService;
            _studentObservationService = studentObservationService;
            _academicYearCourseService = academicYearCourseService;
            _recognitionService = recognitionService;
            _careerService = careerService;
            _evaluationReportService = evaluationReportService;
            _courseRecognitionService = courseRecognitionService;
        }
        /// <summary>
        /// Vista inicial de la gestión de convalidaciones
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista completa de estudiantes filtrada por el usuario
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="admissionType">Id del tipo de admisión</param>
        /// <param name="search">Término a filtrar en nombres y códigos</param>
        /// <returns>Lista de estudiantes filtrada</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career, Guid admissionType, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _recognitionService.GetStudentsDataDatatable(sentParameters, search, faculty, career, admissionType, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna el historial de convalidaciones hechas anteriormente en el sistema
        /// </summary>
        /// <param name="search">Término a filtrar en la lista</param>
        /// <returns>Lista de convalidaciones pasadas</returns>
        [HttpGet("historial/get")]
        public async Task<IActionResult> Historic(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _recognitionService.GetDataDatatable(sentParameters, search, User);
            return Ok(result);
        }

        /// <summary>
        /// Vista para la creación de una convalidación de cursos
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Vista de convalidación</returns>
        [HttpGet("convalidar/{id}")]
        public async Task<IActionResult> Validate(Guid id)
        {
            var term = await _termService.GetActiveTerm();

            if (term == null)
            {
                ErrorToastMessage("Es necesario contar con un periodo activo para convalidar");
                return RedirectToAction("Index");
            }

            var academicHistories = await _academicHistoryService.GetAcademicHistoriesByStudent(id);
            var student = await _studentService.GetStudentWithCareerAndUser(id);

            var model = new StudentViewModel
            {
                Id = student.Id,
                CurriculumCode = student.Curriculum.Name,
                Career = student.Career.Name,
                FullName = student.User.FullName,
                Faculty = student.Career.Faculty.Name,
                HasHistory = academicHistories.Any(),
                AcademicYear = student.CurrentAcademicYear,
                Code = student.User.UserName,
                Term = term.Name,
                MinGrade = term.MinGrade
            };

            return View(model);
        }
        /// <summary>
        /// Retorna el historial académico del alumno hasta la fecha
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="search">Término a filtrar en los cursos</param>
        /// <returns>Lista de notas</returns>
        [HttpGet("convalidar/{id}/historial")]
        public async Task<IActionResult> GetPreviousCourses(Guid id, string search)
        {
            var academicHistories = await _academicHistoryService.GetAcademicHistoriesByStudent(id, null, null, true);

            if (!string.IsNullOrEmpty(search))
                academicHistories = academicHistories.Where(x => x.Course.Code.ToLower().Contains(search.Trim().ToLower()) || x.Course.Name.ToLower().Contains(search.Trim().ToLower()));

            var data = academicHistories.OrderBy(x => x.Course.Code).Select(x => new
            {
                academichistoryId = x.Id,
                id = x.CourseId,
                code = x.Course.Code,
                course = x.Course.Name,
                term = x.Term.Name,
                grade = x.Grade,
                validated = x.Validated,
                approved = x.Approved,
                credits = x.Course.Credits,
                evaluationReport = x.EvaluationReport?.Code ?? "Sin Asignar"
            }).ToList();

            var filterRecords = data.Count;

            var result = GetDataTablePaginationObject(filterRecords, data);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la información de la nota del estudiante
        /// </summary>
        /// <param name="id">Id del historial académico</param>
        /// <returns>Información de la nota</returns>
        [HttpGet("get-acta")]
        public async Task<IActionResult> GetEvaluationReport(Guid id)
        {
            var academicHistory = await _academicHistoryService.Get(id);
            var evaluationReportCode = string.Empty;

            if (academicHistory.EvaluationReportId.HasValue)
            {
                var evaluationReport = await _evaluationReportService.Get(academicHistory.EvaluationReportId.Value);
                evaluationReportCode = evaluationReport.Code;
            }

            var data = new
            {
                academicHistory.EvaluationReportId,
                EvaluationReportCode = evaluationReportCode,
                observation = academicHistory.Observations,
                termId = academicHistory.TermId
            };

            return Ok(data);
        }
        /// <summary>
        /// Retorna la información del acta de notas relacionada a la nota del estudiante
        /// </summary>
        /// <param name="model">Parámetros del acta a mostrar</param>
        /// <returns>Información del acta</returns>
        [HttpPost("get-acta-detalles")]
        public async Task<IActionResult> GetEvaluationReportByCode(EvaluationReportViewModel model)
        {
            if (string.IsNullOrEmpty(model.Code))
            {
                var data = new
                {
                    termId = model.TermId,
                    model.Observations
                };

                return Ok(data);
            }

            var evaluationReport = await _evaluationReportService.GetEvaluationReportsByCode(model.Code, model.TermId);
            if (evaluationReport.Any())
            {
                var data = new
                {
                    id = evaluationReport.Select(x => x.Id).FirstOrDefault(),
                    code = evaluationReport.Select(x => x.Code).FirstOrDefault(),
                    termId = model.TermId,
                    model.Observations
                };

                return Ok(data);
            }

            return BadRequest($"No se encontró el acta con código '{model.Code}'");
        }
        /// <summary>
        /// Método para actualizar el acta relacionada a la nota del alumno
        /// </summary>
        /// <param name="model">Información del acta a cambiar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("actualizar-acta")]
        public async Task<IActionResult> UpdateEvaluationReportOnAcademicHistory(UpdateEvaluationReportViewModel model)
        {
            var user = await _userService.GetUserByClaim(User);
            var academicHistory = await _academicHistoryService.Get(model.AcademicHistoryId);
            var term = await _termService.Get(model.TermId);

            if (string.IsNullOrEmpty(model.EvaluationReportCode))
                return BadRequest("El código del acta es obligatorio");

            var evaluationReports = await _evaluationReportService.GetEvaluationReportsByCode(model.EvaluationReportCode, model.TermId);

            if (!evaluationReports.Any())
                return BadRequest($"No se encontraron actas con el código '{model.EvaluationReportCode}' que pertenezcan al periodo '{term.Name}'");

            academicHistory.EvaluationReportId = evaluationReports.Select(x => x.Id).FirstOrDefault();
            academicHistory.Observations = model.Observation;
            academicHistory.TermId = model.TermId;

            var course = await _courseService.GetAsync(academicHistory.CourseId);
            var termAcademicHistory = await _termService.Get(academicHistory.TermId);

            var activeTerm = await _termService.GetActiveTerm();
            var observation = new StudentObservation
            {
                Observation = $"Se asigno el acta {model.EvaluationReportCode} al curso {course.Name} del periodo {termAcademicHistory.Name}",
                StudentId = academicHistory.StudentId,
                UserId = user.Id,
                Type = ConstantHelpers.OBSERVATION_TYPES.INFO_UPDATE,
                TermId = activeTerm != null ? activeTerm.Id : (Guid?)null
            };

            if (model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var filePath = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INTRANET_FILES,
                    Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INTRANET);

                observation.File = filePath;
            }

            await _studentObservationService.Insert(observation);

            await _academicHistoryService.Update(academicHistory);
            return Ok();
        }
        /// <summary>
        /// Retorna la lista de cursos pendientes del plan del estudiante para su convalidación
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos pendientes</returns>
        [HttpGet("convalidar/{id}/cursos")]
        public async Task<IActionResult> GetNextCourses(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetPendingCoursesStudentDatatable(sentParameters, id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos ya convalidados anteriormente del estudiante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos convalidados</returns>
        [HttpGet("convalidar/{id}/cursos-convalidados")]
        public async Task<IActionResult> GetPrevCourses(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCoursesRecognitionStudentDatatable(sentParameters, id);
            return Ok(result);
        }
        /// <summary>
        /// Método usado para convalidar al estudiante en los cursos seleccionados por el usuario 
        /// </summary>
        /// <param name="model">Parámetros de la convalidación</param>
        /// <returns>Id de la convalidación</returns>
        [HttpPost("convalidar/post")]
        public async Task<IActionResult> Validate(CourseRecognitionViewModel model)
        {
            if (model.Courses == null) return View(model);

            var term = await _termService.GetActiveTerm();
            if (term == null)
                return BadRequest("No existe periodo académico activo");

            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.Get(model.Id);

            var coursesRecognition = new List<CourseRecognition>();
            var academicHistories = new List<AcademicHistory>();

            var recognition = new Recognition
            {
                StudentId = model.Id,
                Comment = model.Comment,
                Resolution = new Resolution
                {
                    Number = model.Resolution,
                    IssueDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),
                    Description = "Convalidación de cursos",
                    TableName = "CourseRecognition",
                    UserName = user.UserName
                }
            };

            if (model.ResolutionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                recognition.Resolution.FilePath = await storage.UploadFile(model.ResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS,
                Path.GetExtension(model.ResolutionFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);
            }

            await _recognitionService.Add(recognition);
            recognition.Resolution.KeyValue = recognition.Id;

            foreach (var item in model.Courses)
            {
                var courseRecognition = new CourseRecognition
                {
                    CourseId = item.Id,
                    RecognitionId = recognition.Id
                };

                if (item.Qualification.HasValue && item.Qualification.Value < term.MinGrade)
                    return BadRequest($"No puede asignar una nota menor a la aprobatoria ({term.MinGrade})");

                var academicHistory = new AcademicHistory
                {
                    Approved = true,
                    Validated = true,
                    Try = 1,
                    TermId = item.TermId ?? term.Id,
                    CourseId = item.Id,
                    StudentId = model.Id,
                    Observations = item.Observations,
                    Grade = item.Qualification.HasValue ? item.Qualification.Value : 0,
                    EvaluationReportId = item.EvaluationReportId,
                    Type = ConstantHelpers.AcademicHistory.Types.CONVALIDATION,
                    CurriculumId = student.CurriculumId
                };

                coursesRecognition.Add(courseRecognition);
                academicHistories.Add(academicHistory);
            }

            var studentObservation = new StudentObservation
            {
                Observation = $"{model.Comment}. {model.Resolution}",
                StudentId = model.Id,
                TermId = term.Id,
                Type = ConstantHelpers.OBSERVATION_TYPES.RECOGNITION,
                File = recognition.Resolution.FilePath,
                UserId = user.Id
            };
            await _studentObservationService.Add(studentObservation);

            recognition.CourseRecognitions = coursesRecognition;

            await _academicHistoryService.InsertRange(academicHistories);
            await _recognitionService.Update(recognition);

            //await _studentService.CalculateEnrollmentAcademicYear

            return Ok(recognition.Id);
        }

        /// <summary>
        /// Vista del detalle de una convalidación realizada anteriormente
        /// </summary>
        /// <param name="id">Id de la convalidación</param>
        /// <returns>Vista de detalle</returns>
        [Route("detalle/{id}")]
        public async Task<IActionResult> HistoricDetail(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var recognition = await _recognitionService.Get(id);
            var academicHistories = await _academicHistoryService.GetAcademicHistoriesByStudent(id);

            var model = new HistoricRecognitionViewModel
            {
                Id = id,
                FullName = recognition.Student.User.FullName,
                Career = recognition.Student.Career.Name,
                Comment = recognition.Comment,
                CurriculumCode = recognition.Student.Curriculum.Code ?? "",
                Faculty = recognition.Student.Career.Faculty.Name,
                HasHistory = academicHistories.Any(),
                AcademicYear = recognition.Student.CurrentAcademicYear,
                Code = recognition.Student.User.UserName,
                Term = term.Name,
                ResolutionNumber = recognition.Resolution.Number,
                ResolutionDate = $"{recognition.Resolution.IssueDate:dd/MM/yyyy}",
                ResolutionPath = recognition.Resolution.FilePath,
            };

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de cursos convalidados en la convalidación seleccionada
        /// </summary>
        /// <param name="id">Id de la convalidación</param>
        /// <returns>Lista de cursos convalidados</returns>
        [HttpGet("detalle/{id}/get")]
        public async Task<IActionResult> HistoricDetailCourses(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _recognitionService.GetCoursesDataDatatable(sentParameters, id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna el archivo relacionado a la convalidación
        /// </summary>
        /// <param name="id">Id de la convalidación</param>
        /// <returns>Documento</returns>
        [HttpGet("descargar/{id}")]
        public async Task DownloadResolution(Guid id)
        {
            var recognition = await _recognitionService.Get(id);

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, recognition.Resolution.FilePath);

                var sOut = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(recognition.Resolution.Number));
                var fileName = $"{sOut}{Path.GetExtension(recognition.Resolution.FilePath)}";

                var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Vista de edición de una convalidación previa
        /// </summary>
        /// <param name="id">Id de la convalidación</param>
        /// <returns>Vista de edición</returns>
        [HttpGet("historial/editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            //var academicHistories = await _academicHistoryService.GetAcademicHistoriesByStudent(id);
            var recognition = await _recognitionService.Get(id);

            var model = new StudentViewModel
            {
                Id = id,
                CurriculumCode = recognition.Student.Curriculum.Code ?? "",
                Career = recognition.Student.Career.Name,
                FullName = recognition.Student.User.FullName,
                Faculty = recognition.Student.Career.Faculty.Name,
                HasHistory = true,//academicHistories.Any(),
                AcademicYear = recognition.Student.CurrentAcademicYear,
                Code = recognition.Student.User.UserName,
                Term = term != null ? term.Name : "---"
            };
            return View(model);
        }

        /// <summary>
        /// Retorna el historial de cursos convalidados del alumno hasta la fecha
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="search">Término a filtrar en los cursos</param>
        /// <returns>Lista de notas</returns>
        [HttpGet("historial/editar/{id}/get")]
        public async Task<IActionResult> GetConvalidationAcademicHistories(Guid id, string search)
        {
            //var academicHistories = await _academicHistoryService.GetAcademicHistoriesByStudent(id, null, null, true);
            //academicHistories = academicHistories.Where(x => x.Validated).ToList();

            //if (!string.IsNullOrEmpty(search))
            //    academicHistories = academicHistories.Where(x => x.Course.Code.ToLower().Contains(search.Trim().ToLower()) || x.Course.Name.ToLower().Contains(search.Trim().ToLower()));

            //var data = academicHistories.OrderBy(x => x.Course.Code).Select(x => new
            //{
            //    academichistoryId = x.Id,
            //    id = x.CourseId,
            //    code = x.Course.Code,
            //    course = x.Course.Name,
            //    term = x.Term.Name,
            //    grade = x.Grade,
            //    validated = x.Validated,
            //    approved = x.Approved,
            //    credits = x.Course.Credits,
            //    evaluationReport = x.EvaluationReport?.Code ?? "Sin Asignar"
            //}).ToList();

            //var filterRecords = data.Count;

            //var result = GetDataTablePaginationObject(filterRecords, data);

            var data = await _courseRecognitionService.GetRecognitionAcademicHistoriesDatatable(id);

            return Ok(data);
        }

        /// <summary>
        /// Método para actualizar la información de una convalidación
        /// </summary>
        /// <param name="model">Parámetros actaulizados de la convalidación</param>
        /// <returns>Id de la convalidación</returns>
        [HttpPost("historial/editar")]
        public async Task<IActionResult> UpdateRecognition(CourseRecognitionViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            if (model.Courses == null) return View(model);

            var term = await _termService.GetActiveTerm();

            if (term == null)
            {
                ModelState.AddModelError(nameof(model.Resolution), "No existe periodo académico activo");
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.Get(model.Id);

            if (model.ResolutionFile == null)
            {
                ModelState.AddModelError(nameof(model.ResolutionFile), "Debe ingresar un documento de cambio");
                return View(model);
            }

            var storage = new CloudStorageService(_storageCredentials);
            var filePath = await storage.UploadFile(model.ResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS,
                Path.GetExtension(model.ResolutionFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);

            //cuando se edita un registro existente
            #region editar
            //buscar recognition del estudiante
            var recognition = await _recognitionService.Get(model.Id);

            //guardar datos viejos en el historial recognition
            var recognitionhistory = new RecognitionHistory()
            {
                //RecognitionId = recognition.Id,
                Comment = recognition.Comment,
                ResolutionNumber = recognition.Resolution.Number,
                ResolutionFilePath = recognition.Resolution.FilePath,
                ResolutionIssueDate = recognition.Resolution.IssueDate,
                ResolutionDescription = recognition.Resolution.Description,
                ResolutionTableName = recognition.Resolution.TableName,
                ResolutionUserName = recognition.Resolution.UserName
            };
            if (recognition.RecognitionHistories == null)
                recognition.RecognitionHistories = new List<RecognitionHistory>();
            recognition.RecognitionHistories.Add(recognitionhistory);

            //asignar datos nuevos de recognition (update)
            //recognition.StudentId = model.Id;
            recognition.Comment = model.Comment;
            recognition.Resolution.Number = model.Resolution;
            recognition.Resolution.FilePath = filePath;
            recognition.Resolution.IssueDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate);
            recognition.Resolution.Description = "Convalidación de cursos";
            recognition.Resolution.TableName = "CourseRecognition";
            recognition.Resolution.UserName = user.UserName;

            recognition.Resolution.KeyValue = recognition.Id;

            var coursesRecognition = new List<CourseRecognition>();
            var academicHistories = new List<AcademicHistory>();
            foreach (var item in model.Courses)
            {
                //si existia y estoy modificando la convalidacion
                if (item.Action == 2)
                {
                    //buscar academichistory del curso
                    //var courseId = item.Id;
                    var academichistory = await _academicHistoryService.Get(item.AcademicHistoryId);
                    //editar academic history tambien
                    academichistory.Approved = true;
                    academichistory.Validated = true;
                    academichistory.Try = 1;
                    //academichistory.TermId = term.Id;
                    //academichistory.CourseId = item.Id;
                    //academichistory.StudentId = model.Id;
                    academichistory.Grade = item.Qualification is null ? 0 : (int)item.Qualification;
                    await _academicHistoryService.Update(academichistory);
                }
                else if (item.Action == 1) //si no existia la convalidacion, crearla
                {
                    var courseRecognition = new CourseRecognition
                    {
                        CourseId = item.Id,
                        Recognition = recognition
                    };

                    var academicHistory = new AcademicHistory
                    {
                        Approved = true,
                        Validated = true,
                        Try = 1,
                        TermId = term.Id,
                        CourseId = item.Id,
                        StudentId = recognition.StudentId,
                        Grade = item.Qualification is null ? 0 : (int)item.Qualification,
                        EvaluationReportId = item.EvaluationReportId,
                        Type = ConstantHelpers.AcademicHistory.Types.CONVALIDATION,
                        CurriculumId = student.CurriculumId
                    };

                    coursesRecognition.Add(courseRecognition);
                    academicHistories.Add(academicHistory);
                }
                else//eliminar la convalidacion anterior
                {
                    var courseId = item.Id;
                    var academichistory = await _academicHistoryService.Get(item.AcademicHistoryId);
                    if (academichistory != null)
                        await _academicHistoryService.Delete(academichistory);

                    if (recognition.CourseRecognitions != null)
                        recognition.CourseRecognitions = recognition.CourseRecognitions.Where(x => x.CourseId != courseId).ToList();
                }
            }
            if (coursesRecognition != null)
                recognition.CourseRecognitions = coursesRecognition;
            if (academicHistories != null)
                await _academicHistoryService.InsertRange(academicHistories);

            #endregion
            await _recognitionService.Update(recognition);

            return Ok(recognition.Id);
            //return Ok();
        }
    }
}
