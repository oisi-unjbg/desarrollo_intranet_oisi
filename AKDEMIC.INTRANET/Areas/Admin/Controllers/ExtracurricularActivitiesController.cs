using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INTRANET.Areas.Admin.Models.ExtracurricularActivitiesViewModel;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INTRANET.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.GENERAL_ACADEMIC_DIRECTORATE + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.INTRANET_ADMIN)]
    [Area("Admin")]
    [Route("admin/actividades-extracurriculares")]
    public class ExtracurricularActivitiesController : BaseController
    {
        private readonly IExtracurricularActivityService _extracurricularActivityService;
        private readonly AkdemicContext _context;

        public ExtracurricularActivitiesController(IDataTablesService dataTablesService,
            IExtracurricularActivityService extracurricularActivityService,
            AkdemicContext context) : base(dataTablesService)
        {
            _extracurricularActivityService = extracurricularActivityService;
            _context = context;
        }

        /// <summary>
        /// Vista donde se gestionan las actividades extracurriculares
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de actividades extracurriculares
        /// </summary>
        /// <returns>Objeto que contiene el listaado de actividades extracurriculares</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetActivities(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _extracurricularActivityService.GetDataDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Método para agregar una actividad extracurricular
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva actividad extracurricular</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> CreateExtracurricularActivity([Bind(Prefix = "Add")] ExtracurricularActivityViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(string.Join(Environment.NewLine, ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));

            var anyActivityByCode = await _extracurricularActivityService.GetByCode(model.Code);
            if (anyActivityByCode != null)
                return BadRequest("Ya existe una actividad extracurricular con el mismo código.");

            var anyActivityByName = await _extracurricularActivityService.GetByName(model.Name);
            if (anyActivityByName != null)
                return BadRequest("Ya existe una actividad extracurricular con el mismo nombre.");

            var extracurricularActivity = new ExtracurricularActivity
            {
                Code = model.Code,
                Credits = model.Credits,
                Description = model.Description,
                Name = model.Name,
                ExtracurricularAreaId = model.AreaId
            };

            await _extracurricularActivityService.Insert(extracurricularActivity);
            return Ok();
        }

        /// <summary>
        /// Método para editar una actividad extracurricular
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la actividad extracurricular</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditExtracurricularActivity([Bind(Prefix = "Edit")] ExtracurricularActivityViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(string.Join(Environment.NewLine, ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));

            var anyActivityByCode = await _extracurricularActivityService.GetByCode(model.Code);
            if (anyActivityByCode != null && anyActivityByCode.Id != model.Id)
                return BadRequest("Ya existe una actividad extracurricular con el mismo código.");

            var anyActivityByName = await _extracurricularActivityService.GetByName(model.Name);
            if (anyActivityByName != null && anyActivityByName.Id != model.Id)
                return BadRequest("Ya existe una actividad extracurricular con el mismo nombre.");

            var extracurricularActivity = await _extracurricularActivityService.Get(model.Id.Value);
            if (extracurricularActivity == null)
                return BadRequest("Actividad extracurricular no encontrada.");

            extracurricularActivity.Code = model.Code;
            extracurricularActivity.Name = model.Name;
            extracurricularActivity.Credits = model.Credits;
            extracurricularActivity.Description = model.Description;
            extracurricularActivity.ExtracurricularAreaId = model.AreaId;

            await _extracurricularActivityService.Update(extracurricularActivity);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar una actividad extracurricular
        /// </summary>
        /// <param name="id">Identificador de la activdad extracurricular</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteExtracurricularActivity(Guid id)
        {
            await _extracurricularActivityService.DeleteById(id);
            return Ok();
        }

        [HttpPost("carga-excel")]
        public async Task<IActionResult> UploadExcelFormat(IFormFile format)
        {
            var textError = "";
            var areas = await _context.ExtracurricularAreas.ToListAsync();
            var activities = await _context.ExtracurricularActivities.ToListAsync();

            var newActivities = new List<ExtracurricularActivity>();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        var code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var credits = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        var areaName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));

                        var area = areas.FirstOrDefault(x => x.Name.ToUpper() == areaName.ToUpper());
                        if (area == null)
                        {
                            textError = textError + $"Fila: {currentRow} | Area {areaName} no existe" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }

                        if (activities.Any(x => x.Code.ToUpper() == code.ToUpper()) || newActivities.Any(x => x.Code.ToUpper() == code.ToUpper()))
                        {
                            textError = textError + $"Fila: {currentRow} | Actividad extracurricular con código {code} ya existe" + Environment.NewLine;
                            currentRow++;
                            continue;
                        }

                        var extracurricularActivity = new ExtracurricularActivity
                        {
                            Code = code,
                            Name = name,
                            Credits = decimal.Parse(credits),
                            Description = null,
                            ExtracurricularAreaId = area.Id
                        };

                        newActivities.Add(extracurricularActivity);

                        currentRow++;
                    }
                }
            }

            await _context.ExtracurricularActivities.AddRangeAsync(newActivities);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Se inserto un total de {newActivities.Count} registros.{Environment.NewLine}Errores: " + textError);
        }
    }
}
