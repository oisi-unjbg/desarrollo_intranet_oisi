using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Services.Google.Models;
using Google.Cloud.TextToSpeech.V1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("pruebas")]
    [Area("Portal")]
    public class TestController : BaseController
    {
        private readonly GoogleServiceAccountCredentials _credentials;
        private readonly ICloudStorageService _cloudStorageService;

        public TestController(
            IOptions<GoogleServiceAccountCredentials> credentials,
            ICloudStorageService cloudStorageService
            )
        {
            _credentials = credentials.Value;
            _cloudStorageService = cloudStorageService;
        }

        public async Task<IActionResult> Index()
        {
            var path = @"D:\home\www\files\2021\aproberesolutions\2852fd0d-a3c3-4ee6-8748-605c14cc4150.pdf";
            using (var mem = new MemoryStream())
            {
                await _cloudStorageService.TryDownload(mem, "", path);
                var result = mem.ToArray();
                var base64 = Convert.ToBase64String(result);
                ViewBag.PDF = base64;
            }

            return View();
        }

        [HttpPost("obtener-audio")]
        public async Task<IActionResult> GetAudio(AudioViewModel model)
        {
            TextToSpeechClientBuilder builder = new TextToSpeechClientBuilder
            {
                JsonCredentials = JsonConvert.SerializeObject(_credentials),
                Scopes = new[]
                    {
                        "https://www.googleapis.com/auth/cloud-platform"
                    }
            };

            var client = await builder.BuildAsync();

            var response = client.SynthesizeSpeech(new SynthesizeSpeechRequest
            {
                Input = new SynthesisInput
                {
                    Text = model.Text
                },
                Voice = new VoiceSelectionParams
                {
                    LanguageCode = "es-ES",
                    SsmlGender = SsmlVoiceGender.Male
                },
                AudioConfig = new AudioConfig
                {
                    AudioEncoding = AudioEncoding.Linear16
                }
            });

            using (var result = new MemoryStream())
            {
                response.AudioContent.WriteTo(result);
                return Ok(result.ToArray());
            }
        }

        [HttpGet("enviar-sms")]
        public async Task<IActionResult> SendSMS()
        {
            var webRequest = (HttpWebRequest)System.Net.WebRequest.Create("https://api.labsmobile.com/json/send");
            var credentials = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes("raraujo@unap.edu.pe" + ":" + "emrB3xDcpm7QTW6XgYFagEMS7VZ69L2c"));

            webRequest.Method = "POST";
            webRequest.Headers.Add(HttpRequestHeader.CacheControl, "no-cache");
            webRequest.Headers.Add(HttpRequestHeader.Authorization, $"Basic  {credentials}");
            webRequest.Headers.Add(HttpRequestHeader.ContentType, "application/json");

            var model = new MessageViewModel
            {
                message = "Mensaje de prueba",
                tpoa = "Sender",
                recipient = new List<UserMessageViewModel>
                {
                    new UserMessageViewModel
                    {
                        msisdn = "51952789996"
                    }
                }
            };

            var parameters = JsonConvert.SerializeObject(model);

            using (var stream = new StreamWriter(webRequest.GetRequestStream()))
            {
                stream.Write(parameters);
            }

            var response = (HttpWebResponse)(await webRequest.GetResponseAsync());
            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            return Ok(responseString);
        }


        [HttpGet("enviar-email")]
        public async Task<IActionResult> SendEmail()
        {
            var emailHelpers = new EmailHelpers();
            var domain = "message.unjbg.org.pe";
            var credentials = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes("api" + ":" + "81e547abef7c4e6b0f9ab2a8c0ef2683-71b35d7e-10201f2b"));

            var client = new RestClient($"https://api.mailgun.net/v3/{domain}/messages");
            var request = new RestRequest("post");

            request.AddHeader("Authorization", $"Basic {credentials}");
            request.AddParameter("from", "sistema@unjbg.edu.pe");
            request.AddParameter("to", "test@test.pe");
            request.AddParameter("subject", "CORREO PRUEBA");
            request.AddParameter("html", emailHelpers.EmailConfirmationCodeFormat("http://intranet.unjbg.edu.pe/", "CÓDIGO DE PRUEBA"));
            await client.ExecuteAsync(request);
            return Ok();
        }
    }

    public class AudioViewModel
    {
        public string Text { get; set; }
    }

    public class UserMessageViewModel
    {
        public string msisdn { get; set; }
    }

    public class MessageViewModel
    {
        public string message { get; set; }
        public string tpoa { get; set; }
        public List<UserMessageViewModel> recipient { get; set; }

    }

    public class EmailViewModel
    {
        public string from { get; set; }
        public string to { get; set; }
        public string subject { get; set; }
        public string html { get; set; }
    }
}
