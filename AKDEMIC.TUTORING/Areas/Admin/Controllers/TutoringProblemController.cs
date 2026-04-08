using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringProblemViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN)]
    [Area("Admin")]
    [Route("admin/problemas")]
    public class TutoringProblemController : BaseController
    {
        private readonly ITutoringProblemService _tutoringProblemService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ITutoringProblemFileService _tutoringProblemFileService;

        public TutoringProblemController(ITutoringProblemService tutoringProblemService,
            ITutoringProblemFileService tutoringProblemFileService,
            IDataTablesService dataTablesService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _tutoringProblemService = tutoringProblemService;
            _tutoringProblemFileService = tutoringProblemFileService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista de los problemas encontrados en tutoría
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la lista de problemas encontrados en tutoría
        /// </summary>
        /// <param name="category">Indicador de categoría del problema</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(byte? category = null, string search = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringProblemService.GetTutoringProblemsDatatable(sentParameters, search, category);
            var newData = result.Data.Select(x => new
            {
                x.Id,
                x.Code,
                x.Description,
                category = ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[x.Category]
            });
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
        /// obtiene el detalle del problema de tutoría
        /// </summary>
        /// <param name="id">Identificador del problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró un problema con el Id '{id}'");
            var tutoringProblem = await _tutoringProblemService.Get(id);
            return Ok(tutoringProblem);
        }

        /// <summary>
        /// Crea un problema de tutoría
        /// </summary>
        /// <param name="model">Modelo con el problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")]TutoringProblemViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var existingProblem = await _tutoringProblemService.FindByCode(model.Code);
            if (existingProblem != null)
                return BadRequest($"Código '{model.Code}' repetido");
            var tutoringProblem = new TutoringProblem
            {
                Code = model.Code,
                Description = model.Description,
                Category = model.Category
            };
            await _tutoringProblemService.Insert(tutoringProblem);
            return Ok();
        }

        /// <summary>
        /// Edita el problema de tutoría
        /// </summary>
        /// <param name="model">Modelo con el problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit([Bind(Prefix = "Edit")]TutoringProblemViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!model.Id.HasValue || model.Id == Guid.Empty)
                return BadRequest($"No se encontró un problema con el Id '{model.Id}'");
            var existingProblem = await _tutoringProblemService.FindByCode(model.Code);
            if (existingProblem != null && existingProblem.Id != model.Id)
                return BadRequest($"Código '{model.Code}' repetido");
            var tutoringAnnouncement = await _tutoringProblemService.Get(model.Id.Value);
            if(tutoringAnnouncement == null)
                return BadRequest($"No se encontró un problema con el Id '{model.Id}'");
            tutoringAnnouncement.Code = model.Code;
            tutoringAnnouncement.Description = model.Description;
            tutoringAnnouncement.Category = model.Category;
            await _tutoringProblemService.Update(tutoringAnnouncement);
            return Ok();
        }

        /// <summary>
        /// Elimina el problema de tutoría
        /// </summary>
        /// <param name="id">Identificador del problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró un problema con el Id '{id}'");
            await _tutoringProblemService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// obtiene los archivos registrados en el problema de tutoría
        /// </summary>
        /// <param name="id">Identificador del problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/archivos/get")]
        public async Task<IActionResult> GetFiles(Guid id)
        {
            var data = await _tutoringProblemFileService.GetAllByTutoringProblemId(id);
            var result = data.Select(x => new 
            {
                id = x.Id,
                url = x.IsUrl ? (x.Url.Contains("://") ? x.Url : $"//{x.Url}") : x.Url,
                name = x.Name,
                isUrl = x.IsUrl
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el archivo del problema de tutoría
        /// </summary>
        /// <param name="problemId">Identificador del problema de tutoría</param>
        /// <param name="id">Identificador del archivo del problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{problemId}/archivos/{id}/get")]
        public async Task<IActionResult> GetFile(Guid problemId, Guid id)
        {
            var result = await _tutoringProblemFileService.Get(id);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un registro a un archivo de problema de tutoría
        /// </summary>
        /// <param name="model">Modelo que contiene el archivo de problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("archivo/crear/post")]
        public async Task<IActionResult> CreateFile([Bind(Prefix = "Add")]TutoringProblemFileViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var tutoringProblemFile = new TutoringProblemFile
            {
                Name = model.Name,
                TutoringProblemId = model.ProblemId,
                IsUrl = model.IsUrl
            };
            if(!model.IsUrl)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PROBLEMS, Path.GetExtension(model.File.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
                tutoringProblemFile.Url = fileUrl;
            }
            else
            {
                tutoringProblemFile.Url = model.Url;
            }
            await _tutoringProblemFileService.Insert(tutoringProblemFile);
            return Ok();
        }

        /// <summary>
        /// Edita un registro a un archivo de problema de tutoría
        /// </summary>
        /// <param name="model">Modelo que contiene el archivo de problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("archivo/editar/post")]
        public async Task<IActionResult> EditFile([Bind(Prefix = "Edit")]TutoringProblemFileViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.IsUrl && string.IsNullOrEmpty(model.Url))
                return BadRequest($"No se subió ningún enlace.");
            if (!model.IsUrl && model.File == null)
                return BadRequest($"No se subió ningún archivo.");

            var tutoringProblemFile = await _tutoringProblemFileService.Get(model.IdProblemFile.Value);
            tutoringProblemFile.Name = model.Name;
            tutoringProblemFile.TutoringProblemId = model.ProblemId;
            if(model.IsUrl)
            {
                tutoringProblemFile.Url = model.Url;
                tutoringProblemFile.IsUrl = true;
            }
            else
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!tutoringProblemFile.IsUrl && !string.IsNullOrEmpty(tutoringProblemFile.Url))
                {
                    var filename = tutoringProblemFile.Url.Split("/").Last();
                    await storage.TryDelete(filename, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PROBLEMS);
                    tutoringProblemFile.Url = null;
                }
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PROBLEMS, Path.GetExtension(model.File.FileName), ConstantHelpers.FileStorage.SystemFolder.TUTORING);
                tutoringProblemFile.Url = fileUrl;
                tutoringProblemFile.IsUrl = false;
            }
            await _tutoringProblemFileService.Update(tutoringProblemFile);
            return Ok();
        }

        /// <summary>
        /// Elimina un archivo de problema de tutoría
        /// </summary>
        /// <param name="tutoringProblemFileId">Identificador del archivo de problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("archivo/eliminar/post")]
        public async Task<IActionResult> DeleteFile(Guid tutoringProblemFileId)
        {
            if (tutoringProblemFileId == Guid.Empty)
                return BadRequest($"No se encontró ningún archivo de Id '{tutoringProblemFileId}'.");

            var tutoringProblemFile = await _tutoringProblemFileService.Get(tutoringProblemFileId);
            if (!tutoringProblemFile.IsUrl && !string.IsNullOrEmpty(tutoringProblemFile.Url))
            {
                var storage = new CloudStorageService(_storageCredentials);
                var filename = tutoringProblemFile.Url.Split("/").Last();
                await storage.TryDelete(filename, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PROBLEMS);
            }
            await _tutoringProblemFileService.Delete(tutoringProblemFile);
            return Ok();
        }

    }
}
