// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.ClassifierViewModels;
using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN
        )]
    [Area("Admin")]
    [Route("admin/clasificadores")]
    public class ClassifierController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IClassifierService _classifierService;
        private readonly IConceptService _conceptService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDataTablesService _dataTablesService;

        public ClassifierController(
            IWebHostEnvironment hostingEnvironment,
            IClassifierService classifierService,
            IConceptService conceptService,
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService
            )
        {
            _hostingEnvironment = hostingEnvironment;
            _classifierService = classifierService;
            _conceptService = conceptService;
            _userManager = userManager;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista principal de la gestion de clasificadores
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de clasificadores
        /// </summary>
        /// <param name="id">Id a excluir de la lista</param>
        /// <returns>Objeto con la lista de clasificadores</returns>
        [HttpGet("lista/get")]
        [HttpGet("lista/{id}/get")]
        [HttpGet("getClassiffiers")]
        public async Task<IActionResult> GetClassifiers(Guid id)
        {
            var data = await _classifierService.GetClassifiersEconomicBy(id);
            var result = new { items = data };

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista completa de clasificadores
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de clasificadores</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classifierService.GetClassifiersDatatableEconomic(sentParameters, search);

            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo clasificador
        /// </summary>
        /// <param name="model">Modelo con los valores del nuevo clasificador</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(ClassifierViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revisa la información ingresada");

            var classifier = new Classifier()
            {
                Code = model.Code,
                Name = model.Name,
                ParentId = model.ParentId == Guid.Empty ? null : (Guid?)model.ParentId,
                Description = model.Description,
            };

            await _classifierService.Insert(classifier);

            return Ok();
        }
        /// <summary>
        /// Método para obtener la información de un clasificador
        /// </summary>
        /// <param name="id">Id del clasificador</param>
        /// <returns>Objeto con la información</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _classifierService.GetClassifiersEdit(id);

            return Ok(model);
        }
        /// <summary>
        /// Método para actualizar la información del clasificador
        /// </summary>
        /// <param name="model">Modelo con los valores actualizados</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ClassifierViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revisa la información ingresada");

            var classifier = await _classifierService.Get(model.Id);

            if (model.ParentId == Guid.Empty)
            {
                classifier.ParentId = null;
            }
            else
            {
                classifier.ParentId = model.ParentId;
            }

            classifier.Code = model.Code;
            classifier.Name = model.Name;
            classifier.Description = model.Description;

            await _classifierService.Update(classifier);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un clasificador
        /// </summary>
        /// <param name="id">Id del clasificador</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var concepts = await _conceptService.GetConceptsByClassifierId(id);
            if (concepts.Any())
                return BadRequest("Existen conceptos relacionados al clasificador");

            var classifier = await _classifierService.Get(id);
            await _classifierService.Delete(classifier);
            return Ok();
        }
        /// <summary>
        /// Método para cargar un archivo Excel con la información de clasificadores de manera masiva
        /// </summary>
        /// <param name="format">Documento Excel</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("subir-clasificadores")]
        public async Task<IActionResult> UploadClassifier(IFormFile format)
        {
            var classifiers = await _classifierService.GetAll();
            var list = new List<Classifier>();

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();
                            if (cells.Count() < 3) continue;

                            var classifier = new Classifier
                            {
                                Code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)).Replace(' ', '.'),
                                Name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1)),
                                Description = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2))
                            };

                            if (classifier.Description.Length > 500)
                            {
                                return BadRequest("Documento inválido. La columna DESCRIPCIÓN DETALLADA tiene un límite de 500 caracteres.");
                            }

                            if (classifier.Code.Split('.').Length > 1)
                            {
                                var parent = classifier.Code.Substring(0, classifier.Code.LastIndexOf('.'));
                                if (classifiers.Any(x => x.Code == parent)) classifier.ParentId = classifiers.FirstOrDefault(x => x.Code == parent).ParentId;
                                else if (list.Any(x => x.Code == parent)) classifier.Parent = list.FirstOrDefault(x => x.Code == parent);
                            }

                            list.Add(classifier);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido. Por favor valide el formato.");
            }

            await _classifierService.InsertRange(list);
            return Ok();
        }

        /// <summary>
        /// Método para descargar el formato de carga de clasificadores
        /// </summary>
        /// <returns>Documento Excel</returns>
        [HttpGet("descargar/formato")]
        public IActionResult DownloadFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/formato_clasificadores.xlsx");

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Formato Clasificador.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
        /// <summary>
        /// Retorna la lista de conceptos relacionados al clasificador
        /// </summary>
        /// <param name="classifierId">Id del clasificador</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con lista de conceptos</returns>
        [HttpGet("get-conceptos")]
        public async Task<IActionResult> GetConcepts(Guid classifierId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classifierService.GetConceptsByClassifierDatatable(sentParameters, classifierId, search);
            return Ok(result);
        }

    }
}
