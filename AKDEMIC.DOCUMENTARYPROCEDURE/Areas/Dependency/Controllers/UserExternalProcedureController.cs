using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserExternalProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserExternalProcedureRecordViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.OFFICE)]
    [Area("Dependency")]
    [Route("dependencia/tramites/externos/usuarios")]
    public class UserExternalProcedureController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly IDependencyService _dependencyService;
        private readonly IExternalProcedureService _externalProcedureService;
        private readonly IInternalProcedureService _internalProcedureService;
        private readonly IPaymentService _paymentService;
        private readonly ITermService _termService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;
        private readonly IConfigurationService _configurationService;
        private readonly IUserExternalProcedureRecordService _userExternalProcedureRecordService;

        public UserExternalProcedureController(
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IDependencyService dependencyService,
            IExternalProcedureService externalProcedureService,
            IInternalProcedureService internalProcedureService,
            IPaymentService paymentService,
            ITermService termService,
            IUserExternalProcedureService userExternalProcedureService,
            IConfigurationService configurationService,
            IUserExternalProcedureRecordService userExternalProcedureRecordService
        ) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _dependencyService = dependencyService;
            _externalProcedureService = externalProcedureService;
            _internalProcedureService = internalProcedureService;
            _paymentService = paymentService;
            _termService = termService;
            _userExternalProcedureService = userExternalProcedureService;
            _configurationService = configurationService;
            _userExternalProcedureRecordService = userExternalProcedureRecordService;
        }

        /// <summary>
        /// Vista principal donde se muestra los trámites externos asignados al usuario logueado
        /// </summary>
        /// <returns>Vista principal</returns>
        public IActionResult Index()
        {
            var userExternalProcedureViewModel = new UserExternalProcedureViewModel
            {
                UserExternalProcedureStatusIndices = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.INDICES,
                UserExternalProcedureStatusValues = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            return View(userExternalProcedureViewModel);
        }

        /// <summary>
        /// Obtiene el listado de trámites externos
        /// </summary>
        /// <param name="externalUserId">Identificador del usuario externo</param>
        /// <returns>Listado de trámites externos</returns>
        [Route("get")]
        public async Task<IActionResult> GetUserExternalProcedures(Guid? externalUserId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            IEnumerable<UserExternalProcedure> result = null;

            if (externalUserId != null)
            {
                result = await _userExternalProcedureService.GetUserExternalProceduresByExternalUser(externalUserId.Value, user.Id);
            }
            else
            {
                result = await _userExternalProcedureService.GetUserExternalProceduresByUserDependencyUser(user.Id);
            }

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de trámites externos para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="externalUserId">Identificador del trámite externo</param>
        /// <returns>Listado de trámites externos</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetUserExternalProceduresDatatable(string searchValue, Guid? externalUserId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var user = await _userManager.GetUserAsync(User);
            DataTablesStructs.ReturnedData<UserExternalProcedure> result;

            if (externalUserId != null)
            {
                result = await _userExternalProcedureService.GetUserExternalProceduresDatatableByExternalUser(sentParameters, externalUserId.Value, user.Id, searchValue);
            }
            else
            {
                result = await _userExternalProcedureService.GetUserExternalProceduresDatatableByUserDependencyUser(sentParameters, user.Id, searchValue);
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene en listado de dependencias para ser usado en select
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de dependencias</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetUserExternalProceduresSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetDependenciesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Método para asignar un trámite interno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite externo / interno</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("asignar/tramites/internos/post")]
        [HttpPost]
        public async Task<IActionResult> AssignInternalProcedure(UserExternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var user = await _userManager.GetUserAsync(User);
            var internalProcedure = await _internalProcedureService.LastYearlyInternalProcedureByDependency(model.InternalProcedureViewModel.DependencyId, model.InternalProcedureViewModel.DocumentTypeId);
            var number = internalProcedure != null ? internalProcedure.Number : 0;

            var internalProcedure2 = new InternalProcedure
            {
                DependencyId = model.InternalProcedureViewModel.DependencyId,
                DocumentTypeId = model.InternalProcedureViewModel.DocumentTypeId,
                UserId = user.Id,
                Number = number + 1,
                IsTransparency = model.InternalProcedureViewModel.IsTransparency,
                SearchNode = 0,
                SearchTree = 0,
                Subject = model.InternalProcedureViewModel.Subject,
                FromExternal = true
            };

            await _internalProcedureService.Insert(internalProcedure2);

            var userExternalProcedure = await _userExternalProcedureService.Get(model.Id);
            userExternalProcedure.Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.IN_PROCESS;
            userExternalProcedure.InternalProcedureId = internalProcedure2.Id;

            await _userExternalProcedureService.Update(userExternalProcedure);

            return Ok(new
            {
                id = internalProcedure2.Id
            });
        }

        /// <summary>
        /// Método para crear un trámite externo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite externo</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateUserExternalProcedure(UserExternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var externalProcedure = await _externalProcedureService.Get(model.ExternalProcedureId);
            var term = await _termService.GetTermByDateTime(DateTime.Now.ToUniversalTime());
            var user = await _userManager.GetUserAsync(User);
            var userExternalProcedure = new UserExternalProcedure
            {
                DependencyId = model.DependencyId,
                ExternalProcedureId = model.ExternalProcedureId,
                ExternalUserId = model.ExternalUserId,
                TermId = term?.Id,
                Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED
            };

            var externalProcedureCost = externalProcedure.Cost;
            var igvAmount = externalProcedureCost * ConstantHelpers.PAYMENT.IGV;

            await _userExternalProcedureService.Insert(userExternalProcedure);

            if (externalProcedureCost != 0)
            {
                var payment = new Payment
                {
                    EntityId = userExternalProcedure.Id,
                    Description = externalProcedure.Name,
                    IgvAmount = igvAmount,
                    SubTotal = externalProcedureCost,
                    Total = externalProcedureCost + igvAmount,
                    Type = ConstantHelpers.PAYMENT.TYPES.EXTERNAL_PROCEDURE
                };

                await _paymentService.Insert(payment);

                userExternalProcedure.PaymentId = payment.Id;
            }

            await _userExternalProcedureService.Update(userExternalProcedure);

            return Ok();
        }

        /// <summary>
        /// Vista donde se obtiene el detalle del trámite externo
        /// </summary>
        /// <param name="id">Identificador del trámite externo</param>
        /// <returns>Vista del detalle</returns>
        [Route("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var userExternalProcedure = await _userExternalProcedureService.GetUserExternalProcedure(id);
            var userExternalProcedureRecord = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordByUserExternalProcedure(userExternalProcedure.Id);

            var userExternalProcedureViewModel = new UserExternalProcedureUpViewModel
            {
                UserExternalProcedureRecordId = userExternalProcedureRecord?.Id,
                UserExternalProcedureId = userExternalProcedure?.Id,
                DocumentType = userExternalProcedure.ExternalUser.DocumentType ?? 0,
                NroDocument = userExternalProcedure.ExternalUser.DocumentNumber,
                Names = userExternalProcedure.ExternalUser.Name,
                PaternalName = userExternalProcedure.ExternalUser.PaternalSurname,
                MaternalName = userExternalProcedure.ExternalUser.MaternalSurname,
                BirthDate = userExternalProcedure.ExternalUser.BirthDate.ToLocalDateFormat(),
                Address = userExternalProcedure.ExternalUser.Address,
                Email = userExternalProcedure.ExternalUser.Email,
                Phone1 = userExternalProcedure.ExternalUser.PhoneNumber,
                Phone2 = userExternalProcedure.ExternalUser.PhoneNumberOptional,
                ExternalProcedureType = userExternalProcedure.ExternalProcedure.Id,
                ExternalProcedureTypeName = userExternalProcedure.ExternalProcedure.Name,
                Subject = !string.IsNullOrEmpty(userExternalProcedure.Observation) ? userExternalProcedure.Observation : userExternalProcedureRecord.Subject,
                Dependency = userExternalProcedure.Dependency.Name,
                DocumentTypeDependency = userExternalProcedureRecord != null ? (userExternalProcedureRecord.DocumentType != null ? userExternalProcedureRecord.DocumentType.Name : "") : "",
                EntryDate = userExternalProcedureRecord != null ? userExternalProcedureRecord.EntryDate.ToLocalDateTimeFormat() : userExternalProcedure.CreatedAt.ToLocalDateTimeFormat(),
                Page = userExternalProcedureRecord != null ? userExternalProcedureRecord.Pages : 0,
                Priority = userExternalProcedureRecord != null ? (userExternalProcedureRecord.RecordSubjectType != null ? userExternalProcedureRecord.RecordSubjectType.Name : "") : ""
            };

            return View(userExternalProcedureViewModel);
        }

        /// <summary>
        /// Método para asignar un usuario a un trámite externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del usuario a asignar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> AddUserExternalProcedure(UserExternalProcedureRequestViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var externalProcedure = await _externalProcedureService.Get(viewModel.ExternalProcedureId);
            var user = await _userManager.GetUserAsync(User);

            var userExternalProcedure = new UserExternalProcedure
            {
                DependencyId = viewModel.DependencyId,
                Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED, //TODO : Ivan change this
                ExternalUserId = viewModel.UserId,
                ExternalProcedureId = viewModel.ExternalProcedureId,
                TermId = (await _termService.GetActiveTerm()).Id
            };

            await _userExternalProcedureService.Insert(userExternalProcedure);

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

            var result = new
            {
                id = userExternalProcedure.Id,
                generatedId = userExternalProcedure.GeneratedId
            };

            return Ok(result);
        }
    }
}
