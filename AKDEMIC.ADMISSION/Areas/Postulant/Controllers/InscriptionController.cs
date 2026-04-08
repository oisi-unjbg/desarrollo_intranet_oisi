using AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using QRCoder;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using static AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration.BachelorTypeConfiguration;

namespace AKDEMIC.ADMISSION.Areas.Postulant.Controllers
{
    [Area("Postulant")]
    [AllowAnonymous]
    //[Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.VALIDATE_ADMISSION + "," + CORE.Helpers.ConstantHelpers.ROLES.CHECKER_ADMISSION)]
    [Route("inscripcion")]
    public class InscriptionController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IExternalUserService _externalUserService;
        private readonly IApplicationTermSurveyQuestionService _applicationTermSurveyQuestionService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IApplicationTermSurveyService _applicationTermSurveyService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IApplicationTermService _applicationTermService;
        private readonly ICampusCareerService _campusCareerService;
        private readonly IStudentService _studentService;
        private readonly IPostulantService _postulantService;
        private readonly ISanctionedPostulantService _sanctionedPostulantService;
        private readonly ICampusService _campusService;
        private readonly ICountryService _countryService;
        private readonly IApplicationTermSurveyUserService _applicationTermSurveyUserService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IApplicationTermAdmissionTypeService _applicationTermAdmissionTypeService;
        private readonly IPostulantCardSectionService _postulantCardSectionService;
        private readonly IVocationalTestQuestionService _vocationalTestQuestionService;
        private readonly ICareerService _careerService;
        private readonly IVocationalTestAnswerCareerService _vocationalTestAnswerCareerService;
        private readonly IVocationalTestAnswerCareerPostulantService _vocationalTestAnswerCareerPostulantService;
        private readonly IProspectService _prospectService;
        private readonly IPaymentService _paymentService;
        private readonly IUserService _userService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IAdmissionRequirementService _admissionRequirementService;
        private readonly IPostulantAdmissionRequirementService _postulantAdmissionRequirementService;
        private readonly IConceptService _conceptService;
        private readonly IInvoiceService _invoiceService;
        private readonly IPostulantOriginalLanguageService _postulantOriginalLanguageService;
        private readonly ISchoolService _schoolService;
        private readonly IVacantService _vacantService;
        private readonly ISpecialCaseService _specialCaseService;
        private readonly IChannelService _channelService;
        private readonly IPostulantBenefitService _postulantBenefitService;

        public InscriptionController(
            IConverter dinkConverter,
            IPostulantOriginalLanguageService postulantOriginalLanguageService,
            IWebHostEnvironment environment,
            IExternalUserService externalUserService,
            IApplicationTermSurveyQuestionService applicationTermSurveyQuestionService,
            IViewRenderService viewRenderService,
            IApplicationTermSurveyService applicationTermSurveyService,
             IOptions<CloudStorageCredentials> storageCredentials,
             IApplicationTermService applicationTermService,
             ICampusCareerService campusCareerService,
             IStudentService studentService,
             IPostulantService postulantService,
             ISanctionedPostulantService sanctionedPostulantService,
             ICampusService campusService,
             ICountryService countryService,
             IApplicationTermSurveyUserService applicationTermSurveyUserService,
             IAcademicProgramService academicProgramService,
             IConfigurationService configurationService,
             IApplicationTermAdmissionTypeService applicationTermAdmissionTypeService,
             IPostulantCardSectionService postulantCardSectionService,
             IVocationalTestQuestionService vocationalTestQuestionService,
             ICareerService careerService,
             IVocationalTestAnswerCareerService vocationalTestAnswerCareerService,
             IVocationalTestAnswerCareerPostulantService vocationalTestAnswerCareerPostulantService,
             IProspectService prospectService,
             IPaymentService paymentService,
             IUserService userService,
             IAdmissionTypeService admissionTypeService,
             IAdmissionRequirementService admissionRequirementService,
             IPostulantAdmissionRequirementService postulantAdmissionRequirementService,
             IConceptService conceptService,
             IInvoiceService invoiceService,
             ISchoolService schoolService,
             IVacantService vacantService,
             ISpecialCaseService specialCaseService,
             IChannelService channelService,
             IPostulantBenefitService postulantBenefitService
            ) : base(configurationService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _applicationTermSurveyService = applicationTermSurveyService;
            _hostingEnvironment = environment;
            _externalUserService = externalUserService;
            _applicationTermSurveyQuestionService = applicationTermSurveyQuestionService;
            _storageCredentials = storageCredentials;
            _applicationTermService = applicationTermService;
            _campusCareerService = campusCareerService;
            _studentService = studentService;
            _postulantService = postulantService;
            _sanctionedPostulantService = sanctionedPostulantService;
            _campusService = campusService;
            _countryService = countryService;
            _applicationTermSurveyUserService = applicationTermSurveyUserService;
            _academicProgramService = academicProgramService;
            _applicationTermAdmissionTypeService = applicationTermAdmissionTypeService;
            _postulantCardSectionService = postulantCardSectionService;
            _vocationalTestQuestionService = vocationalTestQuestionService;
            _careerService = careerService;
            _vocationalTestAnswerCareerService = vocationalTestAnswerCareerService;
            _vocationalTestAnswerCareerPostulantService = vocationalTestAnswerCareerPostulantService;
            _prospectService = prospectService;
            _schoolService = schoolService;
            _paymentService = paymentService;
            _userService = userService;
            _admissionTypeService = admissionTypeService;
            _admissionRequirementService = admissionRequirementService;
            _postulantAdmissionRequirementService = postulantAdmissionRequirementService;
            _conceptService = conceptService;
            _admissionTypeService = admissionTypeService;
            _conceptService = conceptService;
            _invoiceService = invoiceService;
            _postulantOriginalLanguageService = postulantOriginalLanguageService;
            _schoolService = schoolService;
            _vacantService = vacantService;
            _specialCaseService = specialCaseService;
            _channelService = channelService;
            _postulantBenefitService = postulantBenefitService;
        }

        /// <summary>
        /// Obtiene la vista inicial de la inscripción
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new ApplicationFormViewModel();

