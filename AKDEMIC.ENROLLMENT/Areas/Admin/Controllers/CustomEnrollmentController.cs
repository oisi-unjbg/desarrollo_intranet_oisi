using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CustomEnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/matricula-especial")]
    public class CustomEnrollmentController : BaseController
    {
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly ICareerService _careerService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IStudentObservationService _studentObservationService;
        private readonly ITermService _termService;

        public CustomEnrollmentController(IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IEnrollmentTurnService enrollmentTurnService,
            ICareerService careerService,
            IStudentObservationService studentObservationService,
            IOptions<CloudStorageCredentials> storageCredentials,
            ITermService termService)
            : base(dataTablesService, userManager)
        {
            _enrollmentTurnService = enrollmentTurnService;
            _careerService = careerService;
            _storageCredentials = storageCredentials;
            _studentObservationService = studentObservationService;
            _termService = termService;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión de matricula especial
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes con turno de matrícula según los filtros del usuario
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="type">Estado del estudiante</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, int? type, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _enrollmentTurnService.GetDataDatatable(sentParameters, term, search, faculty, career, type, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información detallada de un turno de matrícula seleccionado
        /// </summary>
        /// <param name="id">Id del turno de matrícula</param>
        /// <returns>Información del turno</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var enrollmentTurn = await _enrollmentTurnService.Get(id);

            var result = new
            {
                id = enrollmentTurn.Id,
                code = enrollmentTurn.Student.User.UserName,
                name = enrollmentTurn.Student.User.FullName,
                faculty = enrollmentTurn.Student.Career.Faculty.Name,
                career = enrollmentTurn.Student.Career.Name,
                credits = enrollmentTurn.CreditsLimit,
                special = enrollmentTurn.SpecialEnrollment,
                rectification = enrollmentTurn.IsRectificationActive,
                observations = enrollmentTurn.Observations
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para actualizar los datos del turno de matrícula de un estudiante
        /// </summary>
        /// <param name="model">Parámetros actualizados del turno</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("post")]
        public async Task<IActionResult> UpdateEnrollmentTurn(CustomEnrollmentViewModel model)
        {
            var enrollmentTurn = await _enrollmentTurnService.GetWithData(model.Id);
            if (enrollmentTurn.EnrollmentTurnHistories == null)
                enrollmentTurn.EnrollmentTurnHistories = new List<EnrollmentTurnHistory>();

            enrollmentTurn.EnrollmentTurnHistories.Add(new EnrollmentTurnHistory
            {
                CreatedAt = DateTime.UtcNow,
                ConfirmationDate = enrollmentTurn.ConfirmationDate,
                CreditsLimit = enrollmentTurn.CreditsLimit,
                FileUrl = enrollmentTurn.FileUrl,
                IsConfirmed = enrollmentTurn.IsConfirmed,
                IsReceived = enrollmentTurn.IsReceived,
                IsRectificationActive = enrollmentTurn.IsRectificationActive,
                Observations = enrollmentTurn.Observations,
                SpecialEnrollment = enrollmentTurn.SpecialEnrollment,
            });

            var observation = $"Actualización del turno de matrícula. {model.CreditsLimit} créditos disponibles";
            if (enrollmentTurn.SpecialEnrollment != model.Special)
            {
                if (model.Special)
                    observation = $"Cambio a turno de matrícula especial con {model.CreditsLimit} créditos disponibles";
                else
                    observation = $"Removido el estado de turno especial. {enrollmentTurn.CreditsLimit} créditos disponibles";
            }

            enrollmentTurn.SpecialEnrollment = model.Special;
            if (model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                enrollmentTurn.FileUrl = await storage.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.ENROLLMENT_TURN,
                    Path.GetExtension(model.File.FileName), ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);
            }
            if (model.Special)
            {
                enrollmentTurn.CreditsLimit = model.CreditsLimit;
            }

            if (!User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR))
                enrollmentTurn.IsRectificationActive = model.Rectification;

            enrollmentTurn.IsOnline = model.IsOnline;
            enrollmentTurn.Observations = model.Observations;
            await _enrollmentTurnService.Update(enrollmentTurn);

            var term = await _termService.GetActiveTerm();
            var studentObservation = new StudentObservation
            {
                StudentId = enrollmentTurn.StudentId,
                Observation = observation,
                UserId = _userManager.GetUserId(User),
                Type = ConstantHelpers.OBSERVATION_TYPES.ENROLLMENTTURN_UPDATE,
                TermId = term != null ? term.Id : (Guid?)null
            };
            await _studentObservationService.Insert(studentObservation);

            return Ok();
        }


        [HttpGet("get-estudiante-observacion")]
        public async Task<IActionResult> GetStudentObservation(Guid termId, Guid studentId)
        {
            var data = await _studentObservationService.GetStudentObservations(termId, studentId, ConstantHelpers.OBSERVATION_TYPES.ENROLLMENTTURN_UPDATE);
            var result = data.OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    createdAt = x.CreatedAt.ToLocalDateTimeFormat(),
                    user = $"{x.User.UserName}-{x.User.FullName}",
                    x.Observation
                })
                .FirstOrDefault();

            return Ok(result);
        }

        /// <summary>
        ///  Reporte Excel de estudiantes con matrícula especial
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Documento Excel de alumnos sancionados</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> ExcelReport(Guid term, Guid faculty, Guid career, string search)
        {
            var students = await _enrollmentTurnService.GetSpecialEnrollmentData(term, search, faculty, career, User);
            var termData = await _termService.Get(term);
            var dt = new DataTable();

            dt.TableName = "Matricula Especial";

            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Créditos");
            dt.Columns.Add("¿Rectificación Habilitada?");
            dt.Columns.Add("Observaciones");

            foreach (var item in students)
            {
                dt.Rows.Add(item.UserName, item.FullName, item.Faculty, item.Career, item.Credits, item.EnableRectification ? "Si" : "No", item.Observations);
            }

            dt.AcceptChanges();

            var fileName = $"Reporte Matricula Especial {termData.Name}.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"REPORTE DE MATRICULAS ESPECIALES {termData.Name.ToUpper()}", null, 7);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

    }
}
