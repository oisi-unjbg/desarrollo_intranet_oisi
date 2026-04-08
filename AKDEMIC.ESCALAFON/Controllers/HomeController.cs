using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.SignalR;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.CORE.Services;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

//using AKDEMIC.ESCALAFON.Hubs;

namespace AKDEMIC.ESCALAFON.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly ITeacherService _teacherService;

        public HomeController(
            IDataTablesService dataTablesService,
            ITeacherService teacherService,
            AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration
        ) : base(context, userManager, dataTablesService, configuration)
        {
            _teacherService = teacherService;
        }

        /// <summary>
        /// Obtiene la vista inicial despues del logeo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los cumpleaños que se celebran este mes a los docentes
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("profesores-honomastico/datatable/get")]
        public async Task<IActionResult> GetTeacherBirthDayTable() 
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeachersBirthdayThisMonth(sentParameters);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los contratos que se vencen este mes a los docentes
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("profesores-contratos/datatable/get")]
        public async Task<IActionResult> GetTeacherContractTable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeachersContractThisMonth(sentParameters);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de las licencias de este mes a los docentes
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("profesores-licencias/datatable/get")]
        public async Task<IActionResult> GetTeacherLicenseTable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeachersLicenseThisMonth(sentParameters);
            return Ok(result);
        }

        [AllowAnonymous]
        [Route("error/{code}")]
        public IActionResult Error(int code)
        {
            // Get the details of the exception that occurred
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                // Get which route the exception occurred at
                var routeWhereExceptionOccurred = exceptionFeature.Path;

                // Get the exception that occurred
                var exceptionThatOccurred = exceptionFeature.Error;

                // TODO: Do something with the exception
                // Log it with Serilog?
                // Send an e-mail, text, fax, or carrier pidgeon?  Maybe all of the above?
                // Whatever you do, be careful to catch any exceptions, otherwise you'll end up with a blank page and throwing a 500
            }

            // Valida si el request fue Ajax
            if (HttpContext.Request.Headers["x-requested-with"] == "XMLHttpRequest") return new ObjectResult(ConvertHelpers.ErrorCodeToText(code));

            return View();
        }


        [HttpGet("redirect/{id}")]
        public IActionResult RedirectUrl(Guid id)
        {
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("test/{code}")]
        public async Task<IActionResult> TestExcel(string code)
        {
            var departments = await _context.Departments
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    NormalizedName = x.Name.Normalize()
                }).ToListAsync();

            CompareInfo comp = CultureInfo.InvariantCulture.CompareInfo;
            comp = CompareInfo.GetCompareInfo("es-ES");
            CompareOptions copt = CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase | CompareOptions.IgnoreSymbols;

            var department = departments.Where(x => comp.Compare(x.Name, code, copt) == 0).FirstOrDefault();

            if (department == null)
            {
                return Ok($"No se encontro el departmento con el nombre {code}");
            }
            else
            {
                return Ok($"Se encontro el {department.Name} , con la busqueda {code}");
            }
        }

        [HttpGet("crear-docente-prueba")]
        public async Task<IActionResult> CreateTeacher()
        {
            var teacherToClonate = await _context.Teachers
                .Select(x => new
                {
                    x.CareerId,
                    x.AcademicDepartmentId,
                    x.Status
                })
                .FirstOrDefaultAsync();

            if (teacherToClonate == null)
                return BadRequest("No se ha encontrado un docente para clonar");

            var userName = "docente1";
            var dni = "44448888";
            var name = "CHRISTOBAL";
            var paternalSurname = "DOE";
            var maternalSurname = "PEREZ";

            var userExist = await _context.Users
                .IgnoreQueryFilters()
                .AnyAsync(x => x.UserName == userName);

            if (userExist)
                return BadRequest($"Ya existe el usuario {userName}");

            var user = new ApplicationUser
            {
                UserName = userName,
                RelationId = "MIDO-JOB",
                Dni = dni,
                BirthDate = DateTime.UtcNow.AddYears(-20),
                Name = name,
                PaternalSurname = paternalSurname,
                MaternalSurname = maternalSurname,
                FullName = $"{paternalSurname} {maternalSurname} {name}",
                Sex = ConstantHelpers.SEX.MALE,
                Type = ConstantHelpers.USER_TYPES.TEACHER,
                Document = dni,
                Email = $"{userName}@prueba.enc.edu.pe",
                NormalizedEmail = $"{userName}@PRUEBA.ENC.EDU.PE",
                EmailConfirmed = true,
                IsActive = true,
                IsLockedOut = false,
            };

            var createResult = await _userManager.CreateAsync(user, "Enchufate.2020");

            if (!createResult.Succeeded)
                return BadRequest($"No se ha podido crear el usuario de prueba {userName}");

            var teacher = new Teacher
            {
                RelationId = "MIDO-JOB",
                UserId = user.Id,
                CareerId = teacherToClonate.CareerId,
                AcademicDepartmentId = teacherToClonate.AcademicDepartmentId
            };

            await _context.Teachers.AddAsync(teacher);

            var rolResult = await _userManager.AddToRoleAsync(user, ConstantHelpers.ROLES.TEACHERS);

            if (!rolResult.Succeeded)
                return BadRequest("No se pudo agregar el rol");

            await _context.SaveChangesAsync();

            return Ok($"Se ha creado el docente {user.UserName}");
        }


        [HttpGet("crear-alumno-prueba")]
        public async Task<IActionResult> CreateStudent()
        {
            var curriculumData = await _context.Curriculums
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.Career.Code)
                .ThenByDescending(x => x.Year)
                .ThenByDescending(x => x.ValidityStart)
                .Select(x => new
                {
                    x.Id,
                    x.CareerId,
                    x.AcademicProgramId
                })
                .FirstOrDefaultAsync();

            if (curriculumData == null)
                return BadRequest("No se ha encontrado un curriculum valido para el estudiante");

            var studentToClonate = await _context.Students
                .Where(x => x.CurriculumId == curriculumData.Id)
                .Select(x => new 
                {
                    x.CareerId,
                    x.CurriculumId,
                    x.AcademicProgramId,
                    x.AdmissionDate,
                    x.AdmissionTermId,
                    x.AdmissionTypeId,
                    x.CampusId,
                    x.CurrentAcademicYear,
                    x.Status
                })
                .FirstOrDefaultAsync();

            if (studentToClonate == null)
                return BadRequest("No se ha encontrado un alumno para clonar");

            var userName = "alumno1";
            var dni = "44446666";
            var name = "JOSE DAVID";
            var paternalSurname = "DOE";
            var maternalSurname = "BRACHIO";

            var userExist = await _context.Users
                .IgnoreQueryFilters()
                .AnyAsync(x => x.UserName == userName);

            if (userExist)
                return BadRequest($"Ya existe el usuario {userName}");

            var user = new ApplicationUser
            {
                UserName = userName,
                RelationId = "MIDO-JOB",
                Dni = dni,
                BirthDate = DateTime.UtcNow.AddYears(-20),
                Name = name,
                PaternalSurname = paternalSurname,
                MaternalSurname = maternalSurname,
                FullName = $"{paternalSurname} {maternalSurname} {name}",
                Sex = ConstantHelpers.SEX.MALE,
                Type = ConstantHelpers.USER_TYPES.STUDENT,
                Document = dni,
                Email = $"{userName}@prueba.enc.edu.pe",
                NormalizedEmail = $"{userName}@PRUEBA.ENC.EDU.PE",
                EmailConfirmed = true,
                IsActive = true,
                IsLockedOut = false,
            };

            var createResult = await _userManager.CreateAsync(user, "Enchufate.2020");

            if (!createResult.Succeeded)
                return BadRequest($"No se ha podido crear el usuario de prueba {userName}");

            var student = new Student
            {
                RelationId = "MIDO-JOB",
                UserId = user.Id,
                CareerId = studentToClonate.CareerId,
                CurriculumId = studentToClonate.CurriculumId,
                CurrentAcademicYear = 1,
                AdmissionTermId = studentToClonate.AdmissionTermId,
                AdmissionTypeId = studentToClonate.AdmissionTypeId,
                AcademicProgramId = studentToClonate.AcademicProgramId,
                AdmissionDate = studentToClonate.AdmissionDate,
                CampusId = studentToClonate.CampusId,
                Status = ConstantHelpers.Student.States.ENTRANT,
                CareerNumber = 1
            };

            await _context.Students.AddAsync(student);

            var rolResult = await _userManager.AddToRoleAsync(user, ConstantHelpers.ROLES.STUDENTS);

            if (!rolResult.Succeeded)
                return BadRequest("No se pudo agregar el rol");

            await _context.SaveChangesAsync();

            return Ok($"Se ha creado el alumno {user.UserName}");
        }
    }
}
