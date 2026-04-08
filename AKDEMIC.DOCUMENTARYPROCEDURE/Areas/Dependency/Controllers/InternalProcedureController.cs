using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.InternalProcedureViewModels;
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
using iTextSharp.text.pdf.qrcode;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.OFFICE)]
    [Area("Dependency")]
    [Route("dependencia/tramites/internos")]
    public class InternalProcedureController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IOptions<CloudStorageCredentials> _cloudStorageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly IInternalProcedureFileService _internalProcedureFileService;
        private readonly IInternalProcedureReferenceService _internalProcedureReferenceService;
        private readonly IInternalProcedureService _internalProcedureService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;
        private readonly IUserInternalProcedureService _userInternalProcedureService;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IDependencyService _dependencyService;
        private readonly IExternalProcedureService _externalProcedureService;
        private readonly ITermService _termService;
        private readonly IPaymentService _paymentService;
        private readonly IUserExternalProcedureRecordService _userExternalProcedureRecordService;
        private readonly IDocumentaryRecordTypeService _documentaryRecordTypeService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IUserExternalProcedureRecordDocumentService _userExternalProcedureRecordDocumentService;
        private readonly IUserService _userService;
        private readonly IExternalUserService _externalUserService;
        private readonly ISignedDocumentService _signedDocumentService;

        public InternalProcedureController(
            UserManager<ApplicationUser> userManager,
            AkdemicContext context,
            IOptions<CloudStorageCredentials> cloudStorageCredentials,
            IDataTablesService dataTablesService,
            IInternalProcedureFileService internalProcedureFileService,
            IInternalProcedureReferenceService internalProcedureReferenceService,
            IInternalProcedureService internalProcedureService,
            IUserExternalProcedureService userExternalProcedureService,
            IUserInternalProcedureService userInternalProcedureService,
            IDocumentTypeService documentTypeService,
            IDependencyService dependencyService,
            IExternalProcedureService externalProcedureService,
            ITermService termService,
            IPaymentService paymentService,
            IUserExternalProcedureRecordService userExternalProcedureRecordService,
            IDocumentaryRecordTypeService documentaryRecordTypeService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IUserExternalProcedureRecordDocumentService userExternalProcedureRecordDocumentService,
            IUserService userService,
            IExternalUserService externalUserService,
            ISignedDocumentService signedDocumentService
        ) : base(userManager)
        {
            _context = context;
            _cloudStorageCredentials = cloudStorageCredentials;
            _dataTablesService = dataTablesService;
            _internalProcedureFileService = internalProcedureFileService;
            _internalProcedureReferenceService = internalProcedureReferenceService;
            _internalProcedureService = internalProcedureService;
            _userExternalProcedureService = userExternalProcedureService;
            _userInternalProcedureService = userInternalProcedureService;
            _documentTypeService = documentTypeService;
            _dependencyService = dependencyService;
            _externalProcedureService = externalProcedureService;
            _termService = termService;
            _paymentService = paymentService;
            _userExternalProcedureRecordService = userExternalProcedureRecordService;
            _documentaryRecordTypeService = documentaryRecordTypeService;
            _storageCredentials = storageCredentials;
            _userExternalProcedureRecordDocumentService = userExternalProcedureRecordDocumentService;
            _userService = userService;
            _externalUserService = externalUserService;
            _signedDocumentService = signedDocumentService;
        }


        /// <summary>
        /// Obtiene el listado de trámites borradores creados por el usuario logueado
        /// </summary>
        /// <returns>Listado de trámites borradores</returns>
        [HttpGet("borradores/get")]
        public async Task<IActionResult> GetDraftInternalProcedures()
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _internalProcedureService.GetDraftInternalProceduresByUser(user.Id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de trámites borradores creados por el usuario logueado          
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de trámites borradores</returns>
        [HttpGet("borradores/datatable/get")]
        public async Task<IActionResult> GetDraftInternalProceduresDatatable(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var user = await _userManager.GetUserAsync(User);
            var result = await _internalProcedureService.GetDraftInternalProceduresDatatableToManagement(parameters, user.Id, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado trámites enviados creados por el usuario logueado
        /// </summary>
        /// <returns>Datos del trámite</returns>
        [HttpGet("enviados/get")]
        public async Task<IActionResult> GetSentInternalProcedures()
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _internalProcedureService.GetSentInternalProceduresByUser(user.Id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los detalles del trámite interno
        /// </summary>
        /// <param name="id">Identificador del trámite interno</param>
        /// <returns>Datos del trámite interno</returns>
        [HttpGet("previsualizaciones/get")]
        public async Task<IActionResult> GetPreviewInternalProcedure(Guid id)
        {
            var result = await _internalProcedureService.GetPreviewInternalProcedures(id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del trámite interno junto a sus trámites relacionados
        /// </summary>
        /// <param name="id">Identificador del trámite interno</param>
        /// <returns>Listado de trámites internos</returns>
        [HttpGet("restantes/get")]
        public async Task<IActionResult> GetRemainingInternalProcedure(Guid id)
        {
            var result = await _internalProcedureService.GetRemainingInternalProcedures(id);

            return Ok(result);
        }

        /// <summary>
        /// Método para crear un trámite interno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo trámite interno</param>
        /// <returns>Código de estado HTTP</returns>
        //TRAMITE INTERNO EN RESPUESTA - VISTA "TRAMITES"
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateInternalProcedure(InternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var user = await _userManager.GetUserAsync(User);

            var userInternalProcedure = await _userInternalProcedureService.Get(model.UserInternalProcedureId);
            var files = await _internalProcedureFileService.GetInternalProcedureFilesByInternalProcedure(userInternalProcedure.InternalProcedureId);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return BadRequest("El usuario no está asignado a una Dependencia");

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var internalProcedure = new InternalProcedure
            {
                DependencyId = dependencyClaimId.Id,
                DocumentTypeId = model.DocumentTypeId,
                InternalProcedureParentId = model.InternalProcedureParentId.HasValue ? model.InternalProcedureParentId.Value : userInternalProcedure.InternalProcedureId,
                UserId = user.Id,
                Priority = model.Priority,
                Subject = model.Subject,
                Content = model.Content,
                AnswerType = model.AnswerType,
                InternalProcedureFiles = files.Select(x => new InternalProcedureFile
                {
                    FileName = x.FileName,
                    Path = x.Path,
                    Size = x.Size
                })
                .ToList()
            };

            internalProcedure.Code = await _internalProcedureService.GetNextLastYearlyInternalCodeByDependencyAndDocumentType(dependencyClaimId.Id, model.DocumentTypeId);

            await _internalProcedureService.InsertInternalProcedure(internalProcedure);

            if (model.UserInternalProcedureId != Guid.Empty)
            {
                userInternalProcedure.IsDerived = true;

                //userInternalProcedure.Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DERIVED;
                await _userInternalProcedureService.Update(userInternalProcedure);
            }

            return Ok(new
            {
                id = internalProcedure.Id
            });
        }

        /// <summary>
        /// Método para crear un trámite por una dependencia
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo trámite</param>
        /// <returns>Código de estado HTTP</returns>
        //TRAMITE EXTERNO/INTERNO CREADO POR UNA DEPENDENCIA EN VISTA "TRAMITES"
        [HttpPost("enviar-tramite/post")]
        public async Task<IActionResult> CreateProcedureType(UserProcedureViewModel model)
        {
            if (model.ProcedureType == ConstantHelpers.PROCEDURES.STATIC_TYPE.PROCEDURE_INTERNAL)
            {

                var user = await _userManager.GetUserAsync(User);

                var internalProcedure = new InternalProcedure
                {
                    DependencyId = model.DependencyVId,
                    DocumentTypeId = model.DocumentTypeId,
                    UserId = user.Id,
                    Priority = model.InternalProcedureViewModel.Priority,
                    Subject = model.Subject,
                    Content = model.InternalProcedureViewModel.Content,
                    Pages = model.Pages,
                    //Code = model.Code
                };

                internalProcedure.Code = await _internalProcedureService.GetNextLastYearlyInternalCodeByDependencyAndDocumentType(model.DependencyVId, model.DocumentTypeId);

                await _internalProcedureService.InsertInternalProcedure(internalProcedure);

                if (model.DeleteInternalProcedureReferenceViewModels != null)
                {
                    var deleteInternalProcedureReferences = new List<InternalProcedureReference>();

                    foreach (var deleteInternalProcedureReferenceViewModel in model.DeleteInternalProcedureReferenceViewModels)
                    {
                        var internalProcedureReference = await _internalProcedureReferenceService.Get(deleteInternalProcedureReferenceViewModel.Id);

                        deleteInternalProcedureReferences.Add(internalProcedureReference);
                    }

                    await _internalProcedureReferenceService.DeleteRange(deleteInternalProcedureReferences);
                }

                if (model.CreateInternalProcedureReferenceViewModels != null)
                {
                    var createInternalProcedureReferences = new List<InternalProcedureReference>();

                    foreach (var createInternalProcedureReferenceViewModel in model.CreateInternalProcedureReferenceViewModels)
                    {
                        createInternalProcedureReferences.Add(new InternalProcedureReference
                        {
                            InternalProcedureId = internalProcedure.Id,
                            Reference = createInternalProcedureReferenceViewModel.Reference
                        });
                    }

                    await _internalProcedureReferenceService.InsertRange(createInternalProcedureReferences);
                }

                var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);

                if (model.DeleteInternalProcedureFileViewModels != null)
                {
                    var deleteInternalProcedureFiles = new List<InternalProcedureFile>();

                    foreach (var deleteInternalProcedureFileViewModel in model.DeleteInternalProcedureFileViewModels)
                    {
                        var internalProcedureFile = await _internalProcedureFileService.Get(deleteInternalProcedureFileViewModel.Id);

                        var isDeleted = await cloudStorageService.TryDelete(internalProcedureFile.Path, ConstantHelpers.CONTAINER_NAMES.INTERNAL_PROCEDURE_DOCUMENT);

                        if (isDeleted)
                        {
                            deleteInternalProcedureFiles.Add(internalProcedureFile);
                        }
                    }

                    await _internalProcedureFileService.DeleteRange(deleteInternalProcedureFiles);
                }

                var documentFiles = model.DocumentFiles;

                if (documentFiles != null)
                {
                    var createInternalProcedureFiles = new List<InternalProcedureFile>();

                    foreach (var documentFile in documentFiles)
                    {
                        try
                        {
                            var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INTERNAL_PROCEDURE_DOCUMENT,
                                Path.GetExtension(documentFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);

                            createInternalProcedureFiles.Add(new InternalProcedureFile
                            {
                                InternalProcedureId = internalProcedure.Id,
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

                    await _internalProcedureFileService.InsertRange(createInternalProcedureFiles);
                }

                if (model.SignedDocuments != null)
                {
                    //foreach (var documentFile in documentFiles)
                    //{
                    //    var fileName = documentFile.FileName;

                    //    if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.TEXT.GENERIC)
                    //    {
                    //        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.TEXT.GENERIC / 1024 / 1024}MB");
                    //    }

                    //    if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    //    {
                    //        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    //    }
                    //}

                    var createInternalProcedureFiles = new List<InternalProcedureFile>();

                    foreach (var documentFile in model.SignedDocuments)
                    {
                        try
                        {
                            var signedDocument = await _signedDocumentService.Get(documentFile);

                            if (signedDocument != null)
                                createInternalProcedureFiles.Add(new InternalProcedureFile
                                {
                                    InternalProcedureId = internalProcedure.Id,
                                    FileName = signedDocument.FileName,
                                    Path = signedDocument.FilePath
                                    //Size = documentFile.Length
                                });
                        }
                        catch (Exception)
                        {
                            return BadRequest($"Hubo un problema al subir los archivos");
                        }
                    }

                    await _internalProcedureFileService.InsertRange(createInternalProcedureFiles);
                }

                if (model.UserInternalProcedureViewModels != null)
                {
                    var userInternalProcedures = new List<UserInternalProcedure>();

                    foreach (var userInternalProcedureViewModel in model.UserInternalProcedureViewModels)
                    {
                        userInternalProcedures.Add(new UserInternalProcedure
                        {
                            DependencyId = userInternalProcedureViewModel.DependencyId,
                            InternalProcedureId = internalProcedure.Id,
                            UserId = string.IsNullOrEmpty(userInternalProcedureViewModel.UserId) || userInternalProcedureViewModel.UserId.ToString() == "null" ? null : userInternalProcedureViewModel.UserId,
                            Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED,
                            DependencyParentId = userInternalProcedureViewModel.DependencyId
                        });
                    }

                    await _userInternalProcedureService.InsertRange(userInternalProcedures);
                }

                return Ok();
            }
            else
            {
                if (model.UserExternalProcedureId == Guid.Empty && model.UserExternalProcedureRequestViewModel != null)
                {
                    var externalProcedure =
                    await _externalProcedureService.Get(model.UserExternalProcedureRequestViewModel.ExternalProcedureId);

                    var userExternalProcedure = new UserExternalProcedure
                    {
                        DependencyId = model.UserExternalProcedureRequestViewModel.DependencyId,
                        Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED, //TODO : Ivan change this
                        ExternalProcedureId = model.UserExternalProcedureRequestViewModel.ExternalProcedureId,
                        TermId = (await _termService.GetActiveTerm()).Id
                    };

                    if (model.Type == ConstantHelpers.SEARCH_USER.STUDENT)
                    {
                        var userStudent = await _userService.Get(model.UserExternalProcedureRequestViewModel.UserId.ToString());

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
                        userExternalProcedure.ExternalUserId = model.UserExternalProcedureRequestViewModel.UserId;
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
                    model.UserExternalProcedureId = userExternalProcedure.Id;
                }

                if (await _userExternalProcedureRecordService.CountByUserExternalProcedureId(model.UserExternalProcedureId) >= 1)
                    return BadRequest("Ya se encuentra registrado un expediente para el trámite");

                var recordType = (await _documentaryRecordTypeService.GetAll()).FirstOrDefault();
                var recordNumber = await _userExternalProcedureRecordService.GetNextRecordNumberByDocumentaryRecordTypeId(recordType.Id);

                var userExternalProcedureRecord = new UserExternalProcedureRecord
                {
                    RecordNumber = recordNumber,
                    FullRecordNumber = $"EXTE-ADM-{recordNumber}",
                    DocumentaryRecordTypeId = recordType.Id,
                    EntryDate = ConvertHelpers.DatepickerToUtcDateTime(model.EntryDate),
                    Pages = model.Pages,
                    RecordSubjectTypeId = model.ExternalPriority,
                    Subject = model.Subject,
                    DocumentTypeId = model.DocumentTypeId,
                    UserExternalProcedureId = model.UserExternalProcedureId
                };

                await _userExternalProcedureRecordService.Insert(userExternalProcedureRecord);

                var recordFiles = new List<UserExternalProcedureRecordDocument>();
                var storage = new CloudStorageService(_storageCredentials);


                if (model.DocumentFiles != null && model.DocumentFiles.Count > 0)
                {
                    foreach (var file in model.DocumentFiles)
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



                //EXTERNO A INTERNO
                var user = await _userManager.GetUserAsync(User);
                var userExternalProcedureEx = await _userExternalProcedureService.GetUserExternalProcedure(model.UserExternalProcedureId);
                var internalProcedure = new InternalProcedure
                {
                    DependencyId = userExternalProcedureEx.DependencyId,
                    DocumentTypeId = model.DocumentTypeId,
                    UserId = user.Id,
                    IsTransparency = userExternalProcedureEx.ExternalProcedure.IsTransparency,
                    Subject = model.Subject,
                    Content = $"Código: {userExternalProcedureEx.Code}\n\n{userExternalProcedureEx.Observation}",
                    FromExternal = true,
                    Pages = model.Pages,
                    Priority = model.PriorityInternal
                };

                await _internalProcedureService.InsertInternalProcedure(internalProcedure);

                var userExternalProcedure2 = await _userExternalProcedureService.Get(userExternalProcedureEx.Id);
                userExternalProcedure2.InternalProcedureId = internalProcedure.Id;
                userExternalProcedure2.Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.IN_PROCESS;

                await _userExternalProcedureService.Update(userExternalProcedure2);

                if (model.DocumentFiles != null && model.DocumentFiles.Count > 0)
                {
                    var createInternalProcedureFiles = new List<InternalProcedureFile>();

                    foreach (var documentFile in model.DocumentFiles)
                    {
                        try
                        {
                            var uploadFilePath = await storage.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INTERNAL_PROCEDURE_DOCUMENT,
                                Path.GetExtension(documentFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);

                            createInternalProcedureFiles.Add(new InternalProcedureFile
                            {
                                InternalProcedureId = internalProcedure.Id,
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

                    await _internalProcedureFileService.InsertRange(createInternalProcedureFiles);
                }


                //BORRADOR
                var userInternalProcedures = new UserInternalProcedure()
                {
                    DependencyId = model.UserExternalProcedureRequestViewModel.DependencyId,
                    InternalProcedureId = internalProcedure.Id,
                    Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED
                };

                await _userInternalProcedureService.Insert(userInternalProcedures);

                SuccessToastMessage();


                return Ok();
            }
        }

        /// <summary>
        /// Método para crear un trámite interno en base a un trámite externo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo trámite interno</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("tramites/externos/usuarios/crear/post")]
        public async Task<IActionResult> CreateUserExternalProcedureInternalProcedure(InternalProcedureViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var userExternalProcedure = await _userExternalProcedureService.GetUserExternalProcedure(model.UserExternalProcedureId);
            var userExternalProcedureRecord = await _context.UserExternalProcedureRecords.Where(x => x.UserExternalProcedureId == userExternalProcedure.Id).FirstOrDefaultAsync();

            var internalProcedure = new InternalProcedure
            {
                DependencyId = userExternalProcedure.DependencyId,
                DocumentTypeId = model.DocumentTypeId,
                UserId = user.Id,
                IsTransparency = userExternalProcedure.ExternalProcedure.IsTransparency,
                Subject = userExternalProcedure.ExternalProcedure.Name,
                Content = $"Código: {userExternalProcedureRecord.FullRecordNumber}\n\n{userExternalProcedure.Observation}",
                FromExternal = true,
                Code = userExternalProcedureRecord.FullRecordNumber
            };

            await _internalProcedureService.InsertInternalProcedure(internalProcedure);

            var userExternalProcedure2 = await _userExternalProcedureService.Get(userExternalProcedure.Id);
            userExternalProcedure2.InternalProcedureId = internalProcedure.Id;
            userExternalProcedure2.Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.IN_PROCESS;

            await _userExternalProcedureService.Update(userExternalProcedure2);

            return Ok(new
            {
                id = internalProcedure.Id
            });
        }

        /// <summary>
        /// Método para editar un trámite interno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del trámite interno</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> UpdateInternalProcedure(InternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var internalProcedure = await _internalProcedureService.Get(model.Id);
            internalProcedure.Content = model.Content;
            internalProcedure.Pages = model.Pages;
            internalProcedure.Priority = model.Priority;
            internalProcedure.Subject = model.Subject;

            await _internalProcedureService.Update(internalProcedure);

            if (model.DeleteInternalProcedureReferenceViewModels != null)
            {
                var deleteInternalProcedureReferences = new List<InternalProcedureReference>();

                foreach (var deleteInternalProcedureReferenceViewModel in model.DeleteInternalProcedureReferenceViewModels)
                {
                    var internalProcedureReference = await _internalProcedureReferenceService.Get(deleteInternalProcedureReferenceViewModel.Id);

                    deleteInternalProcedureReferences.Add(internalProcedureReference);
                }

                await _internalProcedureReferenceService.DeleteRange(deleteInternalProcedureReferences);
            }

            if (model.CreateInternalProcedureReferenceViewModels != null)
            {
                var createInternalProcedureReferences = new List<InternalProcedureReference>();

                foreach (var createInternalProcedureReferenceViewModel in model.CreateInternalProcedureReferenceViewModels)
                {
                    createInternalProcedureReferences.Add(new InternalProcedureReference
                    {
                        InternalProcedureId = internalProcedure.Id,
                        Reference = createInternalProcedureReferenceViewModel.Reference
                    });
                }

                await _internalProcedureReferenceService.InsertRange(createInternalProcedureReferences);
            }

            var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);

            if (model.DeleteInternalProcedureFileViewModels != null)
            {
                var deleteInternalProcedureFiles = new List<InternalProcedureFile>();

                foreach (var deleteInternalProcedureFileViewModel in model.DeleteInternalProcedureFileViewModels)
                {
                    var internalProcedureFile = await _internalProcedureFileService.Get(deleteInternalProcedureFileViewModel.Id);
                    var internalProcedureFilePathSplit = internalProcedureFile.Path.Split("/");
                    var isDeleted = await cloudStorageService.TryDelete(internalProcedureFilePathSplit[internalProcedureFilePathSplit.Length - 1], ConstantHelpers.CONTAINER_NAMES.INTERNAL_PROCEDURE_DOCUMENT);

                    if (isDeleted)
                    {
                        deleteInternalProcedureFiles.Add(internalProcedureFile);
                    }

                }

                await _internalProcedureFileService.DeleteRange(deleteInternalProcedureFiles);
            }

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

                var createInternalProcedureFiles = new List<InternalProcedureFile>();

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INTERNAL_PROCEDURE_DOCUMENT,
                            Path.GetExtension(documentFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);

                        createInternalProcedureFiles.Add(new InternalProcedureFile
                        {
                            InternalProcedureId = internalProcedure.Id,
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

                await _internalProcedureFileService.InsertRange(createInternalProcedureFiles);
            }

            if (model.SignedDocuments != null)
            {

                var createInternalProcedureFiles = new List<InternalProcedureFile>();

                foreach (var documentFile in model.SignedDocuments)
                {
                    try
                    {
                        var signedDocument = await _context.SignedDocuments.Where(x => x.Id == documentFile).FirstOrDefaultAsync();

                        createInternalProcedureFiles.Add(new InternalProcedureFile
                        {
                            InternalProcedureId = internalProcedure.Id,
                            FileName = signedDocument.FileName,
                            Path = signedDocument.FilePath
                            //Size = documentFile.Length
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir los archivos");
                    }
                }

                await _internalProcedureFileService.InsertRange(createInternalProcedureFiles);
            }

            return Ok();
        }

        /// <summary>
        /// Método para eliminar un trámite interno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite a eliminar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteInternalProcedure(InternalProcedureViewModel model)
        {
            var internalProcedure = await _internalProcedureService.Get(model.Id);

            var externalProcedure = await _context.UserExternalProcedures.Where(x => x.InternalProcedureId == internalProcedure.Id).FirstOrDefaultAsync();

            if (externalProcedure != null)
            {
                externalProcedure.Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED;
                externalProcedure.InternalProcedureId = null;
            }

            await _internalProcedureService.Delete(internalProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para enviar el trámite interno desde un trámite borrador
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite a enviar</param>
        /// <returns>Código de estado HTTP</returns>
        //TRAMITE INTERNO EN RESPUESTA - VISTA BORRADOR
        [HttpPost("enviar/post")]
        public async Task<IActionResult> SendInternalProcedure(InternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var internalProcedure = await _internalProcedureService.Get(model.Id);
            internalProcedure.Content = model.Content;
            internalProcedure.Pages = model.Pages;
            internalProcedure.Priority = model.Priority;
            internalProcedure.Subject = model.Subject;

            await _internalProcedureService.Update(internalProcedure);

            if (model.DeleteInternalProcedureReferenceViewModels != null)
            {
                var deleteInternalProcedureReferences = new List<InternalProcedureReference>();

                foreach (var deleteInternalProcedureReferenceViewModel in model.DeleteInternalProcedureReferenceViewModels)
                {
                    var internalProcedureReference = await _internalProcedureReferenceService.Get(deleteInternalProcedureReferenceViewModel.Id);

                    deleteInternalProcedureReferences.Add(internalProcedureReference);
                }

                await _internalProcedureReferenceService.DeleteRange(deleteInternalProcedureReferences);
            }

            if (model.CreateInternalProcedureReferenceViewModels != null)
            {
                var createInternalProcedureReferences = new List<InternalProcedureReference>();

                foreach (var createInternalProcedureReferenceViewModel in model.CreateInternalProcedureReferenceViewModels)
                {
                    createInternalProcedureReferences.Add(new InternalProcedureReference
                    {
                        InternalProcedureId = internalProcedure.Id,
                        Reference = createInternalProcedureReferenceViewModel.Reference
                    });
                }

                await _internalProcedureReferenceService.InsertRange(createInternalProcedureReferences);
            }

            var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);

            if (model.DeleteInternalProcedureFileViewModels != null)
            {
                var deleteInternalProcedureFiles = new List<InternalProcedureFile>();

                foreach (var deleteInternalProcedureFileViewModel in model.DeleteInternalProcedureFileViewModels)
                {
                    var internalProcedureFile = await _internalProcedureFileService.Get(deleteInternalProcedureFileViewModel.Id);

                    var isDeleted = await cloudStorageService.TryDelete(internalProcedureFile.Path, ConstantHelpers.CONTAINER_NAMES.INTERNAL_PROCEDURE_DOCUMENT);

                    if (isDeleted)
                    {
                        deleteInternalProcedureFiles.Add(internalProcedureFile);
                    }
                }

                await _internalProcedureFileService.DeleteRange(deleteInternalProcedureFiles);
            }

            if (model.UserInternalProcedureViewModels != null)
            {
                var userInternalProcedures = new List<UserInternalProcedure>();

                foreach (var userInternalProcedureViewModel in model.UserInternalProcedureViewModels)
                {
                    userInternalProcedures.Add(new UserInternalProcedure
                    {
                        DependencyId = userInternalProcedureViewModel.DependencyId,
                        InternalProcedureId = internalProcedure.Id,
                        UserId = string.IsNullOrEmpty(userInternalProcedureViewModel.UserId) || userInternalProcedureViewModel.UserId.ToString() == "null" ? null : userInternalProcedureViewModel.UserId,
                        Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED,
                        DependencyParentId = userInternalProcedureViewModel.DependencyId
                    });
                }

                await _userInternalProcedureService.InsertRange(userInternalProcedures);
            }
            else
            {
                return BadRequest($"No hay destinatarios seleccionados");
            }

            var documentFiles = model.DocumentFiles;

            var createInternalProcedureFiles = new List<InternalProcedureFile>();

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

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INTERNAL_PROCEDURE_DOCUMENT,
                            Path.GetExtension(documentFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);

                        createInternalProcedureFiles.Add(new InternalProcedureFile
                        {
                            InternalProcedureId = internalProcedure.Id,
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

            }

            #region Documentos adjuntados por el usuario externo

            var userExternalProcedure = await _userExternalProcedureService.GetByInternalProcedure(internalProcedure.Id);

            if (userExternalProcedure != null)
            {
                var userExternalProcedureRecord = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordByUserExternalProcedure(userExternalProcedure.Id);

                if (userExternalProcedureRecord != null)
                {
                    if (userExternalProcedureRecord != null)
                    {
                        var externaluserFiles = await _context.UserExternalProcedureRecordDocuments.Where(x => x.UserExternalProcedureRecordId == userExternalProcedureRecord.Id).ToListAsync();

                        foreach (var item in externaluserFiles)
                        {
                            createInternalProcedureFiles.Add(new InternalProcedureFile
                            {
                                InternalProcedureId = internalProcedure.Id,
                                FileName = item.Name,
                                Path = item.DocumentUrl,
                                Size = item.DocumentBytesSize
                            });
                        }
                    }
                    else
                    {
                        var externaluserFiles = await _context.UserExternalProcedureFiles.Where(x => x.UserExternalProcedureId == userExternalProcedure.Id).ToListAsync();

                        foreach (var item in externaluserFiles)
                        {
                            createInternalProcedureFiles.Add(new InternalProcedureFile
                            {
                                InternalProcedureId = internalProcedure.Id,
                                FileName = item.FileName,
                                Path = item.Path,
                                Size = item.Size
                            });
                        }
                    }
                }
            }

            #endregion


            if (model.SignedDocuments != null)
            {
                foreach (var documentFile in model.SignedDocuments)
                {
                    try
                    {
                        var signedDocument = await _context.SignedDocuments.Where(x => x.Id == documentFile).FirstOrDefaultAsync();

                        createInternalProcedureFiles.Add(new InternalProcedureFile
                        {
                            InternalProcedureId = internalProcedure.Id,
                            FileName = signedDocument.FileName,
                            Path = signedDocument.FilePath
                            //Size = documentFile.Length
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir los archivos");
                    }
                }
            }

            await _internalProcedureFileService.InsertRange(createInternalProcedureFiles);


            return Ok();
        }

        /// <summary>
        /// Obtiene el listado de referencias del trámite
        /// </summary>
        /// <param name="id">Identificador del trámite</param>
        /// <returns>Listado de referencias</returns>
        [HttpGet("referencias/{id}/get")]
        public async Task<IActionResult> GetReferencesByInternalProcedure(Guid id)
        {
            var result = await _internalProcedureReferenceService.GetInternalProcedureReferencesByInternalProcedure(id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de archivos relacionados al trámite
        /// </summary>
        /// <param name="id">Identificador del trámite</param>
        /// <returns>Listado de archivos</returns>
        [HttpGet("documentos/{id}/get")]
        public async Task<IActionResult> GetFilesByInternalProcedure(Guid id)
        {
            var result = await _internalProcedureFileService.GetInternalProcedureFilesByInternalProcedure(id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de referencias del trámite
        /// </summary>
        /// <param name="id">Identificador del trámite</param>
        /// <returns>Listado de referencias</returns>
        [HttpGet("referencias2/{id}/get")]
        public async Task<IActionResult> GetReferencesByInternalProcedure2(Guid id)
        {
            var result = await _internalProcedureReferenceService.GetInternalProcedureReferencesByInternalProcedure(id);

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de archivos relacionados al trámite
        /// </summary>
        /// <param name="id">Identificador del trámite</param>
        /// <returns>Listado de archivos</returns>
        [HttpGet("documentos2/{pid}/get")]
        public JsonResult GetFilesByInternalProcedure2(Guid pid)
        {
            var result = _internalProcedureFileService.GetInternalProcedureFilesByInternalProcedure(pid);

            return Json(new { items = result.Result });
        }

        /// <summary>
        /// Obtiene el código para el nuevo trámite en base a los siguientes parámetros
        /// </summary>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="documentTypeId">Identificador del tipo de documento</param>
        /// <param name="uId">Identificador de la relación trámite-usuario</param>
        /// <returns>Datos (código, trámite interno respuesta) para el nuevo trámite</returns>
        [HttpGet("codigos/ultimo/get")]
        public async Task<IActionResult> GetNextCodeForLastYearlyInternalProcedure(Guid dependencyId, Guid documentTypeId, Guid? uId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return BadRequest("El usuario no está asignado a una Dependencia");

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            Guid? internalProcedureAnswer = null;
            if (uId.HasValue)
            {
                internalProcedureAnswer = await _userInternalProcedureService.GetInternalProcedureAnswer(uId.Value, user.Id);
            }

            var result = await _internalProcedureService
                .GetNextLastYearlyInternalCodeByDependencyAndDocumentType(dependencyClaimId.Id, documentTypeId)
                ?? new InternalProcedure
                {
                    GeneratedId = 1,
                    CreatedAt = DateTime.UtcNow.ToDefaultTimeZone(),
                    DocumentType = await _documentTypeService.Get(documentTypeId),
                    Dependency = await _dependencyService.Get(dependencyClaimId.Id),
                    Number = 1
                }.Code;

            var data = new
            {
                code = result,
                ipa = internalProcedureAnswer
            };
            return Ok(data);
        }

        #region Helpers

        /// <summary>
        /// Método para subir un archivo y obtener la ruta
        /// </summary>
        /// <param name="storage">Storage</param>
        /// <param name="file">Archivo adjunto</param>
        /// <returns>Url donde se encuentra el archivo adjunto</returns>
        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_RECORD_DOCUMENTS,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);
        }
        #endregion
    }
}
