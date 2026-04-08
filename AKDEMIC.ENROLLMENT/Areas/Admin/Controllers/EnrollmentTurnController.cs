using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentTurnViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/turnos-matricula")]
    public class EnrollmentTurnController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IEnrollmentShiftService _enrollmentShiftService;
        private readonly ICareerEnrollmentShiftService _careerEnrollmentShiftService;
        private readonly IResolutionService _resolutionService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IConfigurationService _configurationService;
        private readonly IDisapprovedCourseConceptService _disapprovedCourseConceptService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public EnrollmentTurnController(ITermService termService, IDataTablesService dataTablesService, IEnrollmentShiftService enrollmentShiftService,
            ICareerEnrollmentShiftService careerEnrollmentShiftService, IResolutionService resolutionService,
            IEnrollmentTurnService enrollmentTurnService, IConfigurationService configurationService,
            IDisapprovedCourseConceptService disapprovedCourseConceptService, IOptions<CloudStorageCredentials> storageCredentials) : base(termService)
        {
            _enrollmentShiftService = enrollmentShiftService;
            _careerEnrollmentShiftService = careerEnrollmentShiftService;
            _resolutionService = resolutionService;
            _enrollmentTurnService = enrollmentTurnService;
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
            _disapprovedCourseConceptService = disapprovedCourseConceptService;
        }
        /// <summary>
        /// Vista inicial de la gestión de turnos de matrícula
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var term = await _termService.GetActiveTerm();
            if (term == null) return View("ErrorMessage", "No presenta un periodo académico activo");

            var enrollmentShift = await _enrollmentShiftService.GetActiveTermEnrollmentShift();

            var model = new IndexViewModel
            {
                EnrollmentShiftId = enrollmentShift.Id,
                Term = term.Name
            };
            return View(model);
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales con la información de sus rangos de turno configurados
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de escuelas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var enrollmentShift = await _enrollmentShiftService.GetActiveTermEnrollmentShift();
            var result = await _careerEnrollmentShiftService.GetCareerShiftDatatable(sentParameters, enrollmentShift.Id, User, search);
            return Ok(result);
        }
        /// <summary>
        /// Método usado para la creación de la configuración de turnos de matrícula de una escuela
        /// </summary>
        /// <param name="model">Modelo con la información de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("turno-carrera/crear")]
        public async Task<IActionResult> Add([Bind(Prefix = "Add")] CareerShiftViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Por favor revise la información ingresada");
            if (ConvertHelpers.DatetimepickerToUtcDateTime(model.EndDateTime) < ConvertHelpers.DatetimepickerToUtcDateTime(model.StartDateTime))
                return BadRequest("La fecha de fin debe ser mayor a la fecha de inicio");

            var enrollmentShift = await _enrollmentShiftService.GetActiveTermEnrollmentShift();

            var careerShift = new CareerEnrollmentShift
            {
                CareerId = model.CareerId,
                EnrollmentShiftId = enrollmentShift.Id,
                StartDateTime = ConvertHelpers.DatetimepickerToUtcDateTime(model.StartDateTime),
                EndDateTime = ConvertHelpers.DatetimepickerToUtcDateTime(model.EndDateTime)
            };
            await _careerEnrollmentShiftService.Insert(careerShift);

            return Ok();
        }
        /// <summary>
        /// Método para editar los rangos de horario en turnos de la escuela seleccionada
        /// </summary>
        /// <param name="model">Parámetros de configuración de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("turno-carrera/editar")]
        public async Task<IActionResult> Edit([Bind(Prefix = "Edit")] CareerShiftViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Por favor revise la información ingresada");
            if (ConvertHelpers.DatetimepickerToUtcDateTime(model.EndDateTime) < ConvertHelpers.DatetimepickerToUtcDateTime(model.StartDateTime))
                return BadRequest("La fecha de fin debe ser mayor a la fecha de inicio");

            var careerShift = await _careerEnrollmentShiftService.Get(model.Id);

            careerShift.CareerId = model.CareerId;
            careerShift.StartDateTime = ConvertHelpers.DatetimepickerToUtcDateTime(model.StartDateTime);
            careerShift.EndDateTime = ConvertHelpers.DatetimepickerToUtcDateTime(model.EndDateTime);

            await _careerEnrollmentShiftService.Update(careerShift);

            return Ok();
        }
        /// <summary>
        /// Método usado para generar los turnos de matrícula de todas las escuelas configuradas
        /// </summary>
        /// <returns>Redirección al Index</returns>
        [HttpPost("turno-carrera/generar")]
        public async Task<IActionResult> GenerateTurns()
        {
            var term = await _termService.GetActiveTerm();
            var enrollmentShift = await _enrollmentShiftService.GetByTerm(term.Id);

            //if (enrollmentShift.WasExecuted) return RedirectToAction("Index");

            var result = await _enrollmentTurnService.GenerateTurns(enrollmentShift.Id);

            if (!result.Item1)
                ErrorToastMessage(message: result.Item2);
            else
                SuccessToastMessage();

            return RedirectToAction("Index");
        }
        /// <summary>
        /// Método usado para generar los turnos de matrícula de una escuela específica
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("turno-carrera/generar-carrera")]
        public async Task<IActionResult> GenerateTurns(Guid careerId)
        {
            var enrollmentShift = await _enrollmentShiftService.GetActiveTermEnrollmentShift();
            var result = await _enrollmentTurnService.GenerateTurns(enrollmentShift.Id, careerId);

            if (!result.Item1)
                return BadRequest(result.Item2);

            return Ok();
        }
        /// <summary>
        /// Retorna la lista de estudiantes y tu turno de matrícula según la escuela indicada
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("estudiantes/get")]
        public async Task<IActionResult> GetStudents(Guid careerId)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _enrollmentTurnService.GetStudentsDetailDatatable(term.Id, careerId);
            return Ok(result);
        }
        /// <summary>
        /// Método privado para la generación de pagos de matrícula de los estudiantes en caso este configurado el pago previo
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="userId">Id del usuario</param>
        /// <param name="isIntegrated">Flag de integración con trámites</param>
        /// <returns>Lista de entidades de pagos</returns>
        private async Task<List<Payment>> GenerateStudentPayments(Guid studentId, string userId, bool isIntegrated)
        {
            var student = await _context.Students.FirstOrDefaultAsync(x => x.UserId == userId);

            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            if (enrollmentPaymentMethod != 1) return new List<Payment>();
            var payments = new List<Payment>();

            var term = await _termService.GetActiveTerm();


            var regularConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE));

            var enrollmentSpecialConcepts = await _context.EnrollmentConcepts
                .Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ENROLLMENT_CONCEPT)
                .ToListAsync();
            var specialConcept = enrollmentSpecialConcepts
                .OrderByDescending(x => x.CareerId)
                .ThenByDescending(x => x.AdmissionTypeId)
                .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId));
            if (specialConcept != null) regularConceptId = specialConcept.ConceptId;

            var regularConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == regularConceptId);
            var regularEnrollmentCost = regularConcept.Amount;
            var regularEnrollmentSubTotal = regularEnrollmentCost;
            var regularEnrollmentIgvAmount = 0.00M;
            if (regularConcept.IsTaxed)
            {
                regularEnrollmentSubTotal = regularEnrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                regularEnrollmentIgvAmount = regularEnrollmentCost - regularEnrollmentSubTotal;
            }
            var createRegularConcept = false;

            var reentryConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.REENTRY_COST_CONCEPT));
            var reentryConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == reentryConceptId);

            var disapprovedCourseConcepts = await _context.DisapprovedCourseConcepts
                .IgnoreQueryFilters().Include(x => x.Concept)
                .ToListAsync();

            var oldPayments = await _context.Payments
                .Where(x => x.UserId == userId && x.Status == ConstantHelpers.PAYMENT.STATUS.PENDING && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
                .ToListAsync();
            _context.Payments.RemoveRange(oldPayments);

            var terms = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
                .ToListAsync();
            var regularTerm = terms.OrderByDescending(x => x.Year).ThenByDescending(x => x.Number).FirstOrDefault();

            var summerTerm = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "9" || x.Number == "-9"))
                .OrderByDescending(x => x.Year).ThenByDescending(x => x.Number).FirstOrDefaultAsync();

            //var curriculumCourses = 

            var academicHistories = await _context.AcademicHistories
                .Where(x => x.StudentId == studentId)
                .Select(x => new
                {
                    x.StudentId,
                    x.CourseId,
                    x.Course.Credits,
                    x.TermId,
                    termYear = x.Term.Year,
                    termNumber = x.Term.Number,
                    termName = x.Term.Name,
                    x.Approved,
                    x.Validated,
                    x.Term.StartDate,
                    x.Try,
                    x.Course.Code,
                    isInCurrentCurriculum = x.Course.AcademicYearCourses.Any(y => y.CurriculumId == student.CurriculumId)
                })
                .ToListAsync();

            var curriculumHistories = academicHistories
                .Where(x => x.isInCurrentCurriculum)
                .ToList();

            var allSummaries = academicHistories
                         .Where(x => !x.Validated && (x.termNumber == "1" || x.termNumber == "2"))
                         .GroupBy(x => new { x.termYear, x.termNumber, x.StartDate, x.termName })
                         .Select(x => new
                         {
                             Year = x.Key.termYear,
                             Number = x.Key.termNumber,
                             Courses = x.ToList(),
                             x.Key.termName,
                             x.Key.StartDate,
                             DisapprovedCredits = x.Where(y => !y.Approved).Sum(y => y.Credits)
                         }).ToList();

            var lastSummary = allSummaries.OrderBy(x => x.Year).ThenBy(x => x.Number).ThenBy(x => x.StartDate).LastOrDefault();

            //VALIDAR SI ES REINGRESO
            if (lastSummary != null && regularTerm.Name != lastSummary.termName)
            {
                var calculateAcademicYears = terms.Where(x => lastSummary.StartDate < x.StartDate && x.StartDate < term.StartDate).Count();
                if (lastSummary.Courses.Any(x => x.Try >= 3)) calculateAcademicYears = calculateAcademicYears - 1;
                if (calculateAcademicYears > 0)
                {
                    var total = calculateAcademicYears * reentryConcept.Amount;
                    var subtotal = total;
                    var igv = 0.00M;
                    if (reentryConcept.IsTaxed)
                    {
                        subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                        igv = total - subtotal;
                    }

                    payments.Add(new Payment
                    {
                        Description = reentryConcept.Description,
                        SubTotal = subtotal,
                        IgvAmount = igv,
                        Discount = 0.00M,
                        Total = total,
                        EntityId = Guid.Empty,
                        Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                        UserId = student.UserId,
                        ConceptId = reentryConcept.Id,
                        TermId = term.Id
                    });
                    createRegularConcept = true;
                }

                var disapprovedCourses = lastSummary.Courses.Where(x => !academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).ToList();

                foreach (var disapprovedCourse in disapprovedCourses)
                {
                    //SE BUSCA EL ULTIMO INTENTO PORQUE PUDO VARIAR SI LLEVO EN VERANO U OTRA MODALIDAD
                    var lastTry = academicHistories
                        .Where(x => x.CourseId == disapprovedCourse.CourseId)
                        .OrderBy(x => x.Try)
                        .Select(x => x.Try)
                        .Last();

                    var concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == disapprovedCourse.Try + 1 && x.AdmissionTypeId == student.AdmissionTypeId);
                    if (concept == null)
                        concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == disapprovedCourse.Try + 1);
                    if (concept == null) continue;

                    var total = concept.IsCostPerCredit ? disapprovedCourse.Credits * concept.Concept.Amount : concept.Concept.Amount;
                    var subtotal = total;
                    var igv = 0.00M;
                    if (concept.Concept.IsTaxed)
                    {
                        subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                        igv = total - subtotal;
                    }

                    payments.Add(new Payment
                    {
                        Description = $"{concept.Concept.Description} - {disapprovedCourse.Code}",
                        SubTotal = subtotal,
                        IgvAmount = igv,
                        Discount = 0.00M,
                        Total = total,
                        EntityId = disapprovedCourse.CourseId,
                        Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                        UserId = student.UserId,
                        ConceptId = concept.Concept.Id,
                        TermId = term.Id
                    });
                    createRegularConcept = true;
                }
            }
            else
            {
                var regularHistories = curriculumHistories
                    .Where(x => x.TermId == regularTerm.Id)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.CourseId,
                        x.Code,
                        x.TermId,
                        x.Approved,
                        x.Try,
                        x.Credits
                    }).ToList();

                var summerHistories = curriculumHistories
                    .Where(x => x.TermId == summerTerm.Id)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.CourseId,
                        x.Code,
                        x.TermId,
                        x.Approved,
                        x.Try,
                        x.Credits
                    }).ToList();

                var regularDisapprovedCourses = regularHistories
                    .Where(x => !x.Approved && !summerHistories.Any(y => y.CourseId == x.CourseId) && !academicHistories.Any(y => y.Approved && y.CourseId == x.CourseId))
                    .ToList();

                var summerDisapprovedCourses = summerHistories.Where(x => !x.Approved).ToList()
                    .Where(x => !summerHistories.Any(y => y.CourseId == x.CourseId && y.Approved) && !academicHistories.Any(y => y.Approved && y.CourseId == x.CourseId))
                    .Select(x => new
                    {
                        x.StudentId,
                        x.CourseId,
                        x.Try,
                        x.Credits
                    })
                    .Distinct()
                    .ToList();

                if (regularDisapprovedCourses.Any(x => x.StudentId == student.Id) || summerDisapprovedCourses.Any(x => x.StudentId == student.Id))
                {
                    //if (regularDisapprovedCourses.Any(x => x.Try > 2) || summerDisapprovedCourses.Any(x => x.Try > 2))
                    //    return Ok("Tiene un curso con intento 3 o más desaprobado en 2019-II o 2019-NIV. No se generarán deudas.");

                    createRegularConcept = true;

                    foreach (var item in regularDisapprovedCourses.Where(x => x.StudentId == student.Id).ToList())
                    {
                        var concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Try + 1 && x.AdmissionTypeId == student.AdmissionTypeId);
                        if (concept == null)
                            concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Try + 1 && !x.AdmissionTypeId.HasValue);
                        if (concept == null) continue;

                        var total = concept.IsCostPerCredit ? item.Credits * concept.Concept.Amount : concept.Concept.Amount;
                        var subtotal = total;
                        var igv = 0.00M;
                        if (concept.Concept.IsTaxed)
                        {
                            subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                            igv = total - subtotal;
                        }

                        var coursePayment = new Payment
                        {
                            Description = concept.Concept.Description,
                            SubTotal = subtotal,
                            IgvAmount = igv,
                            Discount = 0.00M,
                            Total = total,
                            EntityId = item.CourseId,
                            Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                            UserId = student.UserId,
                            ConceptId = concept.Concept.Id,
                            TermId = term.Id
                        };

                        payments.Add(coursePayment);
                    }

                    foreach (var item in summerDisapprovedCourses.Where(x => x.StudentId == student.Id).ToList())
                    {
                        var concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Try + 1 && x.AdmissionTypeId == student.AdmissionTypeId);
                        if (concept == null)
                            concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Try + 1 && !x.AdmissionTypeId.HasValue);
                        if (concept == null) continue;

                        var total = concept.IsCostPerCredit ? item.Credits * concept.Concept.Amount : concept.Concept.Amount;
                        var subtotal = total;
                        var igv = 0.00M;
                        if (concept.Concept.IsTaxed)
                        {
                            subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                            igv = total - subtotal;
                        }

                        var coursePayment = new Payment
                        {
                            Description = concept.Concept.Description,
                            SubTotal = subtotal,
                            IgvAmount = igv,
                            Discount = 0.00M,
                            Total = total,
                            EntityId = item.CourseId,
                            Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                            UserId = student.UserId,
                            ConceptId = concept.Concept.Id,
                            TermId = term.Id
                        };

                        payments.Add(coursePayment);
                    }
                }
            }

            if (createRegularConcept)
            {
                var payment = new Payment
                {
                    Description = regularConcept.Description,
                    SubTotal = regularEnrollmentSubTotal,
                    IgvAmount = regularEnrollmentIgvAmount,
                    Discount = 0.00M,
                    Total = regularEnrollmentCost,
                    EntityId = Guid.Empty,
                    Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                    UserId = student.UserId,
                    ConceptId = regularConceptId,
                    TermId = term.Id
                };
                payments.Add(payment);
            }

            return payments;
        }
    }
}
