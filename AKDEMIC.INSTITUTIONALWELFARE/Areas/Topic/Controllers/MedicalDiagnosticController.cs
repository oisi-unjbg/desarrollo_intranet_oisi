using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.MedicalDiagnosticViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Controllers
{

    [Authorize(Roles = ConstantHelpers.ROLES.INFIRMARY)]
    [Area("Topic")]
    [Route("topico/diagnosticos-medicos")]
    public class MedicalDiagnosticController : BaseController
    {
        private readonly IMedicalDiagnosticService  _medicalDiagnosticService;

        public MedicalDiagnosticController(
            IDataTablesService dataTablesService,
            IMedicalDiagnosticService medicalDiagnosticService
        ) : base(dataTablesService)
        {
            _medicalDiagnosticService = medicalDiagnosticService;

        }

        /// <summary>
        /// Obtiene una vista inicial de diagnostico medico
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// Obtiene una lista de los diagnosticos medicos
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-diagnosticos-medicos")]
        public async Task<IActionResult> GetAbilites(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _medicalDiagnosticService.GetMedicalDiagnosticDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Guarda un nuevo diagnostico medico
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de los diagnosticos medicos</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-diagnostico-medicos")]
        public async Task<IActionResult> SaveAbilities(MedicalDiagnosticViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar el diagnóstico médico");
            }
            var newEntry = new MedicalDiagnostic
            {
                Code = model.Code,
                Description = model.Description
            };
            await _medicalDiagnosticService.Insert(newEntry);
            return Ok();
        }

        /// <summary>
        /// Elimina un diagnostico medico
        /// </summary>
        /// <param name="id">Identificador del diagnostico medico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-diagnostico-medico/{id}")]
        public async Task<IActionResult> DeleteMedicalDiagnostic(Guid id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest("El diagnóstico médico seleccionado no existe");
                }
                var entry = await _medicalDiagnosticService.Get(id);
                await _medicalDiagnosticService.Delete(entry);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("El diagnóstico médico seleccionado tiene información relacionada.");
            }
        }

        /// <summary>
        /// Obtiene la información de un diagnostico medico
        /// </summary>
        /// <param name="id">Identificador del diagnostico medico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-diagnostico-medico/{id}")]
        public async Task<IActionResult> GetMedicalDiagnostic(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El diagnóstico médico seleccionado no existe");
            }
            var entry = await _medicalDiagnosticService.Get(id);
            return Ok(entry);
        }

        /// <summary>
        /// Edita un diagnostico medico
        /// </summary>
        /// <param name="model">Modelo con los parametros del diagnostico medico a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-diagnostico-medico")]
        public async Task<IActionResult> EditMedicalDiagnostic(MedicalDiagnosticViewModel model)
        {
            var entry = await _medicalDiagnosticService.Get(model.Id);

            if (entry == null)
                return BadRequest("Sucedio un error");
            entry.Code = model.Code;
            entry.Description = model.Description;
            await _medicalDiagnosticService.Update(entry);
            return Ok();
        }

        [HttpPost("cargar-formato")]
        public async Task<IActionResult> UploadFormat(IFormFile file)
        {
            var medicalDiagnostics = new List<MedicalDiagnostic>();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    try
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            var code = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));

                            if (string.IsNullOrEmpty(code))
                                continue;

                            var description = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                            var entity = new MedicalDiagnostic
                            {
                                Code = code,
                                Description = description
                            };

                            medicalDiagnostics.Add(entity);
                        }
                    }
                    catch (Exception) { }
                }
            }

            await _medicalDiagnosticService.InsertRange(medicalDiagnostics);

            return Ok();
        }

    }
}
