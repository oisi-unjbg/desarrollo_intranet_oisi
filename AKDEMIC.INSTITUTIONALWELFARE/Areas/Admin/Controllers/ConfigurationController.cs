using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ConfigurationViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/configuracion")]
    public class ConfigurationController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IUserRoleService _userRoleService;
        private readonly ISupportOfficeService _supportOfficeService;

        public ConfigurationController(IConfigurationService configurationService,
            IUserRoleService userRoleService,
            ISupportOfficeService supportOfficeService)
        {
            _configurationService = configurationService;
            _userRoleService = userRoleService;
            _supportOfficeService = supportOfficeService;
        }

        /// <summary>
        /// Obtiene la vista inicial de configuración
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            //var requireStudentInformation = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRE_STUDENT_INFORMATION));
            var studentInformationVisibility = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_VISIBILITY));
            var studentInformationReiterative = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_REITERATIVE));
            var studentInformationAllStudent = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_ALLSTUDENT));
            var institutionalWelfareSurveyVisibility = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.INSTITUTIONAL_WELFARE_SURVEY_VISIBILITY));
            var supportOffice = !string.IsNullOrEmpty(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.SUPPORT_OFFICE)) ? Guid.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.SUPPORT_OFFICE)) : Guid.Empty;

            var integrationTutoring = CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.INTEGRATION_TUTORING;

            var institutionalWelfareCafeteriaBenefit = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.INSTITUTIONAL_WELFARE_CAFETERIA_BENEFIT));

            var model = new ConfigurationViewModel()
            {
                //RequireStudentInformation = requireStudentInformation,
                InstitutionalWelfareSurveyVisibility = institutionalWelfareSurveyVisibility,
                StudentInformationReiterative = studentInformationReiterative,
                StudentInformationAllStudent = studentInformationAllStudent,
                StudentInformationVisibility = studentInformationVisibility,
                IntegrationTutoring = integrationTutoring,
                SupportOfficeId = supportOffice,
                InstitutionalWelfareCafeteriaBenefit = institutionalWelfareCafeteriaBenefit
            };

            return View(model);

        }

        /// <summary>
        /// Actualiza los parametros de configuración para el sistema
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de configuración</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateConfigurations(ConfigurationViewModel model)
        {
            //await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REQUIRE_STUDENT_INFORMATION, model.RequireStudentInformation.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_VISIBILITY, model.StudentInformationVisibility.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_REITERATIVE, model.StudentInformationReiterative.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_ALLSTUDENT, model.StudentInformationAllStudent.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.INSTITUTIONAL_WELFARE_SURVEY_VISIBILITY, model.InstitutionalWelfareSurveyVisibility.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.SUPPORT_OFFICE, model.SupportOfficeId.ToString());
            await _configurationService.UpdateConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.INSTITUTIONAL_WELFARE_CAFETERIA_BENEFIT, model.InstitutionalWelfareCafeteriaBenefit.ToString());
            //var supportOfficeId = !string.IsNullOrEmpty(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.SUPPORT_OFFICE)) ? Guid.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.InstitutionalWelfareManagement.SUPPORT_OFFICE)) : Guid.Empty;
            //var supportOffice = await _supportOfficeService.Get(supportOfficeId);

            //var userRole = await _userRoleService.GetByUserIdAndRoleName(tutorCoordinator.UserId, CORE.Helpers.ConstantHelpers.ROLES.);
            //await _userRoleService.Delete(userRole);

            //var user = await _userService.Get(model.TeacherId);
            //await _userService.AddToRole(user, ConstantHelpers.ROLES.TUTORING_COORDINATOR);

            return Ok();
        }


    }
}
