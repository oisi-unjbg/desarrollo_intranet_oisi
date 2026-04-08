// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.PaymentRelationViewModels;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("pagos-alumno")]
    [Area("Portal")]
    public class PaymentRelationController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;

        public PaymentRelationController(
            ITransparencyPortalGeneralService transparencyPortalGeneralService
            )
        {
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
        }

        public async Task<IActionResult> Index()
        {
            var tariff = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.PAYMENT_RELATION);

            if (string.IsNullOrEmpty(tariff.Url))
            {
                return RedirectToAction(nameof(PaymentRelationController.Tupa), "PaymentRelationController", new { area = "Portal" });
            }

            var model = new PaymentRelationViewModel();

            if (tariff != null)
            {
                model.Url = tariff.Url;
                if (string.IsNullOrEmpty(tariff.Url))
                {
                    model.IsUrl = true;
                }
                else
                {
                    model.IsUrl = tariff.Url.StartsWith("http://") || tariff.Url.StartsWith("https://");
                }
            }

            return View(model);
        }

        [HttpGet("tupa")]
        public async Task<IActionResult> Tupa()
        {
            var tupa = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.PAYMENT_RELATION_TUPA);

            if (string.IsNullOrEmpty(tupa.Url))
            {
                InfoToastMessage("No se encontraron pagos disponibles", "Información");
                return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "" });
            }

            var model = new PaymentRelationViewModel();


            if (tupa != null)
            {
                model.Url = tupa.Url;
                if (string.IsNullOrEmpty(tupa.Url))
                {
                    model.IsUrl = true;
                }
                else
                {
                    model.IsUrl = tupa.Url.StartsWith("http://") || tupa.Url.StartsWith("https://");
                }
            }

            return View(model);
        }
    }
}
