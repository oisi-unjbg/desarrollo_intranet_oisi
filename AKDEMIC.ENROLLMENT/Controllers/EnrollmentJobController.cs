using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Route("matricula/jobs")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    public class EnrollmentJobController : BaseController
    {
        private readonly IPaymentService _paymentService;

        public EnrollmentJobController(
         AkdemicContext context,
         UserManager<ApplicationUser> userManager,
         RoleManager<ApplicationRole> roleManager,
         IConfiguration configuration,
         ITermService termService,
         IConfigurationService configurationService,
         IPaymentService paymentService
     ) : base(context, userManager, roleManager, termService, configurationService, configuration)
        {
            _paymentService = paymentService;

        }

        [HttpGet("genera-pagos")]
        public async Task<IActionResult> CreateEnrollmentPayments()
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No hay periodo activo");

            await _paymentService.GenerateStudentEnrollmentPayments();

            return Ok("Generacion de pagos finalizado");
        }

        [HttpGet("genera-pago-extemporaneo")]
        public async Task<IActionResult> CreateExtemporaneousEnrollmentPayments()
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No hay periodo activo");

            var enrollmentRegularConcepts = new List<Guid>();
            var regularConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE));
            enrollmentRegularConcepts.Add(regularConceptId);

            var exonerateUnbeatenStudents = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATE_REGULAR_STUDENTS_FROM_PAYMENT));
            var unbeatenConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE));
            if (!exonerateUnbeatenStudents) unbeatenConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_ENROLLMENT_PROCEDURE));
            enrollmentRegularConcepts.Add(unbeatenConceptId);

            var admissionConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.ADMISSION_ENROLLMENT_PROCEDURE));
            enrollmentRegularConcepts.Add(admissionConceptId);

            var extemporaneousEnrollmentModality = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_MODALITY));
            var extemporaneousConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_SURCHARGE_PROCEDURE));

            var concepts = await _context.Concepts.IgnoreQueryFilters().ToListAsync();

            var enrollmentConcepts = await _context.EnrollmentConcepts
               .IgnoreQueryFilters()
               .Select(x => new
               {
                   x.ConceptId,
                   x.Concept.Description,
                   x.Concept.Amount,
                   x.Concept.IsTaxed,
                   x.Type,
                   x.CareerId,
                   x.AdmissionTypeId,
                   x.Condition
               }).ToListAsync();

            enrollmentRegularConcepts.AddRange(enrollmentConcepts
                .Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ENROLLMENT_CONCEPT
                || x.Type == ConstantHelpers.EnrollmentConcept.Type.LESS_THAN_TWELVE_CREDITS_ENROLLMENT
                || x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ENROLLMENT_CONCEPT
                || x.Type == ConstantHelpers.EnrollmentConcept.Type.UNBEATEN_ENROLLMENT_CONCEPT)
                .Select(x => x.ConceptId).ToList());

            var students = await _context.Students
                .FilterActiveStudents()
                //.Where(x => !x.User.Payments.Any(y => y.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT && y.TermId == term.Id && y.Status == ConstantHelpers.PAYMENT.STATUS.PAID))
                .Where(x => !x.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id))
                .Select(x => new
                {
                    x.Id,
                    x.CareerId,
                    x.Career.FacultyId,
                    x.UserId,
                    x.CurriculumId,
                    x.Status,
                    x.AdmissionTypeId,
                    x.AdmissionType.IsExoneratedEnrollment,
                    AdmissionTypeAbbrev = x.AdmissionType.Abbreviation,
                    AdmissionTermStartDate = x.AdmissionTerm.StartDate
                })
                .ToListAsync();

            #region Alumnos exonerados
            var regularTerm = await _context.Terms
                  .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
                  .OrderByDescending(x => x.Year).ThenByDescending(x => x.Number)
                  .FirstOrDefaultAsync();

            var summerTerm = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && x.IsSummer)
                .OrderByDescending(x => x.Year).ThenByDescending(x => x.Number).FirstOrDefaultAsync();

            var allAcademicYearCourses = await _context.AcademicYearCourses
                .Select(x => new
                {
                    x.Curriculum.CareerId,
                    x.CurriculumId,
                    x.CourseId,
                    x.AcademicYear
                }).ToListAsync();

            var careers = await _context.Careers
                .Select(x => new
                {
                    x.Id,
                    x.FacultyId
                })
                .ToListAsync();

            var exemptedStudents = new List<Guid>();

            var exemptFirstPlaces = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.EXEMPT_FIRST_PLACES_FROM_PAYMENTS));
            if (exemptFirstPlaces)
            {
                var firstPlaceQuantity = int.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.FIRST_PLACES_QUANTITY));
                var exemptType = byte.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.PAYMENT_EXEMPTION_TYPE));

                if (exemptType == 1)
                {
                    foreach (var career in careers)
                    {
                        var academicSummaries = await _context.AcademicSummaries
                            .Where(x => x.TermId == regularTerm.Id && x.CareerId == career.Id)
                            .OrderByDescending(x => x.WeightedAverageGrade)
                            .Select(x => new
                            {
                                x.StudentId,
                                x.WeightedAverageGrade,
                                x.CareerId,
                                x.Career.FacultyId,
                                x.StudentAcademicYear
                            }).ToListAsync();

                        var cont = 0;
                        var lastGrade = -1.0M;
                        var i = 0;

                        while (cont < firstPlaceQuantity && i < students.Count())
                        {
                            exemptedStudents.Add(academicSummaries[i].StudentId);

                            if (lastGrade != academicSummaries[i].WeightedAverageGrade)
                            {
                                lastGrade = academicSummaries[i].WeightedAverageGrade;
                                cont++;
                            }

                            i++;
                        }
                    }

                }
                else if (exemptType == 2)
                {
                    foreach (var career in careers)
                    {
                        var academicSummaries = await _context.AcademicSummaries
                            .Where(x => x.TermId == regularTerm.Id && x.CareerId == career.Id)
                            .Select(x => new
                            {
                                x.StudentId,
                                x.WeightedAverageGrade,
                                x.CareerId,
                                x.Career.FacultyId,
                                x.StudentAcademicYear
                            }).ToListAsync();

                        var academicYears = allAcademicYearCourses
                            .Where(x => x.CareerId == career.Id)
                            .Select(x => x.AcademicYear)
                            .Distinct()
                            .ToList();

                        foreach (var academicYear in academicYears)
                        {
                            var yearStudents = academicSummaries
                                .Where(x => x.StudentAcademicYear == academicYear)
                                .OrderByDescending(x => x.WeightedAverageGrade)
                                .ToArray();

                            var cont = 0;
                            var lastGrade = -1.0M;
                            var i = 0;

                            while (cont < firstPlaceQuantity && i < yearStudents.Count())
                            {
                                exemptedStudents.Add(yearStudents[i].StudentId);

                                if (lastGrade != yearStudents[i].WeightedAverageGrade)
                                {
                                    lastGrade = yearStudents[i].WeightedAverageGrade;
                                    cont++;
                                }

                                i++;
                            }
                        }
                    }

                }
                else if (exemptType == 3)
                {
                    var faculties = careers.Select(x => x.FacultyId).Distinct().ToList();

                    foreach (var faculty in faculties)
                    {
                        var academicSummaries = await _context.AcademicSummaries
                            .Where(x => x.TermId == regularTerm.Id && x.Career.FacultyId == faculty)
                            .OrderByDescending(x => x.WeightedAverageGrade)
                            .Select(x => new
                            {
                                x.StudentId,
                                x.WeightedAverageGrade,
                                x.CareerId,
                                x.Career.FacultyId,
                                x.StudentAcademicYear
                            }).ToListAsync();

                        var cont = 0;
                        var lastGrade = -1.0M;
                        var i = 0;

                        while (cont < firstPlaceQuantity && i < academicSummaries.Count())
                        {
                            exemptedStudents.Add(academicSummaries[i].StudentId);

                            if (lastGrade != academicSummaries[i].WeightedAverageGrade)
                            {
                                lastGrade = academicSummaries[i].WeightedAverageGrade;
                                cont++;
                            }

                            i++;
                        }
                    }
                }
            }
            #endregion

            var oldPayments = await _context.Payments
                .Where(x => x.TermId == term.Id && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
                .ToListAsync();
            //var studentEnrollmentFees = await _context.StudentEnrollmentFees.Where(x => x.TermId == term.Id).ToListAsync();

            var payments = new List<Payment>();
            var paymentsToDelete = new List<Payment>();
            //var enrollmentFeeStudentsToDelete = new List<StudentEnrollmentFee>();
            foreach (var student in students)
            {
                var conceptId = extemporaneousConceptId;
                var isExempted = exemptedStudents.Contains(student.Id);

                var extemporaneousConcept = enrollmentConcepts
                  .OrderByDescending(x => x.CareerId)
                  .ThenByDescending(x => x.AdmissionTypeId)
                  .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                  && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                  && x.Type == ConstantHelpers.EnrollmentConcept.Type.EXTEMPORANEOUS_ENROLLMENT_CONCEPT);
                if (extemporaneousConcept != null) conceptId = extemporaneousConcept.ConceptId;

                var concept = concepts.FirstOrDefault(x => x.Id == conceptId);

                var total = isExempted ? 0.00M : concept.Amount;
                var subtotal = total;
                var igv = 0.00M;

                if (concept.IsTaxed)
                {
                    subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                    igv = total - subtotal;
                }

                payments.Add(new Payment
                {
                    Description = concept.Description,
                    SubTotal = subtotal,
                    IgvAmount = igv,
                    Discount = 0.00M,
                    Total = total,
                    EntityId = null,
                    Type = ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT,
                    UserId = student.UserId,
                    ConceptId = concept.Id,
                    TermId = term.Id,
                    CurrentAccountId = concept.CurrentAccountId
                });

                if (extemporaneousEnrollmentModality == 2)
                {
                    //se debe eliminar la deuda regular
                    //var fee = studentEnrollmentFees.FirstOrDefault(x => x.StudentId == student.Id);
                    //if (fee != null) enrollmentFeeStudentsToDelete.Add(fee);

                    var payment = oldPayments.FirstOrDefault(x => x.UserId == student.UserId && x.ConceptId.HasValue && enrollmentRegularConcepts.Contains(x.ConceptId.Value));
                    paymentsToDelete.Add(payment);
                }
            }

            _context.Payments.RemoveRange(paymentsToDelete);
            //_context.StudentEnrollmentFees.RemoveRange(enrollmentFeeStudentsToDelete);

            await _context.Payments.AddRangeAsync(payments);
            await _context.SaveChangesAsync();

            return Ok("Generacion de pagos finalizado");
        }

        [HttpGet("genera-pagos/{code}")]
        public async Task<IActionResult> CreateEnrollmentPaymentsStudent(string code)
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No hay periodo activo");

            var student = await _context.Students
                .Where(x => x.User.UserName == code)
                .FirstOrDefaultAsync();
            if (student == null) return BadRequest("No existe el estudiante");

            await _paymentService.UpdateStudentEnrollmentPayments(student.Id);

            return Ok($"Generacion de pagos del estudiante {code} finalizado");
        }

        [HttpGet("genera-pagos/ingresantes")]
        public async Task<IActionResult> CreateAdmissionEnrollmentPayments()
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No hay periodo activo");

            var admissionConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.ADMISSION_ENROLLMENT_PROCEDURE));
            var admissionConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == admissionConceptId);
            var admissionEnrollmentCost = admissionConcept.Amount;
            var admissionEnrollmentSubTotal = admissionEnrollmentCost;
            var admissionEnrollmentIgvAmount = 0.00M;
            if (admissionConcept.IsTaxed)
            {
                admissionEnrollmentSubTotal = admissionEnrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                admissionEnrollmentIgvAmount = admissionEnrollmentCost - admissionEnrollmentSubTotal;
            }

            var enrollmentConcepts = await _context.EnrollmentConcepts
               .IgnoreQueryFilters()
               .Select(x => new
               {
                   x.ConceptId,
                   x.Concept.Description,
                   x.Concept.Amount,
                   x.Concept.IsTaxed,
                   x.Type,
                   x.CareerId,
                   x.AdmissionTypeId,
                   x.Condition,
                   x.ConceptToReplaceId,
                   ConceptToReplace = x.ConceptToReplaceId.HasValue ? x.ConceptToReplace.Description : "",
                   x.Concept.CurrentAccountId
               }).ToListAsync();

            var concepts = await _context.Concepts.IgnoreQueryFilters().ToListAsync();

            var students = await _context.Students
                  .Where(x => x.Status == ConstantHelpers.Student.States.ENTRANT)
                  .Select(x => new
                  {
                      x.Id,
                      x.UserId,
                      x.CurriculumId,
                      x.Status,
                      x.AdmissionTypeId,
                      x.Condition,
                      x.CareerId,
                      Discount = x.StudentBenefitId.HasValue ? x.StudentBenefit.Discount : 0,
                      x.AdmissionType.IsExoneratedEnrollment
                  })
                  .ToListAsync();

            var oldPayments = await _context.Payments
                .Where(x => x.TermId == term.Id
                && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT)
                && x.Status != ConstantHelpers.PAYMENT.STATUS.PAID)
                .ToListAsync();
            oldPayments = oldPayments.Where(x => students.Any(y => y.UserId == x.UserId)).ToList();
            _context.RemoveRange(oldPayments);

            var payments = new List<Payment>();

            foreach (var student in students)
            {
                var studentConceptId = admissionConceptId;

                var specialConcept = enrollmentConcepts
                    .OrderByDescending(x => x.CareerId)
                    .ThenByDescending(x => x.AdmissionTypeId)
                    .ThenByDescending(x => x.Condition)
                    .FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ENROLLMENT_CONCEPT
                    && (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                    && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                    && (!x.Condition.HasValue || x.Condition == student.Condition));

                if (specialConcept != null) studentConceptId = specialConcept.ConceptId;

                var concept = concepts.FirstOrDefault(x => x.Id == studentConceptId);

                var enrollmentCost = concept.Amount;
                var enrollmentSubTotal = enrollmentCost;
                var enrollmentIgvAmount = 0.00M;

                var enrollmentDiscount = concept.Amount * student.Discount / 100.0M;
                enrollmentCost -= enrollmentDiscount;

                if (concept.IsTaxed)
                {
                    enrollmentSubTotal = enrollmentDiscount + enrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                    enrollmentIgvAmount = enrollmentCost + enrollmentDiscount - enrollmentSubTotal;
                }

                payments.Add(new Payment
                {
                    Id = Guid.NewGuid(),
                    Description = concept.Description,
                    SubTotal = student.IsExoneratedEnrollment ? 0.00M : enrollmentSubTotal,
                    IgvAmount = student.IsExoneratedEnrollment ? 0.00M : enrollmentIgvAmount,
                    Discount = student.IsExoneratedEnrollment ? 0.00M : enrollmentDiscount,
                    Total = student.IsExoneratedEnrollment ? 0.00M : enrollmentCost,
                    EntityId = Guid.Empty,
                    Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                    UserId = student.UserId,
                    ConceptId = studentConceptId,
                    TermId = term.Id
                });

                foreach (var item in enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT && (!x.Condition.HasValue || x.Condition == student.Condition)))
                {

                    var total = item.Amount;
                    var subtotal = total;
                    var igv = 0.00M;

                    var discount = item.Amount * student.Discount / 100.0M;
                    total -= discount;

                    var isTaxed = item.IsTaxed;
                    var description = item.Description;
                    var conceptId = item.ConceptId;

                    if (enrollmentConcepts.Any(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT
                    && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId))
                    {
                        var conceptReplace = enrollmentConcepts.FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT
                        && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId);

                        total = conceptReplace.Amount;
                        subtotal = total;
                        igv = 0.00M;

                        discount = total * student.Discount / 100.0M;
                        total -= discount;

                        isTaxed = conceptReplace.IsTaxed;
                        description = conceptReplace.Description;
                        conceptId = conceptReplace.ConceptId;
                    }

                    if (isTaxed)
                    {
                        subtotal = discount + total / (1.00M + ConstantHelpers.Treasury.IGV);
                        igv = total + discount - subtotal;
                    }

                    payments.Add(new Payment
                    {
                        Id = Guid.NewGuid(),
                        Description = description,
                        SubTotal = subtotal,
                        IgvAmount = igv,
                        Discount = discount,
                        Total = total,
                        EntityId = Guid.Empty,
                        Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                        UserId = student.UserId,
                        ConceptId = conceptId,
                        TermId = term.Id
                    });
                }
            }

            var paidPayments = await _context.Payments
                .Where(x => x.TermId == term.Id && x.Status == ConstantHelpers.PAYMENT.STATUS.PAID)
                .ToListAsync();

            var newPayments = new List<Payment>();
            foreach (var item in payments)
            {
                var paidPayment = paidPayments.FirstOrDefault(x => x.UserId == item.UserId && x.ConceptId == item.ConceptId && x.Total == item.Total);

                if (paidPayment != null)
                {
                    if (paidPayment.IsBankPayment)
                        paidPayment.WasBankPaymentUsed = true;
                    paidPayment.Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT;
                }
                else
                    newPayments.Add(item);
            }

            await _context.Payments.AddRangeAsync(newPayments);
            await _context.SaveChangesAsync();

            return Ok("Generacion de pagos finalizado");
        }


        [HttpGet("genera-pagos/ingresantes/unica")]
        public async Task<IActionResult> CreateAdmissionUNICAPayments()
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.RelationId == "202301");
            if (term == null)
                return BadRequest("No hay periodo activo");

            var students = await _context.Students
                  .Where(x => x.Status == ConstantHelpers.Student.States.ENTRANT && x.AdmissionTermId == term.Id)
                  .Select(x => new
                  {
                      x.Id,
                      x.UserId,
                      x.CurriculumId,
                      x.Status,
                      AdmissionType = x.AdmissionType.Name
                  }).ToListAsync();

            var regularConcepts = await _context.Concepts
                .Where(x => x.Code == "001" || x.Code == "027" || x.Code == "466")
                .Select(x => new
                {
                    x.Id,
                    x.Description,
                    x.Amount,
                    x.IsTaxed,
                    x.CurrentAccountId
                }).ToListAsync();

            var cepuConcepts = await _context.Concepts
                .Where(x => x.Code == "001" || x.Code == "006" || x.Code == "466")
                .Select(x => new
                {
                    x.Id,
                    x.Description,
                    x.Amount,
                    x.IsTaxed,
                    x.CurrentAccountId
                }).ToListAsync();

            var createdPayments = await _context.Payments
                .Where(x => x.TermId == term.Id)
                .ToListAsync();

            var payments = new List<Payment>();

            foreach (var student in students)
            {
                var studentConcepts = regularConcepts;

                if (student.AdmissionType.Contains("CEPU"))
                    studentConcepts = cepuConcepts;

                foreach (var item in studentConcepts)
                {
                    var total = item.Amount;
                    var subtotal = total;
                    var igv = 0.00M;

                    if (item.IsTaxed)
                    {
                        subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                        igv = total - subtotal;
                    }

                    if (!createdPayments.Any(x => x.ConceptId == item.Id && x.UserId == student.UserId))
                        payments.Add(new Payment
                        {
                            Id = Guid.NewGuid(),
                            Description = item.Description,
                            SubTotal = subtotal,
                            IgvAmount = igv,
                            Discount = 0.00M,
                            Total = total,
                            EntityId = Guid.Empty,
                            Type = ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                            UserId = student.UserId,
                            ConceptId = item.Id,
                            TermId = term.Id,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = "sistema",
                            CurrentAccountId = item.CurrentAccountId
                        });
                }
            }

            await _context.Payments.AddRangeAsync(payments);
            await _context.SaveChangesAsync();

            return Ok("Generacion de pagos finalizado");
        }

        [HttpGet("genera-pagos/cursos-dirigidos")]
        public async Task<IActionResult> CreateDirectedCoursesPayments()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var careers = await _context.Careers
                .Select(x => x.Id)
                .ToListAsync();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            var directedCourseConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.DIRECTED_COURSE_COST_CONCEPT));

            var directedCourseConcept = await _context.Concepts.FindAsync(directedCourseConceptId);
            var directedCourseCost = directedCourseConcept.Amount;
            var directedCourseSubTotal = directedCourseCost;
            var directedCourseIgvAmount = 0.00M;
            if (directedCourseConcept.IsTaxed)
            {
                directedCourseSubTotal = directedCourseCost / (1.00M + ConstantHelpers.Treasury.IGV);
                directedCourseIgvAmount = directedCourseCost - directedCourseSubTotal;
            }

            var directedCourses = await _context.StudentSections
                .Where(x => x.Section.IsDirectedCourse && x.Section.CourseTerm.TermId == term.Id)
                .Select(x => new
                {
                    x.Id,
                    x.Student.UserId,
                    x.Section.CourseTerm.Course.Code
                })
                .ToListAsync();

            var payments = new List<Payment>();

            foreach (var course in directedCourses)
            {
                var payment = new Payment
                {
                    Description = $"{directedCourseConcept.Description} - {course.Code}",
                    SubTotal = directedCourseSubTotal,
                    IgvAmount = directedCourseIgvAmount,
                    Discount = 0.00M,
                    Total = directedCourseCost,
                    EntityId = course.Id,
                    Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                    UserId = course.UserId,
                    ConceptId = directedCourseConceptId,
                    TermId = term.Id
                };

                payments.Add(payment);
            }

            _context.Payments.AddRange(payments);
            await _context.SaveChangesAsync();

            return Ok($"Pagos cursos dirigidos generados en {stopwatch.Elapsed}. Total: {payments.Count}");
        }

        [HttpGet("genera-pagos/actualizar")]
        public async Task<IActionResult> UpdateEnrollmentPayments()
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No hay periodo activo");

            //-------- OBTENER LOS CONCEPTOS ---------------
            var regularConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE));

            var exonerateUnbeatenStudents = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATE_REGULAR_STUDENTS_FROM_PAYMENT));

            var unbeatenConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE));
            if (!exonerateUnbeatenStudents) unbeatenConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_ENROLLMENT_PROCEDURE));

            var unbeatenConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == unbeatenConceptId);
            var unbeatenEnrollmentCost = unbeatenConcept.Amount;
            var unbeatenEnrollmentSubTotal = unbeatenEnrollmentCost;
            var unbeatenEnrollmentIgvAmount = 0.00M;
            if (unbeatenConcept.IsTaxed)
            {
                unbeatenEnrollmentSubTotal = unbeatenEnrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                unbeatenEnrollmentIgvAmount = unbeatenEnrollmentCost - unbeatenEnrollmentSubTotal;
            }

            var disapprovedCourseConcepts = await _context.DisapprovedCourseConcepts.IgnoreQueryFilters().Include(x => x.Concept).ToListAsync();
            var admissionConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.ADMISSION_ENROLLMENT_PROCEDURE));

            var performanceEvaluationConceptId = Guid.Parse(await GetConfigurationValueByKey(ConstantHelpers.Configuration.TeacherManagement.CONCEPT_PERFORMANCE_EVALUATION));
            var performanceEvaluationConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == performanceEvaluationConceptId);
            var concepts = await _context.Concepts.IgnoreQueryFilters().ToListAsync();

            var enrollmentConcepts = await _context.EnrollmentConcepts
               .IgnoreQueryFilters()
               //.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR)
               .Select(x => new
               {
                   x.ConceptId,
                   x.Concept.Description,
                   x.Concept.Amount,
                   x.Concept.IsTaxed,
                   x.Type,
                   x.CareerId,
                   x.AdmissionTypeId,
                   x.Condition,
                   x.ConceptToReplaceId,
               }).ToListAsync();

            var enableExtraPayment = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_ADDITIONAL_PAYMENT_FOR_EXTRA_ACADEMIC_YEARS));
            var extraPaymentConceptId = Guid.Empty;
            var gracePeriod = int.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTRA_ACADEMIC_YEARS_GRACE_PERIOD));

            if (enableExtraPayment)
                extraPaymentConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADDITIONAL_PAYMENT_FOR_EXTRA_ACADEMIC_YEARS_CONCEPT));

            var currentPayments = await _context.Payments
                    .Where(x => x.TermId == term.Id && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
                    .ToListAsync();

            var regularTerm = await _context.Terms
                  .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
                  .OrderByDescending(x => x.Year).ThenByDescending(x => x.Number)
                  .FirstOrDefaultAsync();

            var summerTerm = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && x.IsSummer)
                .OrderByDescending(x => x.Year).ThenByDescending(x => x.Number).FirstOrDefaultAsync();

            var validateSummer = summerTerm.StartDate > regularTerm.StartDate;

            var qryCarrers = _context.Careers.AsNoTracking();
            var careers = await qryCarrers
                .Select(x => new
                {
                    x.Id,
                    x.Code
                }).ToListAsync();

            var academicYearCourses = await _context.AcademicYearCourses
                .Select(x => new
                {
                    x.CurriculumId,
                    x.CourseId,
                    x.AcademicYear,
                    x.Curriculum.CareerId
                }).ToListAsync();

            var studentEvaluations = validateSummer ? await _context.PerformanceEvaluationUsers
                .Where(x => x.TermId == summerTerm.Id && x.FromRole.Name == ConstantHelpers.ROLES.STUDENTS)
                .GroupBy(x => x.FromUserId)
                .Select(x => new
                {
                    x.Key,
                    Count = x.Count()
                })
                .ToListAsync()
                : await _context.PerformanceEvaluationUsers
                .Where(x => x.TermId == regularTerm.Id && x.FromRole.Name == ConstantHelpers.ROLES.STUDENTS)
                .GroupBy(x => x.FromUserId)
                .Select(x => new
                {
                    x.Key,
                    Count = x.Count()
                })
                .ToListAsync();

            var studentTeacherSectionss = validateSummer ? await _context.Students
                .Where(x => x.StudentSections.Any(y => y.Section.CourseTerm.TermId == summerTerm.Id))
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    teachers = x.StudentSections.Where(y => y.Section.CourseTerm.TermId == summerTerm.Id).Select(y => y.Section.TeacherSections.Count).ToList()
                })
                .ToListAsync()
                : await _context.Students
                .Where(x => x.StudentSections.Any(y => y.Section.CourseTerm.TermId == regularTerm.Id))
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    teachers = x.StudentSections.Where(y => y.Section.CourseTerm.TermId == regularTerm.Id).Select(y => y.Section.TeacherSections.Count).ToList()
                })
                .ToListAsync();

            var studentTeachers = studentTeacherSectionss
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    teachers = x.teachers.Sum(y => y)
                }).ToList();

            #region Alumnos exonerados
            var exemptedStudents = new List<Guid>();

            var exemptFirstPlaces = bool.Parse(await GetConfigurationValueByKey(ConstantHelpers.Configuration.Enrollment.EXEMPT_FIRST_PLACES_FROM_PAYMENTS));
            if (exemptFirstPlaces)
            {
                var firstPlaceQuantity = int.Parse(await GetConfigurationValueByKey(ConstantHelpers.Configuration.Enrollment.FIRST_PLACES_QUANTITY));
                var exemptType = byte.Parse(await GetConfigurationValueByKey(ConstantHelpers.Configuration.Enrollment.PAYMENT_EXEMPTION_TYPE));

                var academicSummaries = await _context.AcademicSummaries
                    .Where(x => x.TermId == regularTerm.Id)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.WeightedAverageGrade,
                        x.CareerId,
                        x.Career.FacultyId,
                        x.StudentAcademicYear
                    }).ToListAsync();

                if (exemptType == 1)
                {
                    foreach (var career in careers)
                    {
                        var students = academicSummaries
                            .Where(x => x.CareerId == career.Id)
                            .OrderByDescending(x => x.WeightedAverageGrade)
                            .ToArray();

                        var cont = 0;
                        var lastGrade = -1.0M;
                        var i = 0;

                        while (cont < firstPlaceQuantity && i < students.Count())
                        {
                            exemptedStudents.Add(students[i].StudentId);

                            if (lastGrade != students[i].WeightedAverageGrade)
                            {
                                lastGrade = students[i].WeightedAverageGrade;
                                cont++;
                            }

                            i++;
                        }
                    }
                }
                else if (exemptType == 2)
                {
                    foreach (var career in careers)
                    {
                        var academicYears = academicYearCourses
                            .Where(x => x.CareerId == career.Id)
                            .Select(x => x.AcademicYear)
                            .Distinct()
                            .ToList();

                        foreach (var academicYear in academicYears)
                        {
                            var students = academicSummaries
                                .Where(x => x.CareerId == career.Id && x.StudentAcademicYear == academicYear)
                                .OrderByDescending(x => x.WeightedAverageGrade)
                                .ToArray();

                            var cont = 0;
                            var lastGrade = -1.0M;
                            var i = 0;

                            while (cont < firstPlaceQuantity && i < students.Count())
                            {
                                exemptedStudents.Add(students[i].StudentId);

                                if (lastGrade != students[i].WeightedAverageGrade)
                                {
                                    lastGrade = students[i].WeightedAverageGrade;
                                    cont++;
                                }

                                i++;
                            }
                        }
                    }
                }
                else if (exemptType == 3)
                {
                    var faculties = await _context.Faculties
                        .Select(x => x.Id)
                        .ToListAsync();

                    foreach (var faculty in faculties)
                    {
                        var students = academicSummaries
                            .Where(x => x.FacultyId == faculty)
                            .OrderByDescending(x => x.WeightedAverageGrade)
                            .ToArray();

                        var cont = 0;
                        var lastGrade = -1.0M;
                        var i = 0;

                        while (cont < firstPlaceQuantity && i < students.Count())
                        {
                            exemptedStudents.Add(students[i].StudentId);

                            if (lastGrade != students[i].WeightedAverageGrade)
                            {
                                lastGrade = students[i].WeightedAverageGrade;
                                cont++;
                            }

                            i++;
                        }
                    }
                }
            }
            #endregion


            foreach (var career in careers)
            {
                var payments = new List<Payment>();

                var students = await _context.Students
                    .FilterActiveStudents()
                    .Where(x => x.CareerId == career.Id && x.AcademicSummaries.All(y => y.TermHasFinished))
                    .Select(x => new
                    {
                        x.Id,
                        x.UserId,
                        x.CurriculumId,
                        x.Status,
                        x.CareerId,
                        x.AdmissionTypeId,
                        x.AdmissionType.IsExoneratedEnrollment,
                        AdmissionTypeAbbrev = x.AdmissionType.Abbreviation,
                        x.Condition
                    }).ToListAsync();

                var regularHistories = await _context.AcademicHistories
                         .Where(x => x.Student.CareerId == career.Id && x.TermId == regularTerm.Id && !x.Withdraw)
                         .Select(x => new
                         {
                             x.StudentId,
                             x.CourseId,
                             x.Approved,
                             x.Try,
                             x.TermId,
                             x.Course.Credits,
                             x.Course.Code
                         }).ToListAsync();

                var summaries = await _context.AcademicSummaries
                    .Where(x => x.Student.CareerId == career.Id && !x.Term.IsSummer && !x.WasWithdrawn)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.CurriculumId
                    }).ToListAsync();

                var studentSections = await _context.StudentSections
                    .Where(x => x.Student.CareerId == career.Id && x.Section.CourseTerm.TermId == term.Id)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.SectionId,
                        x.Section.CourseTerm.Course.Credits
                    }).ToListAsync();

                foreach (var student in students)
                {
                    if (student.Status == ConstantHelpers.Student.States.TRANSFER || student.Status == ConstantHelpers.Student.States.ENTRANT)
                    {
                        var studentConceptId = admissionConceptId;

                        var specialConcept = enrollmentConcepts
                            .OrderByDescending(x => x.CareerId)
                            .ThenByDescending(x => x.AdmissionTypeId)
                            .ThenByDescending(x => x.Condition)
                            .FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ENROLLMENT_CONCEPT
                            && (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                            && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                            && (!x.Condition.HasValue || x.Condition == student.Condition));
                        if (specialConcept != null) studentConceptId = specialConcept.ConceptId;

                        var concept = concepts.FirstOrDefault(x => x.Id == studentConceptId);
                        var enrollmentCost = concept.Amount;
                        var enrollmentSubTotal = enrollmentCost;
                        var enrollmentIgvAmount = 0.00M;
                        if (concept.IsTaxed)
                        {
                            enrollmentSubTotal = enrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                            enrollmentIgvAmount = enrollmentCost - enrollmentSubTotal;
                        }

                        if (!currentPayments.Any(x => x.ConceptId == studentConceptId && x.UserId == student.UserId))
                            payments.Add(new Payment
                            {
                                Id = Guid.NewGuid(),
                                Description = concept.Description,
                                SubTotal = student.IsExoneratedEnrollment ? 0.00M : enrollmentSubTotal,
                                IgvAmount = student.IsExoneratedEnrollment ? 0.00M : enrollmentIgvAmount,
                                Discount = 0.00M,
                                Total = student.IsExoneratedEnrollment ? 0.00M : enrollmentCost,
                                EntityId = Guid.Empty,
                                Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                UserId = student.UserId,
                                ConceptId = studentConceptId,
                                TermId = term.Id
                            });

                        //GENERAR CONCEPTO REGULAR
                        foreach (var item in enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT
                        && (!x.Condition.HasValue || x.Condition == student.Condition)))
                        {
                            var total = item.Amount;
                            var subtotal = total;
                            var igv = 0.00M;

                            var isTaxed = item.IsTaxed;
                            var description = item.Description;
                            var conceptId = item.ConceptId;

                            if (enrollmentConcepts.Any(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT
                            && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId))
                            {
                                var conceptReplace = enrollmentConcepts.FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT
                                && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId);

                                total = conceptReplace.Amount;
                                subtotal = total;
                                igv = 0.00M;

                                isTaxed = conceptReplace.IsTaxed;
                                description = conceptReplace.Description;
                                conceptId = conceptReplace.ConceptId;
                            }

                            if (isTaxed)
                            {
                                subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                                igv = total - subtotal;
                            }

                            if (!currentPayments.Any(x => x.ConceptId == conceptId && x.UserId == student.UserId))
                                payments.Add(new Payment
                                {
                                    Id = Guid.NewGuid(),
                                    Description = description,
                                    SubTotal = subtotal,
                                    IgvAmount = igv,
                                    Discount = 0.00M,
                                    Total = total,
                                    EntityId = Guid.Empty,
                                    Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                    UserId = student.UserId,
                                    ConceptId = conceptId,
                                    TermId = term.Id
                                });
                        }
                    }
                    else
                    {
                        var createRegularConcept = true;

                        var isExempted = exemptedStudents.Contains(student.Id);

                        var academicHistories = regularHistories
                            .Where(x => x.StudentId == student.Id && x.TermId == regularTerm.Id)
                            .ToList();

                        var curriculumCourses = academicYearCourses
                            .Where(x => x.CurriculumId == student.CurriculumId)
                            .Select(x => x.CourseId)
                            .ToHashSet();

                        var regularDisapprovedCourses = academicHistories
                            .Where(x => curriculumCourses.Contains(x.CourseId) && !x.Approved)
                            .ToList();

                        if (validateSummer)
                        {
                            var summerCourses = await _context.AcademicHistories
                                .Where(x => x.StudentId == student.Id && x.TermId == summerTerm.Id && !x.Withdraw)
                                .Select(x => new
                                {
                                    x.StudentId,
                                    x.CourseId,
                                    x.Approved,
                                    x.Try,
                                    x.TermId,
                                    x.Course.Credits,
                                    x.Course.Code
                                })
                                .ToListAsync();

                            var summerDisapprovedCourses = summerCourses
                                .Where(x => curriculumCourses.Contains(x.CourseId) && !x.Approved)
                                .ToList();

                            if (summerDisapprovedCourses.Any())
                            {
                                createRegularConcept = true;

                                foreach (var item in summerDisapprovedCourses.Where(x => x.StudentId == student.Id).ToList())
                                {
                                    var concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Try + 1 && x.AdmissionTypeId == student.AdmissionTypeId);
                                    if (concept == null)
                                        concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Try + 1 && !x.AdmissionTypeId.HasValue);
                                    if (concept == null) continue;

                                    var total = isExempted ? 0.00M : concept.IsCostPerCredit ? item.Credits * concept.Concept.Amount : concept.Concept.Amount;
                                    var subtotal = total;
                                    var igv = 0.00M;
                                    if (concept.Concept.IsTaxed)
                                    {
                                        subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                                        igv = total - subtotal;
                                    }

                                    if (!currentPayments.Any(x => x.ConceptId == concept.Concept.Id && x.UserId == student.UserId && x.EntityId == item.CourseId))
                                        payments.Add(new Payment
                                        {
                                            Id = Guid.NewGuid(),
                                            Description = concept.Concept.Description,
                                            SubTotal = subtotal,
                                            IgvAmount = igv,
                                            Discount = 0.00M,
                                            Total = total,
                                            EntityId = item.CourseId,
                                            Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                            UserId = student.UserId,
                                            ConceptId = concept.Concept.Id,
                                            TermId = term.Id
                                        });
                                }
                            }

                            regularDisapprovedCourses = regularDisapprovedCourses
                                .Where(x => !summerCourses.Any(y => y.CourseId == x.CourseId))
                                .ToList();
                        }

                        if (regularDisapprovedCourses.Any())
                        {
                            createRegularConcept = true;

                            foreach (var item in regularDisapprovedCourses.Where(x => x.StudentId == student.Id).ToList())
                            {
                                var concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Try + 1 && x.AdmissionTypeId == student.AdmissionTypeId);
                                if (concept == null)
                                    concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Try + 1 && !x.AdmissionTypeId.HasValue);
                                if (concept == null) continue;

                                var total = isExempted ? 0.00M : concept.IsCostPerCredit ? item.Credits * concept.Concept.Amount : concept.Concept.Amount;
                                var subtotal = total;
                                var igv = 0.00M;
                                if (concept.Concept.IsTaxed)
                                {
                                    subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                                    igv = total - subtotal;
                                }

                                if (!currentPayments.Any(x => x.ConceptId == concept.Concept.Id && x.UserId == student.UserId && x.EntityId == item.CourseId))
                                    payments.Add(new Payment
                                    {
                                        Id = Guid.NewGuid(),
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
                                    });
                            }
                        }

                        if (createRegularConcept)
                        {
                            if (student.Status == ConstantHelpers.Student.States.UNBEATEN || student.Status == ConstantHelpers.Student.States.HIGH_PERFORMANCE)
                            {
                                if (!exonerateUnbeatenStudents)
                                {
                                    var studentConceptId = unbeatenConceptId;

                                    var specialConcept = enrollmentConcepts
                                        .OrderByDescending(x => x.CareerId)
                                        .ThenByDescending(x => x.AdmissionTypeId)
                                        .ThenByDescending(x => x.Condition)
                                        .FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.UNBEATEN_ENROLLMENT_CONCEPT
                                        && (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                                        && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                                        && (!x.Condition.HasValue || x.Condition == student.Condition));

                                    if (specialConcept != null) studentConceptId = specialConcept.ConceptId;

                                    var concept = concepts.FirstOrDefault(x => x.Id == studentConceptId);
                                    var enrollmentCost = concept.Amount;
                                    var enrollmentSubTotal = enrollmentCost;
                                    var enrollmentIgvAmount = 0.00M;
                                    if (concept.IsTaxed)
                                    {
                                        enrollmentSubTotal = enrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                                        enrollmentIgvAmount = enrollmentCost - enrollmentSubTotal;
                                    }

                                    if (!currentPayments.Any(x => x.ConceptId == studentConceptId && x.UserId == student.UserId))
                                        //if (enrollmentFees.Any(x => x.AdmissionTypeId == student.AdmissionTypeId) && !isExempted && !student.IsExoneratedEnrollment)
                                        //    enrollmentFeeStudents.Add(new StudentEnrollmentFee
                                        //    {
                                        //        Amount = enrollmentCost,
                                        //        ConceptId = studentConceptId,
                                        //        StudentId = student.Id,
                                        //        TermId = term.Id
                                        //    });
                                        //else
                                        payments.Add(new Payment
                                        {
                                            Id = Guid.NewGuid(),
                                            Description = concept.Description,
                                            SubTotal = isExempted || student.IsExoneratedEnrollment ? 0.00M : enrollmentSubTotal,
                                            IgvAmount = isExempted || student.IsExoneratedEnrollment ? 0.00M : enrollmentIgvAmount,
                                            Discount = 0.00M,
                                            Total = isExempted || student.IsExoneratedEnrollment ? 0.00M : enrollmentCost,
                                            EntityId = Guid.Empty,
                                            Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                            UserId = student.UserId,
                                            ConceptId = studentConceptId,
                                            TermId = term.Id
                                        });
                                }
                            }
                            else
                            {
                                var studentConceptId = regularConceptId;

                                var specialConcept = enrollmentConcepts
                                    .OrderByDescending(x => x.CareerId)
                                    .ThenByDescending(x => x.AdmissionTypeId)
                                    .ThenByDescending(x => x.Condition)
                                    .FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ENROLLMENT_CONCEPT
                                    && (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                                    && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                                    && (!x.Condition.HasValue || x.Condition == student.Condition));

                                if (specialConcept != null) studentConceptId = specialConcept.ConceptId;

                                var concept = concepts.FirstOrDefault(x => x.Id == studentConceptId);
                                var enrollmentCost = concept.Amount;
                                var enrollmentSubTotal = enrollmentCost;
                                var enrollmentIgvAmount = 0.00M;
                                if (concept.IsTaxed)
                                {
                                    enrollmentSubTotal = enrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                                    enrollmentIgvAmount = enrollmentCost - enrollmentSubTotal;
                                }

                                if (!currentPayments.Any(x => x.ConceptId == studentConceptId && x.UserId == student.UserId))
                                    //if (enrollmentFees.Any(x => x.AdmissionTypeId == student.AdmissionTypeId) && !isExempted && !student.IsExoneratedEnrollment)
                                    //    enrollmentFeeStudents.Add(new StudentEnrollmentFee
                                    //    {
                                    //        Amount = enrollmentCost,
                                    //        ConceptId = studentConceptId,
                                    //        StudentId = student.Id,
                                    //        TermId = term.Id
                                    //    });
                                    //else
                                    payments.Add(new Payment
                                    {
                                        Id = Guid.NewGuid(),
                                        Description = concept.Description,
                                        SubTotal = isExempted || student.IsExoneratedEnrollment ? 0.00M : enrollmentSubTotal,
                                        IgvAmount = isExempted || student.IsExoneratedEnrollment ? 0.00M : enrollmentIgvAmount,
                                        Discount = 0.00M,
                                        Total = isExempted || student.IsExoneratedEnrollment ? 0.00M : enrollmentCost,
                                        EntityId = Guid.Empty,
                                        Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                        UserId = student.UserId,
                                        ConceptId = studentConceptId,
                                        TermId = term.Id
                                    });
                            }
                        }

                        //GENERAR CONCEPTO REGULAR
                        foreach (var item in enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT
                        && (!x.Condition.HasValue || x.Condition == student.Condition)))
                        {
                            var total = isExempted ? 0.00M : item.Amount;
                            var subtotal = total;
                            var igv = 0.00M;

                            var isTaxed = item.IsTaxed;
                            var description = item.Description;
                            var conceptId = item.ConceptId;

                            if (enrollmentConcepts.Any(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT_REPLACEMENT
                            && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId))
                            {
                                var conceptReplace = enrollmentConcepts.FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT_REPLACEMENT
                                && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId);

                                total = isExempted ? 0.00M : conceptReplace.Amount;
                                subtotal = total;
                                igv = 0.00M;

                                isTaxed = conceptReplace.IsTaxed;
                                description = conceptReplace.Description;
                                conceptId = conceptReplace.ConceptId;
                            }

                            if (isTaxed)
                            {
                                subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                                igv = total - subtotal;
                            }

                            if (!currentPayments.Any(x => x.ConceptId == conceptId && x.UserId == student.UserId))
                                payments.Add(new Payment
                                {
                                    Id = Guid.NewGuid(),
                                    Description = description,
                                    SubTotal = subtotal,
                                    IgvAmount = igv,
                                    Discount = 0.00M,
                                    Total = total,
                                    EntityId = Guid.Empty,
                                    Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                    UserId = student.UserId,
                                    ConceptId = conceptId,
                                    TermId = term.Id
                                });
                        }

                        if (enableExtraPayment)
                        {
                            var academicYearsEnrolled = summaries.Where(x => x.StudentId == student.Id && x.CurriculumId == student.CurriculumId).Count();
                            var curriculumAcademicYears = academicYearCourses.Where(x => x.CurriculumId == student.CurriculumId).OrderByDescending(x => x.AcademicYear).Select(x => x.AcademicYear).FirstOrDefault();
                            if (academicYearsEnrolled + 1 > curriculumAcademicYears + gracePeriod)
                            {
                                var studentExtraPaymentConceptId = extraPaymentConceptId;
                                var extraEnrollmentConcepts = enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.EXTRA_ENROLLMENT_CONCEPT).ToList();
                                var extraConcept = extraEnrollmentConcepts
                                    .OrderByDescending(x => x.CareerId)
                                    .ThenByDescending(x => x.AdmissionTypeId)
                                    .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                                    && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId));
                                if (extraConcept != null) studentExtraPaymentConceptId = extraConcept.ConceptId;

                                var extraPaymentConcept = concepts.FirstOrDefault(x => x.Id == studentExtraPaymentConceptId);
                                var extraPaymentConceptCost = extraPaymentConcept.Amount;

                                var extraPaymentConceptSubTotal = extraPaymentConceptCost;
                                var extraPaymentConceptIgvAmount = 0.00M;

                                if (extraPaymentConcept.IsTaxed)
                                {
                                    extraPaymentConceptSubTotal = extraPaymentConceptCost / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                                    extraPaymentConceptIgvAmount = extraPaymentConceptCost - extraPaymentConceptSubTotal;
                                }

                                if (!currentPayments.Any(x => x.ConceptId == studentExtraPaymentConceptId && x.UserId == student.UserId))
                                    payments.Add(new Payment
                                    {
                                        Id = Guid.NewGuid(),
                                        Description = extraPaymentConcept.Description,
                                        SubTotal = extraPaymentConceptSubTotal,
                                        IgvAmount = extraPaymentConceptIgvAmount,
                                        Discount = 0.00M,
                                        Total = extraPaymentConceptCost,
                                        EntityId = Guid.Empty,
                                        Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                        UserId = student.UserId,
                                        ConceptId = studentExtraPaymentConceptId,
                                        TermId = term.Id,
                                        CurrentAccountId = extraPaymentConcept.CurrentAccountId
                                    });
                            }
                        }
                    }
                }

                //await _context.StudentEnrollmentFees.AddRangeAsync(enrollmentFeeStudents);
                await _context.Payments.AddRangeAsync(payments);
                await _context.SaveChangesAsync();
            }

            return Ok("Generacion de pagos finalizado");
        }

        [HttpGet("genera-pagos/matricula-especial")]
        public async Task<IActionResult> CreateSpecialEnrollmentPayments()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var careers = await _context.Careers
                .Select(x => x.Id)
                .ToListAsync();

            var term = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .FirstOrDefaultAsync();

            var currentPayments = await _context.Payments
                .Where(x => x.TermId == term.Id && x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT)
                .Select(x => x.UserId)
                .ToListAsync();

            var terms = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
                .ToListAsync();
            var regularTerm = terms.OrderByDescending(x => x.Year).ThenByDescending(x => x.Number).FirstOrDefault();

            var statusHash = new HashSet<int>()
                {
                    ConstantHelpers.Student.States.RESERVED,
                    ConstantHelpers.Student.States.SANCTIONED,
                    ConstantHelpers.Student.States.DESERTION,
                    ConstantHelpers.Student.States.NONPRESENTED,
                    ConstantHelpers.Student.States.NOENROLLMENT,
                    ConstantHelpers.Student.States.EXPELLED,
                };

            var disapprovedCourseConcepts = await _context.DisapprovedCourseConcepts
             .Include(x => x.Concept)
             .ToListAsync();

            #region pago reingreso
            var reentryConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.REENTRY_COST_CONCEPT)); ;
            var reentryConcept = await _context.Concepts.FindAsync(reentryConceptId);

            var regularConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE)); ;
            //var regularConcept = await _context.Concepts.FindAsync(regularConceptId);
            //var regularEnrollmentCost = regularConcept.Amount;
            //var regularEnrollmentSubTotal = regularEnrollmentCost;
            //var regularEnrollmentIgvAmount = 0.00M;
            //if (regularConcept.IsTaxed)
            //{
            //    regularEnrollmentSubTotal = regularEnrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
            //    regularEnrollmentIgvAmount = regularEnrollmentCost - regularEnrollmentSubTotal;
            //}

            var concepts = await _context.Concepts.IgnoreQueryFilters().ToListAsync();

            var enrollmentConcepts = await _context.EnrollmentConcepts
               .IgnoreQueryFilters()
               //.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR)
               .Select(x => new
               {
                   x.ConceptId,
                   x.Concept.Description,
                   x.Concept.Amount,
                   x.Concept.IsTaxed,
                   x.Type,
                   x.CareerId,
                   x.AdmissionTypeId,
                   x.Condition
               }).ToListAsync();

            var regularPayments = await _context.Payments
                .Where(x => x.ConceptId == regularConceptId)
                .ToListAsync();

            foreach (var career in careers)
            {
                var students = await _context.Students
                    .Where(x => x.CareerId == career && statusHash.Contains(x.Status)
                    //&& !x.AcademicSummaries.Any(y => y.TermId == regularTerm.Id))
                    && x.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id))
                    .Select(x => new
                    {
                        x.Id,
                        x.UserId,
                        x.User.UserName,
                        x.CareerId,
                        x.AdmissionTypeId,
                        x.Condition
                    }).ToListAsync();

                var allAcademicHistories = await _context.AcademicHistories
                       .Where(x => x.Student.CareerId == career && !x.Withdraw)
                       .Select(x => new
                       {
                           x.StudentId,
                           x.CourseId,
                           x.Course.Credits,
                           termYear = x.Term.Year,
                           termNumber = x.Term.Number,
                           x.Approved,
                           x.Term.StartDate,
                           x.Try,
                           x.Course.Code,
                           x.TermId,
                           x.Validated,
                           termName = x.Term.Name
                       }).ToListAsync();

                var enrollmentTurns = await _context.EnrollmentTurns
                    .Where(x => x.Student.CareerId == career)
                    .Select(x => x.StudentId)
                    .ToListAsync();

                var payments = new List<Payment>();
                //var enrollmentFeeStudents = new List<StudentEnrollmentFee>();

                var enrollmentReservations = await _context.EnrollmentReservations
                    .Select(x => new
                    {
                        x.StudentId,
                        termYear = x.Term.Year,
                        termNumber = x.Term.Number,
                        x.Term.StartDate,
                        x.TermId
                    }).ToListAsync();

                //var enrollmentFees = await _context.EnrollmentFees.Where(x => x.TermId == term.Id).ToListAsync();

                foreach (var student in students)
                {
                    if (!enrollmentTurns.Contains(student.Id)) continue;
                    if (currentPayments.Contains(student.UserId)) continue;

                    var academicHistories = allAcademicHistories.Where(x => x.StudentId == student.Id).ToList();
                    var allSummaries = academicHistories
                           .Where(x => !x.Validated && (x.termNumber == "1" || x.termNumber == "2"))
                           .GroupBy(x => new { x.termYear, x.termNumber, x.StartDate, x.termName })
                           .Select(x => new
                           {
                               Year = x.Key.termYear,
                               Number = x.Key.termNumber,
                               x.Key.termName,
                               x.Key.StartDate,
                               Courses = x.ToList()
                           }).ToList();

                    var lastSummary = allSummaries.OrderBy(x => x.Year).ThenBy(x => x.Number).ThenBy(x => x.StartDate).LastOrDefault();
                    var createRegularConcept = false;

                    if (lastSummary != null && lastSummary.termName != regularTerm.Name)
                    {
                        var calculateAcademicYears = terms.Where(x => lastSummary.StartDate < x.StartDate && x.StartDate < term.StartDate).Count();

                        var reservations = enrollmentReservations
                            .Where(x => x.StudentId == student.Id)
                            .ToList();

                        if (reservations.Any())
                        {
                            var lastReservation = reservations.OrderBy(x => x.StartDate).Last();
                            if (lastSummary.StartDate < lastReservation.StartDate)
                                calculateAcademicYears = terms.Where(x => lastReservation.StartDate < x.StartDate && x.StartDate < term.StartDate).Count();
                        }

                        if (lastSummary.Courses.Any(x => x.Try >= 3)) calculateAcademicYears -= 1;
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
                                Id = Guid.NewGuid(),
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
                        foreach (var item in disapprovedCourses)
                        {
                            var lastTry = academicHistories
                                  .Where(x => x.CourseId == item.CourseId)
                                  .OrderBy(x => x.Try)
                                  .Select(x => x.Try)
                                  .Last();

                            var concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == lastTry + 1 && x.AdmissionTypeId == student.AdmissionTypeId);
                            if (concept == null)
                                concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == lastTry + 1);
                            if (concept == null) continue;

                            var total = concept.IsCostPerCredit ? item.Credits * concept.Concept.Amount : concept.Concept.Amount;
                            var subtotal = total;
                            var igv = 0.00M;
                            if (concept.Concept.IsTaxed)
                            {
                                subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                                igv = total - subtotal;
                            }

                            payments.Add(new Payment
                            {
                                Id = Guid.NewGuid(),
                                Description = $"{concept.Concept.Description} - {item.Code}",
                                SubTotal = subtotal,
                                IgvAmount = igv,
                                Discount = 0.00M,
                                Total = total,
                                EntityId = item.CourseId,
                                Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                UserId = student.UserId,
                                ConceptId = concept.Concept.Id,
                                TermId = term.Id
                            });
                            createRegularConcept = true;

                        }
                    }
                    else if (enrollmentReservations.Where(x => x.StudentId == student.Id).Any())
                    {
                        var lastReservation = enrollmentReservations.Where(x => x.StudentId == student.Id).OrderBy(x => x.StartDate).Last();
                        var calculateAcademicYears = terms.Where(x => lastReservation.StartDate < x.StartDate && x.StartDate < term.StartDate).Count();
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
                                Id = Guid.NewGuid(),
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
                    }

                    if (createRegularConcept && !regularPayments.Any(x => x.UserId == student.UserId))
                    {
                        var studentConceptId = regularConceptId;

                        var specialConcept = enrollmentConcepts
                            .OrderByDescending(x => x.CareerId)
                            .ThenByDescending(x => x.AdmissionTypeId)
                            .ThenByDescending(x => x.Condition)
                            .FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ENROLLMENT_CONCEPT
                            && (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                            && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                            && (!x.Condition.HasValue || x.Condition == student.Condition));

                        if (specialConcept != null) studentConceptId = specialConcept.ConceptId;

                        var concept = concepts.FirstOrDefault(x => x.Id == studentConceptId);
                        var enrollmentCost = concept.Amount;
                        var enrollmentSubTotal = enrollmentCost;
                        var enrollmentIgvAmount = 0.00M;
                        if (concept.IsTaxed)
                        {
                            enrollmentSubTotal = enrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                            enrollmentIgvAmount = enrollmentCost - enrollmentSubTotal;
                        }

                        //if (enrollmentFees.Any(x => x.AdmissionTypeId == student.AdmissionTypeId))
                        //    enrollmentFeeStudents.Add(new StudentEnrollmentFee
                        //    {
                        //        Amount = enrollmentCost,
                        //        ConceptId = studentConceptId,
                        //        StudentId = student.Id,
                        //        TermId = term.Id
                        //    });
                        //else
                        {
                            var payment = new Payment
                            {
                                Id = Guid.NewGuid(),
                                Description = concept.Description,
                                SubTotal = enrollmentSubTotal,
                                IgvAmount = enrollmentIgvAmount,
                                Discount = 0.00M,
                                Total = enrollmentCost,
                                EntityId = Guid.Empty,
                                Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                UserId = student.UserId,
                                ConceptId = studentConceptId,
                                TermId = term.Id
                            };
                            payments.Add(payment);
                        }
                    }

                    //await _context.StudentEnrollmentFees.AddRangeAsync(enrollmentFeeStudents);
                    await _context.Payments.AddRangeAsync(payments);
                    await _context.SaveChangesAsync();
                }
            }
            #endregion

            return Ok($"Pagos generados en {stopwatch.Elapsed}");
        }

        [HttpGet("genera-pagos/matricula-especial/unamad")]
        public async Task<IActionResult> CreateSpecialEnrollmentPaymentsUNAMAD()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var careers = await _context.Careers
                .Select(x => x.Id)
                .ToListAsync();

            var term = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .FirstOrDefaultAsync();

            var paidPayments = await _context.Payments
                .Where(x => x.TermId == term.Id && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT || x.IsBankPayment) && x.Status == ConstantHelpers.PAYMENT.STATUS.PAID/* && !x.WasBankPaymentUsed*/)
                .ToListAsync();

            var terms = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
                .ToListAsync();
            var regularTerm = terms.OrderByDescending(x => x.Year).ThenByDescending(x => x.Number).FirstOrDefault();

            var admissionConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.ADMISSION_ENROLLMENT_PROCEDURE));
            var admissionConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == admissionConceptId);
            var admissionEnrollmentCost = admissionConcept.Amount;
            var admissionEnrollmentSubTotal = admissionEnrollmentCost;
            var admissionEnrollmentIgvAmount = 0.00M;
            if (admissionConcept.IsTaxed)
            {
                admissionEnrollmentSubTotal = admissionEnrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                admissionEnrollmentIgvAmount = admissionEnrollmentCost - admissionEnrollmentSubTotal;
            }

            var regularConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE)); ;
            var regularConcept = await _context.Concepts.FindAsync(regularConceptId);
            var regularEnrollmentCost = regularConcept.Amount;
            var regularEnrollmentSubTotal = regularEnrollmentCost;
            var regularEnrollmentIgvAmount = 0.00M;
            if (regularConcept.IsTaxed)
            {
                regularEnrollmentSubTotal = regularEnrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                regularEnrollmentIgvAmount = regularEnrollmentCost - regularEnrollmentSubTotal;
            }

            var exonerateUnbeatenStudents = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATE_REGULAR_STUDENTS_FROM_PAYMENT));
            var unbeatenConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE));
            if (!exonerateUnbeatenStudents) unbeatenConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_ENROLLMENT_PROCEDURE));

            var unbeatenConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == unbeatenConceptId);
            var unbeatenEnrollmentCost = unbeatenConcept.Amount;
            var unbeatenEnrollmentSubTotal = unbeatenEnrollmentCost;
            var unbeatenEnrollmentIgvAmount = 0.00M;
            if (unbeatenConcept.IsTaxed)
            {
                unbeatenEnrollmentSubTotal = unbeatenEnrollmentCost / (1.00M + ConstantHelpers.Treasury.IGV);
                unbeatenEnrollmentIgvAmount = unbeatenEnrollmentCost - unbeatenEnrollmentSubTotal;
            }

            var disapprovedCourseConcepts = await _context.DisapprovedCourseConcepts
                .Include(x => x.Concept)
                .ToListAsync();

            var enrollmentConcepts = await _context.EnrollmentConcepts
               .IgnoreQueryFilters()
               .Select(x => new
               {
                   x.ConceptId,
                   x.Concept.Description,
                   x.Concept.Amount,
                   x.Concept.IsTaxed,
                   x.Type,
                   x.Concept.CurrentAccountId,
                   x.CareerId,
                   x.AdmissionTypeId,
                   x.Condition,
                   x.ConceptToReplaceId
               }).ToListAsync();

            var extemporaneousEnrollmentModality = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_MODALITY));
            var extemporaneousConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_SURCHARGE_PROCEDURE));

            var concepts = await _context.Concepts
                .Select(x => new
                {
                    x.Id,
                    x.Description,
                    x.Amount,
                    x.IsTaxed,
                    x.CurrentAccountId
                }).ToListAsync();

            #region pago reingreso

            foreach (var career in careers)
            {
                var students = await _context.Students
                    .Where(x => x.CareerId == career
                    && !x.StudentSections.Any(y => y.Section.CourseTerm.TermId == regularTerm.Id)
                    && x.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id))
                    .ToListAsync();

                var allAcademicHistories = await _context.AcademicHistories
                       .Where(x => x.Student.CareerId == career && !x.Withdraw)
                       .Select(x => new
                       {
                           x.StudentId,
                           x.CourseId,
                           x.Course.Credits,
                           termYear = x.Term.Year,
                           termNumber = x.Term.Number,
                           x.Approved,
                           x.Term.StartDate,
                           x.Try,
                           x.Course.Code,
                           x.TermId,
                           x.Validated,
                           termName = x.Term.Name
                       }).ToListAsync();

                var summaries = await _context.AcademicSummaries
                    .Where(x => x.Student.CareerId == career)
                    .Select(x => new
                    {
                        x.Id,
                        x.StudentId,
                        x.StudentStatus,
                        x.TermId
                    }).ToListAsync();

                var studentSections = await _context.StudentSections
                    .Where(x => x.Student.CareerId == career && x.Section.CourseTerm.TermId == term.Id)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.SectionId,
                        x.CreatedAt
                    }).ToListAsync();

                var adminEnrollments = await _context.AdminEnrollments
                    .Where(x => x.Student.CareerId == career && x.TermId == term.Id)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.CreatedAt
                    }).ToListAsync();

                var payments = new List<Payment>();

                foreach (var student in students)
                {
                    var currentPayments = await _context.Payments
                        .Where(x => x.UserId == student.UserId && x.TermId == term.Id && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT) && x.Status == ConstantHelpers.PAYMENT.STATUS.PENDING)
                        .ToListAsync();
                    _context.Payments.RemoveRange(currentPayments);

                    if (student.Status == ConstantHelpers.Student.States.TRANSFER || student.Status == ConstantHelpers.Student.States.ENTRANT)
                    {
                        if (!paidPayments.Any(x => x.ConceptId == admissionConceptId && x.UserId == student.UserId && x.Total == admissionEnrollmentCost))
                            payments.Add(new Payment
                            {
                                Id = Guid.NewGuid(),
                                Description = admissionConcept.Description,
                                SubTotal = admissionEnrollmentSubTotal,
                                IgvAmount = admissionEnrollmentIgvAmount,
                                Discount = 0.00M,
                                Total = admissionEnrollmentCost,
                                EntityId = Guid.Empty,
                                Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                UserId = student.UserId,
                                ConceptId = admissionConceptId,
                                TermId = term.Id,
                                CurrentAccountId = admissionConcept.CurrentAccountId

                            });
                        else
                        {
                            var paidPayment = paidPayments.FirstOrDefault(x => x.ConceptId == admissionConceptId && x.UserId == student.UserId);
                            if (paidPayment.IsBankPayment) paidPayment.WasBankPaymentUsed = true;
                            paidPayment.Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT;
                        }

                        //GENERAR CONCEPTO REGULAR
                        foreach (var item in enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT
                        && (!x.Condition.HasValue || x.Condition == student.Condition)))
                        {
                            var total = item.Amount;
                            var subtotal = total;
                            var igv = 0.00M;

                            var isTaxed = item.IsTaxed;
                            var description = item.Description;
                            var conceptId = item.ConceptId;
                            var currentAccountId = item.CurrentAccountId;

                            if (enrollmentConcepts.Any(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT
                            && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId))
                            {
                                var conceptReplace = enrollmentConcepts.FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT
                                && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId);

                                total = conceptReplace.Amount;
                                subtotal = total;
                                igv = 0.00M;

                                isTaxed = conceptReplace.IsTaxed;
                                description = conceptReplace.Description;
                                conceptId = conceptReplace.ConceptId;
                                currentAccountId = conceptReplace.CurrentAccountId;
                            }

                            if (isTaxed)
                            {
                                subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                                igv = total - subtotal;
                            }

                            if (!paidPayments.Any(x => x.ConceptId == conceptId && x.UserId == student.UserId && x.Total == total))
                                payments.Add(new Payment
                                {
                                    Id = Guid.NewGuid(),
                                    Description = description,
                                    SubTotal = subtotal,
                                    IgvAmount = igv,
                                    Discount = 0.00M,
                                    Total = total,
                                    EntityId = Guid.Empty,
                                    Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                    UserId = student.UserId,
                                    ConceptId = conceptId,
                                    TermId = term.Id,
                                    CurrentAccountId = currentAccountId
                                });
                            else
                            {
                                var paidPayment = paidPayments.FirstOrDefault(x => x.ConceptId == conceptId && x.UserId == student.UserId && x.Total == total);
                                if (paidPayment.IsBankPayment) paidPayment.WasBankPaymentUsed = true;
                                paidPayment.Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT;
                            }
                        }
                    }
                    else
                    {
                        var enrollmentDate = studentSections.Where(x => x.StudentId == student.Id && x.CreatedAt.HasValue).OrderBy(x => x.CreatedAt).Select(x => x.CreatedAt.Value).FirstOrDefault();
                        var isExtemporaneous = term.ComplementaryEnrollmentStartDate <= enrollmentDate;

                        var academicHistories = allAcademicHistories.Where(x => x.StudentId == student.Id).ToList();
                        var allSummaries = academicHistories
                               .Where(x => !x.Validated && (x.termNumber == "1" || x.termNumber == "2"))
                               .GroupBy(x => new { x.TermId, x.termYear, x.termNumber, x.StartDate, x.termName })
                               .Select(x => new
                               {
                                   x.Key.TermId,
                                   Year = x.Key.termYear,
                                   Number = x.Key.termNumber,
                                   x.Key.termName,
                                   x.Key.StartDate,
                                   Courses = x.ToList()
                               }).ToList();

                        var lastSummary = allSummaries.OrderBy(x => x.Year).ThenBy(x => x.Number).LastOrDefault();
                        var createRegularConcept = true;

                        if (lastSummary != null)
                        {
                            var disapprovedCourses = lastSummary.Courses.Where(x => !academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).ToList();

                            if (disapprovedCourses.Any())
                            {
                                    foreach (var item in disapprovedCourses.Where(x => x.StudentId == student.Id).ToList())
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

                                        if (!paidPayments.Any(x => x.ConceptId == concept.Concept.Id && x.UserId == student.UserId))
                                            payments.Add(new Payment
                                            {
                                                Id = Guid.NewGuid(),
                                                Description = concept.Concept.Description,
                                                SubTotal = subtotal,
                                                IgvAmount = igv,
                                                Discount = 0.00M,
                                                Total = total,
                                                EntityId = item.CourseId,
                                                Type = isExtemporaneous ? ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT : ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                                UserId = student.UserId,
                                                ConceptId = concept.Concept.Id,
                                                TermId = term.Id,
                                                CurrentAccountId = concept.Concept.CurrentAccountId
                                            });
                                        else
                                        {
                                            var paidPayment = paidPayments.FirstOrDefault(x => x.ConceptId == concept.Concept.Id && x.UserId == student.UserId);
                                            if (paidPayment.IsBankPayment)
                                                paidPayment.WasBankPaymentUsed = true;
                                            paidPayment.Type = isExtemporaneous ? ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT : ConstantHelpers.PAYMENT.TYPES.ENROLLMENT;
                                        }
                                    }
                            }
                        }

                        if (lastSummary != null && summaries.Any(x => x.StudentId == student.Id && x.TermId == lastSummary.TermId))
                        {
                            var summary = summaries.FirstOrDefault(x => x.StudentId == student.Id && x.TermId == lastSummary.TermId);

                            if (summary.StudentStatus == ConstantHelpers.Student.States.UNBEATEN || summary.StudentStatus == ConstantHelpers.Student.States.HIGH_PERFORMANCE || summary.StudentStatus == ConstantHelpers.Student.States.REGULAR)
                            {
                                if (lastSummary.Courses.All(x => academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)))
                                    student.Status = summary.StudentStatus;
                                else
                                    student.Status = ConstantHelpers.Student.States.IRREGULAR;
                            }
                            else student.Status = summary.StudentStatus;
                        }
                        else if (student.Status != ConstantHelpers.Student.States.TRANSFER && student.Status != ConstantHelpers.Student.States.ENTRANT)
                            student.Status = ConstantHelpers.Student.States.IRREGULAR;

                        if (isExtemporaneous)
                        {
                            //Se reempllaza al pago regular por lo que ya no se creará
                            if (extemporaneousEnrollmentModality == 2)
                                createRegularConcept = false;

                            var studentExtemporaneousConceptId = extemporaneousConceptId;

                            var enrollmentConcept = enrollmentConcepts
                                .OrderByDescending(x => x.CareerId)
                                .ThenByDescending(x => x.AdmissionTypeId)
                                .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                                && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                            && x.Type == ConstantHelpers.EnrollmentConcept.Type.EXTEMPORANEOUS_ENROLLMENT_CONCEPT);
                            if (enrollmentConcept != null) studentExtemporaneousConceptId = enrollmentConcept.ConceptId;

                            var extemporaneousConcept = concepts.FirstOrDefault(x => x.Id == studentExtemporaneousConceptId);
                            var extemporaneousConceptTotal = extemporaneousConcept.Amount;
                            var extemporaneousConceptSubtotal = extemporaneousConceptTotal;
                            var extemporaneousConceptIgv = 0.00M;
                            if (extemporaneousConcept.IsTaxed)
                            {
                                extemporaneousConceptSubtotal = extemporaneousConceptTotal / (1.00M + ConstantHelpers.Treasury.IGV);
                                extemporaneousConceptIgv = extemporaneousConceptTotal - extemporaneousConceptSubtotal;
                            }

                            if (!paidPayments.Any(x => x.ConceptId == extemporaneousConceptId && x.UserId == student.UserId))
                                payments.Add(new Payment
                                {
                                    Id = Guid.NewGuid(),
                                    Description = extemporaneousConcept.Description,
                                    SubTotal = extemporaneousConceptSubtotal,
                                    IgvAmount = extemporaneousConceptIgv,
                                    Discount = 0.00M,
                                    Total = extemporaneousConceptTotal,
                                    EntityId = null,
                                    Type = ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT,
                                    UserId = student.UserId,
                                    ConceptId = extemporaneousConcept.Id,
                                    TermId = term.Id,
                                    CurrentAccountId = extemporaneousConcept.CurrentAccountId
                                });
                            else
                            {
                                var paidPayment = paidPayments.FirstOrDefault(x => x.ConceptId == extemporaneousConceptId && x.UserId == student.UserId);
                                if (paidPayment.IsBankPayment)
                                    paidPayment.WasBankPaymentUsed = true;
                                paidPayment.Type = ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT;
                            }
                        }

                        if (createRegularConcept)
                        {
                            if (student.Status == ConstantHelpers.Student.States.UNBEATEN || student.Status == ConstantHelpers.Student.States.HIGH_PERFORMANCE)
                            {
                                if (!exonerateUnbeatenStudents)
                                {
                                    if (!paidPayments.Any(x => x.ConceptId == unbeatenConceptId && x.UserId == student.UserId))
                                        payments.Add(new Payment
                                        {
                                            Id = Guid.NewGuid(),
                                            Description = unbeatenConcept.Description,
                                            SubTotal = unbeatenEnrollmentSubTotal,
                                            IgvAmount = unbeatenEnrollmentIgvAmount,
                                            Discount = 0.00M,
                                            Total = unbeatenEnrollmentCost,
                                            EntityId = Guid.Empty,
                                            Type = isExtemporaneous ? ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT : ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                            UserId = student.UserId,
                                            ConceptId = unbeatenConceptId,
                                            TermId = term.Id,
                                            CurrentAccountId = unbeatenConcept.CurrentAccountId
                                        });
                                    else
                                    {
                                        var paidPayment = paidPayments.FirstOrDefault(x => x.ConceptId == unbeatenConceptId && x.UserId == student.UserId);
                                        if (paidPayment.IsBankPayment)
                                            paidPayment.WasBankPaymentUsed = true;
                                        paidPayment.Type = isExtemporaneous ? ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT : ConstantHelpers.PAYMENT.TYPES.ENROLLMENT;
                                    }
                                }
                            }
                            else
                            {
                                if (!paidPayments.Any(x => x.ConceptId == regularConceptId && x.UserId == student.UserId))
                                    payments.Add(new Payment
                                    {
                                        Id = Guid.NewGuid(),
                                        Description = regularConcept.Description,
                                        SubTotal = regularEnrollmentSubTotal,
                                        IgvAmount = regularEnrollmentIgvAmount,
                                        Discount = 0.00M,
                                        Total = regularEnrollmentCost,
                                        EntityId = Guid.Empty,
                                        Type = isExtemporaneous ? ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT : ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                        UserId = student.UserId,
                                        ConceptId = regularConceptId,
                                        TermId = term.Id,
                                        CurrentAccountId = regularConcept.CurrentAccountId
                                    });
                                else
                                {
                                    var paidPayment = paidPayments.FirstOrDefault(x => x.ConceptId == regularConceptId && x.UserId == student.UserId);
                                    if (paidPayment.IsBankPayment)
                                        paidPayment.WasBankPaymentUsed = true;
                                    paidPayment.Type = isExtemporaneous ? ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT : ConstantHelpers.PAYMENT.TYPES.ENROLLMENT;
                                }
                            }
                        }

                        //GENERAR CONCEPTO REGULAR
                        foreach (var item in enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT
                        && (!x.Condition.HasValue || x.Condition == student.Condition)))
                        {
                            var total = item.Amount;
                            var subtotal = total;
                            var igv = 0.00M;

                            var isTaxed = item.IsTaxed;
                            var description = item.Description;
                            var conceptId = item.ConceptId;
                            var currentAccountId = item.CurrentAccountId;

                            if (enrollmentConcepts.Any(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT_REPLACEMENT
                            && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId))
                            {
                                var conceptReplace = enrollmentConcepts.FirstOrDefault(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT_REPLACEMENT
                                && x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId);

                                total = conceptReplace.Amount;
                                subtotal = total;
                                igv = 0.00M;

                                isTaxed = conceptReplace.IsTaxed;
                                description = conceptReplace.Description;
                                conceptId = conceptReplace.ConceptId;
                                currentAccountId = conceptReplace.CurrentAccountId;
                            }

                            if (isTaxed)
                            {
                                subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                                igv = total - subtotal;
                            }

                            if (!paidPayments.Any(x => x.ConceptId == conceptId && x.UserId == student.UserId))
                                payments.Add(new Payment
                                {
                                    Id = Guid.NewGuid(),
                                    Description = description,
                                    SubTotal = subtotal,
                                    IgvAmount = igv,
                                    Discount = 0.00M,
                                    Total = total,
                                    EntityId = Guid.Empty,
                                    Type = isExtemporaneous ? ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT : ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                                    UserId = student.UserId,
                                    ConceptId = conceptId,
                                    TermId = term.Id,
                                    CurrentAccountId = currentAccountId
                                });
                            else
                            {
                                var paidPayment = paidPayments.FirstOrDefault(x => x.ConceptId == conceptId && x.UserId == student.UserId);
                                if (paidPayment.IsBankPayment)
                                    paidPayment.WasBankPaymentUsed = true;
                                paidPayment.Type = isExtemporaneous ? ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT : ConstantHelpers.PAYMENT.TYPES.ENROLLMENT;
                            }
                        }
                    }
                }

                await _context.Payments.AddRangeAsync(payments);
                await _context.SaveChangesAsync();
            }
            #endregion

            return Ok($"Pagos generados en {stopwatch.Elapsed}");
        }

        [HttpGet("genera-pagos/primeros-puestos-fix")]
        public async Task<IActionResult> FixPaymentsFirstPlaces()
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No hay periodo activo");

            var academicSummaries = await _context.AcademicSummaries
                .Where(x => x.Term.RelationId == "20231" && (x.MeritOrder == 1 || x.MeritOrder == 2))
                .Select(x => new
                {
                    x.StudentId,
                    x.Student.UserId,
                    x.Student.User.UserName,
                    x.Student.Condition,
                    x.Student.Status,
                })
                .ToListAsync();

            var paidPayments = await _context.Payments
                .Where(x => x.TermId == term.Id && x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT
                && x.PaymentDate.HasValue)
                .Select(x => x.UserId)
                .ToListAsync();

            var students = academicSummaries
                .Where(x => !paidPayments.Contains(x.UserId))
                //.Select(x => x.StudentId)
                .ToList();

            var dt = new DataTable();
            dt.Columns.Add("Código");
            dt.Columns.Add("Estado");
            dt.Columns.Add("Condcion");

            foreach (var item in students)
            {
                try
                {
                    await _paymentService.UpdateStudentEnrollmentPayments(item.StudentId);
                    dt.Rows.Add(item.UserName, ConstantHelpers.Student.States.VALUES[item.Status], ConstantHelpers.Student.Condition.VALUES[item.Condition]);
                }
                catch (Exception)
                {
                    dt.Rows.Add(item.UserName, "FALLO", "FALLO");
                }
            }

            dt.AcceptChanges();

            var fileName = $"Estudiantes pagos fix.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            //return Ok($"Fix de pagos finalizado. Casos: {students.Count}");
        }

        [HttpGet("genera-turno/{code}")]
        [HttpGet("genera-turno/{code}/{online}")]
        public async Task<IActionResult> GenerateEnrollmentTurnForStudent(string code, bool online = true)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var student = await _context.Students
                .Where(x => x.User.UserName == code)
                .FirstOrDefaultAsync();

            var time = DateTime.UtcNow.AddDays(-2);

            var academicHistories = await _context.AcademicHistories
                .Where(x => x.StudentId == student.Id && !x.Withdraw)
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
                    x.Course.Code
                }).ToListAsync();

            var academicYearCourses = await _context.AcademicYearCourses
                .Where(x => x.CurriculumId == student.CurriculumId)
                .Select(x => x.CourseId)
                .ToListAsync();

            {
                var academicSummary = await _context.AcademicSummaries
                    .Where(x => x.StudentId == student.Id && (x.Term.Number == "1" || x.Term.Number == "2"))
                    .OrderByDescending(x => x.Term.StartDate)
                    .FirstOrDefaultAsync();

                var extraCreditsModality = int.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.EXTRA_CREDITS_MODALITY));
                var unbeatenStudentCredits = decimal.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_CREDITS));
                var unbeatenStudentCreditsByRange = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENTS_CREDITS_BY_RANGE));
                var extraCredisConfigurations = await _context.ExtraCreditConfigurations.ToListAsync();

                var creditsModality = await GetIntConfigurationValue(ConstantHelpers.Configuration.Enrollment.TERM_CREDITS_MODALITY);
                var regularCredits = decimal.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.REGULAR_MAXIMUM_CREDITS));

                var credits = regularCredits;

                if (creditsModality == ConstantHelpers.Term.CreditsModality.MAXIMUM_CREDITS_BASED_ON_CURRICULUM)
                {
                    var creditsQry = _context.AcademicYearCourses
                                      .Where(x => x.CurriculumId == student.CurriculumId && x.AcademicYear == student.CurrentAcademicYear && !x.IsElective);
                    if (student.AcademicProgramId.HasValue)
                        creditsQry = creditsQry.Where(x => !x.Course.AcademicProgramId.HasValue || (x.Course.AcademicProgramId.HasValue && (x.Course.AcademicProgramId == student.AcademicProgramId || x.Course.AcademicProgram.Code == "00")));

                    credits = await creditsQry.SumAsync(x => x.Course.Credits);
                }

                if (creditsModality == ConstantHelpers.Term.CreditsModality.ACADEMIC_YEAR_CREDITS_CONFIGURATION)
                {
                    var academicYearCredits = await _context.AcademicYearCredits
                                      .Where(x => x.CurriculumId == student.CurriculumId && x.AcademicYear == student.CurrentAcademicYear)
                                      .FirstOrDefaultAsync();

                    if (academicYearCredits != null)
                        credits = academicYearCredits.Credits;
                }

                if (creditsModality == ConstantHelpers.Term.CreditsModality.LAST_AVERAGE_GRADE_CREDITS)
                {
                    var averageGradeCredits = await _context.AverageGradeCreditConfigurations.ToListAsync();

                    var averageGradeCredit = averageGradeCredits
                                      .Where(x => ((x.GreaterThan && x.AverageGradeStart <= academicSummary.WeightedAverageGrade) || (!x.GreaterThan && x.AverageGradeStart < academicSummary.WeightedAverageGrade))
                                      && ((x.LessThan && academicSummary.WeightedAverageGrade <= x.AverageGradeEnd) || (!x.LessThan && academicSummary.WeightedAverageGrade < x.AverageGradeEnd)))
                                      .FirstOrDefault();
                    credits = averageGradeCredit.Credits;
                }

                if (extraCreditsModality == ConstantHelpers.Configuration.Enrollment.ExtraCreditModality.UNBEATEN_STUDENTS)
                {
                    if (student.Status == ConstantHelpers.Student.States.UNBEATEN || student.Status == ConstantHelpers.Student.States.HIGH_PERFORMANCE)
                    {
                        if (unbeatenStudentCreditsByRange && academicSummary != null)
                        {
                            var extraCreditsConfiguration = extraCredisConfigurations.FirstOrDefault(x => x.AverageGradeStart <= academicSummary.WeightedAverageGrade && academicSummary.WeightedAverageGrade <= x.AverageGradeEnd);
                            if (extraCreditsConfiguration != null)
                                credits += extraCreditsConfiguration.Credits;
                        }
                        else
                            credits += unbeatenStudentCredits;
                    }
                }
                else
                {
                    var extraCreditsConfiguration = extraCredisConfigurations.FirstOrDefault(x => x.MeritType == student.CurrentMeritType);
                    if (extraCreditsConfiguration != null)
                        credits += extraCreditsConfiguration.Credits;
                }

                var turn = await _context.EnrollmentTurns.FirstOrDefaultAsync(x => x.StudentId == student.Id && x.TermId == term.Id);

                if (turn != null)
                {
                    turn.Time = time;
                    turn.CreditsLimit = credits;
                    turn.IsOnline = online;
                }
                else
                {
                    turn = new EnrollmentTurn
                    {
                        TermId = term.Id,
                        StudentId = student.Id,
                        Time = time,
                        CreditsLimit = credits,
                        IsOnline = online
                    };

                    await _context.EnrollmentTurns.AddAsync(turn);
                }

                await _context.SaveChangesAsync();
            }

            return Ok($"Se actualizó el turno del estudiante {code}");
        }

        [HttpGet("genera-turnos-presenciales")]
        public async Task<IActionResult> GenerateInPersonEnrollmentTurns()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            var count = 0;
            var textError = "";

            var careers = await _context.Careers
                //.Where(
                //|| x.Code == "36"
                //|| x.Code == "24"
                //|| x.Code == "23"
                //|| x.Code == "29"
                //|| x.Code == "27"
                //|| x.Code == "26"
                //|| x.Code == "10"
                //|| x.Code == "28"
                //)
                .ToListAsync();

            var careerHash = careers.Select(x => x.Id).ToHashSet();
            var curriculumCredits = await _context.CurriculumCredits.Where(x => careerHash.Contains(x.Curriculum.CareerId)).ToListAsync();
            var time = DateTime.UtcNow.AddDays(-2);

            foreach (var career in careers)
            {
                var enrollmentTurns = await _context.EnrollmentTurns
                    .Where(x => x.TermId == term.Id && x.Student.CareerId == career.Id)
                    .ToListAsync();

                var students = await _context.Students
                    .Where(x => x.CareerId == career.Id && x.AcademicSummaries.All(y => y.TermHasFinished))
                    .Select(x => new
                    {
                        x.CurriculumId,
                        x.Id,
                        x.CurrentAcademicYear,
                        x.User.UserName
                    })
                    .ToListAsync();

                var academicHistories = await _context.AcademicHistories
                    .Where(x => x.Student.CareerId == career.Id /*&& x.Term.Year >= (term.Year - 3)*/ && !x.Withdraw)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.CourseId,
                        x.Course.Credits,
                        termYear = x.Term.Year,
                        termNumber = x.Term.Number,
                        x.Approved,
                        x.Validated
                    }).ToListAsync();

                var newEnrollmentTurns = new List<EnrollmentTurn>();

                var academicYearCourses = await _context.AcademicYearCourses
                    .Where(x => x.Curriculum.CareerId == career.Id)
                    .Select(x => new
                    {
                        x.CourseId,
                        x.CurriculumId
                    }).ToListAsync();

                foreach (var student in students)
                {
                    if (enrollmentTurns.Any(x => x.StudentId == student.Id)) continue;

                    var studentCurriculumCredits = curriculumCredits.FirstOrDefault(x => x.CurriculumId == student.CurriculumId);
                    if (studentCurriculumCredits == null) continue;

                    var studentCurriculumCourses = academicYearCourses.Where(x => x.CurriculumId == student.CurriculumId).Select(x => x.CourseId).ToList();
                    var studentHistories = academicHistories.Where(x => x.StudentId == student.Id && studentCurriculumCourses.Contains(x.CourseId)).ToList();

                    var summaries = studentHistories
                        .Where(x => x.termNumber == "1" || x.termNumber == "2")
                        .GroupBy(x => new { x.termYear, x.termNumber })
                        .Select(x => new
                        {
                            Year = x.Key.termYear,
                            Number = x.Key.termNumber,
                            Courses = x.ToList(),
                            DisapprovedCredits = x.Where(y => !y.Approved).Sum(y => y.Credits)
                        }).ToList();

                    var lastSummary = summaries.OrderBy(x => x.Year).ThenBy(x => x.Number).LastOrDefault();
                    if (lastSummary == null)
                    {
                        textError = textError + $"{student.UserName} | El estudiante no posee ningun academicsummary" + Environment.NewLine;
                        continue;
                    }
                    var disapprovedCredits = lastSummary == null ? 0
                        : lastSummary.Courses.Where(x => !studentHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).Sum(x => x.Credits);
                    //var creditsLimit = studentCurriculumCredits.CreditsDisapproved <= disapprovedCredits ? studentCurriculumCredits.CreditsObservation : studentCurriculumCredits.MaxCredits;
                    var totalCredits = lastSummary == null ? 0.00M : lastSummary.Courses.Sum(x => x.Credits);
                    var creditsLimit = totalCredits == 0.00M || disapprovedCredits < totalCredits / 2.00M ? studentCurriculumCredits.MaxCredits : studentCurriculumCredits.CreditsObservation;

                    var enrollmentTurn = new EnrollmentTurn
                    {
                        TermId = term.Id,
                        StudentId = student.Id,
                        Time = time,
                        CreditsLimit = creditsLimit,
                        IsOnline = false
                    };

                    newEnrollmentTurns.Add(enrollmentTurn);
                    count++;
                }

                await _context.EnrollmentTurns.AddRangeAsync(newEnrollmentTurns);
            }

            await _context.SaveChangesAsync();

            return Ok($"Se generaron los turnos presenciales: {stopwatch.Elapsed.ToString()}.{Environment.NewLine}Total generados: {count}{Environment.NewLine}{textError}");
        }

        [HttpGet("genera-turnos-faltantes-202002")]
        public async Task<IActionResult> GeneratePendingEnrollmentTurns202002()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            var prevTerm = await _context.Terms.FirstOrDefaultAsync(x => x.RelationId == "202002");

            var count = 0;
            var textError = "";

            var careers = await _context.Careers.ToListAsync();
            var curriculumCredits = await _context.CurriculumCredits.ToListAsync();

            var time = DateTime.UtcNow.AddDays(-2);
            var time2Career = new DateTime(2021, 4, 20);

            var enrollmentTurns = await _context.EnrollmentTurns
                .Where(x => x.TermId == term.Id)
                .Select(x => new
                {
                    x.Student.CareerId,
                    x.Student.User.Document,
                    x.Student.CareerNumber,
                    x.CreditsLimit
                }).ToListAsync();

            foreach (var career in careers)
            {
                var students = await _context.Students
                 .Where(x => x.CareerId == career.Id
                 && !x.EnrollmentTurns.Any(y => y.TermId == term.Id)
                 && x.AcademicSummaries.Any(y => y.TermId == prevTerm.Id && y.TermHasFinished))
                 .Select(x => new
                 {
                     x.CurriculumId,
                     x.Id,
                     x.CurrentAcademicYear,
                     x.User.UserName,
                     x.User.Document,
                     x.CareerNumber
                 })
                 .ToListAsync();

                var otherStudents = enrollmentTurns
                    .Where(x => x.CareerId != career.Id)
                    .ToList();

                var academicSummaries = await _context.AcademicSummaries
                    .Where(x => x.Student.CareerId == career.Id && x.TermId == prevTerm.Id)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.ApprovedCredits,
                        x.TotalCredits
                    }).ToListAsync();

                var academicYearCourses = await _context.AcademicYearCourses
                    .Where(x => x.Curriculum.CareerId == career.Id)
                    .Select(x => new
                    {
                        x.CourseId,
                        x.CurriculumId
                    }).ToListAsync();

                var newEnrollmentTurns = new List<EnrollmentTurn>();
                var secondCareerTurnsCount = 0;

                foreach (var student in students)
                {
                    var date = time;

                    var studentCurriculumCredits = curriculumCredits.FirstOrDefault(x => x.CurriculumId == student.CurriculumId);
                    if (studentCurriculumCredits == null) continue;

                    var studentCurriculumCourses = academicYearCourses.Where(x => x.CurriculumId == student.CurriculumId).Select(x => x.CourseId).ToList();
                    var lastSummary = academicSummaries.FirstOrDefault(x => x.StudentId == student.Id);

                    var disapprovedCredits = lastSummary.TotalCredits - lastSummary.ApprovedCredits;
                    var totalCredits = lastSummary.TotalCredits;

                    var creditsLimit = totalCredits == 0.00M || disapprovedCredits < totalCredits / 2.00M ? studentCurriculumCredits.MaxCredits : studentCurriculumCredits.CreditsObservation;

                    if (enrollmentTurns.Any(x => x.Document == student.Document))
                    {
                        date = time2Career;
                        creditsLimit = 12.00M;
                        secondCareerTurnsCount++;
                    }

                    var enrollmentTurn = new EnrollmentTurn
                    {
                        TermId = term.Id,
                        StudentId = student.Id,
                        Time = date,
                        CreditsLimit = creditsLimit,
                        IsOnline = true
                    };

                    newEnrollmentTurns.Add(enrollmentTurn);
                    count++;
                }

                if (newEnrollmentTurns.Count > 0)
                {
                    textError += $"{career.Code} {career.Name} - Turnos nuevos: {newEnrollmentTurns.Count} - Turnos 2da: {secondCareerTurnsCount}{Environment.NewLine}";
                }
                await _context.EnrollmentTurns.AddRangeAsync(newEnrollmentTurns);
                await _context.SaveChangesAsync();
            }


            return Ok($"Se generaron los turnos presenciales: {stopwatch.Elapsed}.{Environment.NewLine}Total generados: {count}{Environment.NewLine}{textError}");
        }

        [HttpGet("actualiza-turnos-doble")]
        public async Task<IActionResult> UpdateCreditsEnrollmentTurnExtraCareers()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var textError = "";
            var count = 0;

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var careers = _context.Careers.Select(x => x.Id).ToHashSet();
            var curriculumCredits = await _context.CurriculumCredits.ToListAsync();

            var students = await _context.EnrollmentTurns
                .Where(x => x.TermId == term.Id)
                .Select(x => new
                {
                    x.Student.Status,
                    x.Student.User.Document,
                    x.Student.Career.Code,
                    x.Student.CareerId,
                    x.Student.Id,
                    x.Student.CareerNumber,
                    x.Student.User.UserName,
                    x.Student.CurriculumId
                }).ToListAsync();

            var grouped = students
                .GroupBy(x => x.Document)
                .Select(x => new
                {
                    Document = x.Key,
                    Count = x.Count(),
                    Careers = x.ToList()
                }).Where(x => x.Count > 1).ToList();

            grouped = grouped.Where(x => x.Careers.Any(y => careers.Contains(y.CareerId))).ToList();

            var enrollmentTurns = await _context.EnrollmentTurns.Where(x => x.TermId == term.Id).ToListAsync();
            var allAcademicHistories = await _context.AcademicHistories
                .Where(x => x.Student.EnrollmentTurns.Any(y => y.TermId == term.Id) && !x.Withdraw)
                .Select(x => new
                {
                    x.StudentId,
                    x.CourseId,
                    x.Approved,
                    x.Try,
                    x.Validated,
                    TermNumber = x.Term.Number,
                    TermYear = x.Term.Year,
                    x.Course.Credits
                }).ToListAsync();

            foreach (var user in grouped)
            {
                foreach (var student in user.Careers)
                {
                    var enrollmentTurn = enrollmentTurns.FirstOrDefault(x => x.StudentId == student.Id && x.TermId == term.Id);
                    if (enrollmentTurn == null)
                    {
                        textError = textError + $"{student.UserName} | No posee turno. Carrera {student.Code} Nro. Ca. {student.CareerNumber}" + Environment.NewLine;
                        continue;
                    }

                    var creditsLimit = 24.00M;

                    if (student.CareerNumber != user.Careers.OrderBy(x => x.CareerNumber).FirstOrDefault().CareerNumber)
                    {
                        creditsLimit = 12.00M;
                        enrollmentTurn.IsOnline = false;
                    }
                    else
                    {
                        var academicHistories = allAcademicHistories
                            .Where(x => x.StudentId == student.Id)
                            .ToList();

                        var studentCurriculumCredits = curriculumCredits.FirstOrDefault(x => x.CurriculumId == student.CurriculumId);
                        if (studentCurriculumCredits == null)
                        {
                            textError = textError + $"{student.UserName} | No existe en la tabla de creditos por malla. Carrera {student.Code} Nro. Ca. {student.CareerNumber}" + Environment.NewLine;
                            continue;
                        }
                        var summaries = academicHistories
                            .Where(x => !x.Validated && (x.TermNumber == "1" || x.TermNumber == "2"))
                            .GroupBy(x => new { x.TermYear, x.TermNumber })
                            .Select(x => new
                            {
                                Year = x.Key.TermYear,
                                Number = x.Key.TermNumber,
                                Courses = x.ToList()
                            }).ToList();
                        var lastSummary = summaries.OrderBy(x => x.Year).ThenBy(x => x.Number).LastOrDefault();
                        var disapprovedCredits = lastSummary == null ? 0
                            : lastSummary.Courses.Where(x => !academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).Sum(x => x.Credits);

                        creditsLimit = studentCurriculumCredits.CreditsDisapproved <= disapprovedCredits ? studentCurriculumCredits.CreditsObservation : studentCurriculumCredits.MaxCredits;
                    }

                    textError = textError + $"{student.UserName} | Antes {enrollmentTurn.CreditsLimit} Ahora {creditsLimit}" + Environment.NewLine;
                    enrollmentTurn.CreditsLimit = creditsLimit;
                    count++;
                }
            }

            await _context.SaveChangesAsync();

            return Ok($"Turnos actualizados en {stopwatch.Elapsed}. Total: {count}{Environment.NewLine}{textError}");
        }

        [HttpGet("elimina-pagos")]
        public async Task<IActionResult> DeletePendingEnrollmentPayments()
        {
            var activeTerm = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var regularTerm = await _context.Terms
             .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
             .OrderByDescending(x => x.Year).ThenByDescending(x => x.Number)
             .FirstOrDefaultAsync();

            var careers = await _context.Careers.ToListAsync();

            foreach (var item in careers)
            {
                var studentsPayments = await _context.Students
                    .Where(x => x.CareerId == item.Id && !x.StudentSections.Any(y => y.Section.CourseTerm.TermId == activeTerm.Id || y.Section.CourseTerm.TermId == regularTerm.Id))
                    .Select(x => x.User.Payments
                        .Where(y => y.Status == ConstantHelpers.PAYMENT.STATUS.PENDING
                        && (y.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || y.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
                        .Select(y => y.Id).ToList()
                        )
                    .ToListAsync();

                var payments = studentsPayments.SelectMany(x => x).ToList().ToHashSet();

                if (ConstantHelpers.GENERAL.DATABASES.DATABASE == ConstantHelpers.DATABASES.SQL)
                {
                    await _context.Payments.Where(x => payments.Contains(x.Id)).BatchDeleteAsync();
                }
                else
                {
                    var currentPayments = await _context.Payments
                        .Where(x => payments.Contains(x.Id))
                        .ToListAsync();
                    _context.Payments.RemoveRange(currentPayments);
                    await _context.SaveChangesAsync();
                }
            }

            return Ok("Eliminación de pagos finalizada");
        }

        private async Task<string> GetConfigurationValueByKey(string key)
        {
            var configuration = await _context.Configurations.FirstOrDefaultAsync(x => x.Key == key);

            if (configuration == null)
            {
                var value = ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.EconomicManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.EconomicManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.DegreeManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.DegreeManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.AdmissionManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.AdmissionManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.IntranetManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.IntranetManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.JobExchangeManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.JobExchangeManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];

                configuration = new Configuration
                {
                    Key = key,
                    Value = value
                };

                await _context.Configurations.AddAsync(configuration);
                await _context.SaveChangesAsync();
            }

            return configuration.Value;
        }

        [HttpGet("generar-pagos-verano")]
        public async Task<IActionResult> CreateSummerPayments()
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No hay periodo activo");

            //-------- OBTENER LOS CONCEPTOS ---------------
            var concept = await _context.Concepts.Where(x => x.Id == Guid.Parse("51c7a35c-e962-4916-e2f1-08d8df3177fb")).FirstOrDefaultAsync();
            var conceptCost = concept.Amount;
            var conceptSubTotal = conceptCost;
            var conceptoIgvAmount = 0.0M;
            if (concept.IsTaxed)
            {
                conceptSubTotal = conceptCost / (1.00M + ConstantHelpers.Treasury.IGV);
                conceptoIgvAmount = conceptCost - conceptSubTotal;
            }

            var studentsEnrolled = await _context.Students.Where(x => x.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id)).Select(x => new
            {
                StudentId = x.Id,
                UserId = x.UserId,
                Credits = x.StudentSections.Where(x => x.Section.CourseTerm.TermId == term.Id).Select(x => x.Section.CourseTerm.Course.Credits).Sum()
            }).ToListAsync();

            var payments = new List<Payment>();

            var currentPayments = await _context.Payments
                .Where(x => x.TermId == term.Id && x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT)
                .ToListAsync();
            _context.Payments.RemoveRange(currentPayments);

            foreach (var item in studentsEnrolled)
            {
                var payment = new Payment
                {
                    Description = $"{concept.Description} - {item.Credits}",
                    SubTotal = conceptSubTotal * item.Credits,
                    IgvAmount = conceptoIgvAmount * item.Credits,
                    Discount = 0.00M,
                    Total = conceptCost * item.Credits,
                    EntityId = Guid.Empty,
                    Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                    UserId = item.UserId,
                    ConceptId = concept.Id,
                    TermId = term.Id,
                    CurrentAccountId = concept.CurrentAccountId
                };

                payments.Add(payment);
            }

            await _context.Payments.AddRangeAsync(payments);
            await _context.SaveChangesAsync();

            return Ok($"{payments.Count()} creados.");
        }

        [HttpGet("elimina-matriculas-sin-pagar")]
        public async Task<IActionResult> DeleteStudentSectionsPendingPayments()
        {
            var activeTerm = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            //var otherqualifications = await _context.OtherQualificationStudents
            //    .Where(x => !x.StudentSection.Student.User.Payments
            //        .Where(y => y.TermId == activeTerm.Id).Any(y => y.Status == ConstantHelpers.PAYMENT.STATUS.PAID)
            //        && x.StudentSection.Section.CourseTerm.TermId == activeTerm.Id)
            //    .ToListAsync();
            //_context.OtherQualificationStudents.RemoveRange(otherqualifications);
            //await _context.SaveChangesAsync();

            //var studentSections = await _context.StudentSections
            //    .Where(x => !x.Student.User.Payments
            //        .Where(y => y.TermId == activeTerm.Id).Any(y => y.Status == ConstantHelpers.PAYMENT.STATUS.PAID)
            //        && x.Section.CourseTerm.TermId == activeTerm.Id)
            //    .ToListAsync();

            var studentSections = await _context.StudentSections
                .Where(x => x.Section.CourseTerm.TermId == activeTerm.Id
                && x.Student.User.Payments
                    .Where(y => y.TermId == activeTerm.Id
                    && (y.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || y.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
                    .Any(y => y.Status == ConstantHelpers.PAYMENT.STATUS.PENDING))
                .ToListAsync();

            var countStudents = studentSections.GroupBy(x => x.StudentId).Select(x => x.Key).ToList();

            _context.StudentSections.RemoveRange(studentSections);
            await _context.SaveChangesAsync();

            return Ok("Eliminación de matriculas finalizada");
        }

        [HttpGet("alumnos/recrea-matricula-temporal")]
        [HttpGet("alumnos/recrea-matricula-temporal/{code}")]
        public async Task<IActionResult> RecreateTmpEnrollments(string code)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var studentSectionsQry = _context.StudentSections
                .Where(x => x.Section.CourseTerm.TermId == term.Id && !x.Section.IsDirectedCourse)
                .AsNoTracking();
            var tmpEnrollmentQry = _context.TmpEnrollments
                .Where(x => x.Section.CourseTerm.TermId == term.Id)
                .AsQueryable();

            if (!string.IsNullOrEmpty(code))
            {
                studentSectionsQry = studentSectionsQry
                    .Where(x => x.Student.User.UserName == code);
                tmpEnrollmentQry = tmpEnrollmentQry
                    .Where(x => x.Student.User.UserName == code);
            }
            var studentSections = await studentSectionsQry
                .Select(x => new
                {
                    x.Id,
                    x.StudentId,
                    x.SectionId,
                    x.Section.CourseTerm.CourseId,
                    x.Student.User.UserName,
                    CourseCode = x.Section.CourseTerm.Course.Code,
                    SectionCode = x.Section.Code,
                    x.SectionGroupId
                }).ToListAsync();

            var tmpEnrollments = await tmpEnrollmentQry.ToListAsync();
            _context.TmpEnrollments.RemoveRange(tmpEnrollments);

            var newTmps = new List<TmpEnrollment>();

            foreach (var studentSection in studentSections)
            {
                var tmpEnrollment = new TmpEnrollment
                {
                    Id = Guid.NewGuid(),
                    SectionId = studentSection.SectionId,
                    StudentId = studentSection.StudentId,
                    WasApplied = true,
                    SectionGroupId = studentSection.SectionGroupId
                };

                newTmps.Add(tmpEnrollment);
            }

            await _context.TmpEnrollments.AddRangeAsync(newTmps);
            await _context.SaveChangesAsync();

            return Ok("Creación de temporales completada");
        }

        [HttpGet("corrige/matriculados-sin-turno-confirmado")]
        public async Task<IActionResult> EnrollmentTurnsNotEnrolled()
        {
            var term = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).AsNoTracking().FirstOrDefaultAsync();

            if (term == null)
                return BadRequest("No existe un turno activo");

            var turns = await _context.EnrollmentTurns
                .Where(x => x.TermId == term.Id && !x.IsConfirmed && x.Student.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id))
                .ToListAsync();

            var studentSections = await _context.StudentSections
                .Where(x => x.Section.CourseTerm.TermId == term.Id)
                .Select(x => new
                {
                    x.StudentId,
                    x.CreatedAt
                }).ToListAsync();

            foreach (var item in turns)
            {
                item.IsConfirmed = true;

                var enrollmentDate = studentSections.Where(x => x.StudentId == item.StudentId && x.CreatedAt.HasValue).OrderBy(x => x.CreatedAt).Select(x => x.CreatedAt).FirstOrDefault();
                item.ConfirmationDate = enrollmentDate.HasValue ? enrollmentDate.Value : DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();

            return Ok("Job finalizado");
        }

        [HttpGet("alumnos/actualiza-turnos-no-matriculados")]
        public async Task<IActionResult> UpdateEnrollmentTurnsNonEnrolled()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var regularTerm = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .FirstOrDefaultAsync();

            var count = 0;
            var textError = "";

            var careers = await _context.Careers.ToListAsync();

            foreach (var career in careers)
            {
                var enrollmentTurns = await _context.EnrollmentTurns
                    .Where(x => x.TermId == term.Id && x.Student.CareerId == career.Id)
                    .ToListAsync();

                var academicSummaries = await _context.AcademicSummaries
                    .Where(x => x.Student.CareerId == career.Id && x.TermId == regularTerm.Id)
                    .Select(x => new
                    {
                        x.StudentId,
                        x.Student.Status
                    }).ToListAsync();

                foreach (var turn in enrollmentTurns)
                {
                    if (!academicSummaries.Any(x => x.StudentId == turn.StudentId)) continue;
                    var status = academicSummaries.FirstOrDefault(x => x.StudentId == turn.StudentId).Status;
                    if (status == CORE.Helpers.ConstantHelpers.Student.States.REGULAR ||
                        status == CORE.Helpers.ConstantHelpers.Student.States.IRREGULAR ||
                        status == CORE.Helpers.ConstantHelpers.Student.States.REPEATER ||
                        status == CORE.Helpers.ConstantHelpers.Student.States.UNBEATEN ||
                        status == CORE.Helpers.ConstantHelpers.Student.States.HIGH_PERFORMANCE)
                    {
                        turn.IsOnline = true;
                        count++;
                    }
                    else
                    {

                    }
                }

                await _context.SaveChangesAsync();
            }

            return Ok($"Se actualizaorn los turnos: {stopwatch.Elapsed.ToString()}.{Environment.NewLine}Total cambiados a online: {count}{Environment.NewLine}{textError}");
        }

        [HttpGet("alumnos/elimina-turnos-no-matriculados")]
        public async Task<IActionResult> DeleteNotEnrolledEnrollmentTurns()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();
            var count = 0;

            var careers = await _context.Careers
                .Select(x => x.Id)
                .ToListAsync();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var regularTerm = await _context.Terms
              .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
              .OrderByDescending(x => x.Year).ThenByDescending(x => x.Number).FirstOrDefaultAsync();

            foreach (var career in careers)
            {
                var enrollmentTurns = await _context.EnrollmentTurns
                    .Where(x => x.Student.CareerId == career && x.TermId == term.Id)
                    .ToListAsync();

                var academicHistories = await _context.AcademicHistories
                    .Where(x => x.Student.CareerId == career && x.TermId == regularTerm.Id)
                    .Select(x => new
                    {
                        x.StudentId
                    }).ToListAsync();

                var enrollmentTurnsToDelete = new List<EnrollmentTurn>();
                foreach (var enrollmentTurn in enrollmentTurns)
                {
                    if (!academicHistories.Any(x => x.StudentId == enrollmentTurn.StudentId))
                        enrollmentTurnsToDelete.Add(enrollmentTurn);
                }

                count = count + enrollmentTurnsToDelete.Count;
                _context.EnrollmentTurns.RemoveRange(enrollmentTurnsToDelete);
            }

            await _context.SaveChangesAsync();

            return Ok($"{count} Turnos eliminados en {stopwatch.Elapsed}");
        }

        [HttpGet("alumnos/actualiza-turnos")]
        public async Task<IActionResult> UpdateCreditsEnrollmentTurns()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var textError = "";
            var count = 0;
            var careers = await _context.Careers
                          .Where(x => x.Code == "36"
                          || x.Code == "24"
                          || x.Code == "23"
                          || x.Code == "29"
                          || x.Code == "27"
                          || x.Code == "26"
                          || x.Code == "10"
                          || x.Code == "28")
                          .Select(x => x.Id)
                          .ToListAsync();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            var curriculumCredits = await _context.CurriculumCredits.ToListAsync();

            foreach (var career in careers)
            {
                var enrollmentTurns = await _context.EnrollmentTurns
                    .Where(x => x.Student.CareerId == career && x.TermId == term.Id && x.CreditsLimit > 18)
                    .ToListAsync();

                if (enrollmentTurns.Count == 0) continue;

                var students = await _context.Students
                    .Where(x => x.CareerId == career)
                    .Select(x => new
                    {
                        x.Id,
                        x.CurriculumId,
                        x.User.UserName,
                        x.CareerNumber
                    }).ToListAsync();

                var allAcademicHistories = await _context.AcademicHistories
                    .Where(x => x.Student.CareerId == career && x.Student.EnrollmentTurns.Any())// && (x.TermId == regularTerm.Id || x.TermId == summerTerm.Id))                                                            //.Where(x => studentHash.Contains(x.StudentId))
                    .Select(x => new
                    {
                        x.StudentId,
                        x.CourseId,
                        x.Approved,
                        x.Try,
                        x.Validated,
                        TermNumber = x.Term.Number,
                        TermYear = x.Term.Year,
                        x.Course.Credits
                    }).ToListAsync();

                var academicYearCourses = await _context.AcademicYearCourses
                    .Where(x => x.Curriculum.CareerId == career)
                    .Select(x => new
                    {
                        x.CourseId,
                        x.CurriculumId
                    }).ToListAsync();

                foreach (var enrollmentTurn in enrollmentTurns)
                {
                    var student = students.FirstOrDefault(x => x.Id == enrollmentTurn.StudentId);
                    if (student == null) continue;

                    var curriculumCourses = academicYearCourses.Where(x => x.CurriculumId == student.CurriculumId).Select(x => x.CourseId).ToHashSet();
                    var academicHistories = allAcademicHistories
                        .Where(x => x.StudentId == enrollmentTurn.StudentId && curriculumCourses.Contains(x.CourseId))
                        .ToList();

                    var studentCurriculumCredits = curriculumCredits.FirstOrDefault(x => x.CurriculumId == student.CurriculumId);
                    if (studentCurriculumCredits == null) continue;

                    var summaries = academicHistories
                        .Where(x => !x.Validated && (x.TermNumber == "1" || x.TermNumber == "2"))
                        .GroupBy(x => new { x.TermYear, x.TermNumber })
                        .Select(x => new
                        {
                            Year = x.Key.TermYear,
                            Number = x.Key.TermNumber,
                            Courses = x.ToList()
                        }).ToList();
                    var lastSummary = summaries.OrderBy(x => x.Year).ThenBy(x => x.Number).LastOrDefault();
                    var disapprovedCredits = lastSummary == null ? 0
                        : lastSummary.Courses.Where(x => !academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).Sum(x => x.Credits);

                    //var creditsLimit = studentCurriculumCredits.CreditsDisapproved <= disapprovedCredits ? studentCurriculumCredits.CreditsObservation : studentCurriculumCredits.MaxCredits;
                    var totalCredits = lastSummary == null ? 0.00M : lastSummary.Courses.Sum(x => x.Credits);
                    var creditsLimit = totalCredits == 0.00M || disapprovedCredits < totalCredits / 2.00M ? studentCurriculumCredits.MaxCredits : studentCurriculumCredits.CreditsObservation;

                    if (creditsLimit != enrollmentTurn.CreditsLimit)
                    {
                        count++;
                        textError = textError + $"{student.UserName} | Cred. anteriores {enrollmentTurn.CreditsLimit} Cred. nuevos {creditsLimit}" + Environment.NewLine;
                        enrollmentTurn.CreditsLimit = creditsLimit;
                    }
                }
            }

            await _context.SaveChangesAsync();

            return Ok($"Turnos actualizados en {stopwatch.Elapsed}. Total: {count}{Environment.NewLine}{textError}");
        }


        [HttpGet("genera-pagos-condicion/{code}/{condition}")]
        public async Task<IActionResult> CreatePaymentStudentCondition(string code, byte condition)
        {
            var prevTerm = await _context.Terms.FirstOrDefaultAsync(x => x.RelationId == "20222");
            if (prevTerm == null) return BadRequest("No hay periodo 2022-2");

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No hay periodo activo");
            //var conditionValue = ConstantHelpers.Student.Condition.VALUES.FirstOrDefault(x => x.Value.ToUpper() == condition.ToUpper());

            var students = await _context.Students
                .Where(x => x.StudentSections.Any(y => y.Section.CourseTerm.TermId == prevTerm.Id)
                && x.Condition == condition)
                .ToListAsync();

            var concept = await _context.Concepts.FirstOrDefaultAsync(x => x.Code == code);
            if (concept == null) return BadRequest($"No existe el concepto {code}");

            var total = concept.Amount;
            var subtotal = total;
            var igvAmount = 0.00M;

            if (concept.IsTaxed)
            {
                subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                igvAmount = total - subtotal;
            }

            var payments = new List<Payment>();
            foreach (var student in students)
            {
                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    Description = concept.Description,
                    SubTotal = subtotal,
                    IgvAmount = igvAmount,
                    Discount = 0.00M,
                    Total = total,
                    EntityId = Guid.Empty,
                    Type = ConstantHelpers.PAYMENT.TYPES.ENROLLMENT,
                    UserId = student.UserId,
                    ConceptId = concept.Id,
                    TermId = term.Id,
                    CurrentAccountId = concept.CurrentAccountId
                };
                payments.Add(payment);
            }

            await _context.Payments.AddRangeAsync(payments);
            await _context.SaveChangesAsync();

            return Ok($"Generacion de pagos del concepto {code} finalizado. Se crearon un total de {payments.Count} pagos");
        }


        [HttpGet("comparar-pagos")]
        public IActionResult ComparePaymentsExcelData()
        {
            return View();
        }
        [HttpPost("comparar-pagos")]
        public async Task<IActionResult> ComparePaymentsExcelData(IFormFile format)
        {
            var textError = "";
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var payments = await _context.Payments
                .Where(x => x.TermId == term.Id)
                .Select(x => new
                {
                    x.User.UserName,
                    x.Total
                })
                .ToListAsync();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();
                        var code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var amountText = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var amount = decimal.Parse(amountText);

                        var paymentsTotal = payments.Where(x => x.UserName == code).Sum(x => x.Total);

                        textError += $"{code} Monto Excel: {amount} Monto sistema: {paymentsTotal} Diferencia: {amount - paymentsTotal}{Environment.NewLine}";

                        currentRow++;
                    }
                }
            }

            return Ok(textError);
        }

        [HttpGet("actualiza-turnos-ingresantes")]
        public async Task<IActionResult> GenerateEntrantEnrollmentTurns()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var students = await _context.Students
                .Where(x => (x.Status == ConstantHelpers.Student.States.ENTRANT || x.Status == ConstantHelpers.Student.States.TRANSFER)
                && x.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id))
                .Select(x => new
                {
                    x.CurriculumId,
                    x.Id,
                    x.CurrentAcademicYear,
                    x.User.UserName
                })
                .ToListAsync();

            var enrollmentTurns = await _context.EnrollmentTurns
                .Where(x => x.TermId == term.Id
                && (x.Student.Status == ConstantHelpers.Student.States.ENTRANT || x.Student.Status == ConstantHelpers.Student.States.TRANSFER))
                .ToListAsync();

            var academicYearCourses = await _context.AcademicYearCourses
                .Where(x => x.AcademicYear == 1 && !x.IsElective)
                .Select(x => new
                {
                    x.CurriculumId,
                    x.Course.Credits
                })
                .ToListAsync();

            var count = 0;

            var curriculumCredits = await _context.CurriculumCredits.ToListAsync();
            var time = (new DateTime(2023, 4, 2)).ToUtcDateTime();
            var newEnrollmentTurns = new List<EnrollmentTurn>();

            foreach (var student in students)
            {
                var enrollmentTurn = enrollmentTurns.FirstOrDefault(x => x.StudentId == student.Id);

                if (enrollmentTurn != null)
                {
                    if (!enrollmentTurn.IsConfirmed)
                    {
                        enrollmentTurn.IsConfirmed = true;
                        enrollmentTurn.ConfirmationDate = time;
                        count++;
                    }
                }
                else
                {
                    var credits = academicYearCourses.Where(x => x.CurriculumId == student.CurriculumId).Sum(x => x.Credits);

                    enrollmentTurn = new EnrollmentTurn
                    {
                        TermId = term.Id,
                        StudentId = student.Id,
                        Time = time,
                        CreditsLimit = credits,
                        IsOnline = false,
                        IsConfirmed = true,
                        ConfirmationDate = time
                    };
                    newEnrollmentTurns.Add(enrollmentTurn);
                }
            }

            await _context.EnrollmentTurns.AddRangeAsync(newEnrollmentTurns);
            await _context.SaveChangesAsync();

            return Ok($"Se generaron los turnos ingresantes: {stopwatch.Elapsed}.{Environment.NewLine}Total generados: {newEnrollmentTurns.Count}{Environment.NewLine}Total actualizados: {count}");
        }


        [HttpGet("carga-escala-pensiones")]
        public IActionResult UploadStudentEnrollmentFeeTerms()
        {
            return View();
        }
        [HttpPost("carga-escala-pensiones")]
        public async Task<IActionResult> UploadStudentEnrollmentFeeTerms(IFormFile format)
        {
            var textError = "";

            var scales = await _context.StudentScales.ToListAsync();

            var terms = await _context.Terms.ToListAsync();
            var campuses = await _context.Campuses.ToListAsync();
            var careers = await _context.Careers.ToListAsync();
            var concepts = await _context.Concepts
                .Select(x => new
                {
                    x.Id,
                    x.Code
                })
                .ToListAsync();

            var feeTerms = await _context.EnrollmentFeeTerms.ToListAsync();

            var newScales = new List<StudentScale>();
            var newFeeTerms = new List<EnrollmentFeeTerm>();
            using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        var scaleCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var campusCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var careerCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        var termText = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                        var conceptCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                        var amountText = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                        var creditConceptCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                        var creditAmountText = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7));

                        var campus = campuses.FirstOrDefault(x => x.Code == campusCode);
                        if (campus == null)
                        {
                            textError += $"Fila {currentRow}: Campus {campusCode} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var career = careers.FirstOrDefault(x => x.Code == careerCode);
                        if (career == null)
                        {
                            textError += $"Fila {currentRow}: Carrera {careerCode} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var term = terms.FirstOrDefault(x => x.RelationId == termText);
                        if (term == null)
                        {
                            textError += $"Fila {currentRow}: Periodo {termText} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var concept = concepts.FirstOrDefault(x => x.Code == conceptCode);
                        if (concept == null)
                        {
                            textError += $"Fila {currentRow}: Concepto {conceptCode} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var creditConcept = concepts.FirstOrDefault(x => x.Code == creditConceptCode);
                        if (creditConcept == null)
                        {
                            textError += $"Fila {currentRow}: Concepto {creditConceptCode} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var scale = scales.FirstOrDefault(x => x.Name == scaleCode);
                        if (scale == null)
                        {
                            scale = newScales.FirstOrDefault(x => x.Name == scaleCode);
                            if (scale == null)
                            {
                                scale = new StudentScale
                                {
                                    Name = scaleCode,
                                };
                                newScales.Add(scale);
                            }
                        }

                        var total = decimal.Parse(amountText);
                        var creditAmount = decimal.Parse(creditAmountText);

                        var enrollmentFeeTerm = new EnrollmentFeeTerm
                        {
                            StudentScale = scale,
                            TermId = term.Id,
                            CampusId = campus.Id,
                            CareerId = career.Id,
                            ConceptId = concept.Id,
                            Total = total,
                            CreditCostConceptId = creditConcept.Id,
                            CreditCost = creditAmount
                        };

                        if (feeTerms.Any(x => x.StudentScale == enrollmentFeeTerm.StudentScale && x.TermId == enrollmentFeeTerm.TermId && x.CampusId == enrollmentFeeTerm.CampusId && x.CareerId == enrollmentFeeTerm.CareerId)
                            || newFeeTerms.Any(x => x.StudentScale == enrollmentFeeTerm.StudentScale && x.TermId == enrollmentFeeTerm.TermId && x.CampusId == enrollmentFeeTerm.CampusId && x.CareerId == enrollmentFeeTerm.CareerId))
                        {
                            textError += $"Fila {currentRow}: La pension ya existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        newFeeTerms.Add(enrollmentFeeTerm);
                        currentRow++;
                    }
                }
            }

            await _context.StudentScales.AddRangeAsync(newScales);
            await _context.EnrollmentFeeTerms.AddRangeAsync(newFeeTerms);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Se crearon {newScales.Count} escalas nuevas. Se generaron un total de {newFeeTerms.Count} pensiones por periodo.{Environment.NewLine}{textError}");
        }


        [HttpPost("carga-escala-estudiantes")]
        public async Task<IActionResult> UploadStudentScales(IFormFile format)
        {
            var textError = "";

            var scales = await _context.StudentScales.ToListAsync();
            var students = await _context.Students.Include(x => x.User).ToListAsync();
            var terms = await _context.Terms.ToListAsync();

            var enrollmentFeeTerms = await _context.EnrollmentFeeTerms.ToListAsync();
            var enrollmentFees = await _context.EnrollmentFees.ToListAsync();

            var newEnrollmentFees = new List<EnrollmentFee>();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        var studentCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var termText = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var scaleCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        var quotesText = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));

                        var student = students.FirstOrDefault(x => x.User.UserName == studentCode);
                        if (student == null)
                        {
                            textError += $"Fila {currentRow}: Estudiante {studentCode} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var term = terms.FirstOrDefault(x => x.RelationId == termText);
                        if (term == null)
                        {
                            textError += $"Fila {currentRow}: Periodo {termText} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var scale = scales.FirstOrDefault(x => x.Name == scaleCode);
                        if (scale == null)
                        {
                            textError += $"Fila {currentRow}: Escala {scaleCode} no existe. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var enrollmentFeeTerm = enrollmentFeeTerms.FirstOrDefault(x => x.TermId == term.Id && x.StudentScaleId == scale.Id && x.CampusId == student.CampusId && x.CareerId == student.CareerId);
                        if (enrollmentFeeTerm == null)
                        {
                            textError += $"Fila {currentRow}: Escala por periodo {scaleCode} {termText} no existe para el campus y carrera del estudiante {studentCode}. {Environment.NewLine}";
                            currentRow++;
                            continue;
                        }

                        var fees = int.Parse(quotesText);
                        var enrollmentFee = enrollmentFees.FirstOrDefault(x => x.EnrollmentFeeTermId == enrollmentFeeTerm.Id && x.Count == fees);
                        if (enrollmentFee == null)
                        {
                            enrollmentFee = newEnrollmentFees.FirstOrDefault(x => x.EnrollmentFeeTermId == enrollmentFeeTerm.Id && x.Count == fees);
                            if (enrollmentFee == null)
                            {
                                enrollmentFee = new EnrollmentFee
                                {
                                    Count = fees,
                                    EnrollmentFeeTermId = enrollmentFeeTerm.Id,
                                    Total = enrollmentFeeTerm.Total
                                };
                                newEnrollmentFees.Add(enrollmentFee);
                            }
                        }

                        student.EnrollmentFee = enrollmentFee;

                        currentRow++;
                    }
                }
            }

            await _context.EnrollmentFees.AddRangeAsync(newEnrollmentFees);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada.{Environment.NewLine}{textError}");
        }
    }
}
