using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserExternalProcedureRecordViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureRecordViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Area("DocumentReception")]
    [Route("mesa-partes/expedientes-externos")]
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    public class UserExternalProcedureRecordController : BaseController
    {
        private readonly IUserExternalProcedureRecordService _userExternalProcedureRecordService;
        private readonly IDocumentaryRecordTypeService _documentaryRecordTypeService;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IRecordSubjectTypeService _recordSubjectTypeService;
        private readonly IUserProcedureRecordRequirementService _userDocumentaryRecordRequirementService;
        private readonly IUserExternalProcedureRecordDocumentService _userExternalProcedureRecordDocumentService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;
        private readonly IExternalProcedureService _externalProcedureService;
        private readonly IProcedureService _procedureService;
        private readonly IProcedureRequirementService _procedureRequirementService;
        private readonly IExternalUserService _externalUserService;
        private readonly IUserService _userService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITermService _termService;
        private readonly IPaymentService _paymentService;
        private readonly IConverter _dinkConverter;
        private readonly IDependencyService _dependencyService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConfigurationService _configurationService;
        private readonly AkdemicContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public UserExternalProcedureRecordController(AkdemicContext context,
                        UserManager<ApplicationUser> userManager,

            IUserExternalProcedureRecordService userExternalProcedureRecordService,
            IDocumentaryRecordTypeService documentaryRecordTypeService,
            IDocumentTypeService documentTypeService,
            IRecordSubjectTypeService recordSubjectTypeService,
            IUserProcedureRecordRequirementService userDocumentaryRecordRequirementService,
            IUserExternalProcedureRecordDocumentService userExternalProcedureRecordDocumentService,
            IProcedureRequirementService procedureRequirementService,
            IExternalUserService externalUserService,
            IUserService userService,
            IDataTablesService dataTablesService,
            IUserExternalProcedureService userExternalProcedureService,
            IExternalProcedureService externalProcedureService,
            IProcedureService procedureService,
            ITermService termService,
            IPaymentService paymentService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IDependencyService dependencyService,
            IConfigurationService configurationService,
            IWebHostEnvironment hostingEnvironment
        ) 
        {
            _userExternalProcedureRecordService = userExternalProcedureRecordService;
            _documentaryRecordTypeService = documentaryRecordTypeService;
            _documentTypeService = documentTypeService;
            _recordSubjectTypeService = recordSubjectTypeService;
            _userDocumentaryRecordRequirementService = userDocumentaryRecordRequirementService;
            _userExternalProcedureRecordDocumentService = userExternalProcedureRecordDocumentService;
            _procedureRequirementService = procedureRequirementService;
            _externalUserService = externalUserService;
            _userService = userService;
            _procedureService = procedureService;
            _externalProcedureService = externalProcedureService;
            _dataTablesService = dataTablesService;
            _userExternalProcedureService = userExternalProcedureService;
            _termService = termService;
            _paymentService = paymentService;
            _configurationService = configurationService;
            _storageCredentials = storageCredentials;

            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _context = context;
            _userManager = userManager;
            _dinkConverter = dinkConverter;
            _dependencyService = dependencyService;
        }

        /// <summary>
        /// Vista principal para la gestión de de expedientes de trámites externos
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        [HttpGet("inicio")]
        public async Task<IActionResult> Index()
        {
            var isValidTime = await ValidateDocumentReceptionTimeRange();
            if (!isValidTime)
            {
                ErrorToastMessage("No se encuentra en el rango de horario de Mesa de Partes");
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var enableSearchStudentExternal = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_SEARCH_STUDENT_EXTERNAL));

            ViewBag.EnableSearchStudentExternal = enableSearchStudentExternal;
            return View();
        }

        /// <summary>
        /// Método para obtener la cantidad de trámites externos de usuario creados
        /// </summary>
        /// <returns>Cantidad de trámites externos de usuarios</returns>
        [HttpGet("generatedid/get")]
        public async Task<IActionResult> GetGeneratedId()
        {
            var result = await _context.UserExternalProcedures.OrderByDescending(a => a.GeneratedId).Select(a => new
            {
                generatedid = a.GeneratedId + 1
            }).FirstOrDefaultAsync();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Método para obtener el listado de expedientes de trámites externos
        /// </summary>
        /// <returns></Listado de expedientesreturns>
        [Route("get")]
        public async Task<IActionResult> GetUserExternalProcedureRecords()
        {
            var userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecords();

            return Ok(userExternalProcedureRecords);
        }

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetUserExternalProcedureRecordsDatatable(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordsDatatable(parameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de expedientes de trámites externos para uso en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="beginDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Listado de expedientes</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetUserExternalProcedureRecords(string searchValue, string beginDate, string endDate)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            sentParameters.SearchValue = searchValue;

            var beginDateTime = !string.IsNullOrWhiteSpace(beginDate) ? ConvertHelpers.DatepickerToUtcDateTime(beginDate) : (DateTime?)null;
            var endDateTime = !string.IsNullOrWhiteSpace(endDate) ? ConvertHelpers.DatepickerToUtcDateTime(endDate) : (DateTime?)null;

            var dependencyId = Guid.Empty;
            
            var userId = _userManager.GetUserId(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == userId).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);

            if (hasDependency)
            {
                var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
                dependencyId = Guid.Parse(userDependencyId);
            }

            var tuple = await _userExternalProcedureRecordService.GetUserExternalProcedureRecords(beginDateTime, endDateTime, sentParameters, (dependencyId == Guid.Empty ? (Guid?)null : dependencyId));

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }

        /// <summary>
        /// Vista donde se crea el expediente de un trámite externo
        /// </summary>
        /// <returns>Vista</returns>
        [HttpGet("crear")]
        public async Task<IActionResult> AddUserExternalProcedureRecord()
        {
            var isValidTime = await ValidateDocumentReceptionTimeRange();
            if (!isValidTime)
            {
                ErrorToastMessage("No se encuentra en el rango de horario de Mesa de Partes");
                return RedirectToAction("Index", "Home", new { area = "" });
            }   

            var enableSearchStudentExternal = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_SEARCH_STUDENT_EXTERNAL));

            ViewBag.EnableSearchStudentExternal = enableSearchStudentExternal;
            return View();
        }

        /// <summary>
        /// Método para crear un expediente de un trámite externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del nuevo expediente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> AddUserExternalProcedureRecordPost(UserExternalProcedureRecordViewModel viewModel)
        {
            if (viewModel.UserExternalProcedureId == Guid.Empty && viewModel.UserExternalProcedureRequestViewModel != null)
            {
                var externalProcedure =
                    await _externalProcedureService.Get(viewModel.UserExternalProcedureRequestViewModel.ExternalProcedureId);
                var user = await _userManager.GetUserAsync(User);
                var userExternalProcedure = new UserExternalProcedure
                {
                    DependencyId = viewModel.UserExternalProcedureRequestViewModel.DependencyId,
                    Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED, //TODO : Ivan change this
                    ExternalProcedureId = viewModel.UserExternalProcedureRequestViewModel.ExternalProcedureId,
                    TermId = (await _termService.GetActiveTerm()).Id
                };

                if (viewModel.Type == ConstantHelpers.SEARCH_USER.STUDENT)
                {
                    var userStudent = await _userService.Get(viewModel.UserExternalProcedureRequestViewModel.UserId.ToString());

                    var externatUser = await _externalUserService.GetByDni(userStudent.Dni);

                    if (externatUser == null)
                    {
                        var exteneralStudent = new ExternalUser
                        {
                            Name = userStudent.Name,
                            PaternalSurname = userStudent.PaternalSurname,
                            MaternalSurname = userStudent.MaternalSurname,
                            DocumentNumber = userStudent.Dni,
                            DocumentType = userStudent.DocumentType,
                            PhoneNumber = userStudent.PhoneNumber,
                            BirthDate = userStudent.BirthDate,
                            FullName = userStudent.FullName,
                            Address = userStudent.Address,
                            Email = userStudent.Email
                        };
                        await _externalUserService.Insert(exteneralStudent);

                        userExternalProcedure.ExternalUserId = exteneralStudent.Id;
                    }
                    else
                    {
                        userExternalProcedure.ExternalUserId = externatUser.Id;
                    }
                }
                else
                {
                    userExternalProcedure.ExternalUserId = viewModel.UserExternalProcedureRequestViewModel.UserId;
                }

                await _userExternalProcedureService.InsertUserExternalProcedure(userExternalProcedure);

                if (externalProcedure.Cost > 0)
                {
                    var igvAmount = externalProcedure.Cost * ConstantHelpers.PAYMENT.IGV;

                    var payment = new Payment
                    {
                        EntityId = userExternalProcedure.Id,
                        Type = ConstantHelpers.PAYMENT.TYPES.EXTERNAL_PROCEDURE,
                        Description = userExternalProcedure.ExternalProcedure.Name,
                        IgvAmount = igvAmount,
                        SubTotal = externalProcedure.Cost,
                        Total = externalProcedure.Cost + igvAmount
                    };

                    await _paymentService.Insert(payment);

                    userExternalProcedure.PaymentId = payment.Id;
                }

                await _userExternalProcedureService.Update(userExternalProcedure);
                viewModel.UserExternalProcedureId = userExternalProcedure.Id;
            }

            if (await _userExternalProcedureRecordService.CountByUserExternalProcedureId(viewModel.UserExternalProcedureId) >= 1)
                return BadRequest("Ya se encuentra registrado un expediente para el trámite");

            if (viewModel.RecordFiles != null && viewModel.RecordFiles.Count > 0)
            {
                foreach (var file in viewModel.RecordFiles)
                {
                    if (file.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{file.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
                    }

                    if (!file.HasContentType($"{ConstantHelpers.DOCUMENTS.MIME_TYPE.IMAGE.GENERIC},{ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF},{ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.DOC},{ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.DOCX},{ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLS},{ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX}"))
                    {
                        return BadRequest($"El contenido del archivo '{file.FileName}' es inválido");
                    }
                }
            }

            var recordType = (await _documentaryRecordTypeService.GetAll()).FirstOrDefault();
            var recordNumber = await _userExternalProcedureRecordService.GetNextRecordNumberByDocumentaryRecordTypeId(recordType.Id);

            var userExternalProcedureRecord = new UserExternalProcedureRecord
            {
                RecordNumber = recordNumber,
                FullRecordNumber = $"EXTE-ADM-{recordNumber}",
                DocumentaryRecordTypeId = recordType.Id,
                EntryDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EntryDate),
                Attachments = viewModel.Attachments,
                Pages = viewModel.Pages,
                RecordSubjectTypeId = viewModel.RecordSubjectTypeId,
                Subject = viewModel.Subject,
                DocumentTypeId = viewModel.DocumentTypeId,
                UserExternalProcedureId = viewModel.UserExternalProcedureId
            };

            await _userExternalProcedureRecordService.Insert(userExternalProcedureRecord);

            var recordFiles = new List<UserExternalProcedureRecordDocument>();
            var storage = new CloudStorageService(_storageCredentials);


            if (viewModel.RecordFiles != null && viewModel.RecordFiles.Count > 0)
            {
                foreach (var file in viewModel.RecordFiles)
                {
                    recordFiles.Add(new UserExternalProcedureRecordDocument
                    {
                        Name = file.FileName,
                        DocumentBytesSize = file.Length,
                        DocumentUrl = await GetDocumentUrl(storage, file),
                        UserExternalProcedureRecordId = userExternalProcedureRecord.Id
                    });
                }
            }

            await _userExternalProcedureRecordDocumentService.InsertRange(recordFiles);

            SuccessToastMessage();
            var result = new
            {
                id = userExternalProcedureRecord.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los trámites externos que cumplen con los siguientes parámetros 
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Información de los trámites filtrados</returns>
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
        /// Obtiene los trámites externos que cumplen con los siguientes parámetros 
        /// </summary>
        /// <param name="externalUserId">Identificador de la relación trámite - usuario</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Información de los trámites filtrados</returns>
        [HttpGet("tramites-externos/usuario/buscar")]
        public async Task<IActionResult> GetUserExternalProceduresByUser(Guid externalUserId, string searchValue)
        {
            var result = await _userExternalProcedureService.GetUserExternalProceduresBySearchValue(externalUserId, searchValue);

            var data = result.Select(x => new
            {
                id = x.Id,
                text = $"N: {x.GeneratedId} - {x.ExternalProcedure.Name}"
            });

            return Ok(data);
        }

        /// <summary>
        /// Método para obtener el código QR
        /// </summary>
        /// <param name="informacionQR">Información a guardar en el código QR</param>
        /// <returns>Un arreglo de bytes que contiene información del código QR</returns>
        private byte[] GenerarQv2(string informacionQR)
        {
            string valorQR = $"{informacionQR}";
            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
            QRCoder.QRCodeData qrCodeData = qrGenerator.CreateQrCode(valorQR, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
            //var stream = new MemoryStream();
            //qrCode.GetGraphic(5).Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            //return stream.ToArray();
            return qrCode.GetGraphic(5);
        }

        /// <summary>
        /// Genera un reporte del trámite externo
        /// </summary>
        /// <param name="userExternalProcedureRecordId">Identificador del expediente del trámite externo del usuario.</param>
        /// <param name="userExternalProcedureId">Identificador del trámite externo del usuario.</param>
        /// <returns>Archivo en formato PDF</returns>
        [HttpGet("descargarpdf/{userExternalProcedureRecordId}/{userExternalProcedureId}")]
        public async Task<IActionResult> DownloadPDF(Guid userExternalProcedureRecordId, Guid userExternalProcedureId)
        {
            try
            {
                var userExternalProcedureRecord = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordByUserExternalProcedure(userExternalProcedureId);
                var viewModel = new ReportQRViewModel();

                var URLAbsolute = Url.GenerateLink(nameof(AKDEMIC.DOCUMENTARYPROCEDURE.Controllers.UserExternalProcedureController.Detail), "UserExternalProcedure", Request.Scheme, new { id = userExternalProcedureId });

                var execute = GenerarQv2(URLAbsolute);

                var finalQR = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(execute));

                viewModel.QRCode = finalQR;
                viewModel.FullName = $"{userExternalProcedureRecord.UserExternalProcedure.ExternalUser.PaternalSurname} {userExternalProcedureRecord.UserExternalProcedure.ExternalUser.MaternalSurname} {userExternalProcedureRecord.UserExternalProcedure.ExternalUser.Name}";
                viewModel.Document = userExternalProcedureRecord.UserExternalProcedure.ExternalProcedure.Name;
                viewModel.Date = userExternalProcedureRecord.FormattedEntryDate;
                viewModel.Number = userExternalProcedureRecord.FullRecordNumber;

                var viewToString = await _viewRenderService.RenderToStringAsync($"/Areas/DocumentReception/Views/UserExternalProcedureRecord/PDF/Pdf.cshtml", viewModel);

                //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/diplomaReport.css");

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8"
                    //,UserStyleSheet = cssPath
                    },

                };

                var globalSettings = new DinkToPdf.GlobalSettings();

                globalSettings.ColorMode = DinkToPdf.ColorMode.Color;
                globalSettings.Orientation = DinkToPdf.Orientation.Portrait;
                globalSettings.PaperSize = DinkToPdf.PaperKind.A4;
                globalSettings.Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 30, Left = 10, Right = 10 };

                var pdf = new DinkToPdf.HtmlToPdfDocument
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", "descarga.pdf");
            }
            catch (Exception e)
            {
                return BadRequest("No se pudo descargar el archivo");
            }
        }

        /// <summary>
        /// Vista para editar el expediente del trámite externo
        /// </summary>
        /// <param name="userExternalProcedureRecordId">Identificador del expediente del trámite externo</param>
        /// <returns>Vista del expediente del trámite externo a editar</returns>
        [HttpGet("{userExternalProcedureRecordId}/editar")]
        public async Task<IActionResult> EditUserExternalProcedureRecord(Guid userExternalProcedureRecordId)
        {
            var userExternalProcedureRecord = await _userExternalProcedureRecordService.Get(userExternalProcedureRecordId);

            var viewModel = new EditUserExternalProcedureRecordViewModel
            {
                Id = userExternalProcedureRecord.Id,
                Attachments = userExternalProcedureRecord.Attachments,
                EntryDate = userExternalProcedureRecord.EntryDate.ToLocalDateFormat(),
                RecordSubjectTypeId = userExternalProcedureRecord.RecordSubjectTypeId,
                Subject = userExternalProcedureRecord.Subject,
                Pages = userExternalProcedureRecord.Pages
            };

            return View(viewModel);
        }

        /// <summary>
        /// Método para editar el expediente del trámite externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos actualizados del expediente.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditUserExternalProcedureRecordPost(EditUserExternalProcedureRecordViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var userExternalProcedureRecord = await _userExternalProcedureRecordService.Get(viewModel.Id);

            userExternalProcedureRecord.EntryDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EntryDate);
            userExternalProcedureRecord.RecordSubjectTypeId = viewModel.RecordSubjectTypeId;
            userExternalProcedureRecord.Attachments = viewModel.Attachments;
            userExternalProcedureRecord.Pages = viewModel.Pages;
            userExternalProcedureRecord.Subject = viewModel.Subject;

            await _userExternalProcedureRecordService.Update(userExternalProcedureRecord);

            SuccessToastMessage();
            var result = new
            {
                id = userExternalProcedureRecord.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Vista para obtener los detalles del expediente del trámite externo
        /// </summary>
        /// <param name="userExternalProcedureRecordId">Identificador del expediente</param>
        /// <returns>Vista detalle</returns>
        [HttpGet("{userExternalProcedureRecordId}/detalle")]
        public async Task<IActionResult> DetailUserExternalProcedureRecord(Guid userExternalProcedureRecordId)
        {
            var userExternalProcedureRecord = await _userExternalProcedureRecordService.Get(userExternalProcedureRecordId);
            var documentaryRecordType = await _documentaryRecordTypeService.Get(userExternalProcedureRecord.DocumentaryRecordTypeId);
            var recordSubjectType = await _recordSubjectTypeService.Get(userExternalProcedureRecord.RecordSubjectTypeId);

            DocumentType documentType = null;

            if (userExternalProcedureRecord.DocumentTypeId != null)
            {
                documentType = await _documentTypeService.Get((Guid)userExternalProcedureRecord.DocumentTypeId);
            }

            var userExternalProcedure = await _userExternalProcedureService.Get(userExternalProcedureRecord.UserExternalProcedureId);
            var externalProcedure = await _externalProcedureService.Get(userExternalProcedure.ExternalProcedureId);

            var user = await _externalUserService.Get(userExternalProcedure.ExternalUserId);

            var viewModel = new UserExternalProcedureRecordViewModel
            {
                Id = userExternalProcedureRecord.Id,
                FullRecordNumber = userExternalProcedureRecord.FullRecordNumber,
                UserProcedureName = $"N: {userExternalProcedure.GeneratedId} - {externalProcedure.Name}",
                DocumentaryRecordTypeName = documentaryRecordType.Name,
                EntryDate = userExternalProcedureRecord.EntryDate.ToLocalDateFormat(),
                Attachments = userExternalProcedureRecord.Attachments,
                Pages = userExternalProcedureRecord.Pages,
                RecordSubjectTypeName = recordSubjectType.Name,
                Subject = userExternalProcedureRecord.Subject,
                DocumentTypeName = documentType?.Name,
                UserFullName = $"{user.FullName} - DNI: {user.DocumentNumber}"
            };

            return View(viewModel);
        }

        /// <summary>
        /// Obtiene el listado de documentos asociados al expediente para ser usado en tablas
        /// </summary>
        /// <param name="userExternalProcedureRecordId">Identificador del expediente</param>
        /// <returns>Listado de documentos asociados al expediente</returns>
        [HttpGet("{userExternalProcedureRecordId}/documentos/listar")]
        public async Task<IActionResult> GetUserExternalProcedureRecordDocuments(Guid userExternalProcedureRecordId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var tuple = await _userExternalProcedureRecordDocumentService.GetUserExternalProcedureRecordDocuments(userExternalProcedureRecordId, sentParameters);

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }

        #region Helpers

        /// <summary>
        /// Método par subir un archivo 
        /// </summary>
        /// <param name="storage">Storage</param>
        /// <param name="file">Archivo adjunto</param>
        /// <returns>La url donde se guardo el archivo</returns>
        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_RECORD_DOCUMENTS,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);
        }

        private async Task<bool> ValidateDocumentReceptionTimeRange()
        {
            var startTimeConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_START_TIME);
            var endTimeConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_END_TIME);

            var start = ConvertHelpers.TimepickerToTimeSpan(startTimeConfiguration);
            var end = ConvertHelpers.TimepickerToTimeSpan(endTimeConfiguration);
            var currentTime = DateTime.UtcNow.ToDefaultTimeZone();
            return start <= currentTime.TimeOfDay && currentTime.TimeOfDay <= end;
        }
        #endregion
    }
}
