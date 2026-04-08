using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.FinishedTutoringSessionViewModels;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringAssistanceViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Tutor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
    [Area("Tutor")]
    [Route("tutor/sesiones-finalizadas")]
    public class FinishedTutoringSessionController : BaseController
    {
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly ITutoringProblemService _tutoringProblemService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IHistoryReferredTutoringStudentService _historyReferredTutoringStudentService;
        private readonly ITutorService _tutorService;
        private readonly ISupportOfficeService _supportOfficeService;

        public FinishedTutoringSessionController(ITutoringSessionService tutoringSessionService,
            ITutoringProblemService tutoringProblemService,
            ITutoringSessionProblemService tutoringSessionProblemService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            IDataTablesService dataTablesService,
            IUserService userService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IHistoryReferredTutoringStudentService historyReferredTutoringStudentService,
            ITutorService tutorService,
            ISupportOfficeService supportOfficeService) : base(userService, dataTablesService)
        {
            _tutoringSessionService = tutoringSessionService;
            _tutoringProblemService = tutoringProblemService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _storageCredentials = storageCredentials;
            _historyReferredTutoringStudentService = historyReferredTutoringStudentService;
            _tutorService = tutorService;
            _supportOfficeService = supportOfficeService;
        }

        /// <summary>
        /// obtiene la vista inicial de sesiones finalizadas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de la sesiones por usuario logeado según los filtros
        /// </summary>
        /// <param name="isMultiple">Indicador de si es multiple</param>
        /// <param name="typeSection">Indicador del tipo de sección</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="term">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(bool? isMultiple = null, int? typeSection = null, string search = null, Guid? term = null)
        {
            var user = await GetCurrentUserAsync();
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionService.GetTutoringSessionsDatatable(sentParameters, search, user.Id, isMultiple, true, null, null, typeSection, term);//, true);
            var newData = result.Data.Select(x => new
            {
                x.Id,
                x.Classroom,
                date = x.StartTime.ToLocalDateFormat(),
                startTime = x.StartTime.ToLocalTimeFormat(),
                up = x.StartTime >= DateTime.UtcNow ? true : false,
                endTime = x.EndTime.ToLocalTimeFormat(),
                duration = x.EndTime.Subtract(x.StartTime).TotalHours,
                isMultiple = x.TutoringSessionStudents.Count() > 1,
                canBeReferred = x.TutoringSessionStudents.All(tss => !tss.Attended && tss.SupportOfficeId == x.TutoringSessionStudents.FirstOrDefault()?.SupportOfficeId)
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Obtiene el identificador de la oficina de soporte a la que fue referida
        /// </summary>
        /// <param name="id">Identificador de la se sesión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/referido/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar una sesión con el Id '{id}'.");
            var tutoringSession = await _tutoringSessionService.Get(id);
            if (tutoringSession == null)
                return BadRequest($"No se pudo encontrar una sesión con el Id '{id}'.");

            var tutoringSessionStudents = await _tutoringSessionStudentService.GetAllByTutoringSessionId(tutoringSession.Id);
            if (tutoringSessionStudents.Any(tss => tss.Attended || tss.SupportOfficeId != tutoringSessionStudents.First().SupportOfficeId))
                return BadRequest($"La sesión ya ha sido atendida o ha sido referida a otra área.");

            return Ok(new
            {
                supportOfficeId = tutoringSessionStudents?.FirstOrDefault()?.SupportOfficeId
            });
        }

        /// <summary>
        /// Se crea un historial de referido de una sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <param name="supportOfficeId">Identificador de la oficina de soporte</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/referido/post")]
        public async Task<IActionResult> Set(Guid id, Guid supportOfficeId)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar una sesión de tutoría con el Id '{id}'.");
            var tutoringSession = await _tutoringSessionService.GetAllWithData(id);
            if (tutoringSession == null)
                return BadRequest($"No se pudo encontrar una sesión de tutoría con el Id '{id}'.");
            var tutoringSessionStudents = await _tutoringSessionStudentService.GetAllByTutoringSessionId(tutoringSession.Id);
            foreach (var tss in tutoringSessionStudents)
            {
                if (!tss.Attended)
                {
                    tss.SupportOfficeId = supportOfficeId;
                    tss.SendTime = DateTime.UtcNow;
                }
            }
            if (!tutoringSession.IsDictated)
            {
                tutoringSession.IsDictated = true;
            }
            var user = await GetCurrentUserAsync();
            var supportOfficeName = await _supportOfficeService.Get(supportOfficeId);
            tutoringSession.SendTime = DateTime.UtcNow;
            await _tutoringSessionService.Update(tutoringSession);
            await _tutoringSessionStudentService.UpdateRange(tutoringSessionStudents);

            var history = new HistoryReferredTutoringStudent()
            {
                TutoringSessionStudentId = tutoringSessionStudents.FirstOrDefault().Id,
                NameAttend = !string.IsNullOrEmpty(user.FullName) ? user.FullName : " ",
                Rol = "TUTOR",
                SendTime = DateTime.UtcNow,
                SupportOfficeName = !string.IsNullOrEmpty(supportOfficeName.Name) ? supportOfficeName.Name : " ",
                Observation = !string.IsNullOrEmpty(tutoringSessionStudents.FirstOrDefault().TutoringSession.Observations) ? tutoringSessionStudents.FirstOrDefault().TutoringSession.Observations : " ",
                Problems = string.Join(", ", tutoringSession.TutoringSessionProblems.Select(tsp => $"{tsp.TutoringProblem.Description} ({ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[tsp.TutoringProblem.Category]})")),
            };

            await _historyReferredTutoringStudentService.InsertHistoryReferredTutoringStudent(history);

            return Ok();
        }

        /// <summary>
        /// Obtiene los problemas en la sesión de tutoría 
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{id}/problemas/get")]
        public async Task<IActionResult> GetProblems(Guid id)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionProblemService.GetTutoringSessionProblemsDatatable(sentParameters, null, id);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                code = x.TutoringProblem.Code,
                category = ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[x.TutoringProblem.Category],
                description = x.TutoringProblem.Description
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Crea un nuevo problema en una sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <param name="model">Modelo que contiene los parametros del problema en la sesión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/problemas/crear/post")]
        public async Task<IActionResult> CreateProblem(Guid id, TutoringSessionProblemViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.TutoringSessionId == Guid.Empty)
                return BadRequest($"No se encontró una sesión de tutoría con Id '{model.TutoringSessionId}'.");
            if (await _tutoringSessionProblemService.AnyByTutoringSessionIdAndProblemId(model.TutoringSessionId, model.TutoringProblemId))
                return BadRequest($"El problema ya se ha registrado para la sesión.");
            var tutoringSession = await _tutoringSessionService.Get(model.TutoringSessionId);
            if (!tutoringSession.IsDictated)
            {
                tutoringSession.IsDictated = true;
                await _tutoringSessionService.Update(tutoringSession);
            }
            var tutoringSessionProblem = new TutoringSessionProblem
            {
                TutoringSessionId = model.TutoringSessionId,
                TutoringProblemId = model.TutoringProblemId
            };
            await _tutoringSessionProblemService.Insert(tutoringSessionProblem);
            return Ok();
        }

        /// <summary>
        /// Elimina el problema en la sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <param name="problemId">Identificador del problema</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/problemas/eliminar/post")]
        public async Task<IActionResult> DeleteProblem(Guid id, Guid problemId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (problemId == Guid.Empty)
                return BadRequest($"No se encontró una problema de tutoría con Id '{problemId}'.");
            await _tutoringSessionProblemService.DeleteById(problemId);
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de la sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = await GetCurrentUserAsync();
            var tutoringSession = await _tutoringSessionService.Get(id, user.Id);//, true);
            var model = new TutoringSessionViewModel
            {
                Id = tutoringSession.Id,
                Topic = tutoringSession.Topic,
                Date = tutoringSession.StartTime.ToLocalDateFormat(),
                StartTime = tutoringSession.StartTime.ToLocalTimeFormat(),
                EndTime = tutoringSession.EndTime.ToLocalTimeFormat(),
                Classroom = $"{tutoringSession.Classroom.Description} ({tutoringSession.Classroom.ClassroomType.Name})",
                Building = tutoringSession.Classroom.Building.Name,
                Campus = tutoringSession.Classroom.Building.Campus.Name,
                Observation = tutoringSession.Observations,
                IsMultiple = tutoringSession?.TutoringSessionStudents?.Count() > 1,
                UrlGroup = tutoringSession?.urlGroup,
                UrlFileSession = tutoringSession?.UrlFileSession
            };

            string fileExtension;
            if (model.IsMultiple)
            {
                fileExtension = Path.GetExtension(model.UrlGroup);
            }
            else
            {
                fileExtension = Path.GetExtension(model.UrlFileSession);
            }

            if (fileExtension != ".pdf")
            {
                model.IsImage = true;
            }
            return View(model);
        }

        /// <summary>
        /// Obtiene los alumnos de las sesión de tutoría para el usuario logeado
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/editar/alumnos/get")]
        public async Task<IActionResult> GetTutoringStudents(Guid id)
        {
            var user = await GetCurrentUserAsync();
            var tutoringSession = await _tutoringSessionService.Get(id, user.Id);//, true);
            var tutoringSessionStudents = await _tutoringSessionStudentService.GetAllByTutoringSessionId(tutoringSession.Id);
            var result = tutoringSessionStudents.Select(x => new
            {
                x.TutoringSessionId,
                x.TutoringStudentStudentId,
                x.TutoringStudentTermId,
                x.Absent,
                x.Grade,
                tutoringStudent = new AKDEMIC.ENTITIES.Models.Tutoring.TutoringStudent
                {
                    Student = new ENTITIES.Models.Generals.Student
                    {
                        User = new ENTITIES.Models.Generals.ApplicationUser
                        {
                            UserName = x.TutoringStudent.Student.User.UserName,
                            Name = x.TutoringStudent.Student.User.Name,
                            PaternalSurname = x.TutoringStudent.Student.User.PaternalSurname,
                            MaternalSurname = x.TutoringStudent.Student.User.MaternalSurname
                        }
                    }
                }
            });
            return Ok(result);
        }

        /// <summary>
        /// Edita el registro de la sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <param name="model">Lista que contiene los asistentes a la sesión de tutoría</param>
        /// <param name="groupViewModel">Modelo que contiene la imagen y el archivo a subir</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/editar")]
        public async Task<IActionResult> RegisterAssistance(Guid id, IEnumerable<TutoringAssistanceViewModel> model, PictureGroupViewModel groupViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await GetCurrentUserAsync();
            var tutoringSession = await _tutoringSessionService.Get(id, user.Id);//, true);
            foreach (var item in model)
            {
                var tutoringSessionStudent = await _tutoringSessionStudentService
                    .GetByTutoringSessionIdAndTutoringStudentId(tutoringSession.Id, item.TutoringStudentStudentId);
                if (tutoringSessionStudent == null)
                    return BadRequest($"No se encontró al estudiante con Id '{item.TutoringStudentStudentId}' en la Sesión con Id '{tutoringSession.Id}'.");
                tutoringSessionStudent.Absent = item.IsAbsent;
                tutoringSessionStudent.Grade = item.Grade;
                await _tutoringSessionStudentService.Update(tutoringSessionStudent);
            }
            tutoringSession.IsDictated = true;
            if (tutoringSession?.TutoringSessionStudents?.Count() == 1)
            {
                tutoringSession.Observations = model.First().Observations;
            }

            if (groupViewModel.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(tutoringSession.UrlFileSession))
                    await storage.TryDelete(tutoringSession.UrlFileSession, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FILE_INDIVIDUAL);
                tutoringSession.UrlFileSession = await storage.UploadFile(groupViewModel.File.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FILE_INDIVIDUAL, Path.GetExtension(groupViewModel.File.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }

            // Upload Picture
            if (groupViewModel.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(tutoringSession.urlGroup))
                    await storage.TryDelete(tutoringSession.urlGroup, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.PICTURE_GROUP);
                tutoringSession.urlGroup = await storage.UploadFile(groupViewModel.Picture.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.PICTURE_GROUP, Path.GetExtension(groupViewModel.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
            }
            await _tutoringSessionService.Update(tutoringSession);
            return Ok();
        }

        /// <summary>
        /// Descarga el archivo de la sesión de tutoría especificada
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("{id}/descargar-archivo")]
        public async Task<IActionResult> DownloadFile(Guid id)
        {
            var user = await GetCurrentUserAsync();
            var tutoringSession = await _tutoringSessionService.Get(id, user.Id);//, true);
            if (tutoringSession == null || string.IsNullOrEmpty(tutoringSession.UrlFileSession))
                return BadRequest("No se encontró el archivo.");

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                //var storageName = tutoringPlan.Url.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FILE_INDIVIDUAL, tutoringSession.UrlFileSession);

                // Download file
                var fileName = $"Archivo de la Session - {tutoringSession.EndTime} {Path.GetExtension(tutoringSession.UrlFileSession)}";

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                mem.Position = 0;
                return File(mem.ToArray(), "application/octet-stream", fileName);
            }
        }
    }


}
