using System.Net.Http;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.ViewModels.SuneduApiViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Route("sunedu/carne")]
    public class SuneduFaceApiController : Controller
    {
        private const string API_URL = "https://siuclientgw.sunedu.gob.pe";

        public IActionResult Index() => View();

        [HttpPost("adjuntar")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            //var content = new MultipartFormDataContent
            //{
            //    { new StreamContent(file.OpenReadStream()), "archivo"}
            //};

            await using var stream = file.OpenReadStream();
            //using var request = new HttpRequestMessage(HttpMethod.Post, "file");
            using var content = new MultipartFormDataContent
            {
                { new StreamContent(stream), "archivo", file.FileName }
            };

            using (var httpClient = new HttpClient())
            {
                //using (var response = await httpClient.PostAsync($"https://localhost:44379/api/SuneduTestApi/adjuntar", content))
                using (var response = await httpClient.PostAsync($"{API_URL}/api/v1/Carne/imagen/adjuntar", content))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        return BadRequest("Ocurrió un problema con el servicio");

                    var apiResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<UploadResponseModel>(apiResponse);
                    if (!result.success) return BadRequest("Ocurrió un problema realizando la consulta");
                    //var result = JsonConvert.DeserializeObject<bool>(apiResponse);
                    //if (!result) return BadRequest("Ocurrió un problema realizando la consulta");

                    return Ok(result);
                }
            }
        }
    }
}
