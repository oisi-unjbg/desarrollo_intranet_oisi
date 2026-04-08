using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ConfigurationAkdemicViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/configuracion-akdemic")]
    public class ConfigurationAkdemicController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        public ConfigurationAkdemicController(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }
        public async Task<IActionResult> Index()
        {
            var values = await _configurationService.GetDataDictionary();
            var enableTupa = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_TUPA));
            var enableSearchStudentAndExternal = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_SEARCH_STUDENT_EXTERNAL));
            var model = new ConfigurationAkdemicViewModel()
            {
                EnableTupa = enableTupa,
                EnableSearchStudentAndExternal = enableSearchStudentAndExternal
            };
            return View(model);
        }
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationAkdemicViewModel model)
        {
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_TUPA, model.EnableTupa.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_SEARCH_STUDENT_EXTERNAL, model.EnableSearchStudentAndExternal.ToString());
            return Ok();
        }

        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :

                CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES[key] :

                CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES[key];
        }
    }
}
