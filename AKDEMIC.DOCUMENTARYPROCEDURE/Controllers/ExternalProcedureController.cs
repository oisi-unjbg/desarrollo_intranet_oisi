using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedureViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.VisaNet.Templates;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.VisaNet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.EXTERNAL_USER)]
    [Route("tramite-externo")]
    public class ExternalProcedureController : BaseController
    {
        private IWebHostEnvironment _currentEnvironment { get; set; }
        private readonly ITermService _termService;
        private readonly IUserService _userService;
        private readonly IVisaNetPaymentService _visaNetPaymentService;
        private readonly IExternalProcedureService _externalProcedureService;
        private readonly IPaymentService _paymentService;
        private readonly IConceptService _conceptService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;
        private readonly IExternalUserService _externalUserService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IUserExternalProcedureFileService _userExternalProcedureFileService;
        public ExternalProcedureController(
            ITermService termService,
            IExternalProcedureService externalProcedureService,
            IPaymentService paymentService,
            IUserService userService,
            IConceptService conceptService,
            IVisaNetPaymentService visaNetPaymentService,
            IUserExternalProcedureService userExternalProcedureService,
            IExternalUserService externalUserService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IUserExternalProcedureFileService userExternalProcedureFileService,
            IWebHostEnvironment currentEnvironment,
            AkdemicContext context
        ) : base(context)
        {
            _termService = termService;
            _externalProcedureService = externalProcedureService;
            _paymentService = paymentService;
            _conceptService = conceptService;
            _userService = userService;
            _userExternalProcedureService = userExternalProcedureService;
            _externalUserService = externalUserService;
            _storageCredentials = storageCredentials;
            _userExternalProcedureFileService = userExternalProcedureFileService;
            _currentEnvironment = currentEnvironment;
            _visaNetPaymentService = visaNetPaymentService;
        }

        /// <summary>
        /// Vista principal donde se muestra el formulario de solicitud de trámite
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var term = await _termService.GetActiveTerm();
            var user = await _userService.GetUserByClaim(User);
            var externalUser = await _externalUserService.GetExternalUserByUserId(user.Id);

            var result = new AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedurelViewModels.ExternalProcedureViewModel
            {
                Term = term.Name,
                Names = user.Name,
                PaternalName = user.PaternalSurname,
                MaternalName = user.MaternalSurname,
                DocumentType = user.DocumentType,
                NroDocument = user.Document,
                BirthDate = user.BirthDate.ToLocalDateFormat(),
                Address = user.Address,
                Email = user.Email,
                Phone1 = user.PhoneNumber,
                Phone2 = externalUser.PhoneNumberOptional
            };

            return View(result);
        }

        /// <summary>
        /// Obtiene el listado de trámites externos 
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de trámites externos</returns>
        [HttpGet("tramites-externos/buscar")]
        public async Task<IActionResult> GetExternalProcedures(string searchValue)
        {
            var result = await _externalProcedureService.GetExternalProceduresBySearchValue(searchValue);

            var data = result.Select(x => new
            {
                id = x.Id,
                text = $"{x.Code} - {x.Name}",
                dependencyName = x.Dependency?.Name
            });

            return Ok(data);
        }

        /// <summary>
        /// Método para validar el recibo 
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del recibo</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("validar-recibo")]
        [HttpPost]
        public async Task<IActionResult> ValidateReceipt(AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedurelViewModels.ExternalProcedureViewModel model)
        {
            if (model.PaymentReceipt == null)
                return BadRequest($"Datos incompletos");
            var datetime = ConvertHelpers.DatepickerToDatetime(model.PaymentReceipt.Datetime);
            if (!await _paymentService.AnyWithDateOperationAndTotalExternal(datetime.Date, model.PaymentReceipt.Sequence, model.PaymentReceipt.Amount))
                return BadRequest($"No se encuentra los datos de su recibo '{model.PaymentReceipt.Datetime}'  -  N° '{model.PaymentReceipt.Sequence}'  -  S/. '{model.PaymentReceipt.Amount}'");

            var concept = await _conceptService.GetConcept(model.ConceptId.HasValue ? model.ConceptId.Value : Guid.Empty);


            if (concept != null)
            {
                if (model.PaymentReceipt.Amount < concept.Amount)
                    return BadRequest($"No se encuentra los datos de su recibo '{model.PaymentReceipt.Datetime}'  -  N° '{model.PaymentReceipt.Sequence}'  -  S/. '{model.PaymentReceipt.Amount}'");
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle del concepto
        /// </summary>
        /// <param name="id">Identificador del concepto</param>
        /// <returns>Datos del concepto</returns>
        [HttpGet("concepto/get/{id}")]
        public async Task<IActionResult> GetConcept(Guid id)
        {
            var externalProcedure = await _externalProcedureService.GetExternalProcedure(id);

            return Ok(externalProcedure);
        }

        /// <summary>
        /// Método para crear un trámite externo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo trámite externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear-tramite")]
        public async Task<IActionResult> CreateExternalProcedure(AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedurelViewModels.ExternalProcedureViewModel model)
        {
            var status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED;

            //if (await _externalUserService.IsDniDuplicated(model.NroDocument) && model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI)
            //    return BadRequest("El DNI ingresado ya existe");

            var externalProcedure = await _externalProcedureService.Get(model.ExternalProcedureType);
            var concept = await _conceptService.GetConcept(externalProcedure.ConceptId.HasValue ? externalProcedure.ConceptId.Value : Guid.Empty);

            if (model.PaymentTypeNatural == ConstantHelpers.USER_EXTERNAL_PROCEDURES.PaymentType.CAJA)
            {
                var datetime = ConvertHelpers.DatepickerToDatetime(model.PaymentReceipt.Datetime);
                if (!await _paymentService.AnyWithDateOperationAndTotalExternal(datetime.Date, model.PaymentReceipt.Sequence, model.PaymentReceipt.Amount))
                    return BadRequest($"No se encuentra los datos de su recibo '{model.PaymentReceipt.Datetime}'  -  N° '{model.PaymentReceipt.Sequence}'  -  S/. '{model.PaymentReceipt.Amount}'");


                if (concept != null)
                {
                    if (model.PaymentReceipt.Amount < concept.Amount)
                        return BadRequest($"No se encuentra los datos de su recibo '{model.PaymentReceipt.Datetime}'  -  N° '{model.PaymentReceipt.Sequence}'  -  S/. '{model.PaymentReceipt.Amount}'");
                }
                status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.UNPAID;
            }

            //DateTime? birthDate = null;

            //if (model.BirthDate != null)
            //{
            //    birthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            //}

            var user = await _userService.GetUserByClaim(User);
            var externalUser = await _externalUserService.GetExternalUserByUserId(user.Id);

            externalUser.PhoneNumberOptional = model.Phone2;

            var userExternalProcedure = new UserExternalProcedure
            {
                DependencyId = externalProcedure.DependencyId,
                Status = status,
                ExternalUserId = externalUser.Id,
                ExternalProcedureId = model.ExternalProcedureType,
                TermId = (await _termService.GetActiveTerm()).Id,
                Observation = model.Subject
            };

            await _userExternalProcedureService.Add(userExternalProcedure);

            if (model.PaymentTypeNatural == ConstantHelpers.USER_EXTERNAL_PROCEDURES.PaymentType.CAJA)
            {

                var igvAmount = model.ExternalProcedureCost * ConstantHelpers.PAYMENT.IGV;

                decimal total = 0M;
                if (concept != null)
                {
                    if (concept.IsTaxed)
                        total = concept.Amount - igvAmount;
                    else
                        total = concept.Amount;
                }


                var datetime = ConvertHelpers.DatepickerToDatetime(model.PaymentReceipt.Datetime);
                var payment = await _paymentService.GetByDateOperationAndTotal(datetime, model.PaymentReceipt.Sequence, model.PaymentReceipt.Amount);
                payment.EntityId = userExternalProcedure.Id;
                payment.ExternalUserId = externalUser.Id;
                payment.Type = ConstantHelpers.PAYMENT.TYPES.EXTERNAL_PROCEDURE;
                payment.ConceptId = externalProcedure.ConceptId;
                payment.Description = userExternalProcedure.ExternalProcedure.Name;


                await _paymentService.Update(payment);

                userExternalProcedure.PaymentId = payment.Id;

                await _userExternalProcedureService.Update(userExternalProcedure);
            }
            else if (model.PaymentTypeNatural == ConstantHelpers.USER_EXTERNAL_PROCEDURES.PaymentType.VISA)
            {
                var igvAmount = model.ExternalProcedureCost * ConstantHelpers.PAYMENT.IGV;

                decimal total = 0M;
                if (concept != null)
                {
                    if (concept.IsTaxed)
                        total = concept.Amount - igvAmount;
                    else
                        total = concept.Amount;
                }

                var datetime = ConvertHelpers.DatepickerToDatetime(model.PaymentReceipt.Datetime);
                var payment = await _paymentService.GetByDateOperationAndTotal(datetime, model.PaymentReceipt.Sequence, model.PaymentReceipt.Amount);
                payment.EntityId = userExternalProcedure.Id;
                payment.ExternalUserId = externalUser.Id;
                payment.Type = ConstantHelpers.PAYMENT.TYPES.EXTERNAL_PROCEDURE;
                payment.ConceptId = externalProcedure.ConceptId;
                payment.Description = userExternalProcedure.ExternalProcedure.Name;
                userExternalProcedure.PaymentId = payment.Id;

                await _userExternalProcedureService.Update(userExternalProcedure);
            }

            var storage = new CloudStorageService(_storageCredentials);

            var documentFiles = model.DocumentFiles;

            if (documentFiles != null)
            {
                foreach (var documentFile in documentFiles)
                {
                    var fileName = documentFile.FileName;

                    if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.TEXT.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.TEXT.GENERIC / 1024 / 1024}MB");
                    }

                    if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    {
                        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    }
                }

                var userExternalProcedureFiles = new List<UserExternalProcedureFile>();

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await storage.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_FILE,
                            Path.GetExtension(documentFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);

                        userExternalProcedureFiles.Add(new UserExternalProcedureFile
                        {
                            UserExternalProcedureId = userExternalProcedure.Id,
                            FileName = documentFile.FileName,
                            Path = uploadFilePath,
                            Size = documentFile.Length
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                    }
                }

                await _userExternalProcedureFileService.InsertRange(userExternalProcedureFiles);
            }


            SuccessToastMessage();


            return Ok();
        }

        /// <summary>
        /// Obtiene los detalles del trámite externo
        /// </summary>
        /// <param name="id">Identificador del trámite externo</param>
        /// <returns>Vista detalle del trámite externo</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetUserExternalProcedureDetail(Guid id)
        {
            var userExternalProcedure = await _userExternalProcedureService.GetWithIncludes(id);

            if (userExternalProcedure == null) return RedirectToAction(nameof(ExternalProcedureController.Index), "ExternalProcedure");

            var viewmodel = new ExternalProcedurePaymentViewModel
            {
                UserExternalProcedureId = id,
                Name = userExternalProcedure.ExternalUser.Name,
                PaternalSurName = userExternalProcedure.ExternalUser.PaternalSurname,
                MaternalSurName = userExternalProcedure.ExternalUser.MaternalSurname,
                Email = userExternalProcedure.ExternalUser.Email,
                DocumentNumber = userExternalProcedure.ExternalUser.DocumentNumber,
                DocumentType = userExternalProcedure.ExternalUser.DocumentType.HasValue ?
                    ConstantHelpers.DOCUMENT_TYPES.VALUES.ContainsKey((byte)userExternalProcedure.ExternalUser.DocumentType.Value) ?
                    ConstantHelpers.DOCUMENT_TYPES.VALUES[(byte)userExternalProcedure.ExternalUser.DocumentType.Value] : "" : "",
                Description = userExternalProcedure.ExternalProcedure.Name, //Name o en concept estaria el precio dijo Jujuma  
            };

            if (userExternalProcedure.Payment == null)
            {
                //Error ...
                viewmodel.Status = "";
                viewmodel.PaymentDate = "";
                viewmodel.Total = 0.0M;
                viewmodel.SubTotal = 0.0M;
                viewmodel.Igv = 0.0M;
                viewmodel.IsPending = false;
            }
            else
            {
                viewmodel.Status = ConstantHelpers.PAYMENT.STATUS.VALUES.ContainsKey(userExternalProcedure.Payment.Status) ? ConstantHelpers.PAYMENT.STATUS.VALUES[userExternalProcedure.Payment.Status] : "";
                viewmodel.PaymentDate = userExternalProcedure.Payment.PaymentDate != null ? userExternalProcedure.Payment.PaymentDate.ToLocalDateFormat() : "";
                viewmodel.Total = userExternalProcedure.Payment.Total;
                viewmodel.SubTotal = userExternalProcedure.Payment.SubTotal;
                viewmodel.Igv = userExternalProcedure.Payment.IgvAmount;
                if (userExternalProcedure.Payment.Status == ConstantHelpers.PAYMENT.STATUS.PAID)
                {
                    viewmodel.IsPending = false;
                    //Si ya pago
                }
                else if (userExternalProcedure.Payment.Status == ConstantHelpers.PAYMENT.STATUS.PENDING)
                {
                    viewmodel.IsPending = true;
                    //Si esta pendiente de pago ir a VISA

                }
            }

            var visaFormData = await GetPaymentFormData(id);

            viewmodel.VisaFormData = visaFormData;
            return View(viewmodel);
        }

        /// <summary>
        /// Método para pagar el trámite externo
        /// </summary>
        /// <param name="id">Identificador del trámite externo del usuario</param>
        /// <param name="transactionToken">Token</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/pagar")]
        public async Task<IActionResult> EndPayment(Guid id, string transactionToken)
        {

            var userExternalProcedure = await _userExternalProcedureService.GetWithIncludes(id);

            if (userExternalProcedure == null) return RedirectToAction(nameof(ExternalProcedureController.Index), "ExternalProcedure");

            if (userExternalProcedure.Payment == null)
            {
                return RedirectToAction(nameof(ExternalProcedureController.Index), "ExternalProcedure");
            }
            else
            {
                if (userExternalProcedure.Payment.Status == ConstantHelpers.PAYMENT.STATUS.PENDING)
                {
                    var UtcNow = DateTime.UtcNow;
                    var totalAmount = 0M;

                    var user = await _userService.GetByUserName("superadmin");

                    string merchantId = ConstantHelpers.Institution.VisaMerchant[ConstantHelpers.GENERAL.Institution.Value];
                    string uriBase;
                    if (_currentEnvironment.IsDevelopment())
                    {
                        //Desarrollo
                        uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.DEVELOPMENT];
                    }
                    else
                    {
                        //Produccion
                        //uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.PRODUCTION];
                        uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.DEVELOPMENT];
                    }

                    int purchaseNumber = int.Parse(HttpContext.Session.GetString("purchaseNumber"));
                    //TODO estado no pagado traer
                    //var cardPaymentHeader = await _context.CardPaymentHeaders
                    //        .Where(x => x.PurchaseNumber == purchaseNumber && x.UserId == user.Id && x.State == ConstantHelpers.VISA.States.NotConfirmed)
                    //        .FirstOrDefaultAsync();

                    //if (cardPaymentHeader == null)
                    //{
                    //    return Redirect("/deudas/pendientes");
                    //}

                    var response = await _visaNetPaymentService.SendVisaBill(HttpContext.Session.GetString("mainTok"), $"{totalAmount:F}", transactionToken, purchaseNumber, merchantId, uriBase);

                    var model = new EndPaymentViewModel
                    {
                        ActionDescription = "",
                        OperationStatus = "",
                        NumberOfOperation = 0,
                        CreditDebitCardNumber = "",
                        Currency = "",
                        DateOfPayment = UtcNow,
                        TotalAmount = 0,
                        ProductDescription = ""
                    };
                    //Si es correcto
                    if (response.Succesful)
                    {
                        //TODO Actualizar estado
                        //cardPaymentHeader.State = ConstantHelpers.VISA.States.Confirmed;
                        userExternalProcedure.Payment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                        userExternalProcedure.Payment.PaymentDate = DateTime.UtcNow;

                        var detail = new CardPaymentDetail
                        {
                            PaymentId = userExternalProcedure.Payment.Id,
                            //CardPaymentHeaderId = cardPaymentHeader.Id
                        };
                        await _context.CardPaymentDetails.AddAsync(detail);
                        try
                        {
                            var data = JsonConvert.DeserializeObject<SuccessfulResponseTemplate>(response.Response);

                            model.ActionDescription = data.DataMap.ACTION_DESCRIPTION;
                            model.OperationStatus = data.DataMap.STATUS;
                            model.NumberOfOperation = int.Parse(data.Order.purchaseNumber);
                            model.CreditDebitCardNumber = data.DataMap.CARD;
                            model.Currency = data.Order.currency;
                            model.DateOfPayment = UtcNow;
                            model.TotalAmount = totalAmount;
                            model.ProductDescription = "Pagos Múltiples";

                            //cardPaymentHeader.Currency = data.Order.currency;
                            //cardPaymentHeader.PurchaseNumber = int.Parse(data.Order.purchaseNumber);
                            //cardPaymentHeader.TraceNumber = data.DataMap.TRACE_NUMBER;
                            //cardPaymentHeader.TransactionId = data.DataMap.TRANSACTION_ID;

                            return View(model);
                        }
                        catch (Exception e)
                        {
                            model.ActionDescription = "No se ha podido mostrar los campos";
                            return View(model);
                        }
                        finally
                        {
                            await _context.SaveChangesAsync();
                        }

                    }
                    else
                    {
                        try
                        {
                            var data = JsonConvert.DeserializeObject<ErrorResponseTemplate>(response.Response);

                            model.ActionDescription = data.Data.ACTION_DESCRIPTION;
                            model.OperationStatus = data.Data.STATUS;
                            model.NumberOfOperation = 0;
                            model.CreditDebitCardNumber = "-";
                            model.Currency = "-";
                            model.DateOfPayment = UtcNow;
                            model.TotalAmount = 0;
                            model.ProductDescription = "-";

                            return View(model);

                        }
                        catch (Exception e)
                        {
                            model.ActionDescription = "No se ha obtenido respuesta de VisaNET";
                            return View(model);
                        }
                    }
                }
                else
                {
                    return RedirectToAction(nameof(ExternalProcedureController.Index), "ExternalProcedure");
                }
            }
        }

        /// <summary>
        /// Método para obtener el token del pago
        /// </summary>
        /// <param name="id">Identificador del trámite externo</param>
        /// <returns>Datos del pago VISA</returns>
        private async Task<VisaPaymentFormViewModel> GetPaymentFormData(Guid id)
        {
            var userExternalProcedure = await _userExternalProcedureService.GetWithIncludes(id);

            int purchaseNumber = (await _context.CardPaymentHeaders.CountAsync()) + 1;

            decimal totalAmount = 5M;
            if (userExternalProcedure.Payment != null)
            {
                totalAmount = userExternalProcedure.Payment.Total;
            }

            string merchantId = ConstantHelpers.Institution.VisaMerchant[ConstantHelpers.GENERAL.Institution.Value];
            string uriBase;
            string scriptBase;
            string visaCredentials;
            if (_currentEnvironment.IsDevelopment())
            {
                //Desarrollo
                uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.DEVELOPMENT];
                scriptBase = ConstantHelpers.VISA.SCRIPT[ConstantHelpers.VISA.DEVELOPMENT];
                visaCredentials = ConstantHelpers.Institution.VisaTestCredentials[ConstantHelpers.GENERAL.Institution.Value];
            }
            else
            {
                //Produccion
                //uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.PRODUCTION];
                //scriptBase = ConstantHelpers.VISA.SCRIPT[ConstantHelpers.VISA.PRODUCTION];
                //visaCredentials = ConstantHelpers.Institution.VisaCredentials[ConstantHelpers.GENERAL.Institution.Value];
                uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.DEVELOPMENT];
                scriptBase = ConstantHelpers.VISA.SCRIPT[ConstantHelpers.VISA.DEVELOPMENT];
                visaCredentials = ConstantHelpers.Institution.VisaTestCredentials[ConstantHelpers.GENERAL.Institution.Value];
            }


            var token = await _visaNetPaymentService.GetSecurityToken($"{totalAmount:F}", merchantId, uriBase, visaCredentials);

            var utcNow = DateTime.UtcNow;
            var expirationDateUtc = DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(token.ExpirationTime));
            var expirationMinutes = (int)expirationDateUtc.Subtract(utcNow).TotalMinutes;

            var result = new VisaPaymentFormViewModel
            {
                SessionToken = token.SessionKey,
                ExpirationMinutes = expirationMinutes,
                MerchantId = merchantId,
                ScriptBase = scriptBase,
                Amount = totalAmount,
                PurchaseNumber = purchaseNumber
            };

            var user = await _userService.GetByUserName("superadmin");
            var cardPaymentHeader = new CardPaymentHeader
            {
                //PurchaseNumber = purchaseNumber,
                TotalAmount = totalAmount,
                //State = ConstantHelpers.VISA.States.NotConfirmed,
                UserId = user.Id
            };

            await _context.CardPaymentHeaders.AddAsync(cardPaymentHeader);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("purchaseNumber", $"{purchaseNumber}");
            HttpContext.Session.SetString("mainTok", token.MainKey);

            return result;
        }
    }
}
