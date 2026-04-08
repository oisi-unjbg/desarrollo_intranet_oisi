using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Controllers
{
    public class JsonController : BaseController
    {
        private readonly IClassifierService _classifierService;
        private readonly IDependencyService _dependencyService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly IApplicationTermAdmissionTypeService _applicationTermAdmissionTypeService;
        private readonly ICashierDependencyService _cashierDependencyService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly ISupplierCategoryService _supplierCategoryService;
        private readonly IUserService _userService;
        private readonly ISelect2Service _select2Service;
        private readonly IAccountingPlanService _accountingPlanService;
        private readonly ICurrentAccountService _currentAccountService;
        private readonly IConceptDistributionService _conceptDistributionService;
        private readonly IConceptService _conceptService;
        private readonly IOrderService _orderService;
        private readonly IEntityLoadFormatService _entityLoadFormatService;
        private readonly ICareerService _careerService;
        private readonly IConceptGroupService _conceptGroupService;
        private readonly IConceptGroupDetailService _conceptGroupDetailService;
        private readonly IFacultyService _facultyService;

        public JsonController(UserManager<ApplicationUser> userManager,
            IClassifierService classifierService, IConceptService conceptService,
            IDependencyService dependencyService,
            IApplicationTermService applicationTermService,
            IApplicationTermAdmissionTypeService applicationTermAdmissionTypeService,
            ICashierDependencyService cashierDependencyService,
            IUserDependencyService userDependencyService,
            ISupplierCategoryService supplierCategoryService,
            IConceptDistributionService conceptDistributionService,
            IUserService userService,
            ISelect2Service select2Service,
            IAccountingPlanService accountingPlanService, ICurrentAccountService currentAccountService,
            IOrderService orderService,
            IEntityLoadFormatService entityLoadFormatService,
            ICareerService careerService,
            IConceptGroupService conceptGroupService,
            IConceptGroupDetailService conceptGroupDetailService,
            IFacultyService facultyService
        ) : base(userManager)
        {
            _classifierService = classifierService;
            _dependencyService = dependencyService;
            _applicationTermService = applicationTermService;
            _applicationTermAdmissionTypeService = applicationTermAdmissionTypeService;
            _cashierDependencyService = cashierDependencyService;
            _userDependencyService = userDependencyService;
            _supplierCategoryService = supplierCategoryService;
            _userService = userService;
            _select2Service = select2Service;
            _accountingPlanService = accountingPlanService;
            _conceptDistributionService = conceptDistributionService;
            _currentAccountService = currentAccountService;
            _conceptService = conceptService;
            _orderService = orderService;
            _entityLoadFormatService = entityLoadFormatService;
            _careerService = careerService;
            _conceptGroupService = conceptGroupService;
            _conceptGroupDetailService = conceptGroupDetailService;
            _facultyService = facultyService;
        }
        /// <summary>
        /// Retorna la lista de categorías de proveedores en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con la lista de categorías</returns>
        [HttpGet("proveedor-rubros/get")]
        public async Task<IActionResult> GetSupplierCategory()
        {
            var supplierCategories = await _supplierCategoryService.GetAll();

            var result = supplierCategories
                    .Select(x => new
                    {
                        id = x.Id,
                        text = x.Name
                    }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de distribuciones de ingresos registradas en el sistema
        /// </summary>
        /// <returns>Objeto con la lista de distribuciones de ingresos</returns>
        [HttpGet("distribucion-conceptos/get")]
        public async Task<IActionResult> GetConceptDistribution()
        {
            var conceptDistributions = await _conceptDistributionService.GetAll();

            var result = conceptDistributions
                    .Select(x => new
                    {
                        id = x.Id,
                        text = x.Name
                    }).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Retorna la lista de órdenes en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con la lista de órdenes</returns>
        [HttpGet("code-orden-requirement/get")]
        public async Task<IActionResult> GetCodeOrdenRequirement()
        {
            var orders = await _orderService.GetAll();

            var result = orders
                    .Select(x => new
                    {
                        id = x.Id,
                        text = x.Number
                    }).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Retorna la lista de escuelas profesionales y áreas
        /// </summary>
        /// <returns>Objeto con la lista de escuelas y áreas</returns>
        [HttpGet("clasificadores/get")]
        public async Task<IActionResult> GetAreaOrCareer()
        {
            var result = await _classifierService.GetAreaOrCareerJson();

            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de centros de costo
        /// </summary>
        /// <returns>Objeto con la lista de centros de costo</returns>
        [HttpGet("centros-costo/get")]
        public async Task<IActionResult> GetDependencies()
        {
            var result = await _dependencyService.GetDependenciesJson();

            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de años disponibles a partir del año 2010 hacia adelante
        /// </summary>
        /// <returns>Objeto con la lista de años</returns>
        [HttpGet("years-2010/get")]
        public IActionResult GetYearDate2010()
        {
            var nowyear = DateTime.Now.Year;
            var minyear = 2010;
            var result = new[] { new { id = nowyear, text = nowyear } }.ToList();
            for (int i = nowyear - 1; i >= minyear; i--)
            {
                result.Add(new { id = i, text = i });
            }

            return Ok(new { items = result });
        }

        /// <summary>
        /// Retorna la lista completa de centros de costo en formato para elementos Select2 
        /// </summary>
        /// <returns>Objeto con la lista de centros de costo</returns>
        [HttpGet("centros-costo/v2/get")]
        public async Task<IActionResult> GetDependenciesAll()
        {
            var result = await _dependencyService.GetDependeciesAllJson();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de centros de costo relacionadas al usuario cajero
        /// </summary>
        /// <returns>Objeto con la lista de centros de costo del usuario</returns>
        [HttpGet("centros-costo/usuario/get")]
        public async Task<IActionResult> GetCashierDependencies()
        {
            var userId = GetUserId();

            var result = await _cashierDependencyService.GetCashierDependenciesJsonByUserId(userId);

            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista dependencias relacionadas al usuario logeado en el sistema
        /// </summary>
        /// <returns>Objeto con la lista de dependencias del usuario</returns>
        [HttpGet("dependencias/usuario/get")]
        public async Task<IActionResult> GetUserDependencies()
        {
            var userId = GetUserId();

            var result = await _userDependencyService.GetUserDependenciesJsonByUserId(userId);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de usuarios del sistema en formato para elementos Select2
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con la lista de usuarios</returns>
        [HttpGet("usuarios/get")]
        public async Task<IActionResult> GetUsers(string term)
        {
            var result = await _userService.GetUserJson(term);
            return Ok(result);
        }

        [HttpGet("usuarios-cajero/get")]
        public async Task<IActionResult> GetUsersCashierSelect2()
        {
            var roles = new List<string>
            {
                ConstantHelpers.ROLES.CASHIER
            };

            var result = await _userService.GetUsersByRolesSelect2ClientSide(roles);

            if (User.IsInRole(ConstantHelpers.ROLES.CASHIER) && !User.IsInRole(ConstantHelpers.ROLES.TREASURY))
            {
                var userId = _userManager.GetUserId(User);
                result = result.Where(x => x.Id == userId).ToList();
            }

            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de usuarios relacionados a la dependencia indicada
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <returns>Objeto con la lista de usuarios</returns>
        [HttpGet("usuarios-centro-costo/get")]
        public async Task<IActionResult> GetDependecyUsers(Guid dependencyId)
        {
            var paramters = _select2Service.GetRequestParameters();
            var result = await _userService.GetDependencyUsersSelect2ByDependency(paramters, dependencyId);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de planes contables registrados en el sistema en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con la lista de planes contables</returns>
        [HttpGet("planes-contables/get")]
        public async Task<IActionResult> GetAccountingPlans()
        {
            var result = await _accountingPlanService.GetAccountingPlansSelect2ClientSide();
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cuentas corrientes en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con la lista de cuentas corrientes</returns>
        [HttpGet("cuentas-corrientes/get")]
        public async Task<IActionResult> GetCurrentAccounts()
        {
            var result = await _currentAccountService.GettCurrentAccountsSelect2ClientSide();
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de conceptos con su información
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con la lista de conceptos</returns>
        [HttpGet("conceptos/json/get")]
        public async Task<IActionResult> GetConcepts(string term)
        {
            return Ok(new { items = await _conceptService.GetConceptsJson(term) });
        }
        /// <summary>
        /// Retorna la lista de conceptos con sus planes contables 
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con la lista de conceptos con planes contables</returns>
        [HttpGet("conceptos/plan/get")]
        public async Task<IActionResult> GetConceptsWithAccountingPlan(string term)
        {
            var result = await _conceptService.GetConceptsWithAccountingPlanJson(term, User);
            return Ok(new { items = result });
        }

        [HttpGet("conceptos/agrupaciones/get")]
        public async Task<IActionResult> GetGroupConcepts(Guid groupId)
        {
            var concepts = await _conceptGroupDetailService.GetAllWithDataByGroupId(groupId);

            var result = concepts
                .Select(x => new
                {
                    id = x.Concept.Id,
                    text = $"{x.Concept.AccountingPlan.Code} - {x.Concept.Description}",
                    price = x.Concept.Amount,
                    accountingplan = x.Concept.AccountingPlan,
                    isTaxed = x.Concept.IsTaxed,
                    isFixed = x.Concept.IsFixedAmount,
                    accountId = x.Concept.CurrentAccountId
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de estados de órdenes configurados en el sistema
        /// </summary>
        /// <returns>Objeto con la lista de estados de órdenes</returns>
        [HttpGet("ordenes/estado/get")]
        public async Task<IActionResult> GetStatus()
        {
            var status = ConstantHelpers.ORDERS.STATUS.VALUES;

            var result = status
                    .Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();

            return Ok(new { items = result.Where(x => x.id != 0).OrderBy(x => x.text) });
        }

        /// <summary>
        /// Retorna la lista de procesos de admisión activos
        /// </summary>
        /// <returns>Objeto con la lista de procesos de admisión</returns>
        [HttpGet("periodos-admision/activos/get")]
        public async Task<IActionResult> GetActiveAdmissionTerms()
        {
            var applicationTerms = await _applicationTermService.GetAllApplicationTermsWithData();

            var result = applicationTerms
                .Where(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Term.Name} - {x.Name}"
                })
                .ToList();

            return Ok(new { items = result });
        }
        /// <summary>
        /// Retorna la lista de procesos de admisión en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con la lista de procesos de admisión</returns>
        [HttpGet("periodos-admision/get")]
        public async Task<IActionResult> GetAdmissionTerms()
        {
            var applicationTerms = await _applicationTermService.GetAllApplicationTermsWithData();

            var result = applicationTerms
                .OrderByDescending(x => x.Term.Name)
                .ThenBy(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Term.Name} - {x.Name}",
                    Selected = x.Status == ConstantHelpers.TERM_STATES.ACTIVE
                })
                .ToList();

            return Ok(new { items = result });
        }
        /// <summary>
        /// Retorna la lista de modalidades de admisión relacionadas al proceso de admisión
        /// </summary>
        /// <param name="applicationTermId">Id del proceso de admisión</param>
        /// <returns>Objeto con la lista de modalidades</returns>
        [HttpGet("periodo-admision/{applicationTermId}/modalidades/get")]
        public async Task<IActionResult> GetApplicationTermAdmissionTypes(Guid applicationTermId)
        {
            var result = (await _applicationTermAdmissionTypeService.GetAllByApplicationTermId(applicationTermId))
                .Select(c => new
                {
                    id = c.AdmissionTypeId,
                    text = c.AdmissionType.Name
                })
                .OrderBy(x => x.text)
                .ToList();

            return Ok(new
            {
                items = result.ToList()
            });
        }

        [HttpGet("formatos-banco/get")]
        public async Task<IActionResult> GetEntityLoadFormatsSelect2()
        {
            var result = await _entityLoadFormatService.EntityLoadSelect2();

            return Ok(new
            {
                items = result
            });
        }

        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareersSelect2()
        {
            var careers = await _careerService.GetAll();

            var result = careers
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(new
            {
                items = result
            });
        }

        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFacultiesSelect2()
        {
            var faculties = await _facultyService.GetAll();

            var result = faculties
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(new
            {
                items = result
            });
        }
    }
}
