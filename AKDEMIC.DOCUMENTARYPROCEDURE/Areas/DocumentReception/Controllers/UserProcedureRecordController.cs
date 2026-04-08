using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureRecordViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Area("DocumentReception")]
    [Route("mesa-partes/expedientes")]
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    public class UserProcedureRecordController : BaseController
    {
        private readonly IUserProcedureRecordService _userProcedureRecordService;
        private readonly IDocumentaryRecordTypeService _documentaryRecordTypeService;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IRecordSubjectTypeService _recordSubjectTypeService;
        private readonly IUserProcedureRecordRequirementService _userProcedureRecordRequirementService;
        private readonly IUserProcedureRecordDocumentService _userDocumentaryRecordDocumentService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IProcedureService _procedureService;
        private readonly IProcedureRequirementService _procedureRequirementService;
        private readonly IExternalUserService _externalUserService;
        private readonly IUserService _userService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IInternalProcedureService _internalProcedureService;
        private readonly IUserInternalProcedureService _userInternalProcedureService;

        public UserProcedureRecordController(
            IUserProcedureRecordService userProcedureRecordService,
            IDocumentaryRecordTypeService documentaryRecordTypeService,
            IDocumentTypeService documentTypeService,
            IRecordSubjectTypeService recordSubjectTypeService,
            IUserProcedureRecordRequirementService userProcedureRecordRequirementService,
            IUserProcedureRecordDocumentService userDocumentaryRecordDocumentService,
            IProcedureRequirementService procedureRequirementService,
            IExternalUserService externalUserService,
            IUserService userService,
            IDataTablesService dataTablesService,
            IUserProcedureService userProcedureService,
            IProcedureService procedureService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IInternalProcedureService internalProcedureService,
            IUserInternalProcedureService userInternalProcedureService
        )
        {
            _userProcedureRecordService = userProcedureRecordService;
            _documentaryRecordTypeService = documentaryRecordTypeService;
            _documentTypeService = documentTypeService;
            _recordSubjectTypeService = recordSubjectTypeService;
            _userProcedureRecordRequirementService = userProcedureRecordRequirementService;
            _userDocumentaryRecordDocumentService = userDocumentaryRecordDocumentService;
            _procedureRequirementService = procedureRequirementService;
            _externalUserService = externalUserService;
            _userService = userService;
            _procedureService = procedureService;
            _dataTablesService = dataTablesService;
            _userProcedureService = userProcedureService;
            _storageCredentials = storageCredentials;
            _internalProcedureService = internalProcedureService;
            _userInternalProcedureService = userInternalProcedureService;
        }

        /// <summary>
        /// Vista principal donde se gestionan los expedientes de trámites TUPA
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        [HttpGet("inicio")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el listado de expedientes
        /// </summary>
        /// <returns>Listado de expedientes</returns>
        [Route("get")]
        public async Task<IActionResult> GetUserProcedureRecords()
        {
            var userProcedureRecords = await _userProcedureRecordService.GetUserProcedureRecords();

            return Ok(userProcedureRecords);
        }

        /// <summary>
        /// Obtiene el listado de expedientes para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="beginDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Listado de expedientes</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetUserProcedureRecords(string searchValue, string beginDate, string endDate)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            sentParameters.SearchValue = searchValue;

            var beginDateTime = !string.IsNullOrWhiteSpace(beginDate) ? ConvertHelpers.DatepickerToUtcDateTime(beginDate) : (DateTime?)null;
            var endDateTime = !string.IsNullOrWhiteSpace(endDate) ? ConvertHelpers.DatepickerToUtcDateTime(endDate) : (DateTime?)null;

            var tuple = await _userProcedureRecordService.GetUserProcedureRecords(beginDateTime, endDateTime, sentParameters);

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de usuarios
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de usuarios</returns>
        [HttpGet("usuarios-internos/buscar")]
        public async Task<IActionResult> GetInternalUsers(string searchValue)
        {
            var result = await _userService.GetBySearchValue(searchValue);

            var data = result.Select(x => new
            {
                id = x.Id,
                text = $"{(string.IsNullOrWhiteSpace(x.PaternalSurname) ? "" : x.PaternalSurname)} {(string.IsNullOrWhiteSpace(x.MaternalSurname) ? "" : x.MaternalSurname)}, {x.Name} - DNI: {x.Dni}"
            });

            return Ok(data);
        }

        /// <summary>
        /// Método para obtener el listado de usuarios externos
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de usuarios externos</returns>
        [HttpGet("usuarios-externos/buscar")]
        public async Task<IActionResult> GetExternalUsers(string searchValue)
        {
            var result = await _externalUserService.GetExternalUsersBySearchValue(searchValue);

            var data = result.Select(x => new
            {
                id = x.Id,
                text = $"{(string.IsNullOrWhiteSpace(x.PaternalSurname) ? "" : x.PaternalSurname)} {(string.IsNullOrWhiteSpace(x.MaternalSurname) ? "" : x.MaternalSurname)}, {x.Name} - DNI: {x.DocumentNumber}"
            });

            return Ok(data);
        }

        /// <summary>
        /// Método para obtener el listado de trámites de un usuario
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Listado de trámites</returns>
        [HttpGet("usuarios-internos/{userId}/tramites/listar")]
        public async Task<IActionResult> GetInternalUserProcedures(string userId)
        {
            var result = (await _userProcedureService.GetActiveUserProceduresByUser(userId, null))
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Procedure.Name
                });

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los trámites TUPA
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de trámites TUPA</returns>
        [HttpGet("tramites-tupa/buscar")]
        public async Task<IActionResult> GetProceduresBySearchValue(string searchValue)
        {
            var result = await _procedureService.GetProceduresBySearchValue(searchValue);

            var data = result.Select(x => new
            {
                id = x.Id,
                text = $"{x.Code} - {x.Name}"
            });

            return Ok(data);
        }

        /// <summary>
        /// Obtiene el listado de trámites TUPA asociados a un usuario
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de trámites TUPA</returns>
        [HttpGet("tramites-tupa/usuario/buscar")]
        public async Task<IActionResult> GetUserProceduresByUser(string userId, string searchValue)
        {
            var result = await _userProcedureService.GetUserProceduresByUser(userId, searchValue);

            var data = result.Select(x => new
            {
                id = x.Id,
                text = $"N: {x.GeneratedId} - {x.Procedure.Name}"
            });

            return Ok(data);
        }

        /// <summary>
        /// Obtiene el listado de requisitos de un trámite TUPA
        /// </summary>
        /// <param name="userProcedureId">Identificador del </param>
        /// <returns>Listado de requisitos</returns>
        [HttpGet("tramites-tupa-usuarios/{userProcedureId}/requisitos/listar")]
        public async Task<IActionResult> GetProcedureRequirementsByUserProcedure(Guid userProcedureId)
        {
            var result = await _procedureRequirementService.GetProcedureRequirementsByUserProcedure(userProcedureId);
            return Ok(result);
        }

        /// <summary>
        /// Vista para crear un nuevo expediente
        /// </summary>
        /// <returns>Vista de creación</returns>
        [HttpGet("crear")]
        public IActionResult AddUserProcedureRecord()
        {
            return View();
        }

        /// <summary>
        /// Método para crear un nuevo expediente
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del nuevo expediente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> AddUserProcedureRecordPost(UserProcedureRecordViewModel viewModel)
        {
            if (await _userProcedureRecordService.CountByUserProcedureId(viewModel.UserProcedureId) >= 1)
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
            //var recordType = await _documentaryRecordTypeService.Get(viewModel.DocumentaryRecordTypeId);
            var recordNumber = await _userProcedureRecordService.GetNextRecordNumberByDocumentaryRecordTypeId(recordType.Id);
            var userProcedure = await _userProcedureService.Get(viewModel.UserProcedureId);
            var userProcedureRecord = new UserProcedureRecord
            {
                RecordNumber = recordNumber,
                FullRecordNumber = $"TUPA-{recordNumber}",
                DocumentaryRecordTypeId = recordType.Id,
                EntryDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EntryDate),
                Attachments = viewModel.Attachments,
                Pages = viewModel.Pages,
                RecordSubjectTypeId = viewModel.RecordSubjectTypeId,
                Subject = viewModel.Subject,
                DocumentTypeId = viewModel.DocumentTypeId,
                UserProcedureId = viewModel.UserProcedureId
            };
            
            await _userProcedureRecordService.Insert(userProcedureRecord);
            await InsertUserProcedureRecordRequirement(userProcedureRecord.Id, viewModel.Requirements);


            var recordFiles = new List<UserProcedureRecordDocument>();
            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.RecordFiles != null && viewModel.RecordFiles.Count > 0)
            {
                foreach (var file in viewModel.RecordFiles)
                {
                    recordFiles.Add(new UserProcedureRecordDocument
                    {
                        Name = file.FileName,
                        DocumentBytesSize = file.Length,
                        DocumentUrl = await GetDocumentUrl(storage, file),
                        UserProcedureRecordId = userProcedureRecord.Id
                    });
                }
            }

            await _userDocumentaryRecordDocumentService.InsertRange(recordFiles);


            //var internalProcedure = new InternalProcedure
            //{
            //    DependencyId = userProcedure.DependencyId.Value,
            //    DocumentTypeId = viewModel.DocumentTypeId.HasValue ? viewModel.DocumentTypeId.Value : Guid.Empty,
            //    UserId = userProcedure.UserId,
            //    Duration = 3,
            //    Subject = viewModel.Subject,
            //};

            //await _internalProcedureService.InsertInternalProcedure(internalProcedure);

            //var userInternalProcedure = new UserInternalProcedure
            //{
            //    DependencyId = userProcedure.DependencyId.Value,
            //    InternalProcedureId = internalProcedure.Id,
            //    UserId = userProcedure.UserId,
            //    Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED
            //};

            //await _userInternalProcedureService.Insert(userInternalProcedure);

            SuccessToastMessage();

            return Ok();
        }

        /// <summary>
        /// Vista para editar un expediente
        /// </summary>
        /// <param name="userProcedureRecordId">Identificador del expediente</param>
        /// <returns>Vista de edición del expediente</returns>
        [HttpGet("{userProcedureRecordId}/editar")]
        public async Task<IActionResult> EditUserProcedureRecord(Guid userProcedureRecordId)
        {
            var userProcedureRecord = await _userProcedureRecordService.Get(userProcedureRecordId);
            var procedureRequirement = await _userProcedureRecordRequirementService.GetRecordRequirementsByUserProcedureRecordId(userProcedureRecord.Id);

            var viewModel = new EditUserProcedureRecordViewModel
            {
                Id = userProcedureRecord.Id,
                EntryDate = userProcedureRecord.EntryDate.ToLocalDateFormat(),
                RecordSubjectTypeId = userProcedureRecord.RecordSubjectTypeId,
                Attachments = userProcedureRecord.Attachments,
                Subject = userProcedureRecord.Subject,
                Pages = userProcedureRecord.Pages,
                ProcedureRequirements = procedureRequirement.Select(x => new RequirementViewModel
                {
                    RequirementId = x.Id,
                    IsChecked = x.HasUserProcedureRecordRequirement,
                    Name = x.Name,
                    Code = x.Code,
                    Cost = x.Cost
                }).ToList()
            };

            return View(viewModel);
        }

        /// <summary>
        /// Método para editar el expediente
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos actualizados del expediente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditUserProcedureRecordPost(EditUserProcedureRecordViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var userProcedureRecord = await _userProcedureRecordService.Get(viewModel.Id);

            userProcedureRecord.EntryDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EntryDate);
            userProcedureRecord.RecordSubjectTypeId = viewModel.RecordSubjectTypeId;
            userProcedureRecord.Attachments = viewModel.Attachments;
            userProcedureRecord.Pages = viewModel.Pages;
            userProcedureRecord.Subject = viewModel.Subject;

            await _userProcedureRecordService.Update(userProcedureRecord);

            var procedureRequirements = await _userProcedureRecordRequirementService.GetUserProcedureRecordRequirementsByUserProcedureRecordId(userProcedureRecord.Id);
            await _userProcedureRecordRequirementService.DeleteRange(procedureRequirements);

            await InsertUserProcedureRecordRequirement(userProcedureRecord.Id, viewModel.ProcedureRequirements);

            SuccessToastMessage();
            var result = new
            {
                id = userProcedureRecord.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Vista detalle del expediente
        /// </summary>
        /// <param name="userProcedureRecordId">Identificador del expediente</param>
        /// <returns>Vista detalle</returns>
        [HttpGet("{userProcedureRecordId}/detalle")]
        public async Task<IActionResult> DetailUserProcedureRecord(Guid userProcedureRecordId)
        {
            var userProcedureRecord = await _userProcedureRecordService.Get(userProcedureRecordId);
            var documentaryRecordType = await _documentaryRecordTypeService.Get(userProcedureRecord.DocumentaryRecordTypeId);
            var recordSubjectType = await _recordSubjectTypeService.Get(userProcedureRecord.RecordSubjectTypeId);

            DocumentType documentType = null;

            if (userProcedureRecord.DocumentType != null)
            {
                documentType = await _documentTypeService.Get((Guid)userProcedureRecord.DocumentTypeId);
            }

            var userProcedure = await _userProcedureService.Get(userProcedureRecord.UserProcedureId);

            var user = await _userService.Get(userProcedure.UserId);

            var viewModel = new UserProcedureRecordViewModel
            {
                Id = userProcedureRecord.Id,
                FullRecordNumber = userProcedureRecord.FullRecordNumber,
                DocumentaryRecordTypeName = documentaryRecordType.Name,
                EntryDate = userProcedureRecord.EntryDate.ToLocalDateFormat(),
                Attachments = userProcedureRecord.Attachments,
                Pages = userProcedureRecord.Pages,
                RecordSubjectTypeName = recordSubjectType.Name,
                Subject = userProcedureRecord.Subject,
                DocumentTypeName = documentType?.Name,
                UserFullName = $"{user.FullName} - DNI: {user.Dni}"
            };

            var procedure = await _procedureService.Get(userProcedure.ProcedureId);
            viewModel.UserProcedureName = $"N: {userProcedure.GeneratedId} - {procedure.Name}";

            viewModel.UserProcedureId = userProcedureRecord.UserProcedureId;
            viewModel.Requirements = (await _userProcedureRecordRequirementService
                .GetRecordRequirementsByUserProcedureRecordId(userProcedureRecord.Id)).Select(x =>
                new RequirementViewModel
                {
                    RequirementId = x.Id,
                    IsChecked = x.HasUserProcedureRecordRequirement,
                    Name = x.Name,
                    Code = x.Code,
                    Cost = x.Cost
                }).ToList();

            return View(viewModel);
        }

        /// <summary>
        /// Obtiene el listado de documentos asociados al expediente para ser usado en tablas
        /// </summary>
        /// <param name="userProcedureRecordId">Identificador del expediente</param>
        /// <returns>Listado de documentos</returns>
        [HttpGet("{userProcedureRecordId}/documentos/listar")]
        public async Task<IActionResult> GetUserProcedureRecordDocuments(Guid userProcedureRecordId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var tuple = await _userDocumentaryRecordDocumentService.GetUserProcedureRecordDocuments(userProcedureRecordId, sentParameters);

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }

        #region Helpers

        /// <summary>
        /// Método para insertar requerimientos al expediente
        /// </summary>
        /// <param name="userProcedureRecordId">Identificador del expediente</param>
        /// <param name="requirementViewModels">Objeto que contiene los nuevos requerimientos</param>
        private async Task InsertUserProcedureRecordRequirement(Guid userProcedureRecordId, List<RequirementViewModel> requirementViewModels)
        {
            if (requirementViewModels != null && requirementViewModels.Count > 0)
            {
                var requirements = new List<UserProcedureRecordRequirement>();
                foreach (var item in requirementViewModels)
                {
                    if (item.IsChecked)
                    {
                        requirements.Add(new UserProcedureRecordRequirement
                        {
                            UserProcedureRecordId = userProcedureRecordId,
                            ProcedureRequirementId = item.RequirementId
                        });
                    }
                }
                await _userProcedureRecordRequirementService.InsertRange(requirements);
            }
        }

        /// <summary>
        /// Método par subir un archivo 
        /// </summary>
        /// <param name="storage">Storage</param>
        /// <param name="file">Archivo adjunto</param>
        /// <returns>La url donde se guardo el archivo</returns>
        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_RECORD_DOCUMENTS, 
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);
        }

        #endregion
    }
}
