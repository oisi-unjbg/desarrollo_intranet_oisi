// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Net;
using System;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.ViewModels.IziPayViewModels;
using Newtonsoft.Json;
using System.Text;
using IdentityModel.Client;
using System.Threading.Tasks;
using System.Web;
using System.Security.Cryptography;
using Newtonsoft.Json.Serialization;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.Controllers
{
    [Authorize]
    [Area("Student")]
    [Route("izipay-test")]
    public class IziPayController : BaseController
    {
        public IziPayController(UserManager<ApplicationUser> userManager) : base(userManager)
        {
        }

        public async Task<IActionResult> Index()
        {
            var formToken = await GetFormToken();
            ViewData["formToken"] = formToken;
            return View();
        }

        [HttpPost("pago")]
        public IActionResult Paid()
        {
            var response = Response;

            ViewData["Payment"] = HttpUtility.HtmlDecode(Request.Form["kr-answer"]);
            ViewData["SHACheck"] = this.CheckHMACSHA256();

            return View();
        }

        private async Task<string> GetFormToken()
        {
            var apiUrl = "https://api.micuentaweb.pe";

            var apiModel = new CreatePaymentRequestModel
            {
                Amount = 180,
                Currency = "PEN",
                OrderId = "myOrderId-999999",
                Customer = new CustomerRequestModel
                {
                    Email = "test@enchufate.pe"
                }
            };

            var apiModelJson = JsonConvert.SerializeObject(apiModel, new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                NullValueHandling = NullValueHandling.Ignore // ignore null values
            });

            var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.SetBasicAuthentication("69693358", "testpassword_z1I7wPIKvzpEecp8xgpFWE9hM0tmptGhdDEUCsBr0nTPe");

                using (var response = await httpClient.PostAsync($"{apiUrl}/api-payment/V4/Charge/CreatePayment", requestContent))
                {
                    if (response.StatusCode == HttpStatusCode.NotFound)
                        return "Ocurrió un problema con el servicio";

                    var apiResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CreatePaymentResponseModel>(apiResponse);
                    if (result.Answer == null) return "Ocurrió un problema realizando el pago";

                    return result.Answer.FormToken;
                }
            }
        }

        private string CheckHMACSHA256()
        {
            //var hashKey = "38453613e7f44dc58732bad3dca2bca3";
            var hashKey = "8sRgvHo95NvxzoPkm9q1xiHHYZDhmp8kbzK8Oo24ZxEy0";
            var rawAnswer = Request.Form["kr-answer"];
            var rawAnswerHash = Request.Form["kr-hash"];

            var hashKeyByte = new UTF8Encoding().GetBytes(hashKey);
            var rawAnswerByte = new UTF8Encoding().GetBytes(rawAnswer);
            var calculatedHashByte = new HMACSHA256(hashKeyByte).ComputeHash(rawAnswerByte);
            var calculatedHash = BitConverter.ToString(calculatedHashByte).Replace("-", "").ToLower();

            if (calculatedHash == rawAnswerHash) return "OK";
            return "Invalid hash";
        }
    }
}
