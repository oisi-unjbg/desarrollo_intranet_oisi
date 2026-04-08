using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureRecordViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Area("DocumentReception")]
    [Route("mesa-partes/seguimiento")]
    public class SearchUserRecordController : BaseController
    {
        private readonly IUserProcedureRecordService _userProcedureRecordService;
        private readonly IDocumentaryRecordTypeService _documentaryRecordTypeService;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IRecordSubjectTypeService _recordSubjectTypeService;
        private readonly IUserProcedureRecordRequirementService _userProcedureRecordRequirementService;
        private readonly IUserProcedureRecordDocumentService _userDocumentaryRecordDocumentService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IProcedureService _procedureService;
        private readonly IUserService _userService;
        private readonly IDataTablesService _dataTablesService;

        public SearchUserRecordController(
            IUserProcedureRecordService userProcedureRecordService,
            IDocumentaryRecordTypeService documentaryRecordTypeService,
            IDocumentTypeService documentTypeService,
            IRecordSubjectTypeService recordSubjectTypeService,
            IUserProcedureRecordRequirementService userProcedureRecordRequirementService,
            IUserProcedureRecordDocumentService userDocumentaryRecordDocumentService,
            IUserService userService,
            IDataTablesService dataTablesService,
            IUserProcedureService userProcedureService,
            IProcedureService procedureService
        )
        {
            _userProcedureRecordService = userProcedureRecordService;
            _documentaryRecordTypeService = documentaryRecordTypeService;
            _documentTypeService = documentTypeService;
            _recordSubjectTypeService = recordSubjectTypeService;
            _userProcedureRecordRequirementService = userProcedureRecordRequirementService;
            _userDocumentaryRecordDocumentService = userDocumentaryRecordDocumentService;
            _userService = userService;
            _procedureService = procedureService;
            _dataTablesService = dataTablesService;
            _userProcedureService = userProcedureService;
        }

        /// <summary>
        /// Vista principal para el seguimiento de expedientes
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        [HttpGet("expedientes/consultar")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Método para obtener el listado de expedientes para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de expedientes</returns>
        [HttpGet("expedientes/listar")]
        public async Task<IActionResult> GetUserDocumentaryRecords(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            sentParameters.SearchValue = searchValue;

            var tuple = await _userProcedureRecordService.GetUserProcedureRecordsByDniOrRecordNumber(sentParameters);

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }

        /// <summary>
        /// Vista donde se muestran los detalles del expediente
        /// </summary>
        /// <param name="userProcedureRecordId">Identificador del expediente</param>
        /// <returns>Vista con los detalles del expediente</returns>
        [HttpGet("expedientes/{userProcedureRecordId}/detalle")]
        public async Task<IActionResult> Detail(Guid userProcedureRecordId)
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
                Pages = userProcedureRecord.Pages,
                RecordSubjectTypeName = recordSubjectType.Name,
                Subject = userProcedureRecord.Subject,
                DocumentTypeName = documentType.Name,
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
        /// Método para obtener los documentos del expediente
        /// </summary>
        /// <param name="userProcedureRecordId">Identificador del expediente</param>
        /// <returns>Listado de documentos</returns>
        [HttpGet("expedientes/{userProcedureRecordId}/documentos/listar")]
        public async Task<IActionResult> GetUserProcedureRecordDocuments(Guid userProcedureRecordId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var tuple = await _userDocumentaryRecordDocumentService.GetUserProcedureRecordDocuments(userProcedureRecordId, sentParameters);

            var result = _dataTablesService.GetPaginationObject(tuple.Item1, tuple.Item2);

            return Ok(result);
        }
    }
}
