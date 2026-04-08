using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Implementations;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutorViewModels;
using AKDEMIC.TUTORING.Controllers;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.WindowsAzure.Storage.Auth;
using static AKDEMIC.CORE.Helpers.ConstantHelpers.VirtualDirectory.DirectoryDependency;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Admin")]
    [Route("admin/tutores")]
    public class TutorController : BaseController
    {
        private readonly ITutorService _tutorService;
        private readonly ITextSharpService _pdfSharpService;
        private readonly ITeacherService _teacherService;
        private readonly IUserRoleService _userRoleService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IRoleService _roleService;
        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly ICareerService _careerService;
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        private readonly ITutoringStudentService _tutoringStudentService;
        public TutorController(
            ITutorService tutorService,
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService, ITermService term,
            ITeacherService teacherService, IUserService userService,
            IUserRoleService userRoleService,
            IConverter dinkConverter,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            RoleManager<ApplicationRole> roleManager,
            ITextSharpService pdfSharpService,
            IRoleService roleService,
            ICareerService careerService,
            ITutoringSessionService tutoringSessionService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            ITutoringStudentService tutoringStudentService) : base(term, userService, dataTablesService, userManager)
        {
            _tutorService = tutorService;
            _teacherService = teacherService;
            _userRoleService = userRoleService;
            _roleManager = roleManager;
            _roleService = roleService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _careerService = careerService;
            _tutoringSessionService = tutoringSessionService;
            _tutorTutoringStudentService = tutorTutoringStudentService;
            _tutoringStudentService = tutoringStudentService;
            _pdfSharpService = pdfSharpService;
        }

        /// <summary>
        /// Obtiene la vista inicial de tutores
        /// </summary>
        /// <returns></returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el detalle del tutor
        /// </summary>
        /// <param name="id">Identificador del tutor</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest($"Id {id} inválido.");
            var tutor = await _tutorService.GetWithData(id);
            var career = await _careerService.Get(tutor.CareerId);

            if (tutor == null)
                return BadRequest($"Tutor con id '{id}' no encontrado.");
            var model = new TutorViewModel
            {
                Id = tutor.UserId,
                Name = tutor.User.Name,
                MaternalSurname = tutor.User.MaternalSurname,
                PaternalSurname = tutor.User.PaternalSurname,
                Dni = tutor.User.Dni,
                Email = tutor.User.Email,
                PhoneNumber = tutor.User.PhoneNumber,
                PictureUrl = tutor.User.Picture,
                Sex = tutor.User.Sex,
                BirthDate = tutor.User.BirthDate.ToLocalDateFormat(),
                Address = tutor.User.Address,
                UserName = tutor.User.UserName,
                CareerId = tutor.CareerId,
                FacultyId = career.FacultyId
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene la lista de los tutores según los filtros
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="type">Tipo de tutor</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetTutors(Guid? careerId = null, string search = null, int? type = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutorService.GetTutorsDatatable(sentParameters, search, careerId, type);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo tutor
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del tutor</param>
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

            if (model.Type == ConstantHelpers.TUTORING.TUTOR_TYPE.TEACHER)
            {
                if (await _tutorService.Any(model.TeacherId))
                    return BadRequest($"El profesor ya se encuentra registrado como tutor.");
                var tutor = new ENTITIES.Models.Tutoring.Tutor
                {
                    UserId = model.TeacherId,
                    CareerId = model.CareerId,
                    Type = ConstantHelpers.TUTORING.TUTOR_TYPE.TEACHER
                };
                var user = await _userService.Get(model.TeacherId);
                await _tutorService.Add(tutor);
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
                    CareerId = model.CareerId,
                    Type = ConstantHelpers.TUTORING.TUTOR_TYPE.STUDENT
                };
                await _tutorService.Add(tutor);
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
        /// Elimina un tutor
        /// </summary>
        /// <param name="id">Identificador del tutor</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(string id)
        {
            var tutor = await _tutorService.Get(id);
            if (tutor == null)
                return BadRequest("Sucedio un error");

            if (await _tutorTutoringStudentService.AnyByTutor(id))
                return BadRequest($"No se puede eliminar tiene tutorados asignados");

            if (await _tutoringSessionService.AnyByTutor(id))
                return BadRequest($"No se puede eliminar tiene sessiones de tutoria");

            await _tutorService.DeleteById(id);

            var userRole = await _userRoleService.GetByUserIdAndRoleName(id, ConstantHelpers.ROLES.TUTOR);

            if (userRole != null) await _userRoleService.Delete(userRole);
            return Ok();
        }

        [HttpGet("get/reporte-excel")]
        public async Task<IActionResult> GetTutorsReportExcel(Guid? careerId = null, int? type = null)
        {
            var data = await _tutorService.GetTutorsReportExcel(careerId, type);

            var dt = new DataTable
            {
                TableName = "Tutores"
            };
            //Datos de alumno
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Tipo");
            foreach (var item in data)
            {
                dt.Rows.Add(item.UserName, item.Name, item.PaternalSurname, item.MaternalSurname, item.Dni, item.Career, item.Type);
            }
            dt.AcceptChanges();
            string fileName = $"reporte-tutores.xlsx";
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

        [HttpGet("{id}/constancia")]
        public async Task<IActionResult> GetTutorPdfConstancy(string id)
        {

            var model = new TutorReportViewModel();

            model.ImgLogoUrl = Path.Combine(_hostingEnvironment.WebRootPath, $@"images\themes\{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png");

            model.ConstancyNumber = "0042"; //No existe una forma de tracking del numero de constancia **
            model.TutorFullName = "QUILIANO NAVARRO, MONICA ROXANA"; //Nombre completo del tutor, quizas ver el tema del formato del nombre
            model.FacultyName = "ENFERMERÍA"; //Seria la facultad de la escuela a la que ha sido asignado como tutor
            model.CareerName = "ENFERMERÍA"; //Seria la escuela a la que ha sido asignado como tutor
            model.SemesterText = "QUINTO"; //NO EXISTE UN CICLO AL QUE ATIENDE EL TUTOR **
            model.TermName = "2022-I"; //Periodo Actual, o segun si tiene registrado un tutorado
            model.TutorCharge = "Tutor de Aula"; //Cargo que desempeña ?? necesario como variable ?

            //De variables de Configuración
            model.UniversityAddress = "";
            model.UniversityMainCampus = "";
            model.UniversityEmail = "";

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Tutor/PDF/_Constancy.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            //_pdfSharpService.AddWatermarkToAllPages(ref fileByte, "Solo Lectura", 130);
            _pdfSharpService.AddImageWatermarkToAllPages(ref fileByte, model.ImgLogoUrl);


            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "constancia_tutor.pdf");
        }
    }
}
