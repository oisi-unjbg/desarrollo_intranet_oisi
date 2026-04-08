using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Extensions;
using Microsoft.EntityFrameworkCore.Metadata;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using System.Linq;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    //TUPA
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/tramites/usuarios")]
    public class UserProcedureController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        private readonly IPaymentService _paymentService;
        private readonly IProcedureService _procedureService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IProcedureDependencyService _procedureDependencyService;
        private readonly IProcedureRequirementService _procedureRequirementService;
        private readonly IStudentService _studentService;
        private readonly IStudentPortfolioService _studentPortfolioService;
        private readonly ITermService _termService;
        private readonly IUITService _uitService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly ITeacherService _teacherService;
        private readonly IUserProcedureDerivationService _userProcedureDerivationService;
        private readonly IUserService _userService;
        private readonly IProcedureTaskService _procedureTaskService;
        private readonly AkdemicContext _context;
        private readonly IUserProcedureDerivationFileService _userProcedureDerivationFileService;

        public UserProcedureController(
            UserManager<ApplicationUser> userManager,
            IDependencyService dependencyService,
            IPaymentService paymentService,
            IProcedureService procedureService,
            ICloudStorageService cloudStorageService,
            IProcedureDependencyService procedureDependencyService,
            IProcedureRequirementService procedureRequirementService,
            IStudentService studentService,
            IStudentPortfolioService studentPortfolioService,
            ITermService termService,
            IUITService uitService,
            IUserProcedureService userProcedureService,
            ITeacherService teacherService,
            IUserProcedureDerivationService userProcedureDerivationService,
            IUserService userService,
            IDataTablesService dataTablesService,
            IProcedureTaskService procedureTaskService,
            AkdemicContext context,
            IUserProcedureDerivationFileService userProcedureDerivationFileService
            ) : base(userManager, dataTablesService)
        {
            _dependencyService = dependencyService;
            _paymentService = paymentService;
            _procedureService = procedureService;
            _cloudStorageService = cloudStorageService;
            _procedureDependencyService = procedureDependencyService;
            _procedureRequirementService = procedureRequirementService;
            _studentService = studentService;
            _studentPortfolioService = studentPortfolioService;
            _termService = termService;
            _uitService = uitService;
            _userProcedureService = userProcedureService;
            _teacherService = teacherService;
            _userProcedureDerivationService = userProcedureDerivationService;
            _userService = userService;
            _procedureTaskService = procedureTaskService;
            _context = context;
            _userProcedureDerivationFileService = userProcedureDerivationFileService;
        }

        /// <summary>
        /// Vista principal para la gestión de trámites de usuario
        /// </summary>
        /// <returns>Vista principal</returns>
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var uit = await _uitService.GetCurrentUIT();
            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            var userProcedureViewModel = new UserProcedureViewModel
            {
                UITViewModel = (uit != null ? new UITViewModel
                {
                    Value = uit.Value
                } : null),
                ProcedureStaticTypeIndices = ConstantHelpers.PROCEDURES.STATIC_TYPE.INDICES,
                UserProcedureStatusIndices = ConstantHelpers.USER_PROCEDURES.STATUS.INDICES,
                UserProcedureStatusValues = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES.ToStringString(),
                UserProcedureObservationStatusIndices = ConstantHelpers.USER_PROCEDURES.OBSERVATION.STATUS.INDICES,
                UserProcedureObservationStatusValues = ConstantHelpers.USER_PROCEDURES.OBSERVATION.STATUS.VALUES.ToStringString(),
                HasDependency = hasDependency
            };

            var userProcedurePending = await _context.UserProcedures.Where(x => x.DependencyId == dependencyClaimId.Id && x.Status != ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED)
                .Select(x => new
                {
                    x.Id,
                    x.CreatedAt,
                    x.Procedure.Duration
                })
                .ToListAsync();

            userProcedureViewModel.ProcedurePending = userProcedurePending.Count();
            userProcedureViewModel.ProcedurePass = userProcedurePending.Where(x => (x.CreatedAt.Value - DateTime.UtcNow).TotalDays > x.Duration).Count();
            userProcedureViewModel.CompletedProcedures = await _context.UserProcedures.Where(x => x.DependencyId == dependencyClaimId.Id && x.Status == ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED).CountAsync();

            return View(userProcedureViewModel);
        }

        /// <summary>
        /// Obtiene el listado de trámites de usuarios para ser usado en tablas
        /// </summary>
        /// <param name="userId">Identificador del usuario asociado</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="status">Identificador del estado</param>
        /// <returns>Listado de trámites de usuario</returns>
        [Route("activos/get")]
        [HttpGet]
        public async Task<IActionResult> GetActiveUserProcedures(string userId = null, string searchValue = null, int? status = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();
            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();
            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));
            var result = new DataTablesStructs.ReturnedData<object>();

            if (userId != null)
            {
                result = await _userProcedureService.GetActiveUserProceduresByUserDependencyUserDatatable(sentParameters, user.Id, userId, searchValue, dependencyClaimId.Id, status);
            }
            else
            {
                result = await _userProcedureService.GetActiveUserProceduresByUserDependencyUserDatatable(sentParameters, user.Id, null, searchValue, dependencyClaimId.Id, status);
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado del historico de trámites de usuarios 
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado del historico de trámites de usuario</returns>
        [Route("historicos/get")]
        [HttpGet]
        public async Task<IActionResult> GetHistoricUserProcedures(string userId = null, string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = new DataTablesStructs.ReturnedData<object>();

            if (userId != null)
            {
                result = await _userProcedureService.GetHistoricUserProceduresByUserDependencyUserDatatable(sentParameters, user.Id, userId, searchValue);
            }
            else
            {
                result = await _userProcedureService.GetHistoricUserProceduresByUserDependencyUserDatatable(sentParameters, user.Id, null, searchValue);
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de trámites de usuarios derivados
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de trámites de usuarios derivados</returns>
        [Route("derivation/get")]
        [HttpGet]
        public async Task<IActionResult> GetDerivationUserProcedures(string userId = null, string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return Ok();

            var result = new DataTablesStructs.ReturnedData<object>();

            if (userId != null)
            {
                result = await _userProcedureService.GetDerivationUserProceduresByUserDependencyUserDatatable(sentParameters, user.Id, userId, searchValue);
            }
            else
            {
                result = await _userProcedureService.GetDerivationUserProceduresByUserDependencyUserDatatable(sentParameters, user.Id, null, searchValue);
            }

            return Ok(result);
        }

        /// <summary>
        /// Método para crear la relación del trámite con el usuario
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite y usuario</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateUserProcedure(UserProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedure = await _procedureService.Get(model.ProcedureId);
            var procedureDependency = await _procedureDependencyService.FirstProcedureDependencyByProcedure(procedure.Id);
            var term = await _termService.GetTermByDateTime(DateTime.Now.ToUniversalTime());
            var user = await _userManager.GetUserAsync(User);

            var userProcedure = new UserProcedure
            {
                DependencyId = procedureDependency?.DependencyId,
                ProcedureId = model.ProcedureId,
                TermId = term?.Id,
                UserId = model.UserId,
                Comment = "Generado desde el sistema por " + user.FullName
            };

            var procedureRequirementsCost = await _procedureRequirementService.GetProcedureRequirementsCostSumByProcedure(model.ProcedureId);
            var igvAmount = procedureRequirementsCost * ConstantHelpers.PAYMENT.IGV;

            await _userProcedureService.Insert(userProcedure);

            if (procedureRequirementsCost != 0)
            {
                var payment = new Payment
                {
                    EntityId = userProcedure.Id,
                    UserId = model.UserId,
                    Description = procedure.Name,
                    IgvAmount = igvAmount,
                    SubTotal = procedureRequirementsCost,
                    Total = procedureRequirementsCost + igvAmount,
                    Type = ConstantHelpers.PAYMENT.TYPES.PROCEDURE
                };

                await _paymentService.Insert(payment);

                userProcedure.PaymentId = payment.Id;
            }
            else
            {
                userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.IN_PROCESS;
            }

            await _userProcedureService.Update(userProcedure);

            // Adding the userProcedure as a result creates problems since the models for the values using InverseProperty are generated when AddSync is executed

            var result = new
            {
                id = userProcedure.Id,
                generatedId = userProcedure.GeneratedId
            };

            return Ok(result);
        }

        /// <summary>
        /// Método para aceptar la relación del trámite con el usuario
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite y usuario</param>
        /// <returns>Código de estadodo HTTP</returns>
        [Route("aceptar/post")]
        [HttpPost]
        public async Task<IActionResult> AcceptUserProcedure(UserProcedureViewModel model)
        {
            var userProcedure = await _userProcedureService.Get(model.Id);

            if (userProcedure.Status != ConstantHelpers.USER_PROCEDURES.STATUS.IN_PROCESS)
            {
                return BadRequest("No se puede aceptar un trámite que no se encuentre en proceso");
            }

            userProcedure.Observation = model.Observation ?? "";
            userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.ACCEPTED;

            if (userProcedure.PaymentId != null)
            {
                var payment = await _paymentService.Get((Guid)userProcedure.PaymentId);

                if (payment.Status == ConstantHelpers.PAYMENT.STATUS.PENDING)
                {
                    return BadRequest("No se puede aceptar un trámite que tenga un pago pendiente");
                }
            }

            await _userProcedureService.Update(userProcedure);

            var procedure = await _procedureService.Get(userProcedure.ProcedureId);

            switch (procedure.StaticType)
            {
                case ConstantHelpers.PROCEDURES.STATIC_TYPE.RESUMPTION_OF_STUDIES_APPLICATION:
                    var student = await _studentService.GetStudentByUser(userProcedure.UserId);

                    if (student != null)
                    {
                        student.Status = ConstantHelpers.Student.States.REGULAR;

                        await _studentService.Update(student);
                    }

                    break;
                default:
                    break;
            }

            return Ok();
        }

   
        /// <summary>
        /// Método para archivar un trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("archivar/post")]
        [HttpPost]
        public async Task<IActionResult> ArchiveUserProcedure(UserProcedureViewModel model)
        {
            var userProcedure = await _userProcedureService.Get(model.Id);

            if (userProcedure.Status != ConstantHelpers.USER_PROCEDURES.STATUS.IN_PROCESS)
            {
                return BadRequest("No se puede archivar un trámite que no se encuentre en proceso");
            }

            userProcedure.Observation = model.Observation ?? "";
            userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.ARCHIVED;

            await _userProcedureService.Update(userProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para denegar la relación del trámite con el usuario 
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite y del usuario</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("denegar/post")]
        [HttpPost]
        public async Task<IActionResult> DenyUserProcedure(UserProcedureViewModel model)
        {
            var userProcedure = await _userProcedureService.Get(model.Id);

            if (userProcedure.Status != ConstantHelpers.USER_PROCEDURES.STATUS.REQUESTED && userProcedure.Status != ConstantHelpers.USER_PROCEDURES.STATUS.IN_PROCESS)
            {
                return BadRequest("No se puede denegar un trámite que no se encuentre en proceso");
            }

            userProcedure.Observation = model.Observation ?? "";
            userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.NOT_APPLICABLE;

            if (userProcedure.PaymentId != null)
            {
                var payment = await _paymentService.Get((Guid)userProcedure.PaymentId);

                if (payment.Status == ConstantHelpers.PAYMENT.STATUS.PENDING)
                {
                    return BadRequest("No se puede denegar un trámite que tenga un pago pendiente");
                }
            }

            await _userProcedureService.Update(userProcedure);

            return Ok();
        }

        /// <summary>
        /// Método para restaurar un trámite archivado
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("restaurar/post")]
        [HttpPost]
        public async Task<IActionResult> RestoreUserProcedure(UserProcedureViewModel model)
        {
            var userProcedure = await _userProcedureService.Get(model.Id);

            if (userProcedure.Status != ConstantHelpers.USER_PROCEDURES.STATUS.ARCHIVED)
            {
                return BadRequest("No se puede restaurar un trámite que no se encuentre archivado");
            }

            userProcedure.Observation = "";
            userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.IN_PROCESS;

            await _userProcedureService.Update(userProcedure);

            return Ok();
        }

        [HttpPost("generar-documento")]
        public async Task<IActionResult> UpdateRecordHistory(RecordHistoryViewModel model)
        {
            var recordHistory = await _context.RecordHistories.Where(x => x.Id == model.RecordHistoryId).FirstOrDefaultAsync();
            recordHistory.HtmlContent = model.HtmlContent;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("cambiar-estado-archivo")]
        public async Task<IActionResult> ChangeStatusProcedureFile(Guid id)
        {
            var entity = await _context.UserProcedureFiles.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (entity.Status == CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.STATUS.OBSERVED)
                return BadRequest("El archivo se encuentra con estado observado.");

            entity.Status = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.STATUS.OBSERVED;
            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Vista detalle del trámite del usuario
        /// </summary>
        /// <param name="id">Identificador del trámite de usuario</param>
        /// <returns>Vista detalle</returns>
        [Route("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            var userProcedure = await _userProcedureService.GetUserProcedure(id);
            var student = await _studentService.GetStudentByUser(userProcedure.User.Id);
            var teacher = await _teacherService.GetByUserId(userProcedure.User.Id);
            var administrative = await _userService.GetAdminitrativeByUserId(userProcedure.User.Id);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
            if (!hasDependency)
                return BadRequest("El usuario no está asignado a una Dependencia");

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var lstFiles = new List<RequirementViewModel>();
            var userFile = await _userProcedureService.GetRequerimentProcedureList(id, CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.STATUS.SENT);
            var derivationFile = await _userProcedureDerivationFileService.GetUserProcedureDerivationFilesByUserProcedure(id);
            var finalyFile = await _userProcedureService.GetRequerimentProcedureList(id, CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.STATUS.RESOLVED);
            var procedure = await _context.Procedures.Where(x => x.Id == userProcedure.ProcedureId).FirstOrDefaultAsync();

            foreach (var item in userFile)
            {
                var file = new RequirementViewModel()
                {
                    RequirementCode = item.ProcedureRequirement.Code,
                    RequirementName = item.ProcedureRequirement.Name,
                    Id = item.Id,
                    FileName = item.FileName,
                    Size = item.Size.ToString(),
                    Path = item.Path,
                    Dependency = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.TYPE.VALUES[1],
                    Type = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.TYPE.EXTERNAL_USER,
                    Title = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.TITLE.REQUIREMENT
                };
                lstFiles.Add(file);
            }
            foreach (var item in derivationFile)
            {
                var file = new RequirementViewModel()
                {
                    Id = item.Id,
                    FileName = item.FileName,
                    Size = item.Size.ToString(),
                    Path = item.Path,
                    Dependency = item.UserProcedureDerivation.DependencyFrom.Name,
                    Type = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.TYPE.DEPENDENCY,
                    Title = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.TITLE.ANEXANNEXED
                };
                lstFiles.Add(file);
            }
            foreach (var item in finalyFile)
            {
                var file = new RequirementViewModel()
                {
                    RequirementCode = item.ProcedureRequirement.Code,
                    RequirementName = item.ProcedureRequirement.Name,
                    Id = item.Id,
                    FileName = item.FileName,
                    Size = item.Size.ToString(),
                    Path = item.Path,
                    Dependency = $"Finalizado por la dependencia {item.UserProcedure.Dependency.Name}",
                    Type = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.TYPE.FINALY,
                    Title = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.TITLE.FINALY
                };
                lstFiles.Add(file);
            }

            var firstProcedureDependency = await _procedureDependencyService.FirstProcedureDependencyByProcedure(userProcedure.ProcedureId);
            var lastProcedureDependency = await _procedureDependencyService.LastProcedureDependencyByProcedure(userProcedure.ProcedureId);
            var next = await _userProcedureService.GetNextByGeneratedId(userProcedure.GeneratedId, user.Id, userProcedure.UserId, dependencyClaimId.Id);
            var previous = await _userProcedureService.GetPreviousByGeneratedId(userProcedure.GeneratedId, user.Id, userProcedure.UserId, dependencyClaimId.Id);

            var lastProcedureTask = await _context.UserProcedureDerivations.Where(x => x.UserProcedureId == userProcedure.Id)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => x.ProcedureTask)
                .FirstOrDefaultAsync();

            var userProcedureViewModel = new UserProcedureViewModel
            {
                Next = next,
                Previous = previous,
                Id = userProcedure.Id,
                DependencyId = userProcedure.DependencyId,
                PaymentId = userProcedure.PaymentId,
                ProcedureId = userProcedure.ProcedureId,
                TermId = userProcedure.TermId,
                UserId = userProcedure.UserId,
                GeneratedId = userProcedure.GeneratedId,
                FirstDependencyId = firstProcedureDependency?.Dependency.Id,
                LastDependencyId = lastProcedureDependency?.Dependency.Id,
                DNI = userProcedure.DNI,
                HasPicture = userProcedure.Procedure.HasPicture,
                Status = userProcedure.Status,
                Comment = userProcedure.Comment,
                UrlImage = userProcedure.UrlImage,
                UserDependencyId = Guid.Parse(userDependencyId),
                Observation = userProcedure.ObservationStatus,
                RequirementViewModel = lstFiles,
                LastTaskDescription = lastProcedureTask != null ? lastProcedureTask.Description : null,
                DependencyViewModel = (userProcedure.Dependency != null ? new DependencyViewModel
                {
                    Id = userProcedure.DependencyId.HasValue ? userProcedure.DependencyId.Value : Guid.Empty,
                    Name = userProcedure.Dependency.Name
                } : null),
                FirstDependencyViewModel = (firstProcedureDependency != null ? new DependencyViewModel
                {
                    Name = firstProcedureDependency.Dependency.Name
                } : null),
                LastDependencyViewModel = (lastProcedureDependency != null ? new DependencyViewModel
                {
                    Name = lastProcedureDependency.Dependency.Name
                } : null),
                PaymentViewModel = userProcedure.Payment != null ? new PaymentViewModel
                {
                    OperationCodeB = userProcedure.Payment.OperationCodeB,
                    PayDateTime = userProcedure.Payment.PaymentDate.HasValue ? userProcedure.Payment.PaymentDate.Value.ToLocalDateFormat() : "",
                    Discount = userProcedure.Payment.Discount,
                    IgvAmount = userProcedure.Payment.IgvAmount,
                    Quantity = userProcedure.Payment.Quantity,
                    SubTotal = userProcedure.Payment.SubTotal,
                    Total = userProcedure.Payment.Total
                } : null,
                ProcedureViewModel = (userProcedure.Procedure != null ? new ProcedureViewModel
                {
                    Name = userProcedure.Procedure.Name
                } : null),
                TermViewModel = (userProcedure.Term != null ? new TermViewModel
                {
                    Name = userProcedure.Term.Name
                } : null),
                UserViewModel = (userProcedure.User != null ? new UserViewModel
                {
                    FullNameCode = $"{userProcedure.User.UserName} - {userProcedure.User.FullName}",
                    FullName = userProcedure.User.FullName,
                    Type = student != null ? 1 : (teacher != null ? 2 : (administrative != null ? 3 : 0)),
                    Dni = userProcedure.User.Dni,
                    Email = userProcedure.User.Email,
                    Phone = userProcedure.User.PhoneNumber,
                    Username = userProcedure.User.UserName
                } : null),
                UserProcedureStatusValues = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            if (student != null)
            {
                userProcedureViewModel.UserViewModel.Faculty = student.Career.Faculty.Name;
                userProcedureViewModel.UserViewModel.Career = student.Career.Name;
            }


            if (procedure.Score == ConstantHelpers.PROCEDURES.SCORE.AUTOMATIC || procedure.Score == ConstantHelpers.PROCEDURES.SCORE.SEMIAUTOMATIC)
            {
                var task = await _procedureTaskService.GetProcedureTasks(procedure.Id);

                userProcedureViewModel.TaskBachelor = task.Any(y => y.ActivityType == ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.BACHELOR_REQUEST);
                userProcedureViewModel.TaskJobTitle = task.Any(y => y.ActivityType == ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.JOB_TITLE_REQUEST);

                var studentData = await _context.Students.Where(x => x.Id == student.Id)
                    .Select(x => new
                    {
                        Career = x.Career.Name,
                        Faculty = x.Career.Faculty.Name,
                        UserName = x.User.UserName,
                        AdmissionTerm = x.AdmissionTerm.Name,
                        x.User.FullName,
                        EnrolledCourseCount = x.StudentSections.Where(y => y.Section.CourseTerm.TermId == x.AdmissionTermId).Count(),
                        EnrolledCourseCredits = x.StudentSections.Where(y => y.Section.CourseTerm.TermId == x.AdmissionTermId).Select(y => y.Section.CourseTerm.Course.Credits).Sum(),
                        MeritOrder = x.AcademicSummaries.OrderByDescending(y => y.Term.Year).ThenByDescending(y => y.Term.Number).Select(y => y.MeritOrder).FirstOrDefault(),
                        TotalMeritOrder = x.AcademicSummaries.OrderByDescending(y => y.Term.Year).ThenByDescending(y => y.Term.Number).Select(y => y.TotalMeritType).FirstOrDefault(),
                        WeightedAverageGrade = x.AcademicSummaries.OrderByDescending(y => y.Term.Year).ThenByDescending(y => y.Term.Number).Select(y => y.WeightedAverageGrade).FirstOrDefault(),
                        MeritOrderTerm = x.AcademicSummaries.OrderByDescending(y => y.Term.Year).ThenByDescending(y => y.Term.Number).Select(y => y.Term.Name).FirstOrDefault(),
                        MeritOrderStudentAcademicYear = x.AcademicSummaries.OrderByDescending(y => y.Term.Year).ThenByDescending(y => y.Term.Number).Select(y => y.StudentAcademicYear).FirstOrDefault(),
                    })
                    .FirstOrDefaultAsync();

                var automaticTask = task.Where(x => x.Type != ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION).FirstOrDefault();
                if (automaticTask != null)
                {
                    if (automaticTask.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.RECORD_HISTORY)
                    {
                        var recordhistory = await _context.RecordHistories.Where(x => x.Id == userProcedure.RecordHistoryId).FirstOrDefaultAsync();
                        if (recordhistory != null)
                        {
                            userProcedureViewModel.ProcedureTask = new ProcedureTaskViewModel
                            {
                                RecordHistoryId = userProcedure.RecordHistoryId,
                                RecordHistoryType = automaticTask.RecordHistoryType,
                                Career = studentData.Career,
                                Faculty = studentData.Faculty,
                                FullName = studentData.FullName,
                                Username = studentData.UserName,
                                AdmissionTerm = studentData.AdmissionTerm,
                                HtmlContent = recordhistory.HtmlContent
                            };

                            if (recordhistory.Type == ConstantHelpers.RECORDS.FIRST_ENROLLMENT && string.IsNullOrEmpty(userProcedureViewModel.ProcedureTask.HtmlContent))
                            {
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p style='font-weight:bold;'>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"LA DIRECCIÓN DE LA OFICINA DE ASUNTOS ACADÉMICOS DE LA {AKDEMIC.CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper()} - {AKDEMIC.CORE.Helpers.ConstantHelpers.Institution.Locations[AKDEMIC.CORE.Helpers.ConstantHelpers.GENERAL.Institution.Value]}, QUE SUSCRIBE";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>Hace constar:</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Que, la ex estudiante <span class='bold'>{studentData.FullName}</span>, de la Facultad ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"de <span class='bold'>{studentData.Faculty}</span> - Escuela Profesional de <span class='bold'>{studentData.Career}</span>, con Código de ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Matrícula Nº <span class='bold'>{studentData.UserName}</span>, registra primera matrícula en el semestre académico ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"{studentData.AdmissionTerm} (matriculándose en {studentData.EnrolledCourseCount} asignaturas del I Ciclo ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"con {studentData.EnrolledCourseCredits} créditos), como consta en los archivos correspondientes ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Se expide la presente Constancia, a solicitud de la interesada para los fines que estime conveniente. ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                            }

                            if (recordhistory.Type == ConstantHelpers.RECORDS.UPPERTHIRD && string.IsNullOrEmpty(userProcedureViewModel.ProcedureTask.HtmlContent))
                            {
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p style='font-weight:bold;'>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"LA DIRECCIÓN DE LA OFICINA DE ASUNTOS ACADÉMICOS DE LA {AKDEMIC.CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper()} - {AKDEMIC.CORE.Helpers.ConstantHelpers.Institution.Locations[AKDEMIC.CORE.Helpers.ConstantHelpers.GENERAL.Institution.Value]}, QUE SUSCRIBE";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>Hace constar:</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Que, el(la) estudiante <span class='bold'>{studentData.FullName}</span>, de la Facultad ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"de <span class='bold'>{studentData.Faculty}</span> - Escuela Profesional de <span class='bold'>{studentData.Career}</span>, con Código de ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Matrícula Nº <span class='bold'>{studentData.UserName}</span>, se encuentra ubicada dentro del Tercio ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Superior, en el {studentData.MeritOrder}º puesto de {studentData.TotalMeritOrder} que ocupan el Tercio Superior del {studentData.MeritOrderStudentAcademicYear} ciclo en el semestre académico ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"{studentData.MeritOrderTerm} con promedio semestral de {studentData.WeightedAverageGrade}; como consta en el archivo correspondientes.";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Se expide la presente Constancia, a solicitud de la interesada para los fines que estime conveniente. ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                            }

                            if (recordhistory.Type == ConstantHelpers.RECORDS.CERTIFICATE_MERIT_ORDER && string.IsNullOrEmpty(userProcedureViewModel.ProcedureTask.HtmlContent))
                            {
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p style='font-weight:bold;'>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"LA DIRECCIÓN DE LA OFICINA DE ASUNTOS ACADÉMICOS DE LA {AKDEMIC.CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper()} - {AKDEMIC.CORE.Helpers.ConstantHelpers.Institution.Locations[AKDEMIC.CORE.Helpers.ConstantHelpers.GENERAL.Institution.Value]}, QUE SUSCRIBE";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>Hace constar:</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Que, la ex estudiante <span class='bold'>{studentData.FullName}</span>, de la Facultad ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"de <span class='bold'>{studentData.Faculty}</span> - Escuela Profesional de <span class='bold'>{studentData.Career}</span>, con Código de ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Matrícula Nº <span class='bold'>{studentData.UserName}</span>, ha ocupado el {studentData.MeritOrder} Puesto del Orden de Mérito de {studentData.TotalMeritOrder} ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"estudiantes matriculados en el Semestre Académico {studentData.MeritOrderTerm}, con Promedio Ponderado semestral de {studentData.WeightedAverageGrade}; ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"como consta en los archivos correspondientes.";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "<p>";
                                userProcedureViewModel.ProcedureTask.HtmlContent += $"Se expide la presente Constancia, a solicitud de la interesada para los fines que estime conveniente. ";
                                userProcedureViewModel.ProcedureTask.HtmlContent += "</p>";
                            }
                        }
                    }
                }
            }

            if (teacher != null)
                userProcedureViewModel.UserViewModel.DepartmentAcademic = teacher.AcademicDepartment.Name;

            if (administrative != null)
            {
                var model = administrative.UserDependencies.Where(x => x.UserId == userProcedure.User.Id).ToList();
                var list = "";
                foreach (var item in model)
                {
                    if (model.IndexOf(item) == model.Count - 1)
                        list = list + item.Dependency.Name;
                    else
                        list = list + item.Dependency.Name + ", ";
                }
                userProcedureViewModel.UserViewModel.Dependency = list;
            }
            return View(userProcedureViewModel);
        }

        /// <summary>
        /// Método para obtener el listado de requerimientos del trámite para ser usado en tablas
        /// </summary>
        /// <param name="id">Identificador del trámite</param>
        /// <returns>Listado de requerimientos</returns>
        [HttpGet("get-req/{id}")]
        public async Task<IActionResult> GetRequerimentProcedure(Guid id)
        {
            var sentParameter = _dataTablesService.GetSentParameters();
            var result = await _userProcedureService.GetRequerimentProcedure(sentParameter, id/*, CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.STATUS.SENT*/);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de archivos asociados al trámite del usuario
        /// </summary>
        /// <param name="id">Identificador del trámite del usuario</param>
        /// <returns>Listado de archivos</returns>
        [HttpGet("get-observation-file/{id}")]
        public async Task<IActionResult> GetObservationFile(Guid id)
        {
            var result = await _userProcedureService.GetRequerimentProcedureListPt2(id, CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.STATUS.RESOLVED);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener las derivaciones del trámite del usuario
        /// </summary>
        /// <param name="upid">Identificador del trámite de usuario</param>
        /// <returns>Listado de derivaciones</returns>
        [HttpGet("derivaciones/todos/{upid}/get")]
        public async Task<IActionResult> GetUserProcedureByUserProcedureAll(Guid upid)
        {
            var resultIsFinishedList = await _userProcedureService.GetFinishByUserProcedure(upid);
            var resultAllDerivations = await _userProcedureDerivationService.GetUserProcedureDerivationsByUserProcedure(upid);

            return Ok(new { itsFinished = resultIsFinishedList.Count() > 0, derivationFinishedList = resultIsFinishedList, derivationList = resultAllDerivations });
        }

        [HttpGet("portafolio-estudiante")]
        public async Task<IActionResult> StudentPortfolioDatatable(string userId)
        {
            //var currentUser = await _userService.GetUserByClaim(User);
            //var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == currentUser.Id).ToListAsync();
            //var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            //var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));

            var student = await _studentService.GetStudentByUser(userId);
            var result = await _studentPortfolioService.GetStudentPortfolioDatatable(student == null ? Guid.Empty : student.Id, user: User );
            return Ok(result);
        }

        [HttpPost("portafolio-estudiante/subir")]
        public async Task<IActionResult> UpdateFileStudentPortfolio(Guid portfolioTypeId, string userId, IFormFile file)
        {
            var student = await _studentService.GetStudentByUser(userId);
            if (student == null)
                return BadRequest("El usuario no es un alumno");

            var studentPortfolio = await _context.StudentPortfolios.Where(x => x.StudentPortfolioTypeId == portfolioTypeId && x.StudentId == student.Id).FirstOrDefaultAsync();
            if (studentPortfolio == null)
            {
                studentPortfolio = new ENTITIES.Models.Intranet.StudentPortfolio
                {
                    StudentId = student.Id,
                    StudentPortfolioTypeId = portfolioTypeId
                };

                studentPortfolio.File = await _cloudStorageService.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.STUDENT_PORTFOLIO,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INTRANET);

                await _context.StudentPortfolios.AddAsync(studentPortfolio);
            }
            else
            {
                studentPortfolio.File = await _cloudStorageService.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.STUDENT_PORTFOLIO,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INTRANET);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
