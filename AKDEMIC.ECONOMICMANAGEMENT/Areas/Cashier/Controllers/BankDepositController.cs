using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.BankDepositViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER)]
    [Area("Cashier")]
    [Route("depositos-bancarios")]
    public class BankDepositController : BaseController
    {
        private readonly IUserRoleService _userRoleService;
        private readonly IBankDepositService _bankDepositService;
        private readonly ICurrentAccountService _currentAccountService;
        public BankDepositController(IUserRoleService userRoleService, IOptions<CloudStorageCredentials> storageCredentials,
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IBankDepositService bankDepositService,
            ICurrentAccountService currentAccountService) : base(userManager, dataTablesService)
        {
            _userRoleService = userRoleService;
            _bankDepositService = bankDepositService;
            _currentAccountService = currentAccountService;
        }
        /// <summary>
        /// Vista principal de la gestión de depósitos bancarios
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista completa de depósitos bancarioos registrados
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de depósitos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetDeposit(string search = null)
        {
            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _bankDepositService.GetBankDepositDatatable(sentParamters, search);

            return Ok(result);
        }
        /// <summary>
        /// Método para insertar un nuevo depósito bancario
        /// </summary>
        /// <param name="model">Modelo con los datos del depósito bancario</param>
        /// <returns>Código de esto HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateDeposit([Bind(Prefix = "Add")] BankDepositViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var bankDeposit = new BankDeposit
            {
                Number = model.Number,
                CurrentAccountId = model.CurrentAccountId,
                Amount = model.Amount,
                Date = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.Date),
                Description = model.Description
            };

            await _bankDepositService.InsertBankDeposit(bankDeposit);
            return Ok();
        }
        /// <summary>
        /// Retorna la información del depósito bancario seleccionado
        /// </summary>
        /// <param name="id">Id del depósito bancario</param>
        /// <returns>Objeto con la información del depósito</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> EditDeposit(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id {id} inválido.");
            var item = await _bankDepositService.GetObjectById(id);
            return Ok(item);
        }
        /// <summary>
        /// Método para actualizar la información de un depósito bancario
        /// </summary>
        /// <param name="model">Modelo con datos actualizados del depósito</param>
        /// <returns>Código de esto HTTP</returns>
        [HttpPost("edit/post")]
        public async Task<IActionResult> EditDeposit([Bind(Prefix = "Edit")] BankDepositViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var deposit = await _bankDepositService.GetBankDepositById(model.Id.Value);

            deposit.Number = model.Number;
            deposit.Description = model.Description;
            deposit.Date = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.Date);
            deposit.Amount = model.Amount;
            deposit.CurrentAccountId = model.CurrentAccountId;
            await _bankDepositService.UpdateBankDeposit(deposit);

            return Ok();
        }
        /// <summary>
        /// Métoddo para eliminar un deposito bancario
        /// </summary>
        /// <param name="id">Id del deposito bancario</param>
        /// <returns>Código de esto HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteDeposit(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id {id} inválido.");
            var item = await _bankDepositService.GetBankDepositById(id);
            await _bankDepositService.DeleteBankDeposit(item);
            return Ok();
        }

        /// <summary>
        /// Retorna la lista de cuentas corrientes en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con lista de cuentas corrientes</returns>
        [HttpGet("cuentas/get")]
        public async Task<IActionResult> GetCurrentAcounts()
        {
            var currents = await _currentAccountService.GettCurrentAccountsSelect2ClientSide();

            var items = currents.Select(x => new
            {
                id = x.Id,
                text = x.Text
            });

            return Ok(items);
        }
    }
}
