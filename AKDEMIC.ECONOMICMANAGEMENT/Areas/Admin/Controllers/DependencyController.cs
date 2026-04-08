using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.DependencyViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Route("admin/centros-costo")]
    public class DependencyController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _cloudStorageCredentials;
        private readonly IDependencyService _dependencyService;
        private readonly IConceptService _conceptService;

        public DependencyController(IDataTablesService dataTablesService,
            IOptions<CloudStorageCredentials> cloudStorageCredentials,
            IDependencyService dependencyService,
            IConceptService conceptService) : base(dataTablesService)
        {
            _dependencyService = dependencyService;
            _cloudStorageCredentials = cloudStorageCredentials;
            _conceptService = conceptService;
        }
        /// <summary>
        /// Vista principal de la gestión de centros de costo
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista completo de centros de costo
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de centros de costo</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _dependencyService.GetDependenciesObjectDatatable(sentParameters, search);
            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo centro de costo
        /// </summary>
        /// <param name="model">Modelo con los datos del nuevo centro de costo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create(DependencyViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Revise la información ingresada");

            var dependencyAny = await _dependencyService.AnyDependencyByName(model.Name);
            if (dependencyAny) return BadRequest("El nombre de la dependencia ya existe");

            if (await _dependencyService.AnyDependencyByAcronym(model.Name))
                return BadRequest("Las siglas de la dependencia ya existen");

            if (await _dependencyService.AnyDependencyByAcronymIgnoreQueryFilters(model.Name))
                return BadRequest("Ya existe una dependencia eliminada con las mismas siglas");

            var dependency = new ENTITIES.Models.DocumentaryProcedure.Dependency
            {
                Acronym = model.Acronym,
                Name = model.Name,
                IsActive = model.IsActive
            };

            await _dependencyService.Insert(dependency);
            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información de un centro de costo
        /// </summary>
        /// <param name="model">Módelo con información actualizada</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Update(DependencyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var dependency = await _dependencyService.Get(model.Id);
            var dependencyAny = await _dependencyService.AnyDependencyByName(model.Name);

            if (dependencyAny && dependency.Name != model.Name)
            {
                return BadRequest("El nombre de la dependencia ya existe");
            }

            dependency.Acronym = model.Acronym;
            dependency.Name = model.Name;
            dependency.IsActive = model.IsActive;

            await _dependencyService.Update(dependency);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un centro de costo
        /// </summary>
        /// <param name="id">Id del centro de costo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var dependency = await _dependencyService.Get(id);
            var concepts = await _conceptService.GetConceptListByDependecyId(dependency.Id);

            if (concepts.Any())
                return BadRequest("El centro de costo posee conceptos relacionados");

            if (!string.IsNullOrEmpty(dependency.Signature))
            {
                var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);
                await cloudStorageService.TryDelete(dependency.Signature, ConstantHelpers.CONTAINER_NAMES.DEPENDENCY_SIGNATURE);
            }

            await _dependencyService.Delete(dependency);
            return Ok();
        }
        /// <summary>
        /// Método para realizar la carga masiva de centros de costo a través de un formato Excel 
        /// </summary>
        /// <param name="file">DDocumento Excel</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("subir-excel")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            var centroCostoExcel = new List<DependencyExcel>();

            if (file == null)
                return BadRequest("Debe ingresar un archivo Excel");

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            if (cells.ElementAt(0).CellValue == null ||
                                cells.ElementAt(1).CellValue == null)
                                continue;


                            string acronymString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            string nameString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                            if (acronymString.Length > 50)
                            {
                                return BadRequest("El Acronimo no puede tener mas de 50 caracteres");
                            }
                            if (nameString.Length > 250)
                            {
                                return BadRequest("El nombre no puede tener mas de 250 caracteres");
                            }

                            var dependencyExcelData = new DependencyExcel
                            {
                                Acronym = acronymString,
                                Name = nameString
                            };

                            centroCostoExcel.Add(dependencyExcelData);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido. Por favor valide el formato.");
            }

            var dependencies = (await _dependencyService.GetAll()).ToList();

            //Eliminamos de nuestro excel cualquier data que ya esta registrada
            centroCostoExcel.RemoveAll(x => dependencies.Any(y => y.Name.ToUpper() == x.Name.ToUpper() && y.Acronym.ToUpper() == x.Acronym.ToUpper()));

            //Realizamos la busqueda por Name y updateamos su acronymo, esto es por el ETL
            foreach (var centroCosto in centroCostoExcel)
            {
                var centroCostoDB = dependencies.Where(x => x.Name == centroCosto.Name).FirstOrDefault();

                //si ya existe una dependencia con el mismo nombre le cambiamos el acronimo
                if (centroCostoDB != null)
                {
                    centroCostoDB.Acronym = centroCosto.Acronym;
                }
            }

            foreach (var centroCosto in centroCostoExcel)
            {
                var centroCostoDB = dependencies.Where(x => x.Acronym == centroCosto.Acronym).FirstOrDefault();

                //si ya existe una dependencia con el mismo acronimo o mismo centro de costo
                if (centroCostoDB == null)
                {
                    var dependency = new ENTITIES.Models.DocumentaryProcedure.Dependency
                    {
                        Name = centroCosto.Name,
                        Acronym = centroCosto.Acronym
                    };

                    await _dependencyService.Add(dependency);
                }
                else
                {
                    centroCostoDB.Name = centroCosto.Name;
                    centroCostoDB.Acronym = centroCosto.Acronym;

                    dependencies.Remove(centroCostoDB);
                }
            }

            if (centroCostoExcel.Count > 0)
                await _dependencyService.Update();

            return Ok();
        }
    }
}
