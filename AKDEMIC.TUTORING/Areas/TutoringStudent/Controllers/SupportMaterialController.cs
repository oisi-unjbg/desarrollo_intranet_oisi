using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TUTORING.Areas.TutoringStudent.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_STUDENT)]
    [Area("TutoringStudent")]
    [Route("tutorado/materiales-apoyo")]
    public class SupportMaterialController : BaseController
    {
        private readonly ITutoringProblemService _tutoringProblemService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringProblemFileService _tutoringProblemFileService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public SupportMaterialController(ITutoringProblemService tutoringProblemService,
            IDataTablesService dataTablesService,
            ITutoringStudentService tutoringStudentService,
            IUserService userService,
            ITutoringProblemFileService tutoringProblemFileService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(userService, dataTablesService)
        {
            _tutoringProblemService = tutoringProblemService;
            _tutoringStudentService = tutoringStudentService;
            _tutoringProblemFileService = tutoringProblemFileService;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Obtiene la vista de materiales de apoyo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los problemas presentados en la sesión de tutoria del estudiante logeado
        /// </summary>
        /// <param name="category">Indicador de la categoria del problema</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(byte? category = null)
        {
            var user = await GetCurrentUserAsync();
            var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringProblemService.GetTutoringProblemsDatatableByTutoring(sentParameters, tutoringStudent.StudentId, null, category);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                code = x.Code,
                description = x.Description,
                category = ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES.ContainsKey(x.Category) ? ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[x.Category] : ""
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Obtiene todos los archivos registrados por el problema en la sesión de tutoria
        /// </summary>
        /// <param name="id">Identificador del problema en la sesión de tutoria</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/archivos/get")]
        public async Task<IActionResult> GetFiles(Guid id)
        {
            var result = await _tutoringProblemFileService.GetAllByTutoringProblemId(id);
            return Ok(result);
        }

        /// <summary>
        /// Descarga el archivo en especifico del problema en la sesión de tutoria
        /// </summary>
        /// <param name="id">Identificador del problema en la sesión de tutoria</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("archivo/{id}/descargar")]
        public async Task DownloadFile(Guid id)
        {
            var tutoringProblemFile = await _tutoringProblemFileService.Get(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = tutoringProblemFile.Url.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PROBLEMS, storageName);

                // Download file
                var fileName = $"{tutoringProblemFile.Name}{Path.GetExtension(storageName)}";

                var text = $"inline;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
