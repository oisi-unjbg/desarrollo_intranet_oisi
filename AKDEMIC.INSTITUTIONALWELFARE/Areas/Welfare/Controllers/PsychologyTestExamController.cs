using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologyViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.PsychologicalTest;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize]
    [Area("Welfare")]
    [Route("welfare/psicologia_exam")]
    public class PsychologyTestExamController :  BaseController
    {
        public PsychologyTestExamController(AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager)
        {

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Index(Guid id)
        {
            var psychologicalRecord = await _context.PsychologicalRecords.Where(x => x.Id == id).FirstOrDefaultAsync();
            //Quizas validar si ya hizo el test para no ingresar por URL ?
            if (psychologicalRecord == null)
                return Redirect("/");

            var result = new IndexTestViewModel
            {
                PsychologycalRecordId = id
            };

            return View(result);
        }

        /// <summary>
        /// Obtiene una lista de las preguntas del test psicologico
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("list")]
        public async Task<IActionResult> GetListPsychologyTestQuestionExam()
        {
            try
            {
                var result = await _context.PsychologyTestQuestions
                    .Where(a => a.State)
                    .Select(a => new
                    {
                        id = a.Id,
                        question = a.Question,
                        options = a.State,
                        state = a.State
                    }).ToListAsync();

                return Ok(
                new
                {
                    data = result
                });

            }
            catch (Exception)
            {
                return BadRequest("ERROR AL CARGAR LA LISTA DE PREGUNTAS");
            }
        }

        /// <summary>
        /// Crea una nueva pregunta para un test psicologico
        /// </summary>
        /// <param name="model">Modelo que contiene la pregunta con las respuestas</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreatePsychologyTestQuestion(AnswerExamViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var psychologicalRecord = await _context.PsychologicalRecords
                .Where(x => x.Id == model.PsychologycalRecordId)
                .Select(x => new
                {
                    x.Id,
                    MedicalAppointmentId = x.MedicalAppointment.Id,
                    HasAnswers = x.PsychologyTestExams.Any(y => y.PsychologicalRecordId == x.Id)
                })
                .FirstOrDefaultAsync();

            if (psychologicalRecord == null)
            {
                return BadRequest("Sucedio un error");
            }

            if (model.ListAnswer == null || model.ListAnswer.Count == 0)
            {
                return BadRequest("No hay preguntas para enviar");
            }

            if (psychologicalRecord.HasAnswers)
            {
                return BadRequest("Este test ya fue respondido");
            }


            foreach (var item in model.ListAnswer)
            {
                var answer = new PsychologyTestExam
                {
                    Answer = (item.Answer == 1) ? true : false,
                    PsychologyTestQuestionId = item.PsychologyTestQuestionId,
                    PsychologicalRecordId = model.PsychologycalRecordId
                };
                await _context.PsychologyTestExams.AddAsync(answer);
            }

            await _context.SaveChangesAsync();
            SuccessToastMessage("Test Psicológico guardado satisfactoriamente", ConstantHelpers.MESSAGES.SUCCESS.TITLE);
            return Ok(new { medicalAppointmentId = psychologicalRecord.MedicalAppointmentId });
        }
    }
}
