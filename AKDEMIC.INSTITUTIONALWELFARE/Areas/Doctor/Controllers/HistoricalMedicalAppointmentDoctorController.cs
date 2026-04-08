using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareViewModels;
using AKDEMIC.CORE.Helpers;
using DinkToPdf.Contracts;
using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Hosting;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," +
        ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
        ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Doctor")]
    [Route("doctor/historial-citas")]
    public class HistoricalMedicalAppointmentDoctorController : BaseController
    {
        public HistoricalMedicalAppointmentDoctorController(AkdemicContext context, UserManager<ApplicationUser> userManager
           ) : base(context, userManager)
        {
        }

        /// <summary>
        /// Obtiene la vista inicial del historial de citas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene La lista de doctores por especialidad
        /// </summary>
        /// <param name="sid">Identificador de la especialidad</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("especialidad/{sid}")]
        public async Task<IActionResult> GetDoctors(string sid)
        {
            var result = await _context.Users.Where(x => x.UserRoles.Any(y=>y.RoleId == sid))
            .Select(x => new
            {
                id = x.Id,
                code = x.UserName,
                name = x.FullName,
                email = x.Email

            }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene un historial de citas por doctor
        /// </summary>
        /// <param name="dic">Identificador del doctor</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("historial/doctor/{dic}")]
        public IActionResult HistoricalMedicalDoctor(Guid dic)
        {
            return View(dic);
        }

        /// <summary>
        /// Obtiene un historial de citas segun doctor
        /// </summary>
        /// <param name="dic">Identificador del doctor</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("historicalmedicalappointments/doctor/{dic}")]
        public async Task<IActionResult> GetHistoricalMedicalAppointments(string dic)
        {
            var result = await _context.MedicalAppointments
                .Where(x => x.DoctorId == dic && x.Attended)
                .Select(x => new
                {
                    id = x.Id,
                    doctorid = x.DoctorId,
                    code = x.User.UserName,
                    name = x.User.FullName,
                    email = x.User.Email,
                    date = x.StartTimeMedicalCare.ToShortDateString(),
                    specialty = string.Join(", ", x.Doctor.UserRoles
                            .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                            .Select(y => y.Role.Name))
                }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de la cita
        /// </summary>
        /// <param name="did">Identificador del doctor</param>
        /// <param name="sid">Identificador del registro psicologico</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle/{did}/{sid}/get")]
        public async Task<IActionResult> DetailMedicalAppointment(string did, Guid sid)
        {
            var querylist = _context.PsychologicRecordDiagnostics.Where(x => x.PsychologicalRecordId == sid).AsQueryable();
            var ListcurrentHistoricalDiagnostic = await querylist.ToListAsync();
            Guid currentHistoricalDiagnostic;
            if (ListcurrentHistoricalDiagnostic.Count != 0)
            {
                currentHistoricalDiagnostic = ListcurrentHistoricalDiagnostic.OrderByDescending(x => x.DateHistorical).FirstOrDefault().PsychologicalDiagnosticId;
            }
            else
            {
                currentHistoricalDiagnostic = Guid.Empty;
            }

            var result = await _context.MedicalAppointments
                .Where(x => x.Id == sid && x.DoctorId == did)
                .Select(x => new PsychologicalRecordViewModel
                {
                    Id = x.Id,
                    DoctorId = x.DoctorId,
                    FullName = x.User.FullName,
                    Birthday = $"{x.User.BirthDate:dd/MM/yyyy}",
                    Sex = ConstantHelpers.SEX.VALUES.ContainsKey(x.User.Sex) ?
                    ConstantHelpers.SEX.VALUES[x.User.Sex] : "-",
                    Address = String.IsNullOrEmpty(x.User.Address) == false ? "" : x.User.Address,
                    Age = x.User.Age,
                    UserName = x.User.UserName,
                    DNI = x.User.Dni,
                    ComeFrom = x.User.District.Province.Department.Name,
                    CurrentAddress = x.User.Address,
                    CareerName = x.User.Students.Any(y => y.UserId == x.UserId) ?
                        x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.Career.Name).FirstOrDefault() : "",
                    IsStudent = x.User.Students.Any(y => y.UserId == x.UserId) ,
                    Cycle = x.User.Students.Any(y => y.UserId == x.UserId) ?
                        x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.CurrentAcademicYear.ToString()).FirstOrDefault() : "",
                    AcademicDepartment = x.User.Teachers.Any(y => y.UserId == x.UserId) ?
                        x.User.Teachers.Where(y => y.UserId == x.UserId).Select(y => y.AcademicDepartment.Name).FirstOrDefault() : "",
                    Phone = x.User.PhoneNumber,
                    currenthistoricaldiagnostic = currentHistoricalDiagnostic
                })
                .FirstOrDefaultAsync();


            return View(result);

        }


    }
}
