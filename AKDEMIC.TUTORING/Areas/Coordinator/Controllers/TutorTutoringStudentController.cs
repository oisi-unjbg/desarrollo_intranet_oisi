using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutorViewModels;
using AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutorTutoringStudentViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Coordinator.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_COORDINATOR + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Coordinator")]
    [Route("coordinador/asignaciones")]
    public class TutorTutoringStudentController : BaseController
    {
        private readonly ITutorService _tutorService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IRoleService _roleService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IUserRoleService _userRoleService;
        private readonly IStudentService _studentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringMessageService _tutoringMessageService;

        public TutorTutoringStudentController(
            ITutorService tutorService,
            ITermService termService,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IRoleService roleService,
            ITutoringCoordinatorService tutoringCoordinatorService,
            ITutoringStudentService tutoringStudentService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            IDataTablesService dataTablesService,
            IUserService userService,
            IAcademicYearCourseService academicYearCourseService,
            IUserRoleService userRoleService,
            IStudentService studentService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            ITutoringMessageService tutoringMessageService) : base(termService, userService, dataTablesService, userManager)
        {
            _tutorService = tutorService;
            _roleManager = roleManager;
            _roleService = roleService;
            _tutoringStudentService = tutoringStudentService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _tutorTutoringStudentService = tutorTutoringStudentService;
            _academicYearCourseService = academicYearCourseService;
            _userRoleService = userRoleService;
            _studentService = studentService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _tutoringMessageService = tutoringMessageService;
        }

        /// <summary>
        /// Obtiene la vista inicial de asignación de tutorados
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            var coordinator = await _tutoringCoordinatorService.GetWithData(user.Id);
            if (coordinator != null)
            {
                ViewBag.career = coordinator.CareerId;
                ViewBag.careerName = coordinator.Career.Name;
                ViewBag.IsCoordinatorAdmin = false;
            }
            else
            {
                ViewBag.IsCoordinatorAdmin = true;
            }

            return View();
        }

        /// <summary>
        /// Obtiene la lista de los tutorados por filtros la escuela profesional de coordinador de tutoría logeado
        /// </summary>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{tutorId}/tutorados/get/{term}")]
        public async Task<IActionResult> GetTutoringStudents(string tutorId, Guid term, string search)
        {
            var sentParameters = GetDatatableSentParameters();
            var user = await GetCurrentUserAsync();
            Guid? careerCoordinator;
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            if (coordinator != null)
                careerCoordinator = coordinator.CareerId;
            else
                careerCoordinator = null;
            var result = await _tutoringStudentService.GetTutoringStudentsAdminViewDatatable(sentParameters, term, search, careerCoordinator, tutorId);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo tutor
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del nuevo tutor</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create(NewTutorViewModel model)
        {
            var role = await _roleService.GetByName(ConstantHelpers.ROLES.TUTOR);

            if (role == null)
            {
                var result = await _roleManager.CreateAsync(new ApplicationRole
                {
                    Name = ConstantHelpers.ROLES.TUTOR
                });

                if (!result.Succeeded)
                    return BadRequest($"Error al crear el rol '{ConstantHelpers.ROLES.TUTOR}'");
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return BadRequest("Sucedio un error");

            var coordinator = await _tutoringCoordinatorService.GetWithData(currentUser.Id);

            if (coordinator == null)
            {
                return BadRequest("Sucedio un error");
            }


            if (model.Type == ConstantHelpers.TUTORING.TUTOR_TYPE.TEACHER)
            {
                if (await _tutorService.Any(model.TeacherId))
                    return BadRequest($"El profesor ya se encuentra registrado como tutor.");
                var tutor = new ENTITIES.Models.Tutoring.Tutor
                {
                    UserId = model.TeacherId,
                    CareerId = coordinator.CareerId,
                    Type = ConstantHelpers.TUTORING.TUTOR_TYPE.TEACHER
                };
                var user = await _userService.Get(model.TeacherId);
                await _tutorService.Insert(tutor);
                var isInRole = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TUTOR);
                if (!isInRole)
                {
                    await _userService.AddToRole(user, ConstantHelpers.ROLES.TUTOR);
                }
            }

            else if (model.Type == ConstantHelpers.TUTORING.TUTOR_TYPE.STUDENT)
            {
                if (await _tutorService.Any(model.StudentId))
                    return BadRequest($"El alumno ya se encuentra registrado como tutor.");
                if (await _tutoringStudentService.AnyByUser(model.StudentId))
                    return BadRequest($"El alumno ya se encuentra registrado como tutorado. No puede ser tutor");

                var user = await _userService.Get(model.StudentId);
                var tutor = new ENTITIES.Models.Tutoring.Tutor
                {
                    UserId = model.StudentId,
                    CareerId = model.CareerHiddenId.Value,
                    Type = ConstantHelpers.TUTORING.TUTOR_TYPE.STUDENT
                };
                await _tutorService.Insert(tutor);
                var isInRole = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TUTOR);
                if (!isInRole)
                {
                    await _userService.AddToRole(user, ConstantHelpers.ROLES.TUTOR);
                }
            }
            else
            {
                return BadRequest($"No existe el tipo de tutor");
            }


            return Ok();
        }

        /// <summary>
        /// Asigna un tutor a un estudiante
        /// </summary>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="model">Modelo que contiene los parametros de la relacion del estudiante y el tutor</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{tutorId}/asignar/post")]
        public async Task<IActionResult> CreateNewAssignements(string tutorId, TutorTutoringStudentViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.TutorId != tutorId)
                return BadRequest("Inconsistencia de Id entre el parámetro de la url y lo enviado en el cuerpo de la petición.");

            await _roleManager.CreateAsync(new ApplicationRole
            {
                Name = ConstantHelpers.ROLES.TUTORING_STUDENT
            });


            var confirmedIds = new List<Guid>();
            foreach (var id in model.TutoringStudentIds)
            {
                if (!await _tutoringStudentService.AnyByTermId(id, model.TermId))
                {
                    var tutoringStudent = new AKDEMIC.ENTITIES.Models.Tutoring.TutoringStudent
                    {
                        StudentId = id,
                        TermId = model.TermId
                    };
                    await _tutoringStudentService.Insert(tutoringStudent);
                }
                if (!await _tutorTutoringStudentService.AnyByTutorIdAndTutoringStudentId(tutorId, id, model.TermId))
                    confirmedIds.Add(id);
            }
            await _tutorTutoringStudentService
                .InsertRange(confirmedIds
                .Select(x => new TutorTutoringStudent
                {
                    TutorId = tutorId,
                    TutoringStudentStudentId = x,
                    TutoringStudentTermId = model.TermId
                }));

            foreach (var item in model.TutoringStudentIds)
            {
                var student = await _studentService.GetWithData(item);
                var user = await _userService.Get(student.UserId);

                var roles = await _userService.GetRoles(user);
                if (!roles.Any(x => x == ConstantHelpers.ROLES.TUTORING_STUDENT))
                    await _userService.AddToRole(user, ConstantHelpers.ROLES.TUTORING_STUDENT);
            }


            return Ok();
        }

        /// <summary>
        /// Elimina la relacion del estudiante y el tutor
        /// </summary>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="tutoringStudentId">Identificador del estudiante</param>
        /// <param name="term">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{tutorId}/eliminar/post")]
        public async Task<IActionResult> Delete(string tutorId, Guid tutoringStudentId, Guid term)
        {
            if (string.IsNullOrEmpty(tutorId))
                return BadRequest($"Tutor no encontrado.");
            if (tutoringStudentId == Guid.Empty)
                return BadRequest($"Tutorado no encontrado.");
            if (await _tutoringSessionStudentService.AnyByTutorIdAndTutoringStudentId(tutoringStudentId, tutorId, null, term))
                return BadRequest($"No se puede eliminar a un Tutorado que ya tiene una session.");
            if (term == Guid.Empty)
                return BadRequest($"Debe colocar un periodo para desasignar el Tutorado.");

            await _tutorTutoringStudentService.DeleteByTutorIdAndTutoringStudentId(tutorId, tutoringStudentId, term);
            return Ok();
        }

        /// <summary>
        /// Obtiene los ciclos por escuela profesional del tutor
        /// </summary>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("semestre/get")]
        public async Task<IActionResult> GetAcademicYearAll(string tutorId)
        {
            var tutor = await _tutorService.Get(tutorId);
            var data = await _academicYearCourseService.GetAllAcademicYearByCareerId(tutor.CareerId);
            var result = data;
            return Ok(new { items = result });
        }

        /// <summary>
        /// Elimina un tutor
        /// </summary>
        /// <param name="id">Identificador del tutor</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            if (await _tutorTutoringStudentService.AnyByTutor(id))
                return BadRequest($"No se puede eliminar un tutor ya asignado");
            await _tutorService.DeleteById(id);
            var userRole = await _userRoleService.GetByUserIdAndRoleName(id, ConstantHelpers.ROLES.TUTOR);

            if (userRole != null) await _userRoleService.Delete(userRole);
            return Ok();
        }

        [HttpGet("{tutorId}/tutorados/get/{term}/reporte-excel")]
        public async Task<IActionResult> GetTutoringStudentsReportExcel(string tutorId, Guid term)
        {
            var user = await GetCurrentUserAsync();
            Guid? careerCoordinator;
            var coordinator = await _tutoringCoordinatorService.Get(user.Id);
            if (coordinator != null)
                careerCoordinator = coordinator.CareerId;
            else
                careerCoordinator = null;
            var data = await _tutoringStudentService.GetTutoringStudentsReportExcel(term, careerCoordinator, tutorId);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };
            //Datos de alumno
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Periodo de Ingreso");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Teléfono");
            foreach (var item in data)
            {
                dt.Rows.Add(item.UserName, item.Name, item.PaternalSurname, item.MaternalSurname, item.Dni, item.Career, item.AdmissionTerm, item.Email, item.PhoneNumber);
            }
            dt.AcceptChanges();
            string fileName = $"reporte-tutorados.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
