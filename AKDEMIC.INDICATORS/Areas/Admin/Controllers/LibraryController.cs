using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INDICATORS.Areas.Admin.Models.LibraryViewModels;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("/admin/biblioteca")]
    public class LibraryController : BaseController
    {
        public LibraryController(AkdemicContext _context) : base(_context)
        {

        }

        public IActionResult Index()
        {
            return View();
        }

        
        [HttpGet("lista")]
        public async Task<IActionResult> GetList(Guid idterm, Guid? idfaculty)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://quibuk.akdemic.pe");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await client.GetAsync("js/prestamos.json");

            if (response.IsSuccessStatusCode)
            {
                var stringResult = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<JObject>(stringResult);
                var result = data.Value<JArray>("data").ToObject<List<LibraryViewModel>>();

                return Ok(new { data = result });
            }
            return BadRequest();
        }

        [HttpGet("filtro")]
        public async Task<IActionResult> GetChart(Guid idterm, Guid? idfaculty)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://quibuk.akdemic.pe");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await client.GetAsync("js/prestamos.json");

            if (response.IsSuccessStatusCode)
            {
                var stringResult = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<JObject>(stringResult);
                var result = data.Value<JArray>("data").ToObject<List<LibraryViewModel>>();

                return Ok(result);
            }
            return BadRequest();
        }
        [HttpGet("solicitados")]
        public IActionResult GetRequestLibrary()
        {
            return View();
        }

        [HttpGet("lista/solicitados")]
        public async Task<IActionResult> GetListRequest(Guid idterm, Guid? idfaculty)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://quibuk.akdemic.pe");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await client.GetAsync("js/prestamos.json");

            if (response.IsSuccessStatusCode)
            {
                var stringResult = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<JObject>(stringResult);
                var result = data.Value<JArray>("data").ToObject<List<LibraryViewModel>>();

                return Ok(new { data = result });
            }
            return BadRequest();
        }

        [HttpGet("filtro/solicitados")]
        public async Task<IActionResult> GetChartRequest(Guid idterm, Guid? idfaculty)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://quibuk.akdemic.pe");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await client.GetAsync("js/solicitados.json");

            if (response.IsSuccessStatusCode)
            {
                var stringResult = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<JObject>(stringResult);
                var result = data.Value<JArray>("data").ToObject<List<LibraryViewModel>>();

                return Ok(result);
            }
            return BadRequest();
        }












    }
}