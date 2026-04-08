using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.FamilyReport;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/familiares")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class FamilyReportController : BaseController
    {
        private readonly IStringLocalizer<FamilyReportController> _localizer;
        private readonly IDataTablesService _dataTablesService;
        IStringLocalizer<SharedResource> sharedLocalizer;
        private readonly IUserService _userService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IWorkerFamilyInformationService _workerFamilyInformationService;

        public FamilyReportController(
            IStringLocalizer<FamilyReportController> localizer,
            IDataTablesService dataTablesService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IUserService userService,
            IWorkerLaborInformationService workerLaborInformationService,
            IWorkerFamilyInformationService workerFamilyInformationService
            ) : base(sharedLocalizer)
        {
            _localizer = localizer;
            _dataTablesService = dataTablesService;
            _userService = userService;
            _workerLaborInformationService = workerLaborInformationService;
            _workerFamilyInformationService = workerFamilyInformationService;
        }

        /// <summary>
        /// Obtiene la vista inicial
        /// </summary>
        /// <returns>Retorna la vista inicial</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Retorna los usuarios de escalafon
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetApplicationUsers(string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetScaleUsersDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de los familiares del usuario especificado
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna una vista con la informacion familiar del usuario</returns>
        [HttpGet("detalles/{userId}")]
        public async Task<IActionResult> Details(string userId)
        {
            var user = await _userService.Get(userId);
            var laborInformation = await _workerLaborInformationService.GetByUserId(userId);
            var model = new FamilyDetails
            {
                User = user.FullName,
                UserId = userId
            };

            if (laborInformation == null)
                return View(model);

            var familyInformations = await _workerFamilyInformationService.GetAllByUserId(userId);

            model.CivilStatus = laborInformation.CivilStatus;
            model.SpouseBirthDate = laborInformation.SpouseBirthDate.ToLocalDateFormat();
            model.SpouseEmail = laborInformation.SpouseEmail;
            model.SpouseLeDni = laborInformation.SpouseLeDni;
            model.SpouseMaternalName = laborInformation.SpouseMaternalName;
            model.SpouseName = laborInformation.SpouseName;
            model.SpouseOcupation = laborInformation.SpouseOcupation;
            model.SpousePaternalName = laborInformation.SpousePaternalName;
            model.SpousePhoneNumber = laborInformation.SpousePhoneNumber;
            model.SpouseWorkPlace = laborInformation.SpouseWorkPlace;
            model.MarriageCertificateNumber = laborInformation.MarriageCertificateNumber;
            model.MarriageDate = laborInformation.MarriageDate.ToLocalDateFormat();


            model.BeneficiaryStatementDescription = laborInformation.BeneficiaryStatementDescription;
            model.BeneficiaryStatementFile = laborInformation.BeneficiaryStatementFile;

            model.FamilyInformations = familyInformations
                .Select(x => new FamilyInformation
                {
                    BirthDate = x.BirthDate != null ? x.BirthDate.Value.ToLocalDateFormat() : "-",
                    DniOtherDoc = x.DniOtherDoc,
                    HasDiscapacity = x.HasDiscapacity,
                    MaternalName = x.MaternalName,
                    Name = x.Name,
                    PaternalName = x.PaternalName,
                    IsAlive = x.IsAlive,
                    SexText = ConstantHelpers.SEX.VALUES.ContainsKey(x.Sex) ? ConstantHelpers.SEX.VALUES[x.Sex] : "",
                    RelationshipText = ConstantHelpers.WORKERFAMILYINFORMATION_RELATIONSHIP.VALUES.ContainsKey(x.Relationship) ? ConstantHelpers.WORKERFAMILYINFORMATION_RELATIONSHIP.VALUES[x.Relationship] : ""
                })
                .ToList();

            return View(model);

        }
    }
}
