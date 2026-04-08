using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserInternalProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using iTextSharp.text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/tramites/internos/usuarios")]
    public class UserInternalProcedureController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserInternalProcedureService _userInternalProcedureService;
        private readonly IInternalProcedureService _internalProcedureService;
        private readonly IDependencyService _dependencyService;
        private readonly IUserService _userService;
        private readonly IConfigurationService _configurationService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly IUserProcedureDerivationService _userProcedureDerivationService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;
        private readonly IUserExternalProcedureFileService _userExternalProcedureFileService;
        private readonly IUserExternalProcedureRecordService _userExternalProcedureRecordService;
        private readonly IUserExternalProcedureRecordDocumentService _userExternalProcedureRecordDocumentService;
        private readonly IProcedureFolderService _procedureFolderService;
        private IHostingEnvironment _hostingEnvironment;

        public UserInternalProcedureController(AkdemicContext context, UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IUserInternalProcedureService userInternalProcedureService,
            IInternalProcedureService internalProcedureService,
            IDependencyService dependencyService, IUserService userService,
            IConfigurationService configurationService,
            IUserDependencyService userDependencyService,
            IUserProcedureDerivationService userProcedureDerivationService,
            ICloudStorageService cloudStorageService,
            IUserExternalProcedureService userExternalProcedureService,
            IUserExternalProcedureFileService userExternalProcedureFileService,
            IUserExternalProcedureRecordService userExternalProcedureRecordService,
            IUserExternalProcedureRecordDocumentService userExternalProcedureRecordDocumentService,
            IProcedureFolderService procedureFolderService,
            IHostingEnvironment hostingEnvironment) : base(context, userManager)
        {
            _dataTablesService = dataTablesService;
            _userInternalProcedureService = userInternalProcedureService;
            _internalProcedureService = internalProcedureService;
            _dependencyService = dependencyService;
            _userService = userService;
            _configurationService = configurationService;
            _userDependencyService = userDependencyService;
            _userProcedureDerivationService = userProcedureDerivationService;
            _cloudStorageService = cloudStorageService;
            _userExternalProcedureService = userExternalProcedureService;
            _userExternalProcedureFileService = userExternalProcedureFileService;
            _userExternalProcedureRecordService = userExternalProcedureRecordService;
            _userExternalProcedureRecordDocumentService = userExternalProcedureRecordDocumentService;
            _procedureFolderService = procedureFolderService;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<IActionResult> Index(int? tab = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);

            var userInternalProcedureViewModel = new UserInternalProcedureViewModel
            {
                InternalProcedurePriorityIndices = ConstantHelpers.INTERNAL_PROCEDURES.PRIORITY.INDICES,
                InternalProcedurePriorityValues = ConstantHelpers.INTERNAL_PROCEDURES.PRIORITY.VALUES.ToStringString(),
                UserInternalProcedureStatusIndices = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.INDICES,
                UserInternalProcedureStatusValues = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES.ToStringString(),
                UserInternalProcedureTypeAnswerValues = ConstantHelpers.USER_INTERNAL_PROCEDURES.TYPE.VALUES.ToStringString(),
                DurationInternalProcedure = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DURATION_INTERNAL_PROCEDURE))
            };

            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (hasDependency)
            {
                var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
                var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

                var dependencies = await _context.UserDependencies
                    .Where(x => x.UserId == user.Id)
                    .Select(x => new AKDEMIC.ENTITIES.Models.DocumentaryProcedure.Dependency
                    {
                        Id = x.DependencyId
                    }).ToListAsync();

                userInternalProcedureViewModel.DocumentaryPendiing = await _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => !x.IsDerived && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ARCHIVED && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.NOT_APPLICABLE)
                .Where(x => x.UserId == null || x.UserId == user.Id)
                .CountAsync();

                userInternalProcedureViewModel.DocumentaryPass = await _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ACCEPTED || x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
                .Where(x => x.FinishAt < DateTime.UtcNow)
                .Where(x => dependencies.Contains(x.Dependency) && x.UserId == null || x.UserId == user.Id).CountAsync();

                userInternalProcedureViewModel.DocumentaryDerived = await _context.UserInternalProcedures
                .Where(x => x.InternalProcedure.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
                .Where(x => x.InternalProcedure.UserId == user.Id)
                .CountAsync();

                userInternalProcedureViewModel.DocumentaryArchived = await _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ARCHIVED)
                .Where(x => x.UserId == null || x.UserId == user.Id)
                .CountAsync();

                userInternalProcedureViewModel.DocumentaryFinalized = await _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED)
                .Where(x => x.UserId == null || x.UserId == user.Id)
                .CountAsync();

                userInternalProcedureViewModel.DocumentaryTotality = await _context.UserInternalProcedures
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => x.UserId == null || x.UserId == user.Id)
                .CountAsync();

            }
            userInternalProcedureViewModel.Tab = tab;

            return View(userInternalProcedureViewModel);
        }

        /// <summary>
        /// Método para obtener el listado de trámites internos acecptados por el usuario logueado
        /// </summary>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Listado de trámites internos aceptados</returns>
        //SALIDA EN LA TABLA: SON LOS QUE HE ACEPTADO
        [HttpGet("aceptados/get")]
        public async Task<IActionResult> GetAcceptedUserInternalProcedures(Guid? dependencyId, string userId = null, string search = null)
        {
            var user = await _userManager.GetUserAsync(User);
            IEnumerable<UserInternalProcedure> result = null;
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            if (dependencyId != null && userId != null)
            {
                result = await _userInternalProcedureService.GetAcceptedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyId.Value, userId, dependencyClaimId.Id, search);
            }
            else if (dependencyId != null)
            {
                result = await _userInternalProcedureService.GetAcceptedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyId.Value, dependencyClaimId.Id, search);
            }
            else if (userId != null)
            {
                result = await _userInternalProcedureService.GetAcceptedUserInternalProceduresByInternalProcedureUser(user.Id, userId, dependencyClaimId.Id, search);
            }
            else
            {
                result = await _userInternalProcedureService.GetAcceptedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyClaimId.Id, search);
            }

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de trámites internos aceptados por usuario logueado para ser usado en tablas
        /// </summary>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Listado de trámites internos aceptados</returns>
        [HttpGet("aceptados/datatable/get")]
        public async Task<IActionResult> GetAcceptedUserInternalProceduresDatatable(Guid? dependencyId, string userId = null, string search = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var user = await _userManager.GetUserAsync(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var query = _context.UserInternalProcedures
                .OrderByDescending(x => x.CreatedAt)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ACCEPTED
                || x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.NOT_APPLICABLE)
   .Where(x => x.InternalProcedure.UserId == user.Id)
              //.Where(x => x.DependencyId == dependencyId)
              //.Where(x => x.UserId == userId)
              .Where(x => x.InternalProcedure.DependencyId == dependencyClaimId.Id);

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();
                query = query.Where(x => x.InternalProcedure.Number.ToString().Contains(search) || x.InternalProcedure.User.FullName.ToLower().Trim().Contains(search) || x.InternalProcedure.Subject.ToLower().Trim().Contains(search));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
               .Skip(parameters.PagingFirstRecord)
               .Take(parameters.RecordsPerDraw)
               .SelectUserInternalProcedure()
               .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
            //.SelectUserInternalProcedure()
            //.OrderByDescending(x => x.GeneratedId);
        }

        /// <summary>
        /// Método para obtener el listado de trámites internos archivados por el usuario logueado
        /// </summary>
        /// <param name="sid">Identificador del estado</param>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Listado de trámites internos archivados</returns>
        //ARCHIVADO EN LA TABLA: SON LOS QUE ESTAN ARCHIVADOS O FINALIZADOS
        [HttpGet("archivados/{sid}/get")]
        public async Task<IActionResult> GetArchivedUserInternalProcedures(int? sid = null, Guid? dependencyId = null, string userId = null, string search = null, Guid? procedureFolderId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            IEnumerable<UserInternalProcedure> result = null;

            if (procedureFolderId == Guid.Empty)
                procedureFolderId = null;

            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            if (dependencyId != null && userId != null)
            {
                result = await _userInternalProcedureService.GetArchivedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyId.Value, userId, dependencyClaimId.Id, sid, search, procedureFolderId);
            }
            else if (dependencyId != null)
            {
                result = await _userInternalProcedureService.GetArchivedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyId.Value, dependencyClaimId.Id, sid, search, procedureFolderId);
            }
            else if (userId != null)
            {
                result = await _userInternalProcedureService.GetArchivedUserInternalProceduresByInternalProcedureUser(user.Id, userId, dependencyClaimId.Id, sid, search, procedureFolderId);
            }
            else
            {
                result = await _userInternalProcedureService.GetArchivedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyClaimId.Id, sid, search, procedureFolderId);
            }

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de trámites internos archivados por el usuario logueado para ser usado en tablas
        /// </summary>
        /// <param name="sid">Identificador del estado</param>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Listado de trámites internos archivados</returns>
        [HttpGet("archivados/datatable/get")]
        public async Task<IActionResult> GetArchivedUserInternalProceduresDatatable(int? status, Guid? dependencyId, string userId = null, Guid? procedureFolderId = null, string search = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var user = await _userManager.GetUserAsync(User);

            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var query = _context.UserInternalProcedures
                .OrderByDescending(x => x.CreatedAt)
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ARCHIVED || x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED || x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.NOT_APPLICABLE)
                //.Where(x => x.InternalProcedure.UserId == user.Id)
                //.Where(x => x.DependencyId == dependencyId)
                .Where(x => x.UserId == user.Id || x.UserId == null)
                .Where(x => x.DependencyId == dependencyClaimId.Id);

            if (status.HasValue)
                query = query.Where(x => x.Status == status);

            if (procedureFolderId != Guid.Empty && procedureFolderId.HasValue)
                query = query.Where(x => x.ProcedureFolderId == procedureFolderId);

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();
                query = query.Where(x => x.InternalProcedure.Number.ToString().Contains(search) || x.InternalProcedure.User.FullName.ToLower().Trim().Contains(search) || x.InternalProcedure.Subject.ToLower().Trim().Contains(search));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
               .Skip(parameters.PagingFirstRecord)
               .Take(parameters.RecordsPerDraw)
               .SelectUserInternalProcedure()
               .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });

            //var condition = sentParameters.OrderDirection == ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION;
            //IEnumerable<UserInternalProcedure> data = null;




            //if (dependencyId != null && userId != null)
            //{
            //    data = await _userInternalProcedureService.GetArchivedUserInternalProceduresDatatableByInternalProcedureUser(sentParameters, user.Id, dependencyId.Value, userId);
            //}
            //else if (dependencyId != null)
            //{
            //    data = await _userInternalProcedureService.GetArchivedUserInternalProceduresDatatableByInternalProcedureUser(sentParameters, user.Id, dependencyId.Value);
            //}
            //else if (userId != null)
            //{
            //    data = await _userInternalProcedureService.GetArchivedUserInternalProceduresDatatableByInternalProcedureUser(sentParameters, user.Id, userId);
            //}
            //else
            //{
            //    data = await _userInternalProcedureService.GetArchivedUserInternalProceduresDatatableByInternalProcedureUser(sentParameters, user.Id);
            //}

            //var recordsFiltered = data.Count();
            //var recordsTotal = await _userInternalProcedureService.Count();

            //switch (sentParameters.OrderColumn)
            //{
            //    case "0":
            //        data = data.OrderByDescendingCondition(condition, (x) => x.GeneratedId);

            //        break;
            //    case "1":
            //        data = data.OrderByDescendingCondition(condition, (x) => x.GeneratedId);

            //        break;
            //    default:
            //        data = data.OrderByDescendingCondition(condition, (x) => x.GeneratedId);

            //        break;
            //}

            //return Ok(new DataTablesStructs.ReturnedData<UserInternalProcedure>
            //{
            //    Data = data,
            //    DrawCounter = sentParameters.DrawCounter,
            //    RecordsFiltered = recordsFiltered,
            //    RecordsTotal = recordsTotal
            //});
        }

        /// <summary>
        /// Método para obtener el listado de trámites internos derivados asociados al usuario logueado
        /// </summary>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Listado de trámites internos derivados</returns>
        //PENDIENTE EN LA TABLA: SON LOS QUE HAN SIDO DERIVDAO.
        [HttpGet("despachados/get")]
        public async Task<IActionResult> GetDispatchedUserInternalProcedures(Guid? dependencyId, string userId = null, string search = null)
        {
            var user = await _userManager.GetUserAsync(User);
            IEnumerable<UserInternalProcedure> result = null;
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            if (dependencyId != null && userId != null)
            {
                result = await _userInternalProcedureService.GetDispatchedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyId.Value, userId, dependencyClaimId.Id, search);
            }
            else if (dependencyId != null)
            {
                result = await _userInternalProcedureService.GetDispatchedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyId.Value, dependencyClaimId.Id, search);
            }
            else if (userId != null)
            {
                result = await _userInternalProcedureService.GetDispatchedUserInternalProceduresByInternalProcedureUser(user.Id, userId, dependencyClaimId.Id, search);
            }
            else
            {
                result = await _userInternalProcedureService.GetDispatchedUserInternalProceduresByInternalProcedureUser(user.Id, dependencyClaimId.Id, search);
            }

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de trámites internos derivados asociados al usuario logueado para ser usado en tablas
        /// </summary>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Listado de trámites internos derivados</returns>
        [HttpGet("despachados/datatable/get")]
        public async Task<IActionResult> GetDispatchedUserInternalProceduresDatatable(Guid? dependencyId, string userId = null, string search = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var user = await _userManager.GetUserAsync(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));


            var query = _context.UserInternalProcedures
                .OrderByDescending(x => x.CreatedAt)
              .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
              .Where(x => x.InternalProcedure.UserId == user.Id)
              //.Where(x => x.DependencyId == dependencyId)
              //.Where(x => x.UserId == userId)
              .Where(x => x.InternalProcedure.DependencyId == dependencyClaimId.Id);

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();
                query = query.Where(x => x.InternalProcedure.Number.ToString().Contains(search) || x.InternalProcedure.User.FullName.ToLower().Trim().Contains(search) || x.InternalProcedure.Subject.ToLower().Trim().Contains(search));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
               .Skip(parameters.PagingFirstRecord)
               .Take(parameters.RecordsPerDraw)
            .SelectUserInternalProcedure()
               .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });

        }

        /// <summary>
        /// Método para obtener el listado de trámites internos recibidos
        /// </summary>
        /// <param name="sid">Identificador del estado</param>
        /// <param name="internalProcedureDependencyId">Identificador de la dependencia asociada al trámite</param>
        /// <param name="internalProcedureUserId">Identificador del trámite interno</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Listado de trámites internos recibidos</returns>
        //ENTRADA EN LA TABLA: SON LOS QUE RECIBO
        [HttpGet("recibidos/{sid}/get")]
        public async Task<IActionResult> GetRecievedUserInternalProcedures(int? sid = null, Guid? internalProcedureDependencyId = null, string internalProcedureUserId = null, string search = null)
        {
            var user = await _userManager.GetUserAsync(User);
            IEnumerable<UserInternalProcedure> result = null;
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            if (internalProcedureDependencyId != null && internalProcedureUserId != null)
            {
                result = await _userInternalProcedureService.GetRecievedUserInternalProceduresByUserDependencyUser(user.Id, internalProcedureDependencyId.Value, internalProcedureUserId, dependencyClaimId.Id);
            }
            else if (internalProcedureDependencyId != null)
            {
                result = await _userInternalProcedureService.GetRecievedUserInternalProceduresByUserDependencyUser(user.Id, internalProcedureDependencyId.Value, dependencyClaimId.Id);
            }
            else if (internalProcedureUserId != null)
            {
                result = await _userInternalProcedureService.GetRecievedUserInternalProceduresByUserDependencyUser(user.Id, internalProcedureUserId, dependencyClaimId.Id);
            }
            else
            {
                result = await _userInternalProcedureService.GetRecievedUserInternalProceduresByUserDependencyUser(user.Id, dependencyClaimId.Id, search, sid);
            }

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de trámites internos recibidos para ser usado en tablas
        /// </summary>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Listado de trámites internos recibidos</returns>
        [HttpGet("recibidos/datatable/get")]
        public async Task<IActionResult> GetRecievedUserInternalProceduresDatatable(Guid? dependencyId, string userId = null, int? status = null, string search = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var user = await _userManager.GetUserAsync(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var dependencies = await _context.UserDependencies
                .Where(x => x.UserId == user.Id)
                .Select(x => x.DependencyId).ToListAsync();

            var query = _context.UserInternalProcedures
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking();

            if (status.HasValue)
                query = query.Where(x => x.Status == status);

            query = query
                .Where(x => x.DependencyId == dependencyClaimId.Id)
                .Where(x => !x.IsDerived && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ARCHIVED && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.NOT_APPLICABLE)
                .Where(x => dependencies.Contains(x.DependencyId) && x.UserId == null || x.UserId == user.Id);


            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();
                query = query.Where(x => x.InternalProcedure.Number.ToString().Contains(search) || x.InternalProcedure.User.FullName.ToLower().Trim().Contains(search) || x.InternalProcedure.Subject.ToLower().Trim().Contains(search));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
               .Skip(parameters.PagingFirstRecord)
               .Take(parameters.RecordsPerDraw)
               .SelectUserInternalProcedure()
               .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });

        }

        /// <summary>
        /// Método para asignar un trámite a un usuario externo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite y del usuario</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateUserInternalProcedure(UserInternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var userInternalProcedure = new UserInternalProcedure
            {
                DependencyId = model.DependencyId,
                InternalProcedureId = model.InternalProcedureId,
                UserId = model.UserId,
                Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED
            };

            await _userInternalProcedureService.Insert(userInternalProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para asignar un trámite a un listado de usuarios externos
        /// </summary>
        /// <param name="models">Objeto que contiene los datos de los usuarios externos</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/multiple/post")]
        public async Task<IActionResult> CreateUserInternalProcedures(IEnumerable<UserInternalProcedureViewModel> models)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var userInternalProcedures = new List<UserInternalProcedure>();

            foreach (var model in models)
            {
                userInternalProcedures.Add(new UserInternalProcedure
                {
                    DependencyId = model.DependencyId,
                    InternalProcedureId = model.InternalProcedureId,
                    UserId = model.UserId,
                    Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED
                });
            }

            await _userInternalProcedureService.InsertRange(userInternalProcedures);

            return Ok();
        }

        /// <summary>
        /// Método para aceptar un trámite interno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite interno</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("aceptar/post")]
        public async Task<IActionResult> AcceptUserInternalProcedure(UserInternalProcedureViewModel model)
        {
            var durationInternalProcedure = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DURATION_INTERNAL_PROCEDURE));

            var userInternalProcedure = await _userInternalProcedureService.Get(model.Id);

            if (userInternalProcedure.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
            {
                return BadRequest("No se puede aceptar un trámite interno que no se encuentre despachado");
            }

            userInternalProcedure.Observation = model.Observation ?? "";
            userInternalProcedure.Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ACCEPTED;
            userInternalProcedure.Duration = durationInternalProcedure + model.IncreasedDuration;
            var finished = DateTime.UtcNow.AddDays(durationInternalProcedure + model.IncreasedDuration);
            userInternalProcedure.FinishAt = finished;
            await _userInternalProcedureService.Update(userInternalProcedure);

            return Ok();
        }

        [HttpPost("aceptar-bloque/post")]
        public async Task<IActionResult> AcceptBlockUserInternalProcedure(List<Guid> ids)
        {
            var procedures = await _context.UserInternalProcedures.Where(x => ids.Contains(x.Id)).ToListAsync();
            procedures.ForEach(x => x.Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ACCEPTED);
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Método para finalizar un trámite interno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite a finalizar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("finalizar/post")]
        public async Task<IActionResult> FinishtUserInternalProcedure(UserInternalProcedureViewModel model)
        {
            var userInternalProcedure = await _userInternalProcedureService.Get(model.Id);

            //if (userInternalProcedure.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
            //{
            //    return BadRequest("No se puede aceptar un trámite interno que no se encuentre despachado");
            //}
            //userInternalProcedure.
            userInternalProcedure.ProcedureFolderId = model.FolderId;
            userInternalProcedure.Observation = model.Observation ?? "";

            if (model.FinishFile != null)
            {
                userInternalProcedure.FinalUrl = await _cloudStorageService.UploadFile(model.FinishFile.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.USER_INTERNAL_PROCEDURE_DERIVATION_DOCUMENT, Path.GetExtension(model.FinishFile.FileName), ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);
            }

            userInternalProcedure.Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED;
            userInternalProcedure.FinishAt = DateTime.UtcNow;
            await _userInternalProcedureService.Update(userInternalProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para archivar un trámite interno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite a archivar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("archivar/post")]
        public async Task<IActionResult> ArchiveUserInternalProcedure(UserInternalProcedureViewModel model)
        {
            var userInternalProcedure = await _userInternalProcedureService.Get(model.Id);

            //if (userInternalProcedure.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
            //{
            //    return BadRequest("No se puede archivar un trámite interno que no se encuentre despachado");
            //}

            userInternalProcedure.ProcedureFolderId = model.FolderId;
            userInternalProcedure.Observation = model.Observation ?? "";
            userInternalProcedure.Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ARCHIVED;

            await _userInternalProcedureService.Update(userInternalProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para denegar un trámite interno
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite a denegar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("denegar/post")]
        public async Task<IActionResult> DenyUserInternalProcedure(UserInternalProcedureViewModel model)
        {
            var userInternalProcedure = await _userInternalProcedureService.Get(model.Id);

            if (userInternalProcedure.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
            {
                return BadRequest("No se puede denegar un trámite interno que no se encuentre despachado");
            }

            userInternalProcedure.Observation = model.Observation ?? "";
            userInternalProcedure.Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.NOT_APPLICABLE;
            userInternalProcedure.FinishAt = DateTime.UtcNow;

            await _userInternalProcedureService.Update(userInternalProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para restaurar un trámite interno archivado
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite interno archivado</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("restaurar/post")]
        public async Task<IActionResult> RestoreUserInternalProcedure(UserInternalProcedureViewModel model)
        {
            var userInternalProcedure = await _userInternalProcedureService.Get(model.Id);

            if (userInternalProcedure.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.ARCHIVED)
            {
                return BadRequest("No se puede restaurar un trámite interno que no se encuentre archivado");
            }

            userInternalProcedure.Observation = model.Observation ?? "";
            userInternalProcedure.Status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED;

            await _userInternalProcedureService.Update(userInternalProcedure);

            return Ok();
        }

        /// <summary>
        /// Vista donde se encuentra el detalle del trámite interno de usuario
        /// </summary>
        /// <param name="id">Identificador del trámite interno de usuario</param>
        /// <returns>Vista</returns>
        [Route("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var user = await _userService.GetUserByClaim(User);
            var userInternalProcedure = await _userInternalProcedureService.GetUserInternalProcedure(id);
            var parentInternalProceduresCount = await _internalProcedureService.CountParentInternalProcedures(userInternalProcedure.InternalProcedureId);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
            {
                //return BadRequest("El usuario no está asignado a una Dependencia");
                ErrorToastMessage("El usuario no está asignado a una Dependencia");
                return RedirectToAction("Index");
            }

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));
            var userUserProcedureDerivation = await _userProcedureDerivationService.GetByUserInternalProcedure(id);

            var listToParent = await _userInternalProcedureService.GetRelatedUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, null, null, userInternalProcedure.Id);
            var isExternal = listToParent.Any(x => x.InternalProcedure.FromExternal && !x.InternalProcedure.InternalProcedureParentId.HasValue);


            var userInternalProcedureViewModel = new UserInternalProcedureViewModel
            {
                Id = userInternalProcedure.Id,
                InternalProcedureId = userInternalProcedure.InternalProcedureId,
                DependencyId = dependencyClaimId.Id,
                Page = userInternalProcedure.InternalProcedure.Pages,
                CanAccept = userInternalProcedure.DependencyId == dependencyClaimId.Id,
                InternalProcedureViewModel = new InternalProcedureViewModel
                {
                    Count = parentInternalProceduresCount
                },
                IsExternal = isExternal,
                Status = userInternalProcedure.Status,
                InternalProcedurePriorityIndices = ConstantHelpers.INTERNAL_PROCEDURES.PRIORITY.INDICES,
                InternalProcedurePriorityValues = ConstantHelpers.INTERNAL_PROCEDURES.PRIORITY.VALUES.ToStringString(),
                UserInternalProcedureStatusIndices = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.INDICES,
                UserInternalProcedureStatusValues = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES.ToStringString(),
                DurationInternalProcedure = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DURATION_INTERNAL_PROCEDURE)),
                DocumentReceptionVirtual = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DOCUMENT_RECEPTION_VIRTUAL))
            };

            return View(userInternalProcedureViewModel);
        }

        /// <summary>
        /// Método para obtener los datos del trámite interno
        /// </summary>
        /// <param name="id">Identificador del trámite interno de usuario</param>
        /// <returns>Datos del trámite interno</returns>
        [HttpGet("previsualizaciones/get-externo")]
        public async Task<IActionResult> GetPreviewInternalProcedure(Guid id)
        {
            var userInternalProcedure = await _userInternalProcedureService.GetUserInternalProcedure(id);
            var listToParent = await _userInternalProcedureService.GetRelatedUserInternalProceduresByInternalProcedure(id, null, null, userInternalProcedure.Id);
            var getPaternt = listToParent.Where(x => x.InternalProcedure.FromExternal && !x.InternalProcedure.InternalProcedureParentId.HasValue).FirstOrDefault();
            if (getPaternt == null)
            {
                return Ok();
            }
            var userExternalProcedure = await _userExternalProcedureService.GetByInternalProcedure(getPaternt.InternalProcedureId);
            var sentParameters = _dataTablesService.GetSentParameters();

            var userExternalProcedureFiles = await _userExternalProcedureFileService.GetRequerimentDocuments(sentParameters, userExternalProcedure != null ? userExternalProcedure.Id : Guid.Empty);
            var userExternalProcedureRecord = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordByUserExternalProcedure(userExternalProcedure != null ? userExternalProcedure.Id : Guid.Empty);
            var result = new
            {
                id = userExternalProcedure.Id,
                hasFiles = userExternalProcedureFiles.Data != null ? true : false,
                dni = userExternalProcedure.ExternalUser.DocumentNumber,
                fullName = $"{userExternalProcedure.ExternalUser.PaternalSurname} {userExternalProcedure.ExternalUser.MaternalSurname}, {userExternalProcedure.ExternalUser.Name}",
                phone = userExternalProcedure.ExternalUser.PhoneNumber,
                address = userExternalProcedure.ExternalUser.Address,
                externalProcedure = $"{userExternalProcedure.ExternalProcedure.Code} - {userExternalProcedure.ExternalProcedure.Name}",
                costExternalProcedure = userExternalProcedure.Payment != null ? userExternalProcedure.Payment.Total : 0.0M,
                receipt = userExternalProcedure.Payment != null ? ($"{userExternalProcedure.Payment.OperationCodeB} - {userExternalProcedure.Payment.PaymentDate}") : "Recibo no encontrado",
                priority = userExternalProcedureRecord != null ? (userExternalProcedureRecord.RecordSubjectType != null ? userExternalProcedureRecord.RecordSubjectType.Name : "") : ""
            };
            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de archivos de un trámite interno
        /// </summary>
        /// <param name="ipid">Identificador del trámite interno</param>
        /// <returns>Listado de archivos asociados al trámite interno</returns>
        [HttpGet("archivos/{ipid}/get")]
        public async Task<IActionResult> GetInternalProcedureFilesByInternalProcedure(Guid ipid)
        {

            var userExternalProcedure = await _userExternalProcedureService.Get(ipid);
            var userExternalProcedureRecord = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordByUserExternalProcedure(userExternalProcedure.Id);

            object result = null;

            if (userExternalProcedureRecord != null)
                result = await _userExternalProcedureRecordDocumentService.GetUserExternalProcedureRecordDocumentsByuserExternalProcedureRecord(userExternalProcedureRecord.Id);
            else
                result = await _userExternalProcedureFileService.GetExternalProcedureFilesByUserExternalProcedure(ipid);

            return Ok(result);

        }

        /// <summary>
        /// Método para editar un trámite externo
        /// </summary>
        /// <param name="id">Identificador del trámite externo</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="userInternalProcedureId">Identificador del usuario asignado al trámite interno</param>
        /// <returns>Vista de edición del trámite externo</returns>
        [Route("editar/{id}/{userId?}/{dependencyId?}")]
        public async Task<IActionResult> Edit(Guid id, string userId, Guid? dependencyId, Guid? userInternalProcedureId)
        {
            var durationInternalProcedure = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DURATION_INTERNAL_PROCEDURE));

            var userExternalProcedure = await _userExternalProcedureService.GetByInternalProcedure(id);
            var internalProcedure = await _internalProcedureService.GetInternalProcedure(id);
            var internalProcedureViewModel = new UserInternalProcedureViewModel
            {
                Id = id,
                InternalProcedureId = id,
                InternalProcedureViewModel = new InternalProcedureViewModel
                {
                    Id = internalProcedure.Id,
                    DependencyId = internalProcedure.DependencyId,
                    DocumentTypeId = internalProcedure.DocumentTypeId,
                    InternalProcedureParentId = internalProcedure.InternalProcedureParentId,
                    UserId = internalProcedure.UserId,
                    Content = internalProcedure.Content,
                    Duration = durationInternalProcedure,
                    Pages = internalProcedure.Pages,
                    Priority = internalProcedure.Priority,
                    Subject = internalProcedure.Subject,
                    Code = internalProcedure.Code,
                    UserExternalProcedure = userExternalProcedure != null ? userExternalProcedure.Id : Guid.Empty
                }
            };

            var dependency = new ENTITIES.Models.DocumentaryProcedure.Dependency();
            if (internalProcedure.DependencyId != null)
            {
                dependency = await _dependencyService.Get(internalProcedure.DependencyId);
            }
            var user = new ApplicationUser();
            if (!String.IsNullOrEmpty(userId))
            {
                user = await _userService.Get(userId);
            }

            //  ViewBag.Activity = activity;
            ViewBag.DependencyId = internalProcedure.DependencyId;//internalProcedureViewModel.InternalProcedureViewModel.DependencyId;
            ViewBag.DependencyName = internalProcedure.DependencyId != null ? dependency.Name : "";
            ViewBag.UserId = userId; //internalProcedureViewModel.InternalProcedureViewModel.UserId;
            ViewBag.FullName = !String.IsNullOrEmpty(userId) ? user.FullName : "";
            ViewBag.OriginalId = id;

            ViewBag.UserDestinId = internalProcedure.InternalProcedureParent != null ? internalProcedure.InternalProcedureParent.Dependency.Id : Guid.Empty;
            ViewBag.UserDestin = internalProcedure.InternalProcedureParent != null ? internalProcedure.InternalProcedureParent.Dependency.Name : "";
            return View(internalProcedureViewModel);
        }

        /// <summary>
        /// Método para listar los documentos asociados al trámite externo
        /// </summary>
        /// <param name="id">Identificador del trámite externo</param>
        /// <returns>Listado de documentos</returns>
        [HttpGet("{id}/documentos/listar")]
        public async Task<IActionResult> GetUserExternalToInternalProcedureDocuments(Guid id)
        {
            var userExternalProcedure = await _userExternalProcedureService.GetByInternalProcedure(id);
            var userExternalProcedureRecord = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordByUserExternalProcedure(userExternalProcedure.Id);
            if (userExternalProcedure == null) return Ok();
            var sentParameters = _dataTablesService.GetSentParameters();

            object result = null;

            if (userExternalProcedureRecord != null)
                result = await _userExternalProcedureRecordDocumentService.GetUserExternalProcedureRecordDocumentsDatatableByuserExternalProcedureRecord(sentParameters, userExternalProcedureRecord.Id);
            else
                result = await _userExternalProcedureFileService.GetRequerimentDocuments(sentParameters, userExternalProcedure.Id);

            return Ok(result);
        }

        /// <summary>
        /// Método para listar el historial de los trámites internos relacionados
        /// </summary>
        /// <param name="id">Identificador del trámite interno</param>
        /// <returns>Historial de trámites</returns>
        [HttpGet("{id}/historico/get")]
        public async Task<IActionResult> GetUserInternalProcedureRemaining(Guid id)
        {
            var remaining = await _internalProcedureService.GetParentInternalProcedures(id);//.GetRemainingInternalProcedures(id);
            return Ok(remaining);
        }

        /// <summary>
        /// Vista donde se muestra la ruta del trámite interno del usuario
        /// </summary>
        /// <param name="id">Identificador del trámite interno</param>
        /// <returns>Vista de la hoja de ruta</returns>
        [Route("hojaruta/{id}")]
        public async Task<IActionResult> Roadmap(Guid id)
        {
            var userInternalProcedure = await _userInternalProcedureService.Get(id);
            var userInternalProcedureViewModel = new UserInternalProcedureViewModel
            {
                Id = userInternalProcedure.Id,
                InternalProcedurePriorityValues = ConstantHelpers.INTERNAL_PROCEDURES.PRIORITY.VALUES.ToStringString(),
                UserInternalProcedureStatusValues = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            return View(userInternalProcedureViewModel);
        }

        /// <summary>
        /// Método para obtener la hoja de ruta del trámite interno del usuario
        /// </summary>
        /// <param name="id">Identificador del trámite interno del usuario</param>
        /// <param name="did">Identificador de la dependencia</param>
        /// <param name="sd">Fec. Inicio</param>
        /// <param name="ed">Fec. Fin</param>
        /// <returns></returns>
        [HttpGet("hojaruta/get")]
        public async Task<IActionResult> GetUserInternalProcedureRoadmaps(Guid id, Guid did, string sd, string ed)
        {
            DateTime? dtStartDate = null;
            DateTime? dtEndDate = null;
            if (!string.IsNullOrEmpty(sd))
                dtStartDate = ConvertHelpers.DatepickerToUtcDateTime(sd);
            if (!string.IsNullOrEmpty(ed))
                dtEndDate = ConvertHelpers.DatepickerToUtcDateTime(ed);
            var userInternalProcedure = await _userInternalProcedureService.GetUserInternalProcedure(id);
            IEnumerable<UserInternalProcedure> result = null;

            var sentParameters = _dataTablesService.GetSentParameters();

            if (did != Guid.Empty)
                result = await _userInternalProcedureService.GetParentUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, did, dtStartDate, dtEndDate);
            else
                result = await _userInternalProcedureService.GetParentUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, dtStartDate, dtEndDate);

            var list = result.Select(a => new
            {
                id = a.Id,
                from = a.InternalProcedure.User?.FullName,
                to = a.User?.FullName,
                fromdependency = a.InternalProcedure.Dependency?.Name,
                todependency = a.Dependency.Name,
                documenttype = a.InternalProcedure.DocumentType?.Name,
                date = a.ParsedCreatedAt,
                status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[a.Status],
                observation = a.Observation
            }).ToList();

            return Ok(list);
        }

        /// <summary>
        /// Genera un reporte donde se detalla la hoja de ruta del trámite interno
        /// </summary>
        /// <param name="id">Identificador del trámite interno del usuario</param>
        /// <param name="did">Identificador de la dependencia</param>
        /// <param name="sd">Fec. Inicio</param>
        /// <param name="ed">Fec. Fin</param>
        /// <returns>Archivo en formato EXCEL</returns>
        [HttpGet("hojaruta/get/excel")]
        public async Task<IActionResult> GetUserInternalProcedureRoadmapsExcel(Guid id, Guid did, string sd, string ed)
        {
            DateTime? dtStartDate = null;
            DateTime? dtEndDate = null;
            if (!string.IsNullOrEmpty(sd))
                dtStartDate = ConvertHelpers.DatepickerToUtcDateTime(sd);
            if (!string.IsNullOrEmpty(ed))
                dtEndDate = ConvertHelpers.DatepickerToUtcDateTime(ed);
            var userInternalProcedure = await _userInternalProcedureService.GetUserInternalProcedure(id);
            IEnumerable<UserInternalProcedure> result = null;

            var sentParameters = _dataTablesService.GetSentParameters();

            if (did != Guid.Empty)
                result = await _userInternalProcedureService.GetParentUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, did, dtStartDate, dtEndDate);
            else
                result = await _userInternalProcedureService.GetParentUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, dtStartDate, dtEndDate);

            var list = result.Select(a => new
            {
                id = a.Id,
                from = a.InternalProcedure.User?.FullName,
                to = a.User?.FullName,
                fromdependency = a.InternalProcedure.Dependency?.Name,
                todependency = a.Dependency.Name,
                documenttype = a.InternalProcedure.DocumentType?.Name,
                date = a.ParsedCreatedAt,
                status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[a.Status],
                observation = a.Observation
            }).ToList();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Remite");
            dt.Columns.Add("Para");
            dt.Columns.Add("Tipo de Documento");
            dt.Columns.Add("Fecha Envío");
            dt.Columns.Add("Observación");
            dt.Columns.Add("Estado");

            foreach (var item in list)
                dt.Rows.Add(item.fromdependency, item.todependency, item.documenttype, item.date, item.observation, item.status);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + AKDEMIC.CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Hoja de Ruta.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Hoja de Ruta", img, 13);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene el listado de trámites relacionados para ser usado en tablas.
        /// </summary>
        /// <param name="id">Identificador del trámite interno del usuario</param>
        /// <param name="did">Identificador de la dependencia</param>
        /// <param name="sd">Fec. Inicio</param>
        /// <param name="ed">Fec. Fin</param>
        /// <returns>Listado de trámites relacionados</returns>
        [HttpGet("hojaruta/datatable-get")]
        public async Task<IActionResult> GetUserInternalProcedureRoadmapsDatatable(Guid id, Guid? did = null, string sd = null, string ed = null)
        {
            DateTime? dtStartDate = null;
            DateTime? dtEndDate = null;
            if (!string.IsNullOrEmpty(sd) && !string.IsNullOrEmpty(ed))
            {
                dtStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(sd).Date;
                dtEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(ed).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            var userInternalProcedure = await _userInternalProcedureService.GetUserInternalProcedure(id);

            var parameters = _dataTablesService.GetSentParameters();

            //var result = await _userInternalProcedureService.GetParentUserInternalProceduresByInternalProcedureDatatble(userInternalProcedure.InternalProcedureId, did, dtStartDate, dtEndDate);

            IEnumerable<UserInternalProcedure> result = null;
            if (did != Guid.Empty)
                result = await _userInternalProcedureService.GetParentUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, did.Value, dtStartDate, dtEndDate);
            else
                result = await _userInternalProcedureService.GetParentUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, dtStartDate, dtEndDate);

            var list = result.Select(a => new
            {
                id = a.Id,
                from = a.InternalProcedure.User?.FullName,
                to = a.User?.FullName,
                fromdependency = a.InternalProcedure.Dependency?.Name,
                todependency = a.Dependency.Name,
                documenttype = a.InternalProcedure.DocumentType?.Name,
                date = a.ParsedCreatedAt,
                status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[a.Status],
                observation = a.Observation
            }).ToList();

            return Ok(list);
        }

        /// <summary>
        /// Obtiene el listado de trámites relacionados (trámites padres e hijos ) para ser usado en tablas.
        /// </summary>
        /// <param name="id">Identificador del trámite interno del usuario</param>
        /// <param name="did">Identificador de la dependencia</param>
        /// <param name="sd">Fec. Inicio</param>
        /// <param name="ed">Fec. Fin</param>
        /// <returns>Listado de trámites relacionados</returns>
        [AllowAnonymous]
        [HttpGet("hojaruta/avanzado/get")]
        public async Task<IActionResult> GetAdvancedUserInternalProcedureRoadmaps(Guid id, Guid did, string sd, string ed)
        {
            DateTime? dtStartDate = null;
            DateTime? dtEndDate = null;
            if (!string.IsNullOrEmpty(sd))
                dtStartDate = ConvertHelpers.DatepickerToUtcDateTime(sd);
            if (!string.IsNullOrEmpty(ed))
                dtEndDate = ConvertHelpers.DatepickerToUtcDateTime(ed);
            var userInternalProcedure = await _userInternalProcedureService.GetUserInternalProcedure(id);

            if (userInternalProcedure != null)
            {
                IEnumerable<UserInternalProcedure> result = null;

                //result = await _userInternalProcedureService.GetRelatedUserInternalProceduresByUserInternalProcedure(id, dtStartDate, dtEndDate);

                result = await _userInternalProcedureService.GetRelatedUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, dtStartDate, dtEndDate, userInternalProcedure.Id);

                var list = result
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(a => new
                    {
                        id = a.Id,
                        from = a.InternalProcedure.User?.FullName,
                        to = a.User?.FullName,
                        fromdependency = a.InternalProcedure.Dependency?.Name,
                        todependency = a.Dependency.Name,
                        documenttype = a.InternalProcedure.DocumentType?.Name,
                        date = a.ParsedCreatedAt,
                        status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[a.Status],
                        statusInt = a.Status,
                        observation = a.Observation
                    }).ToList();

                return Ok(list);
            }

            return Ok();
        }

        /// <summary>
        /// Genera un reporte donde se detalla la hoja de ruta del trámite interno
        /// </summary>
        /// <param name="id">Identificador del trámite interno del usuario</param>
        /// <param name="did">Identificador de la dependencia</param>
        /// <param name="sd">Fec. Inicio</param>
        /// <param name="ed">Fec. Fin</param>
        /// <returns>Archivo en formato EXCEL</returns>
        [HttpGet("hojaruta/avanzado/get/excel")]
        public async Task<IActionResult> GetAdvancedUserInternalProcedureRoadmapsExcel(Guid id, Guid did, string sd, string ed)
        {
            DateTime? dtStartDate = null;
            DateTime? dtEndDate = null;
            if (!string.IsNullOrEmpty(sd))
                dtStartDate = ConvertHelpers.DatepickerToUtcDateTime(sd);
            if (!string.IsNullOrEmpty(ed))
                dtEndDate = ConvertHelpers.DatepickerToUtcDateTime(ed);
            var userInternalProcedure = await _userInternalProcedureService.GetUserInternalProcedure(id);
            IEnumerable<UserInternalProcedure> result = null;

            result = await _userInternalProcedureService.GetRelatedUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, dtStartDate, dtEndDate, userInternalProcedure.Id);

            var list = result.Select(a => new
            {
                id = a.Id,
                from = a.InternalProcedure.User?.FullName,
                to = a.User?.FullName,
                fromdependency = a.InternalProcedure.Dependency?.Name,
                todependency = a.Dependency.Name,
                documenttype = a.InternalProcedure.DocumentType?.Name,
                date = a.ParsedCreatedAt,
                status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[a.Status],
                observation = a.Observation
            }).ToList();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Remite");
            dt.Columns.Add("Para");
            dt.Columns.Add("Tipo de Documento");
            dt.Columns.Add("Fecha Envío");
            dt.Columns.Add("Observación");
            dt.Columns.Add("Estado");

            foreach (var item in list)
                dt.Rows.Add(item.fromdependency, item.todependency, item.documenttype, item.date, item.observation, item.status);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + AKDEMIC.CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Hoja de Ruta.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Hoja de Ruta", img, 13);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Vista para crear un trámite interno
        /// </summary>
        /// <returns>Vista principal</returns>
        [HttpGet("crear-tramite")]
        public async Task<IActionResult> AddUserProcedureType()
        {
            var user = await _userService.GetUserByClaim(User);

            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();
            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            var maxFileSizeMB = Convert.ToDecimal(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.PROCEDURE_MAX_FILE_SIZE_MB));

            if (!hasDependency)
            {
                //return BadRequest("El usuario no está asignado a una Dependencia");
                ErrorToastMessage("El usuario no está asignado a una Dependencia");
                return RedirectToAction("Index");
            }

            var enableSearchStudentExternal = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_SEARCH_STUDENT_EXTERNAL));


            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            ViewBag.MaxFileSizeMB = maxFileSizeMB;
            ViewBag.DependecyId = dependencyClaimId.Id;
            ViewBag.EnableSearchStudentExternal = enableSearchStudentExternal;
            return View();
        }

        [HttpGet("documentos-firmados")]
        public async Task<IActionResult> GetSignedDocuments()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);

            var query = _context.SignedDocuments
                .Where(x => x.IsSigned && x.UserId == userId)
                .AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.FileName,
                    x.FilePath
                })
                .ToListAsync();

            var recordsTotal = data.Count;

            var result = new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }
        [HttpGet("archivadores/get")]
        public async Task<IActionResult> GetProcedureFolders()
        {
            var user = await _userService.GetUserByClaim(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependency = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var result = await _procedureFolderService.GetSelect2DataClientSide(dependency.Id);
            return Ok(result);
        }
    }
}