            var validateAdmissionFolder = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_ADMISSION_FOLDER));
            var postulantHandbookPath = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ADM_POSTULANT_HANDBOOK);

            var previousPayment = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK));
            var previousPaymentType = int.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PREVIOUS_PAYMENT_TYPE));
            model.RequireVoucher = previousPayment && previousPaymentType != ConstantHelpers.PREVIOUS_PAYMENT_TYPE.VALIDATE_DNI;

            model.validateAdmissionFolder = validateAdmissionFolder;
            model.PostulantHandbookPath = postulantHandbookPath;


            return View(model);
        }

        /// <summary>
        /// Método para registrar un postulante con toda su información.
        /// </summary>
        /// <param name="model">Objeto con los datos del Postulante</param>
        /// <returns></returns>
        [DisableRequestSizeLimit]
        [HttpPost("guardar-datos")]
        public async Task<IActionResult> Save(IndexViewModel model)
        {
            var isChannelsEnabled = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION));
            var enablePostulantUploadDocument = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ENABLE_POSTULANT_UPLOAD_DOCUMENT));
            if (model.CampusId == Guid.Empty && !isChannelsEnabled)
            {
                return BadRequest("Sede inválida");
            }

            if (model.CareerId == Guid.Empty)
            {
                return BadRequest("Escuela profesional invalida");
            }

            //var academicProgram = await _careerService.Get(model.AcademicProgramId);
            var careerAvailable = await _vacantService.IsCareerAvailableInCampus(model.CampusId, model.CareerId, model.AcademicProgramId);
            if (!careerAvailable && !isChannelsEnabled)
            {
                return BadRequest("No existe la escuela profesional en la sede seleccionada");
            }
            var studentsWithDni = await _studentService.GetByDni(model.Document);

            if (studentsWithDni.Any(x => x.CareerId == model.CareerId && x.Status == ConstantHelpers.Student.States.EXPELLED))
            {
                return BadRequest("El alumno ha sido expulsado de la escuela profesional anteriormente. No puede postular a la misma escuela de nuevo.");
            }
            //VERIFICAR QUE EL POSTULANTE NO ESTE EN OTRO PROCESO ACTIVO
            var existpostulant = await _postulantService.GetPostulantByDniIdAndActiveApplicationTerms(model.Document);
            if (existpostulant)
                return BadRequest("Ya se ha postulado en otro proceso activo");

            var appTermAdmissionType = await _applicationTermAdmissionTypeService.Get(model.AppTermAdmissionTypeId);
            if (!(appTermAdmissionType.ApplicationTerm.InscriptionStartDate <= DateTime.UtcNow && DateTime.UtcNow <= appTermAdmissionType.ApplicationTerm.InscriptionEndDate)
                && !(appTermAdmissionType.ApplicationTerm.ExtraStartDate <= DateTime.UtcNow && DateTime.UtcNow <= appTermAdmissionType.ApplicationTerm.ExtraEndDate))
                return BadRequest("El proceso seleccionado ya no se encuentra disponible");

            var admissionType = await _admissionTypeService.GetAdmissionTypeById(appTermAdmissionType.AdmissionTypeId);

            var at = (await _applicationTermService.GetWithTerm(appTermAdmissionType.ApplicationTermId));

            var postulant = new ENTITIES.Models.Admission.Postulant();

            postulant.Id = Guid.NewGuid();
            postulant.AdmissionTypeId = appTermAdmissionType.AdmissionTypeId;
            postulant.ApplicationTermId = appTermAdmissionType.ApplicationTermId;
            postulant.AdmissionFolder = model.Admissionfolder;

            //pago previo
            var hasVoucher = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK));
            var validatePreviousPayment = int.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PREVIOUS_PAYMENT_TYPE));
            var showPaymentPdf = false;

            var schoolType = model.SecondaryEducationType;
            if (model.SecondaryEducationType != ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN)
            {
                var school = await _schoolService.Get(model.SecondaryEducationSchoolId);
                if (school != null)
                    schoolType = school.Type == ConstantHelpers.Admission.School.Type.PRIVATE_SCHOOL
                        ? ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE : ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC;
            }

            var paymentBenefit = await _postulantBenefitService.GetByDocument(model.Document);
            var discountPercentage = 0.0M;
            if (paymentBenefit != null && paymentBenefit.ApplicationTermId == appTermAdmissionType.ApplicationTermId)
            {
                discountPercentage = 0.5M;
            }

            if (admissionType.IsExonerated || discountPercentage == 1)
            {
                postulant.PaidAdmission = true;
                await SavePostulant(postulant, model);
            }
            else
            {
                var conceptid = await GetConceptId(schoolType, admissionType, model.CareerId);
                var concept = await _conceptService.GetConcept(conceptid);

                var extracontemporaryId = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.EXCONTEMPORARY_CONCEPT);
                var additionalAmount = 0.00M;

                //si es previo pago en el banco Y no se valida con dni
                if (hasVoucher)
                {
                    if (validatePreviousPayment == ConstantHelpers.PREVIOUS_PAYMENT_TYPE.VALIDATE_DNI)
                    {
                        //si es previo pago en el banco Y se valida con dni
                        //buscar los pagos realizados con ese dni
                        var client = await _externalUserService.GetByDni(model.Document);
                        if (client is null)
                            return BadRequest($"No se encontraron pagos asociados al documento {model.Document}");

                        var paymentsByClient = await _paymentService.GetPaymentsByClientId(client.Id, CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID);
                        paymentsByClient = paymentsByClient.Where(x => !x.WasBankPaymentUsed).ToList();

                        if (paymentsByClient is null || !paymentsByClient.Any())
                            return BadRequest($"No se encontraron pagos asociados al documento {model.Document}");

                        if (schoolType != ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC && schoolType != ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE)
                            return BadRequest($"No se encontró el concepto para Tipo de Educacion {ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[schoolType]}");

                        //if (payments.Any(y => y.ConceptId != educationTypeConcept.Id))
                        //    return BadRequest($"No se encontró pagos realizados bajo el concepto {educationTypeConcept.Description} para tipo de educación {ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[model.SecondaryEducationType]}");

                        if (appTermAdmissionType.ApplicationTerm.ExtraStartDate.HasValue && appTermAdmissionType.ApplicationTerm.ExtraEndDate.HasValue)
                        {
                            var startDate = appTermAdmissionType.ApplicationTerm.ExtraStartDate.Value;
                            var endDate = appTermAdmissionType.ApplicationTerm.ExtraEndDate.Value;
                            var date = paymentsByClient.FirstOrDefault().PaymentDate.Value.ToDefaultTimeZone();

                            if (startDate.Date <= date.Date && date.Date <= endDate.Date && !string.IsNullOrEmpty(extracontemporaryId))
                            {
                                var extracontemporaryIdVal = Guid.Parse(extracontemporaryId);
                                var extracontemporaryConcept = await _conceptService.GetConcept(extracontemporaryIdVal);
                                additionalAmount = extracontemporaryConcept.Amount;
                            }
                        }

                        var total = concept.Amount + additionalAmount;
                        var discount = total * discountPercentage;

                        total -= discount;

                        if (total > paymentsByClient.Sum(y => y.Total))
                            return BadRequest("El monto pagado es menor al monto mínimo requerido");

                        if (paymentsByClient.Any(x => x.Total == total))
                        {
                            var payment = paymentsByClient.FirstOrDefault(x => x.Total == total);
                            payment.WasBankPaymentUsed = true;
                            payment.EntityId = postulant.Id;
                            payment.Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT;
                        }
                        else if (paymentsByClient.Any(x => x.Total >= total))
                        {
                            var payment = paymentsByClient.FirstOrDefault(x => x.Total >= total);
                            payment.WasBankPaymentUsed = true;
                            payment.EntityId = postulant.Id;
                            payment.Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT;
                        }
                        else
                        {
                            paymentsByClient = paymentsByClient.OrderByDescending(x => x.Total).ToList();
                            var totalAmount = 0.0M;
                            foreach (var item in paymentsByClient)
                            {
                                if (totalAmount < total)
                                {
                                    item.WasBankPaymentUsed = true;
                                    item.EntityId = postulant.Id;
                                    item.Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT;

                                    totalAmount += item.Total;
                                }
                            }
                        }

                        postulant.PaidAdmission = true;
                        await SavePostulant(postulant, model);
                    }
                    else
                    {
                        postulant.PaidAdmission = true;

                        if (model.Payments == null || model.Payments.Count == 0)
                            return BadRequest("Debe ingresar los datos del pago previo");

                        var paymentsTotalAmount = 0.00M;
                        foreach (var item in model.Payments)
                        {
                            var date = ConvertHelpers.DatepickerToDatetime(item.PaymentDate);
                            if (appTermAdmissionType.ApplicationTerm.ExtraStartDate.HasValue && appTermAdmissionType.ApplicationTerm.ExtraEndDate.HasValue)
                            {
                                var startDate = appTermAdmissionType.ApplicationTerm.ExtraStartDate.Value;
                                var endDate = appTermAdmissionType.ApplicationTerm.ExtraEndDate.Value;

                                if (startDate.Date <= date.Date && date.Date <= endDate.Date && !string.IsNullOrEmpty(extracontemporaryId))
                                {
                                    var extracontemporaryIdVal = Guid.Parse(extracontemporaryId);
                                    var extracontemporaryConcept = await _conceptService.GetConcept(extracontemporaryIdVal);
                                    additionalAmount = extracontemporaryConcept.Amount;
                                }
                            }

                            if (item.PaymentType == ConstantHelpers.PLACE_OF_PAYMENT.CASH)//CAJA
                            {
                                var invoice = await _invoiceService.GetByData(date, item.Serie, item.Receipt, item.Amount);
                                if (invoice == null)
                                    return BadRequest($"Datos del pago {item.Serie}-{item.Receipt} no son válidos.");

                                var payments = await _paymentService.GetPaymentListByInvoiceId(invoice.Id);

                                if (payments.Any(x => x.WasBankPaymentUsed))
                                    return BadRequest($"El pago {item.Serie}-{item.Receipt} ya fue utilizado");

                                if (appTermAdmissionType.ApplicationTerm.ExtraStartDate.HasValue && appTermAdmissionType.ApplicationTerm.ExtraEndDate.HasValue)
                                {
                                    var startDate = appTermAdmissionType.ApplicationTerm.ExtraStartDate.Value;
                                    var endDate = appTermAdmissionType.ApplicationTerm.ExtraEndDate.Value;

                                    if (startDate.Date <= date.Date && date.Date <= endDate.Date && !string.IsNullOrEmpty(extracontemporaryId))
                                    {
                                        var extracontemporaryIdVal = Guid.Parse(extracontemporaryId);
                                        var extracontemporaryConcept = await _conceptService.GetConcept(extracontemporaryIdVal);
                                        additionalAmount = extracontemporaryConcept.Amount;
                                    }
                                }

                                paymentsTotalAmount += invoice.TotalAmount;
                                //if (payments.Sum(x => x.Total) < concept.Amount + additionalAmount)
                                //    return BadRequest("El monto del recibo es menor al del concepto de la modalidad de admisión.");

                                //await SavePostulant(postulant, model);

                                foreach (var payment in payments)
                                {
                                    payment.EntityId = postulant.Id;
                                    payment.Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT;
                                    payment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                                    payment.WasBankPaymentUsed = true;
                                }
                                //await _paymentService.UpdateRange(payments);
                            }
                            else//BANCO
                            {
                                var phantompayment = await _paymentService.GetPhantomPaymentByVoucher(date, item.Sequence, item.Amount);
                                if (phantompayment == null) return BadRequest($"El voucher {item.Sequence} no es válido.");
                                if (phantompayment.WasBankPaymentUsed) return BadRequest($"El nro. de voucher {item.Sequence} ya está enlazado a otro pago");

                                paymentsTotalAmount += phantompayment.Total;

                                if (appTermAdmissionType.ApplicationTerm.ExtraStartDate.HasValue && appTermAdmissionType.ApplicationTerm.ExtraEndDate.HasValue)
                                {
                                    var startDate = appTermAdmissionType.ApplicationTerm.ExtraStartDate.Value;
                                    var endDate = appTermAdmissionType.ApplicationTerm.ExtraEndDate.Value;
                                    //var date = payment.PaymentDate.Value.ToDefaultTimeZone();

                                    if (startDate.Date <= date.Date && date.Date <= endDate.Date && !string.IsNullOrEmpty(extracontemporaryId))
                                    {
                                        var extracontemporaryIdVal = Guid.Parse(extracontemporaryId);
                                        var extracontemporaryConcept = await _conceptService.GetConcept(extracontemporaryIdVal);
                                        additionalAmount = extracontemporaryConcept.Amount;
                                    }
                                }

                                phantompayment.EntityId = postulant.Id;
                                phantompayment.Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT;
                                phantompayment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                                phantompayment.WasBankPaymentUsed = true;
                                //await _paymentService.Update(payment);
                            }
                        }

                        var total = concept.Amount + additionalAmount;
                        var discount = total * discountPercentage;
                        total -= discount;

                        if (paymentsTotalAmount < total)
                            return BadRequest("El monto pagado es menor al monto del concepto de la modalidad de admisión");

                        await SavePostulant(postulant, model);
                    }
                }
                else //si no requiere voucher crear deuda y guardar al postulante
                {
                    //generar la deuda
                    await SavePostulant(postulant, model);

                    var total = concept.Amount;
                    var subtotal = total;
                    var igvAmount = 0.00M;

                    var discount = total * discountPercentage;
                    total -= discount;

                    if (concept.IsTaxed)
                    {
                        subtotal = discount + total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                        igvAmount = total + discount - subtotal;
                    }

                    var debt = new Payment
                    {
                        EntityId = postulant.Id,
                        Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT,
                        Status = ConstantHelpers.PAYMENT.STATUS.PENDING,
                        ConceptId = concept.Id,
                        Description = concept.Description,
                        SubTotal = subtotal,
                        IgvAmount = igvAmount,
                        Total = total,
                        Discount = discount,
                        TermId = appTermAdmissionType.ApplicationTerm.TermId
                    };
                    await _paymentService.Insert(debt);
                    showPaymentPdf = true;

                    if (!string.IsNullOrEmpty(extracontemporaryId))
                    {
                        var extracontemporaryIdVal = Guid.Parse(extracontemporaryId);
                        var extracontemporaryConcept = await _conceptService.GetConcept(extracontemporaryIdVal);
                        if (appTermAdmissionType.ApplicationTerm.ExtraStartDate.HasValue && appTermAdmissionType.ApplicationTerm.ExtraEndDate.HasValue)
                        {
                            var startDate = appTermAdmissionType.ApplicationTerm.ExtraStartDate.Value;
                            var endDate = appTermAdmissionType.ApplicationTerm.ExtraEndDate.Value;
                            var today = DateTime.UtcNow.ToDefaultTimeZone();

                            if (startDate.Date <= today.Date && today.Date <= endDate.Date)
                            {
                                var extracontemporaryTotal = extracontemporaryConcept.Amount;
                                var extracontemporarySubtotal = extracontemporaryTotal;
                                var extracontemporaryIgvAmount = 0.00M;

                                var extracontemporaryDiscount = extracontemporaryConcept.Amount * discountPercentage;
                                extracontemporaryTotal -= extracontemporaryDiscount;

                                if (extracontemporaryConcept.IsTaxed)
                                {
                                    extracontemporarySubtotal = extracontemporaryDiscount + extracontemporaryTotal / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                                    extracontemporaryIgvAmount = extracontemporaryDiscount + extracontemporaryTotal - extracontemporarySubtotal;
                                }
                                var debtExtracontemporary = new Payment
                                {
                                    EntityId = postulant.Id,
                                    Type = ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ADMISSION,
                                    Status = ConstantHelpers.PAYMENT.STATUS.PENDING,
                                    ConceptId = extracontemporaryConcept.Id,
                                    Description = extracontemporaryConcept.Description,
                                    SubTotal = extracontemporarySubtotal,
                                    IgvAmount = extracontemporaryIgvAmount,
                                    Total = extracontemporaryTotal,
                                    Discount = extracontemporaryDiscount,
                                    TermId = appTermAdmissionType.ApplicationTerm.TermId
                                };
                                await _paymentService.Insert(debtExtracontemporary);
                            }
                        }
                    }
                }
            }

            //PAGO POR PROSPECTO
            var prospectConcetpConfi = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PROSPECT_CONCEPT);
            var enabledProspectConcept = Guid.TryParse(prospectConcetpConfi, out var prospectConceptId);

            if (enabledProspectConcept && prospectConceptId != Guid.Empty)
            {
                var prospectConcept = await _conceptService.GetConcept(prospectConceptId);

                if (prospectConcept != null)
                {
                    var total = prospectConcept.Amount;
                    var subtotal = total;
                    var igvAmount = 0.00M;

                    var discount = total * discountPercentage;
                    total -= discount;

                    if (prospectConcept.IsTaxed)
                    {
                        subtotal = discount + total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                        igvAmount = discount + total - subtotal;
                    }

                    var paymentProspectConcept = new Payment
                    {
                        EntityId = postulant.Id,
                        Type = ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT,
                        Status = ConstantHelpers.PAYMENT.STATUS.PENDING,
                        ConceptId = prospectConcept.Id,
                        Description = prospectConcept.Description,
                        SubTotal = subtotal,
                        IgvAmount = igvAmount,
                        Total = total,
                        Discount = discount,
                        TermId = appTermAdmissionType.ApplicationTerm.TermId
                    };

                    await _paymentService.Insert(paymentProspectConcept);
                }
            }
            var vocationalResultLoaded = false;

            //TEST VOCACIONAL
            if (model.VocationalTestAnswerPostulants != null)
            {
                if (model.VocationalTestAnswerPostulants.Count > 0)
                {
                    foreach (var item in model.VocationalTestAnswerPostulants)
                    {
                        foreach (var item2 in await _vocationalTestAnswerCareerService.GetVocationalTestAnswerCareersFiltered(item.VocationalTestAnswerId))
                        {
                            var vocationalTestAnswerCareerPostulant = new VocationalTestAnswerCareerPostulant()
                            {
                                PostulantId = postulant.Id,
                                VocationalTestAnswerCareerId = item2.Id
                            };
                            await _vocationalTestAnswerCareerPostulantService.Insert(vocationalTestAnswerCareerPostulant);

                        }

                    }
                    vocationalResultLoaded = true;
                }

            }

            //Si tiene habilitado los documentos
            if (enablePostulantUploadDocument && model.ModalityRequirements != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var postulantAdmissionRequirements = new List<PostulantAdmissionRequirement>();

                foreach (var item in model.ModalityRequirements)
                {
                    if (item.Document != null)
                    {
                        item.DocumentUrl = await storage.UploadFile(item.Document.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.ADM_REQUIREMENT_DOCUMENT,
                        Path.GetExtension(item.Document.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);


                        var postulantAdmissionRequirement = new PostulantAdmissionRequirement
                        {
                            PostulantId = postulant.Id,
                            AdmissionRequirementId = item.Id,
                            File = item.DocumentUrl
                        };
                        postulantAdmissionRequirements.Add(postulantAdmissionRequirement);
                    }
                }

                if (postulantAdmissionRequirements.Count > 0) await _postulantAdmissionRequirementService.InsertRange(postulantAdmissionRequirements);
            }

            //survey
            if (model.Survey.Enabled)
            {
                var surveyUser = new ApplicationTermSurveyUser
                {
                    ApplicationTermSurveyId = model.Survey.SurveyId.Value,
                    PostulantId = postulant.Id
                };

                if (model.Survey.AnswerByUser != null && model.Survey.AnswerByUser.Any())
                {
                    surveyUser.ApplicationTermSurveyAnswerByUsers = model.Survey.AnswerByUser.Select(x => new ApplicationTermSurveyAnswerByUser
                    {
                        ApplicationTermSurveyQuestionId = x.QuestionId,
                        Description = x.Response,
                        ApplicationTermSurveyAnswerId = x.AnswerId
                    }).ToList();
                }

                await _applicationTermSurveyUserService.Insert(surveyUser);
            }

            if (vocationalResultLoaded)
            {
                var vocationalResults = await _vocationalTestAnswerCareerPostulantService.GetVocationalTestAnswerCareerPostulantsFiltered(postulant.Id);
                var resultvoc = new { vocationalResults, postulantid = postulant.Id };
                return Ok(resultvoc);
            }

            var result = new { postulantid = postulant.Id, showPaymentPdf = showPaymentPdf };
            return Ok(result);

        }

        /// <summary>
        /// Valida el pago del concepto de inscripcion
        /// </summary>
        /// <param name="payment">Modelo del pago</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("validar-pagos")]
        public async Task<IActionResult> ValidatePayment(PaymentViewModel model)
        {
            var appTermAdmissionType = await _applicationTermAdmissionTypeService.Get(model.AppTermAdmissionTypeId);
            var admissionType = await _admissionTypeService.GetAdmissionTypeById(appTermAdmissionType.AdmissionTypeId);

            var extracontemporaryId = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.EXCONTEMPORARY_CONCEPT);
            var additionalAmount = 0.00M;

            var paymentsTotalAmount = 0.00M;
            foreach (var item in model.Payments)
            {
                var date = ConvertHelpers.DatepickerToUtcDateTime(item.PaymentDate);
                if (appTermAdmissionType.ApplicationTerm.ExtraStartDate.HasValue && appTermAdmissionType.ApplicationTerm.ExtraEndDate.HasValue)
                {
                    var startDate = appTermAdmissionType.ApplicationTerm.ExtraStartDate.Value;
                    var endDate = appTermAdmissionType.ApplicationTerm.ExtraEndDate.Value;

                    if (startDate.Date <= date.Date && date.Date <= endDate.Date && !string.IsNullOrEmpty(extracontemporaryId))
                    {
                        var extracontemporaryIdVal = Guid.Parse(extracontemporaryId);
                        var extracontemporaryConcept = await _conceptService.GetConcept(extracontemporaryIdVal);
                        additionalAmount = extracontemporaryConcept.Amount;
                    }
                }

                if (item.PaymentType == ConstantHelpers.PLACE_OF_PAYMENT.CASH)
                {
                    //buscar el invoice y comparar los datos ingresados por el postulante
                    var invoice = await _invoiceService.GetByData(date, item.Serie, item.Receipt, item.Amount);
                    if (invoice == null)
                        return BadRequest($"Datos del pago {item.Serie}-{item.Receipt} no son válidos.");

                    // si hay concepto diferido
                    //si necesita carpeta de admision
                    //var validateAdmissionFolder = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_ADMISSION_FOLDER));
                    //var prospectconcept = new Concept();
                    //if (validateAdmissionFolder)
                    //{
                    //    if (payment.Admissionfolder.HasValue)
                    //    {
                    //        var prospect = await _prospectService.GetByNumber(payment.Admissionfolder.Value);
                    //        prospectconcept = await _conceptService.GetConcept(prospect.ConceptId.Value);
                    //    }
                    //}

                    var payments = await _paymentService.GetPaymentListByInvoiceId(invoice.Id);
                    //var payment_ = payments.Where(x => x.ConceptId == conceptid);
                    //si existe comparar su monto pagado con el monto del concepto de la modalidad de admision
                    if (payments.Any(x => x.WasBankPaymentUsed))
                        return BadRequest($"El pago {item.Serie}-{item.Receipt} ya fue utilizado");

                    paymentsTotalAmount += invoice.TotalAmount;
                }
                else
                {
                    //buscar pagos fantasmas
                    var phantompayment = await _paymentService.GetPhantomPaymentByVoucher(date, item.Sequence, item.Amount);

                    if (phantompayment == null) return BadRequest($"El voucher {item.Sequence} no es válido.");
                    if (phantompayment.WasBankPaymentUsed) return BadRequest($"El nro. de voucher {item.Sequence} ya está enlazado a otro pago");

                    paymentsTotalAmount += phantompayment.Total;

                }
            }

            var conceptid = await GetConceptId(model.SecondaryEducationType, admissionType);
            var concept = await _conceptService.GetConcept(conceptid);

            if (paymentsTotalAmount >= (concept.Amount + additionalAmount))
            {
                return Ok(new { /*id = invoice.Id, paymentType = .PaymentType,*/ amount = paymentsTotalAmount });
            }
            else
            {
                //if (validateAdmissionFolder)
                //{
                //    return BadRequest("El monto del recibo es menor al del concepto de la modalidad de admsión más su prospecto.");
                //}
                return BadRequest("El monto del recibo es menor al del concepto de la modalidad de admsión.");
            }
        }

        [HttpGet("validar-datos-pago")]
        public async Task<IActionResult> ValidatePaymentData(PaymentDataViewModel payment)
        {
            var date = ConvertHelpers.DatepickerToDatetime(payment.PaymentDate);
            if (payment.PaymentType == ConstantHelpers.PLACE_OF_PAYMENT.CASH)
            {
                //buscar el invoice y comparar los datos ingresados por el postulante
                var invoice = await _invoiceService.GetByData(date, payment.Serie, payment.Receipt, payment.Amount);
                if (invoice == null)
                    return BadRequest($"Datos del pago {payment.Serie}-{payment.Receipt} no son válidos.");

                var payments = await _paymentService.GetPaymentListByInvoiceId(invoice.Id);
                if (payments.Any(x => x.WasBankPaymentUsed))
                    return BadRequest($"El pago {payment.Serie}-{payment.Receipt} ya fue utilizado");
            }
            else
            {
                //buscar pagos fantasmas
                var phantompayment = await _paymentService.GetPhantomPaymentByVoucher(date, payment.Sequence, payment.Amount);

                if (phantompayment == null) return BadRequest($"El voucher {payment.Sequence} no es válido.");
                if (phantompayment.WasBankPaymentUsed) return BadRequest($"El nro. de voucher {payment.Sequence} ya está enlazado a otro pago");
            }

            return Ok();
        }

        [HttpGet("obtener-monto-pagar")]
        public async Task<IActionResult> GetPaymentAmount(Guid appTermAdmissionTypeId, int educationType)
        {
            var appTermAdmissionType = await _applicationTermAdmissionTypeService.Get(appTermAdmissionTypeId);
            var admissionType = await _admissionTypeService.GetAdmissionTypeById(appTermAdmissionType.AdmissionTypeId);
            var conceptid = await GetConceptId(educationType, admissionType);
            var concept = await _conceptService.GetConcept(conceptid);
            return Ok($"{concept.Amount:f2}");
        }

        /// <summary>
        /// Obtiene el concepto para pagar segun la configuracion del sistema
        /// </summary>
        /// <param name="secondaryEducationType">Tipo de educación publica o privada</param>
        /// <param name="admissionType">Tipo de Admisión</param>
        /// <returns>Retorna el identificador del concepto</returns>
        private async Task<Guid> GetConceptId(int secondaryEducationType, AdmissionType admissionType, Guid? careerId = null)
        {
            var conceptid = new Guid();
            var deferredConcept = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT));
            var specialCases = await _specialCaseService.GetAllByAdmissionTypeId(admissionType.Id);

            if (!deferredConcept)
            {
                if (admissionType.PublicSchoolConceptId.HasValue)
                    conceptid = admissionType.PublicSchoolConceptId.Value;
                if (careerId.HasValue && specialCases.Any(x => x.CareerId == careerId))
                {
                    var specialCase = specialCases.FirstOrDefault(x => x.CareerId == careerId);
                    if (specialCase.IsExonerated) conceptid = new Guid();
                    else conceptid = specialCase.PublicConceptId.HasValue ? specialCase.PublicConceptId.Value : Guid.Empty;
                }
            }
            else
            {
                switch (secondaryEducationType)
                {
                    case ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC:
                        conceptid = admissionType.PublicSchoolConceptId.HasValue ? admissionType.PublicSchoolConceptId.Value : Guid.Empty;
                        break;
                    case ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE:
                        conceptid = admissionType.PrivateSchoolConceptId.HasValue ? admissionType.PrivateSchoolConceptId.Value : Guid.Empty;
                        break;
                    case ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN:
                        conceptid = admissionType.ForeignSchoolConceptId.HasValue ? admissionType.ForeignSchoolConceptId.Value : Guid.Empty;
                        break;
                }

                if (careerId.HasValue && specialCases.Any(x => x.CareerId == careerId))
                {
                    var specialCase = specialCases.FirstOrDefault(x => x.CareerId == careerId);
                    if (specialCase.IsExonerated) conceptid = new Guid();
                    else
                    {
                        switch (secondaryEducationType)
                        {
                            case ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC:
                                conceptid = specialCase.PublicConceptId.HasValue ? specialCase.PublicConceptId.Value : Guid.Empty;
                                break;
                            case ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE:
                                conceptid = specialCase.PrivateConceptId.HasValue ? specialCase.PrivateConceptId.Value : Guid.Empty;
                                break;
                            case ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN:
                                conceptid = specialCase.ForeignConceptId.HasValue ? specialCase.ForeignConceptId.Value : Guid.Empty;
                                break;
                        }
                    }
                }
            }

            return conceptid;
        }

        /// <summary>
        /// Valida que le postulante no este en otro proceso activo
        /// </summary>
        /// <param name="AppTermAdmissionTypeId">Identificador del periodo de aplicacion por tipo de admisión</param>
        /// <param name="document">DNI</param>
        /// <param name="folder">Folder del prospecto</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("validar")]
        public async Task<IActionResult> Validate(ValidateViewModel model)
        {
            var appTermAdmissionType = await _applicationTermAdmissionTypeService.Get(model.AppTermAdmissionTypeId);
            var admissionType = await _admissionTypeService.GetAdmissionTypeById(appTermAdmissionType.AdmissionTypeId);

            var conceptEducationPublic = await GetConceptId(ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC, admissionType);
            var conceptEducationPrivate = await GetConceptId(ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE, admissionType);

            if (!(appTermAdmissionType.ApplicationTerm.InscriptionStartDate <= DateTime.UtcNow && DateTime.UtcNow <= appTermAdmissionType.ApplicationTerm.InscriptionEndDate)
                && !(appTermAdmissionType.ApplicationTerm.ExtraStartDate <= DateTime.UtcNow && DateTime.UtcNow <= appTermAdmissionType.ApplicationTerm.ExtraEndDate))
            {
                //return BadRequest("El proceso seleccionado ya no se encuentra disponible");
                ErrorToastMessage("El proceso seleccionado ya no se encuentra disponible");
                return RedirectToAction("Index");
            }

            //VERIFICAR QUE EL POSTULANTE NO ESTE EN OTRO PROCESO ACTIVO
            var existpostulant = await _postulantService.GetPostulantByDniIdAndActiveApplicationTerms(model.Document);
            if (existpostulant)
            {
                //return BadRequest("Ya se ha postulado en otro proceso activo");
                ErrorToastMessage("Ya se ha postulado en otro proceso activo");
                return RedirectToAction("Index");
            }

            var students = await _studentService.GetByDni(model.Document);
            var enableStudentInscription = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.ENABLE_STUDENT_INSCRIPTION));
            if (!enableStudentInscription)
            {
                if (students.Any(x => x.Status != ConstantHelpers.Student.States.RESIGNATION
                && x.Status != ConstantHelpers.Student.States.GRADUATED
                && x.Status != ConstantHelpers.Student.States.BACHELOR))
                {
                    //return BadRequest("La persona ya esta estudiando y no puede postular a una segunda escuela a la par");
                    ErrorToastMessage("La persona ya esta estudiando y no puede postular a una segunda escuela a la par");
                    return RedirectToAction("Index");
                }
            }

            var validateGraduateAdmission = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_GRADUATE_ADMISSION_TYPE));
            if (validateGraduateAdmission)
            {
                if (students.Any(x => x.Status == ConstantHelpers.Student.States.GRADUATED
                || x.Status == ConstantHelpers.Student.States.BACHELOR))
                {
                    if (!admissionType.IsGraduateAdmissionType)
                    {
                        //return BadRequest("Los egresados deben inscribirse por la modalidad para graduados");
                        ErrorToastMessage("Los egresados deben inscribirse por la modalidad para graduados");
                        return RedirectToAction("Index");
                    }
                }
            }

            if (admissionType.IsInternalTransfer)
            {
                if (students.Count == 0 || students.All(x => x.Status == ConstantHelpers.Student.States.EXPELLED))
                {
                    //return BadRequest("Debe contar con una matricula previa para inscribirse por la modalidad de traslado interno");
                    ErrorToastMessage("Debe contar con una matricula previa para inscribirse por la modalidad de traslado interno");
                    return RedirectToAction("Index");
                }
                if (admissionType.IsGraduateAdmissionType)
                    if (!students.Any(x => x.Status == ConstantHelpers.Student.States.GRADUATED || x.Status == ConstantHelpers.Student.States.BACHELOR))
                    {
                        //return BadRequest("Debe contar con una matricula previa para inscribirse por la modalidad de traslado interno");
                        ErrorToastMessage("Debe contar con una matricula previa para inscribirse por la modalidad de traslado interno");
                        return RedirectToAction("Index");
                    }
            }

            if (await _sanctionedPostulantService.SanctionedDNI(model.Document, appTermAdmissionType.ApplicationTermId))
            {
                //return BadRequest($"El documento {model.Document} se encuentra sancionado.");
                ErrorToastMessage($"El documento {model.Document} se encuentra sancionado.");
                return RedirectToAction("Index");
            }

            var paymentBenefit = await _postulantBenefitService.GetByDocument(model.Document);
            var discountPercentage = 0.0M;
            if (paymentBenefit != null && paymentBenefit.ApplicationTermId == appTermAdmissionType.ApplicationTermId)
            {
                discountPercentage = 0.5M;

            }

            var previouspayment = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK));
            if (previouspayment && !admissionType.IsExonerated && discountPercentage != 1)
            {
                var validatePreviousPayment = int.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PREVIOUS_PAYMENT_TYPE));

                var extracontemporaryId = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.EXCONTEMPORARY_CONCEPT);

                if (validatePreviousPayment == ConstantHelpers.PREVIOUS_PAYMENT_TYPE.VALIDATE_DNI)
                {
                    var client = await _externalUserService.GetByDni(model.Document);

                    if (client is null)
                    {
                        //return BadRequest($"No se encontraron pagos asociados al documento {model.Document}");
                        ErrorToastMessage($"No se encontraron pagos asociados al documento {model.Document}");
                        return RedirectToAction("Index");
                    }
                    var paymentsByClient = await _paymentService.GetPaymentsByClientId(client.Id, CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID);
                    paymentsByClient = paymentsByClient.Where(x => !x.WasBankPaymentUsed).ToList();

                    if (paymentsByClient is null || !paymentsByClient.Any())
                    {
                        //return BadRequest($"No se encontraron pagos asociados al documento {model.Document}");
                        ErrorToastMessage($"No se encontraron pagos asociados al documento {model.Document}");
                        return RedirectToAction("Index");
                    }

                    var conceptPublic = await _conceptService.GetConcept(conceptEducationPublic);
                    var conceptPrivate = await _conceptService.GetConcept(conceptEducationPrivate);

                    var minAmount = conceptPublic?.Amount > conceptPrivate?.Amount ? conceptPrivate?.Amount : conceptPublic?.Amount;

                    if (appTermAdmissionType.ApplicationTerm.ExtraStartDate.HasValue && appTermAdmissionType.ApplicationTerm.ExtraEndDate.HasValue)
                    {
                        var startDate = appTermAdmissionType.ApplicationTerm.ExtraStartDate.Value;
                        var endDate = appTermAdmissionType.ApplicationTerm.ExtraEndDate.Value;
                        var date = paymentsByClient.FirstOrDefault().PaymentDate.Value.ToDefaultTimeZone();

                        if (startDate.Date <= date.Date && date.Date <= endDate.Date && !string.IsNullOrEmpty(extracontemporaryId))
                        {
                            var extracontemporaryIdVal = Guid.Parse(extracontemporaryId);
                            var extracontemporaryConcept = await _conceptService.GetConcept(extracontemporaryIdVal);
                            minAmount += extracontemporaryConcept.Amount;
                        }
                    }

                    if (minAmount > paymentsByClient.Sum(y => y.Total))
                    {
                        //return BadRequest("El monto pagado es menor al monto mínimo requerido");
                        ErrorToastMessage($"El monto pagado es menor al monto mínimo requerido");
                        return RedirectToAction("Index");
                    }
                }

                if (validatePreviousPayment == ConstantHelpers.PREVIOUS_PAYMENT_TYPE.VALIDATE_VOUCHER)
                {
                    if (model.Payments == null || model.Payments.Count == 0)
                    {
                        //return BadRequest("Debe ingresar los datos del pago previo");
                        ErrorToastMessage($"Debe ingresar los datos del pago previo");
                        return RedirectToAction("Index");
                    }
                    //if (!voucher.HasValue || voucher == Guid.Empty || !type.HasValue || type == 0)
                    //    return BadRequest("Debe ingresar los datos del pago previo");

                    var conceptid = await GetConceptId(model.SecondaryEducationType, admissionType);
                    var concept = await _conceptService.GetConcept(conceptid);
                    var minAmount = concept.Amount;
                    var additionalAmount = 0.00M;

                    var paymentsTotalAmount = 0.00M;
                    foreach (var item in model.Payments)
                    {
                        var date = ConvertHelpers.DatepickerToDatetime(item.PaymentDate);
                        if (appTermAdmissionType.ApplicationTerm.ExtraStartDate.HasValue && appTermAdmissionType.ApplicationTerm.ExtraEndDate.HasValue)
                        {
                            var startDate = appTermAdmissionType.ApplicationTerm.ExtraStartDate.Value;
                            var endDate = appTermAdmissionType.ApplicationTerm.ExtraEndDate.Value;

                            if (startDate.Date <= date.Date && date.Date <= endDate.Date && !string.IsNullOrEmpty(extracontemporaryId))
                            {
                                var extracontemporaryIdVal = Guid.Parse(extracontemporaryId);
                                var extracontemporaryConcept = await _conceptService.GetConcept(extracontemporaryIdVal);
                                additionalAmount = extracontemporaryConcept.Amount;
                            }
                        }

                        if (item.PaymentType == ConstantHelpers.PLACE_OF_PAYMENT.CASH)//CAJA
                        {
                            var invoice = await _invoiceService.GetByData(date, item.Serie, item.Receipt, item.Amount);
                            if (invoice == null)
                            {
                                //return BadRequest($"Datos del pago {item.Serie}-{item.Receipt} no son válidos.");
                                ErrorToastMessage($"Datos del pago {item.Serie}-{item.Receipt} no son válidos.");
                                return RedirectToAction("Index");
                            }
                            var payments = await _paymentService.GetPaymentListByInvoiceId(invoice.Id);

                            if (payments.Any(x => x.WasBankPaymentUsed))
                            {
                                //return BadRequest($"El pago {item.Serie}-{item.Receipt} ya fue utilizado");
                                ErrorToastMessage($"El pago {item.Serie}-{item.Receipt} ya fue utilizado");
                                return RedirectToAction("Index");
                            }

                            paymentsTotalAmount += invoice.TotalAmount;
                        }
                        else//BANCO
                        {
                            var phantompayment = await _paymentService.GetPhantomPaymentByVoucher(date, item.Sequence, item.Amount);

                            if (phantompayment == null)
                            {
                                //return BadRequest($"El voucher {item.Sequence} no es válido.");
                                ErrorToastMessage($"El voucher {item.Sequence} no es válido.");
                                return RedirectToAction("Index");
                            }
                            if (phantompayment.WasBankPaymentUsed)
                            {
                                //return BadRequest($"El nro. de voucher {item.Sequence} ya está enlazado a otro pago");
                                ErrorToastMessage($"El nro. de voucher {item.Sequence} ya está enlazado a otro pago");
                                return RedirectToAction("Index");
                            }
                            paymentsTotalAmount += phantompayment.Total;
                        }
                    }

                    if (paymentsTotalAmount < minAmount + additionalAmount)
                    {
                        //return BadRequest("El monto pagado es menor al monto mínimo requerido");
                        ErrorToastMessage($"El monto pagado es menor al monto mínimo requerido");
                        return RedirectToAction("Index");

                    }
                }
            }

            //VERIFICAR QUE EL PROSPECTO SEA CORRECTO
            var validateAdmissionFolder = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_ADMISSION_FOLDER));
            if (validateAdmissionFolder)
            {
                if (model.Folder.HasValue)
                {
                    var exist = await _prospectService.Exists(model.Folder.Value);
                    if (!exist)
                    {
                        //return BadRequest("La carpeta ingresada no es válida");
                        ErrorToastMessage($"La carpeta ingresada no es válida");
                        return RedirectToAction("Index");
                    }
                }
                else
                {
                    //return BadRequest("La carpeta ingresada no es válida");
                    ErrorToastMessage($"La carpeta ingresada no es válida");
                    return RedirectToAction("Index");
                }
            }

            //return RedirectToAction("_ApplicationForm", new { data = model });
            return await _ApplicationForm(model);
        }

        /// <summary>
        /// Obtiene la ficha de postulacion por dni
        /// </summary>
        /// <param name="document">DNI del postulante</param>
        /// <param name="appTermAdmissionTypeId">Identificador del periodo de aplicacion por tipo de admisión</param>
        /// <param name="folder">Indicador del folder de admisión</param>
        /// <returns>Retorna una vista</returns>
        //[HttpGet("ficha-postulacion/{document}/{appTermAdmissionTypeId}")]
        [HttpPost("ficha-postulacion")]
        //public async Task<IActionResult> _ApplicationForm(ValidateViewModel model /*string document, Guid appTermAdmissionTypeId, int? folder = null, List<PaymentDataViewModel> payments = null, int? type = null*/)
        public async Task<IActionResult> _ApplicationForm(ValidateViewModel data)
        {
            //VERIFICAR QUE EL POSTULANTE NO ESTE EN OTRO PROCESO ACTIVO
            var existpostulant = await _postulantService.GetPostulantByDniIdAndActiveApplicationTerms(data.Document);
            if (existpostulant)
            {
                return BadRequest("Ya se ha postulado en otro proceso activo");
            }
            var appTermAdmissionType = await _applicationTermAdmissionTypeService.Get(data.AppTermAdmissionTypeId);

            var requirements = new List<ModalityRequirement>();

            var hasVocationalTest = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VOCATIONAL_TEST_VISIBILITY_FLAG));
            var vocationalTestRequired = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VOCATIONAL_TEST_REQUIRED_FLAG));
            var previouspayment = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK));

            var validatePreviousPayment = int.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PREVIOUS_PAYMENT_TYPE));

            var enablePostulantUploadDocument = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.ENABLE_POSTULANT_UPLOAD_DOCUMENT));
            var enablePostulantUploadPicture = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PICTURE));
            var postulantUploadPictureRequired = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_PICTURE_REQUIRED));

            if (enablePostulantUploadDocument)
            {
                var admissionRequirements = await _admissionRequirementService.GetAdmissionRequirementByAdmissionTypeId(appTermAdmissionType.AdmissionTypeId);
                requirements = admissionRequirements.Select(x => new ModalityRequirement
                {
                    Requirement = x.Name,
                    Id = x.Id,
                    IsOptional = x.IsOptional
                }).ToList();
            }
            //var hasUniversityPreparation = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VOCATIONAL_TEST_VISIBILITY_FLAG));
            //var hasUniversityPreparationRequired = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.VOCATIONAL_TEST_VISIBILITY_FLAG));


            var lstPostulantSections = await _postulantCardSectionService.GetConfiguration(appTermAdmissionType.AdmissionTypeId);
            var vocationalTestQuestions = await _vocationalTestQuestionService.GetActiveVocationalTestQuestions();
            var currentTerm = await _applicationTermService.GetWithTerm(appTermAdmissionType.ApplicationTermId);
            var termAndConditions = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.TERMS_AND_CONDITIONS);
            var imageWidth = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_INSCRIPTION_IMAGE_WIDTH));
            var imageHeight = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_INSCRIPTION_IMAGE_HEIGHT));
            var messageForYounger = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.MESSAGE_FOR_YOUNGER);

            var model = new IndexViewModel()
            {
                TermAndConditions = termAndConditions,
                CanUploadPicture = enablePostulantUploadPicture,
                UploadPictureRequired = postulantUploadPictureRequired,
                ApplicationTerm = currentTerm.Name,
                HasVocationalTest = hasVocationalTest,
                postulantCardSections = lstPostulantSections,
                VocationalTestQuestions = vocationalTestQuestions,
                HasVoucher = previouspayment && !appTermAdmissionType.AdmissionType.IsExonerated && validatePreviousPayment != ConstantHelpers.PREVIOUS_PAYMENT_TYPE.VALIDATE_DNI,
                VocationalTestRequired = vocationalTestRequired,
                AppTermAdmissionTypeId = data.AppTermAdmissionTypeId,
                ApplicationTermId = appTermAdmissionType.ApplicationTermId,
                Admissionfolder = data.Folder,
                IsPostulantDocumentEnabled = enablePostulantUploadDocument,
                ModalityRequirements = requirements,
                MessageForYounger = messageForYounger,
                //HasUniversityPreparation=hasUniversityPreparation,
                //HasUniversityPreparationRequired=hasUniversityPreparationRequired,
                ImageHeight = imageHeight,
                ImageWidth = imageWidth,
                //Voucher = voucher,
                Payments = data.Payments,
                //PaymentType = type
            };

            var pideIntegrated = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.PIDE_INTEGRATED));

            if (pideIntegrated)
            {
                var reniecUser = await _userService.GetReniecUserByDni(data.Document);

                if (reniecUser != null)
                {
                    model.Name = reniecUser.Name;
                    model.PaternalLastName = reniecUser.PaternalSurname;
                    model.MaternalLastName = reniecUser.MaternalSurname;
                    model.Address = reniecUser.Address;
                    model.DocumentType = reniecUser.DocumentType;
                    model.ReniecPictureBase64 = reniecUser.Picture;
                    model.PideSuccessfulRequest = true;
                }
            }

            //Survey

            var survey = await _applicationTermSurveyService.GetByApplicationTermId(currentTerm.Id);

            model.Survey = new SurveyViewModel
            {
                Enabled = survey != null,
            };

            if (survey != null)
            {
                var questions = await _applicationTermSurveyQuestionService.GetQuestionsBySurveyId(survey.Id);

                model.Survey.SurveyId = survey.Id;
                model.Survey.Name = survey.Name;
                model.Survey.Questions = questions.Select(x => new SurveyQuestionViewModel
                {
                    Id = x.Id,
                    Description = x.Description,
                    Type = x.Type,
                    SurveyAnswers = x.ApplicationTermSurveyAnswers.Select(y => new SurveyAnswerViewModel
                    {
                        Id = y.Id,
                        Description = y.Description
                    }).ToList()
                }).ToList();
            }

            model.IsChannelsEnabled = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION));
            model.RequireAcademicProgramId = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.AdmissionManagement.INSCRIPTION_REQUIRE_ACADEMIC_PROGRAM));

            return View("_ApplicationForm", model);
        }

        /// <summary>
        /// Obtiene los periodos de admision
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-periodos-admision")]
        public async Task<IActionResult> GetActiveApplicationTerms()
        {
            return Ok(await _applicationTermService.GetAvailableInscriptionApplicationTerms());
        }

        /// <summary>
        /// Obtiene las modalidades de admisión según el perido de aplicación
        /// </summary>
        /// <param name="applicationTermId"></param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-modalidades-admision/{applicationTermId}")]
        public async Task<IActionResult> GetApplicationTermAdmissionTypeTypes(Guid applicationTermId)
        {
            return Ok(await _applicationTermAdmissionTypeService.GetByApplicationTermIdSelect2(applicationTermId));
        }

        /// <summary>
        /// Obtiene los tipos de admision según el periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-modalidades-admision/v2/{applicationTermId}")]
        public async Task<IActionResult> GetAdmissionTypes(Guid applicationTermId)
        {
            return Ok(await _applicationTermAdmissionTypeService.GetByApplicationTermId(applicationTermId));
        }

        /// <summary>
        /// Guarda la información del postulante según el viewModel
        /// </summary>
        /// <param name="postulant">Entidad del postulante a editar</param>
        /// <param name="model">Modelo con los parametros a guardar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        private async Task SavePostulant(ENTITIES.Models.Admission.Postulant postulant, IndexViewModel model)
        {
            /* General Information */
            postulant.Name = model.Name;
            postulant.PaternalSurname = model.PaternalLastName;
            postulant.MaternalSurname = model.MaternalLastName;
            postulant.Document = model.Document;
            postulant.DocumentType = model.DocumentType;
            postulant.Sex = model.Sex == 0 ? 1 : model.Sex;
            //postulant.NationalityCountryId = _context.Countries.First(x => x.Code.Equals(model.NationalityCountryCode)).Id;
            postulant.NationalityCountryId = (await _countryService.Get(Guid.Parse(model.NationalityCountryCode))).Id;
            postulant.MaritalStatus = model.MaritalStatus;
            postulant.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            postulant.Childrens = model.Childrens;

            //postulant.OriginalPeople = model.OriginalPeople;
            //postulant.IsAfroperuvian = model.IsAfroperuvian;
            //postulant.IsAsianDescendant = model.IsAsianDescendant;

            postulant.RacialIdentity = model.RacialIdentity <= 0 ? ConstantHelpers.Student.RacialIdentity.OTHER : model.RacialIdentity;
            if (model.RacialIdentity == ConstantHelpers.Student.RacialIdentity.NATIVE && ConstantHelpers.OriginalLanguage.VALUES.ContainsKey(model.RacialIdentityCommunity))
                postulant.OriginalPeople = ConstantHelpers.OriginalLanguage.VALUES[model.RacialIdentityCommunity];

            /* Birth Place */
            //postulant.BirthCountryId = _context.Countries.First(x => x.Code.Equals(model.BirthCountryCode)).Id;
            var birthCountry = await _countryService.Get(Guid.Parse(model.BirthCountryCode));
            postulant.BirthCountryId = birthCountry.Id;
            if (birthCountry.Code.ToUpper().Equals("PE"))
            {
                postulant.BirthDepartmentId = model.BirthDepartmentId;
                postulant.BirthProvinceId = model.BirthProvinceId;
                postulant.BirthDistrictId = model.BirthDistrictId;
            }

            /* Address */
            postulant.DepartmentId = model.DepartmentId;
            postulant.ProvinceId = model.ProvinceId;
            postulant.DistrictId = model.DistrictId;
            postulant.Address = model.Address;

            /* Contact Information */
            postulant.Email = model.Email;
            postulant.Phone1 = model.Phone1;
            postulant.Phone2 = model.Phone2;

            /* Job */
            postulant.WorkingCurrently = model.WorkingCurrently;
            if (model.WorkingCurrently)
            {
                postulant.Occupation = model.Occupation;
                postulant.EmploymentStatus = model.EmploymentStatus;
                postulant.Business = model.Business;
            }

            /* Representative */
            postulant.Representative = model.Representative;
            if (postulant.Representative != ConstantHelpers.REPRESENTATIVE_TYPE.NONE)
            {
                postulant.RepresentativeName = model.RepresentativeName;
                postulant.RepresentativeOcupation = model.RepresentativeOccupation;
                postulant.RepresentativePhone = model.RepresentativePhone;
                postulant.RepresentativeEmail = model.RepresentativeEmail;
                postulant.RepresentativeBusiness = model.RepresentativeBusiness;
                postulant.RepresentativeRelation = (postulant.Representative == ConstantHelpers.REPRESENTATIVE_TYPE.OTHER) ? model.RepresentativeRelation
                    : EnumHelpers.GetDescription((ConstantHelpers.RepresentativeType)postulant.Representative);
            }

            /* Secondary Education */
            if (model.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN)
            {
                postulant.SecondaryEducationSchoolId = null;
                postulant.SecondaryEducationType = model.SecondaryEducationType;
                postulant.SecondaryEducationTypeOther = "";
                postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
                postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished != ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;
                postulant.SecondaryEducationName = string.IsNullOrEmpty(model.SecondaryEducationName) ? string.Empty : model.SecondaryEducationName;
                postulant.SecondaryEducationAddress = model.SecondaryEducationAddress;
                postulant.SecondaryEducationDepartmentId = null;
                postulant.SecondaryEducationProvinceId = null;
                postulant.SecondaryEducationDistrictId = null;
                postulant.SecondaryEducationStarts = !string.IsNullOrEmpty(model.SecondaryEducationStarts) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}")
                    : !string.IsNullOrEmpty(model.SuperiorEducationStarts1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts1}") : DateTime.UtcNow;
                if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                    postulant.SecondaryEducationEnds = !string.IsNullOrEmpty(model.SecondaryEducationEnds) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}")
                        : !string.IsNullOrEmpty(model.SuperiorEducationEnds1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds1}") : (DateTime?)null;
            }
            else
            {
                var school = await _schoolService.Get(model.SecondaryEducationSchoolId);

                if (school == null)
                {
                    postulant.SecondaryEducationSchoolId = null;
                    postulant.SecondaryEducationType = model.SecondaryEducationType;
                    postulant.SecondaryEducationTypeOther = string.Empty;
                    postulant.SecondaryEducationFinished = ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES;
                    postulant.SecondaryEducationFinishedOther = string.Empty;
                    postulant.SecondaryEducationName = string.Empty;
                    postulant.SecondaryEducationAddress = string.Empty;
                    postulant.SecondaryEducationDepartmentId = null;
                    postulant.SecondaryEducationProvinceId = null;
                    postulant.SecondaryEducationDistrictId = null;
                    postulant.SecondaryEducationStarts = !string.IsNullOrEmpty(model.SecondaryEducationStarts) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}")
                        : !string.IsNullOrEmpty(model.SuperiorEducationStarts1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts1}") : DateTime.UtcNow;
                    if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                        postulant.SecondaryEducationEnds = !string.IsNullOrEmpty(model.SecondaryEducationEnds) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}")
                            : !string.IsNullOrEmpty(model.SuperiorEducationEnds1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds1}") : (DateTime?)null;
                }
                else
                {
                    var schoolType = school.Type == ConstantHelpers.Admission.School.Type.PRIVATE_SCHOOL
                    ? ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE : ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC;

                    postulant.SecondaryEducationSchoolId = school.Id;
                    postulant.SecondaryEducationType = schoolType;
                    postulant.SecondaryEducationTypeOther = "";
                    postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
                    postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished != ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;
                    postulant.SecondaryEducationName = school.Name;
                    postulant.SecondaryEducationAddress = school.Address;
                    postulant.SecondaryEducationDepartmentId = school.DepartmentId != Guid.Empty ? school.DepartmentId : (Guid?)null;
                    postulant.SecondaryEducationProvinceId = school.ProvinceId != Guid.Empty ? school.ProvinceId : (Guid?)null;
                    postulant.SecondaryEducationDistrictId = school.DistrictId != Guid.Empty ? school.DistrictId : (Guid?)null;
                    postulant.SecondaryEducationStarts = !string.IsNullOrEmpty(model.SecondaryEducationStarts) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}")
                        : !string.IsNullOrEmpty(model.SuperiorEducationStarts1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts1}") : DateTime.UtcNow;
                    if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                        postulant.SecondaryEducationEnds = !string.IsNullOrEmpty(model.SecondaryEducationEnds) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}")
                            : !string.IsNullOrEmpty(model.SuperiorEducationEnds1) ? ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds1}") : (DateTime?)null;

                }
            }

            /* Studies */
            //postulant.HasOtherSuperiorEducation = model.HasOtherSuperiorEducation;
            postulant.HasOtherSuperiorEducation = string.IsNullOrEmpty(model.SuperiorEducationInstitution1) ? false : true;

            postulant.SuperiorEducationInstitution1 = model.SuperiorEducationInstitution1;
            postulant.SuperiorEducationCareer1 = model.SuperiorEducationCareer1;
            postulant.SuperiorEducationFinished1 = model.SuperiorEducationFinished1;

            if (!string.IsNullOrEmpty(model.SuperiorEducationStarts1))
                postulant.SuperiorEducationStarts1 = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts1}");

            postulant.SuperiorEducationObtainedDegree1 = model.SuperiorEducationObtainedDegree1;
            if (model.SuperiorEducationFinished1)
                postulant.SuperiorEducationEnds1 = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds1}");

            if (model.HasTwoSuperiorEducations)
            {
                postulant.SuperiorEducationInstitution2 = model.SuperiorEducationInstitution2;
                postulant.SuperiorEducationCareer2 = model.SuperiorEducationCareer2;
                postulant.SuperiorEducationFinished2 = model.SuperiorEducationFinished2;
                postulant.SuperiorEducationStarts2 = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationStarts2}");
                postulant.SuperiorEducationObtainedDegree2 = model.SuperiorEducationObtainedDegree2;
                if (model.SuperiorEducationFinished2)
                    postulant.SuperiorEducationEnds2 = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SuperiorEducationEnds2}");
            }

            /* Admission */
            postulant.BroadcastMedium = model.BroadcastMedium;
            postulant.BroadcastMediumOther = (model.BroadcastMedium != ConstantHelpers.BROADCAST_MEDIUM.OTHER) ? "" : model.BroadcastMediumOther;

            if (model.ExamCampusId.HasValue && model.ExamCampusId.Value != Guid.Empty) postulant.ExamCampusId = model.ExamCampusId;
            if (model.CampusId == Guid.Empty) postulant.CampusId = (await _campusService.GetFirstCampus()).Id;
            else postulant.CampusId = model.CampusId;

            postulant.ChannelId = model.ChannelId == Guid.Empty ? (Guid?)null : model.ChannelId;
            //var academicProgram = await _academicProgramService.Get(model.AcademicProgramId);
            postulant.CareerId = model.CareerId;
            postulant.AcademicProgramId = model.AcademicProgramId == Guid.Empty ? (Guid?)null : model.AcademicProgramId;

            //postulant.AdmissionTypeId = model.PostulationTypeId;
            //postulant.ApplicationTermId = (await _applicationTermService.GetActiveTerm()).Id;
            postulant.RegisterDate = DateTime.UtcNow;

            // Upload Picture
            if (!string.IsNullOrEmpty(model.urlCropImg))
            {
                var storage = new CloudStorageService(_storageCredentials);
                var imgArray1 = model.urlCropImg.Split(";");
                var imgArray2 = imgArray1[1].Split(",");

                var newImage = Convert.FromBase64String(imgArray2[1]);
                var rnd = new Random();
                var imageName = rnd.Next(10000).ToString() + ".png";

                using (var stream = new MemoryStream(newImage))
                {
                    if (!string.IsNullOrEmpty(model.PictureUrl))
                        await storage.TryDelete(model.PictureUrl.Split('/').Last(), ConstantHelpers.CONTAINER_NAMES.POSTULANT_PHOTOS);

                    postulant.Picture = await storage.UploadFile(stream, ConstantHelpers.CONTAINER_NAMES.POSTULANT_PHOTOS,
                        System.IO.Path.GetExtension(imageName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
                }
                //if (!string.IsNullOrEmpty(postulant.Picture))
                //    await storage.TryDelete(postulant.Picture, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
                //postulant.Picture = await storage.UploadFile(model.Picture.OpenReadStream(),
                //    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE,
                //    Path.GetExtension(model.Picture.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
            }

            //Upload Pide Picture
            if (!string.IsNullOrEmpty(model.ReniecPictureBase64))
            {
                var storage = new CloudStorageService(_storageCredentials);
                var reniecPicture = Convert.FromBase64String(model.ReniecPictureBase64);

                using (var stream = new MemoryStream(reniecPicture))
                {
                    postulant.ReniecPicture = await storage.UploadFile(stream, "pideadmision",
                        System.IO.Path.GetExtension(".png"), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
                }
            }

            // Upload CV
            if (model.CvPostulant != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(postulant.CvPostulant))
                    await storage.TryDelete(postulant.CvPostulant, "CvPostulant");
                postulant.CvPostulant = await storage.UploadFile(model.CvPostulant.OpenReadStream(),
                    "CvPostulant",
                    Path.GetExtension(model.CvPostulant.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
            }
            //nuevas secciones 
            //deportistas calificados
            postulant.Sport = model.Sport;
            //traslado externo
            postulant.OriginUniversity = model.OriginUniversity;
            postulant.OriginAcademicProgam = model.OriginAcademicProgam;
            postulant.LastEnrolledTermExternal = model.LastEnrolledTermExternal;
            postulant.LastEnrolledYear = model.LastEnrolledYear;
            postulant.ApprovedCredits = model.ApprovedCredits;

            //graduados o titulados
            postulant.GraduationUniversity = model.GraduationUniversity;
            postulant.GraduationAcademicProgam = model.GraduationAcademicProgam;
            postulant.StudyTerm = model.StudyTerm;
            postulant.BachelorOrGraduate = model.BachelorOrGraduate;

            //traslado interno
            postulant.InternalAcademicProgram = model.InternalAcademicProgram;
            postulant.InternalLastEnrolledTerm = model.InternalLastEnrolledTerm;
            postulant.InternalApprovedCredits = model.InternalApprovedCredits;

            //fuerzas armadas y policia nacional
            postulant.GraduationSchool = model.GraduationSchool;
            postulant.StudyTermPNP = model.StudyTermPNP;

            //preparacion universitaria 
            postulant.UniversityPreparationId = model.UniversityPreparationId;
            //voucher de pago
            //postulant.Voucher =model.Voucher;

            postulant.HasDiscapacity = model.HasDiscapacity;
            postulant.DiscapacityType = model.DiscapacityType;

            var postulantCodeUsingDNI = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.POSTULATION_CODE_USING_DNI));

            await _postulantService.InsertPostulant(postulant, postulantCodeUsingDNI);


            if (model.LanguageOriginLevels != null)
            {
                if (model.LanguageOriginLevels.Count() > 0)
                {
                    foreach (var i1 in model.LanguageOrigins)
                    {
                        foreach (var i2 in model.LanguageOriginLevels.Where(x => x.LanguageOriginKey == i1.LanguageOriginKey).ToList())
                        {
                            var postulantLanguage = new PostulantOriginalLanguage
                            {
                                Postulant = postulant,
                                Language = i1.LanguageOriginKey,
                                Level = i2.LanguageOriginLevelKey
                            };
                            await _postulantOriginalLanguageService.Insert(postulantLanguage);
                        }
                    }
                }
                else
                {
                    foreach (var i1 in model.LanguageOrigins)
                    {
                        var postulantLanguage = new PostulantOriginalLanguage
                        {
                            Postulant = postulant,
                            Language = i1.LanguageOriginKey,
                            Level = 0
                        };
                        await _postulantOriginalLanguageService.Insert(postulantLanguage);
                    }
                }
            }

        }

        /// <summary>
        /// Obtiene el documento de la declaración jurada del postulante
        /// </summary>
        /// <param name="postulantId">Identifiacor del postulante</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("declaracion-jurada/{postulantId}")]
        public async Task<IActionResult> SwornDeclarationPdf(Guid postulantId)
        {
            var postulant = await _postulantService.GetWithData(postulantId);
            //var storage = new CloudStorageService(_storageCredentials);
            var swornDeclarationNoCriminalRecordDescription = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_NO_CRIMINAL_RECORD_DESCRIPTION);

            var fingerprint1 = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FINGERPRINT_1);
            var fingerprint2 = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FINGERPRINT_2);
            var officeText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_OFFICE_TEXT);
            var title = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_TITLE);

            var isChannelsEnabled = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_CHANNEL_POSTULANT_INSCRIPTION));

            var channelText = "";
            if (isChannelsEnabled)
            {
                channelText = "---";
                if (postulant.ChannelId.HasValue)
                {
                    var channel = await _channelService.Get(postulant.ChannelId.Value);
                    channelText = channel.Name;
                }
            }
            var model = new SwornDeclarationPdfViewModel
            {
                PostulantPicture = String.IsNullOrEmpty(postulant.Picture) ? null : await GeneralHelpers.GetImageForStringPartialView(_storageCredentials, postulant.Picture),
                QrImage = GetImageQR(postulant.Id),
                QrImageDni = GetImageQR(postulant.Document),
                image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Postulant = postulant,
                SwornDeclarationNoCriminalRecordDescription = swornDeclarationNoCriminalRecordDescription,
                Fingerprint1 = fingerprint1,
                Fingerprint2 = fingerprint2,
                OfficeText = officeText,
                Channel = channelText,
                Title = title,
                BarCodeImage = GetBarCode(postulant.Document)
            };

            var postulantSections = await _postulantCardSectionService.GetConfiguration(postulant.AdmissionTypeId);
            var sectionExamCampus = postulantSections.FirstOrDefault(x => x.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.EXAM_CAMPUS);
            model.ShowExamCampus = sectionExamCampus.IsVisible;

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Declaración Jurada"
            };

            var format = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.SWORN_DECLARATION_FORMAT));

            var viewToString = string.Empty;
            if (format == 1)
            {
                viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Postulant/Views/Inscription/SwornDeclaration.cshtml", model);
            }
            else if (format == 2)
            {
                globalSettings.Orientation = DinkToPdf.Orientation.Landscape;
                globalSettings.Margins = new DinkToPdf.MarginSettings { Top = 15, Bottom = 15, Left = 5, Right = 5 };
                viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Postulant/Views/Inscription/SwornDeclarationCarne.cshtml", model);
            }

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            var date = postulant.BirthDate;
            var currentDate = DateTime.Now;
            var currentAge = currentDate.Year - date.Year;

            globalSettings.Orientation = DinkToPdf.Orientation.Portrait;

            if (currentAge < 18)
            {
                var mainPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);

                using (var outPdf = new PdfDocument())
                {
                    CopyPages(mainPdf, outPdf);
                    //CopyPages(partialPdf, outPdf);
                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                    var stream = new MemoryStream();
                    outPdf.Save(stream, false);
                    var bytess = stream.ToArray();
                    return File(bytess, "application/pdf", $"{postulant.Document}-declaración-jurada.pdf");
                }
            }
            else
            {
                string partialViewToString = await _viewRenderService.RenderToStringAsync("/Areas/Postulant/Views/Inscription/CriminalRecordSwornDeclaration.cshtml", model);

                var partialObjectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = partialViewToString,
                    WebSettings = { DefaultEncoding = "utf-8" }
                };

                var pdf2 = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { partialObjectSettings }
                };

                byte[] fileByte2 = _dinkConverter.Convert(pdf2);

                var mainPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);
                var partialPdf = PdfReader.Open(new MemoryStream(fileByte2), PdfDocumentOpenMode.Import);

                using (var outPdf = new PdfDocument())
                {
                    CopyPages(mainPdf, outPdf);
                    CopyPages(partialPdf, outPdf);
                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                    var stream = new MemoryStream();
                    outPdf.Save(stream, false);

                    var bytess = stream.ToArray();
                    //return File(bytess, "application/pdf");
                    return File(bytess, "application/pdf", $"{postulant.Document}-declaración-jurada.pdf");
                }
            }
        }

        /// <summary>
        /// Obtiene el documento de la declaración jurada del postulante
        /// </summary>
        /// <param name="postulantId">Identifiacor del postulante</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("orden-pago/{postulantId}")]
        public async Task<IActionResult> PaymentOrderPdf(Guid postulantId)
        {
            var postulant = await _postulantService.GetWithData(postulantId);
            var informationText = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_ORDER_TEXT);

            var model = new PaymentOrderViewModel
            {
                AdmissionType = postulant.AdmissionType.Name,
                Career = postulant.Career.Name,
                Code = postulant.Code,
                Document = postulant.Document,
                DocumentType = ConstantHelpers.DOCUMENT_TYPES.VALUES[postulant.DocumentType],
                EducationType = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[postulant.SecondaryEducationType],
                Name = postulant.Name,
                Surname = $"{postulant.PaternalSurname} {postulant.MaternalSurname}",
                Term = postulant.ApplicationTerm.Term.Name,
                InformationText = informationText,
            };

            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var payments = await _paymentService.GetPostulantPayments(postulantId);
            model.Amount = payments.Sum(x => x.Total);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Orden de Pago",
                DPI = 290
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Postulant/Views/Inscription/PaymentOrder.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 9,
                    Line = false,
                    Left = "",
                    Center = "Página [page] de [toPage]",
                    Right = $"{DateTime.UtcNow.ToLocalDateTimeFormat()}"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"{postulant.Code} - Orden de Pago.pdf");
        }

        /// <summary>
        /// Obtiene la vista parcial de las lenguas originarias
        /// </summary>
        /// <param name="count">Indicador del contador</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("obtener-lenguas-originarias")]
        public IActionResult _OriginLanguages(int count)
        {
            return PartialView(count);
        }

        //CODIGO QRSS
        /// <summary>
        /// Genera un codigo QRS en base al id del postulante
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <returns>Retorna un codigo QR</returns>
        private byte[] GenerarQv2(Guid postulantId)
        {
            var qrGenerator = new QRCodeGenerator();
            var URLAbsolute = HttpContext.Request.Host + "/resultados-admision?p=" + postulantId;
            var qrCodeData = qrGenerator.CreateQrCode(URLAbsolute, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(qrCodeData);
            return qrCode.GetGraphic(5);
        }

        private byte[] GenerarQR(string text)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(qrCodeData);
            return qrCode.GetGraphic(5);
        }

        /// <summary>
        /// Obtiene el QR del postulante en imagen png
        /// </summary>
        /// <param name="postulantid">Identificador del postulante</param>
        /// <returns>Retorna el QR en formato string</returns>
        private string GetImageQR(Guid postulantid)
        {
            var bitMap = GenerarQv2(postulantid);
            var finalQR = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitMap));
            return finalQR;
        }

        /// <summary>
        /// Obtiene el QR del postulante en imagen png
        /// </summary>
        /// <param name="postulantid">Identificador del postulante</param>
        /// <returns>Retorna el QR en formato string</returns>
        private string GetImageQR(string text)
        {
            var bitMap = GenerarQR(text);
            var finalQR = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitMap));
            return finalQR;
        }

        private void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
            }
        }


        private string GetBarCode(string str)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            using (var barCode = new BarcodeLib.Barcode())
            {
                using (var barcodeImage = barCode.Encode(BarcodeLib.TYPE.CODE128, str, 200, 50))
                {
                    using (var ms = new MemoryStream())
                    {
                        barcodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        byte[] imageBytes = ms.ToArray();
                        barcodeImage.Dispose();

                        return string.Format("data:image/png;base64,{0}", Convert.ToBase64String(imageBytes));
                    }
                }
            }
        }
    }
}
