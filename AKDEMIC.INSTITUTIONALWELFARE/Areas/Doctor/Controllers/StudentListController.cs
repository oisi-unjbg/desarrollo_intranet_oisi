using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Doctor")]
    [Route("doctor/alumnos")]
    public class StudentListController : BaseController
    {
        public StudentListController(AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager) { }

        /// <summary>
        /// Obtiene la vista inicial de los alumnos para el psicologo
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de la informacion de los estudiantes estudiantes
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents()

        {
            var result = await _context.Students
                .Select(x => new
                {
                    id = x.Id,
                    username = x.User.UserName,
                    fullname = x.User.FullName,
                    email = x.User.Email,
                    faculty = x.Career.Faculty.Name,
                    iscreatedpsychologyrecord =  (x.PsychologicalRecordId == null) ? false : true,
                    psycologyid = x.PsychologicalRecordId
                }).OrderByDescending(x=>x.iscreatedpsychologyrecord).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Elimina la ficha psicologica del estudiante
        /// </summary>
        /// <param name="sid">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("ficha-psicologica/eliminar/{sid}")]
        public async Task<IActionResult> DeletePsychologicalRecord(Guid sid)

        {
            var student = await _context.Students.FindAsync(sid);
            var psychologicalRecord = await _context.PsychologicalRecords.FindAsync(student.PsychologicalRecordId);
            var lstMedicalConsultReasons = await _context.MedicalConsultReasons.Where(x => x.PsychologicalRecordId == psychologicalRecord.Id).ToListAsync();
            var lstMedicalDiagnosticImpressions = await _context.MedicalDiagnosticImpressions.Where(x => x.PsychologicalRecordId == psychologicalRecord.Id).ToListAsync();
            var lstMedicalFamilyHistories = await _context.MedicalFamilyHistories.Where(x => x.PsychologicalRecordId == psychologicalRecord.Id).ToListAsync();
            var lstMedicalObservations = await _context.MedicalObservations.Where(x => x.PsychologicalRecordId == psychologicalRecord.Id).ToListAsync();
            var lstMedicalPersonalHistories = await _context.MedicalPersonalHistories.Where(x => x.PsychologicalRecordId == psychologicalRecord.Id).ToListAsync();
            var lstPyschologicRecordDiagnostics = await _context.PsychologicRecordDiagnostics.Where(x => x.PsychologicalRecordId == psychologicalRecord.Id).ToListAsync();
            var lstTestExams = await _context.PsychologyTestExams.Where(x => x.PsychologicalRecordId == psychologicalRecord.Id).ToListAsync();


            if (lstMedicalConsultReasons != null || lstMedicalConsultReasons.Count >=0)
            {
                foreach (var itemMedicalReason in lstMedicalConsultReasons)
                {
                    _context.MedicalConsultReasons.Remove(itemMedicalReason);
                }
            }
            if (lstMedicalDiagnosticImpressions != null || lstMedicalDiagnosticImpressions.Count >= 0)
            {
                foreach (var itemMedicalDiagnosticImpression in lstMedicalDiagnosticImpressions)
                {
                    _context.MedicalDiagnosticImpressions.Remove(itemMedicalDiagnosticImpression);
                }
            }
            if (lstMedicalFamilyHistories != null || lstMedicalFamilyHistories.Count >= 0)
            {
                foreach (var itemMedicalFamilyHistory in lstMedicalFamilyHistories)
                {
                    _context.MedicalFamilyHistories.Remove(itemMedicalFamilyHistory);
                }
            }
            if (lstMedicalObservations != null || lstMedicalObservations.Count >= 0)
            {
                foreach (var itemMedicalObservation in lstMedicalObservations)
                {
                    _context.MedicalObservations.Remove(itemMedicalObservation);
                }
            }
            if (lstMedicalPersonalHistories != null || lstMedicalPersonalHistories.Count >= 0)
            {
                foreach (var itemMedicalPersonalHistory in lstMedicalPersonalHistories)
                {
                    _context.MedicalPersonalHistories.Remove(itemMedicalPersonalHistory);
                }
            }
            if (lstPyschologicRecordDiagnostics != null || lstPyschologicRecordDiagnostics.Count >= 0)
            {
                foreach (var itemPyschologicRecordDiagnostic in lstPyschologicRecordDiagnostics)
                {
                    _context.PsychologicRecordDiagnostics.Remove(itemPyschologicRecordDiagnostic);
                }
            }
            if (lstTestExams != null || lstTestExams.Count >= 0)
            {
                foreach (var itemTestExam in lstTestExams)
                {
                    _context.PsychologyTestExams.Remove(itemTestExam);
                }
            }

            student.PsychologicalRecordId = null;
            _context.PsychologicalRecords.Remove(psychologicalRecord);
            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de la ficha psicologica del registro del diagnostico
        /// </summary>
        /// <param name="pid">Identificador del registro del diagnostico</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha/{pid}")]
        public async Task<IActionResult> PyschologicalRecordDetail(Guid pid)
        {
            var querylist = _context.PsychologicRecordDiagnostics.Where(x => x.PsychologicalRecordId == pid).AsQueryable();
            var ListcurrentHistoricalDiagnostic = querylist.ToList();
            Guid currentHistoricalDiagnostic;
            if (ListcurrentHistoricalDiagnostic.Count != 0)
            {
                currentHistoricalDiagnostic = ListcurrentHistoricalDiagnostic.OrderByDescending(x => x.DateHistorical).FirstOrDefault().PsychologicalDiagnosticId;
            }
            else
            {
                currentHistoricalDiagnostic = Guid.Empty;
            }
            var result = await _context.Students.Include(x=>x.User.District.Province.Department).Where(x => x.PsychologicalRecordId == pid).Select(x => new PsychologicalRecordViewModel
            {
                Id = x.PsychologicalRecordId,
                FullName = x.User.FullName,
                Birthday = $"{x.User.BirthDate:dd/MM/yyyy}",
                Sex = ConstantHelpers.SEX.VALUES.ContainsKey(x.User.Sex) ?
                    ConstantHelpers.SEX.VALUES[x.User.Sex] : "-",
                Address = String.IsNullOrEmpty(x.User.Address) == false ? "" : x.User.Address,
                Age = DateTime.Today.Year - x.User.BirthDate.Year,
                UserName = x.User.UserName,
                DNI = x.User.Dni,
                ComeFrom = x.User.District.Province.Department.Name,
                CurrentAddress = x.User.Address,
                CareerName = x.Career.Name,
                Cycle = x.CurrentAcademicYear.ToString(),
                Phone = x.User.PhoneNumber,
                currenthistoricaldiagnostic = currentHistoricalDiagnostic
            }).FirstOrDefaultAsync();

            return View(result);
        }
    }
}
