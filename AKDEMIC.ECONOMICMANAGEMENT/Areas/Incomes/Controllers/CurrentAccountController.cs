using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Incomes.ViewModels.CurrentAccountViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Incomes.Controllers
{
    [Area("Incomes")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.INCOMES)]
    [Route("ingresos/cuenta-corriente")]
    public class CurrentAccountController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IUserCurrentAccountService _userCurrentAccountService;

        public CurrentAccountController(UserManager<ApplicationUser> userManager, IUserCurrentAccountService userCurrentAccountService, IConfigurationService configurationService) : base(userManager)
        {
            _userCurrentAccountService = userCurrentAccountService;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista principal de la gestión de cuentas corrientes del rol ingresos
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var accounts = await _userCurrentAccountService.GetUserCurrentAccounts(userId);

            var cutDependency = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.CUT_DEPENDENCY);

            var model = new IndexViewModel
            {
                IncomesCurrentAccount = accounts.Where(x => !x.IsExpenseAccount).Select(x => x.CurrentAccountId).FirstOrDefault(),
                ExpensesCurrentAccount = accounts.Where(x => x.IsExpenseAccount).Select(x => x.CurrentAccountId).FirstOrDefault(),
                CutDependency = cutDependency
            };

            return View(model);
        }
        /// <summary>
        /// Método para actualizar los datos de la cuenta corriente y configuración del sistema
        /// </summary>
        /// <param name="model">Modelo con datos actualizados</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateInformation(IndexViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var accounts = await _userCurrentAccountService.GetUserCurrentAccounts(userId);

            if (model.IncomesCurrentAccount != Guid.Empty && !accounts.Any(x => !x.IsExpenseAccount && x.CurrentAccountId == model.IncomesCurrentAccount))
            {
                var prevAccounts = accounts.Where(x => !x.IsExpenseAccount).ToList();
                await _userCurrentAccountService.DeleteRange(prevAccounts);
                await _userCurrentAccountService.Insert(new ENTITIES.Models.EconomicManagement.UserCurrentAccount
                {
                    CurrentAccountId = model.IncomesCurrentAccount,
                    IsExpenseAccount = false,
                    UserId = userId
                });
            }

            if (model.ExpensesCurrentAccount != Guid.Empty && !accounts.Any(x => x.IsExpenseAccount && x.CurrentAccountId == model.ExpensesCurrentAccount))
            {
                var prevAccounts = accounts.Where(x => x.IsExpenseAccount).ToList();
                await _userCurrentAccountService.DeleteRange(prevAccounts);

                await _userCurrentAccountService.Insert(new ENTITIES.Models.EconomicManagement.UserCurrentAccount
                {
                    CurrentAccountId = model.ExpensesCurrentAccount,
                    IsExpenseAccount = true,
                    UserId = userId
                });
            }

            await UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.CUT_DEPENDENCY, model.CutDependency);

            return Ok();
        }
        /// <summary>
        /// Método privado para actualizar la información de la variabble de configuración
        /// </summary>
        /// <param name="key">Llave única de la variable</param>
        /// <param name="value">Valor de la variable</param>
        private async Task UpdateConfigurationValue(string key, string value)
        {
            if (value != null)
            {
                var configuration = await _configurationService.GetByKey(key);

                if (configuration != null)
                {
                    configuration.Value = value;
                }
                else
                {
                    configuration = new Configuration
                    {
                        Key = key,
                        Value = value
                    };
                    await _configurationService.Add(configuration);
                }

                await _configurationService.Update(configuration);
            }
        }
    }
}
