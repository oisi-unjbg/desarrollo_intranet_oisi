using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.SanctionedPostulantViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/postulantes-sancionados")]
    public class SanctionedPostulantController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISanctionedPostulantService _sanctionedPostulantService;
        private readonly ITermService _termService;
        private readonly IApplicationTermService _applicationTermService;

        public SanctionedPostulantController(
            IDataTablesService dataTablesService,
            ISanctionedPostulantService sanctionedPostulantService,
            ITermService termService,
            IApplicationTermService applicationTermService
            )
        {
            _dataTablesService = dataTablesService;
            _sanctionedPostulantService = sanctionedPostulantService;
            _termService = termService;
            _applicationTermService = applicationTermService;
        }

        /// <summary>
        /// Obtiene una vista inicial de postulantes sancionados
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene una lista de todos los postulantes sancionados por filtros
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? applicationTermId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _sanctionedPostulantService.GetSanctionedPostulantDatatable(parameters, applicationTermId, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la información del postulante sancionado
        /// </summary>
        /// <param name="id">Identificador del postulante sancionado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get-detalle")]
        public async Task<IActionResult> GetDetails(Guid id)
        {
            var entity = await _sanctionedPostulantService.Get(id);
            var data = new
            {
                entity.Id,
                entity.DNI,
                entity.MaternalSurname,
                entity.PaternalSurname,
                entity.Name,
                entity.ApplicationTermId,
                entity.Reason
            };
            return Ok(data);
        }

        /// <summary>
        /// Agrega un postulante sancionado
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del postulante sancionado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(SanctionedPostulantViewModel model)
        {
            if (await _sanctionedPostulantService.AnyByDni(model.DNI, model.ApplicationTermId))
                return BadRequest($"El DNI {model.DNI} ya se encuentra registrado.");

            var entity = new SanctionedPostulant
            {
                DNI = model.DNI,
                MaternalSurname = model.MaternalSurname,
                PaternalSurname = model.PaternalSurname,
                Name = model.Name,
                ApplicationTermId = model.ApplicationTermId.HasValue && model.ApplicationTermId != Guid.Empty ? model.ApplicationTermId : null,
                Reason = model.Reason,
                FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}"
            };

            await _sanctionedPostulantService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Edita los datos del postulante sancionado
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del postulante sancionado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(SanctionedPostulantViewModel model)
        {
            if (await _sanctionedPostulantService.AnyByDni(model.DNI, model.ApplicationTermId, model.Id))
                return BadRequest($"El DNI {model.DNI} ya se encuentra registrado.");

            var entity = await _sanctionedPostulantService.Get(model.Id.Value);

            entity.DNI = model.DNI;
            entity.MaternalSurname = model.MaternalSurname;
            entity.PaternalSurname = model.PaternalSurname;
            entity.Name = model.Name;
            entity.ApplicationTermId = model.ApplicationTermId.HasValue && model.ApplicationTermId != Guid.Empty ? model.ApplicationTermId : null;
            entity.Reason = model.Reason;
            entity.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";

            await _sanctionedPostulantService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Elimina el postulante sancionado
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _sanctionedPostulantService.Get(id);
            await _sanctionedPostulantService.Delete(entity);
            return Ok();
        }

        /// <summary>
        /// Genera el reporte Excel de postulantes sancionados
        /// </summary>
        /// <param name="applicationTermId">Id del proceso</param>
        /// <param name="search">Término a buscar</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid? applicationTermId, string search)
        {
            var result = await _sanctionedPostulantService.GetSanctionedPostulantData(applicationTermId, search);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Proceso de admisión");

            foreach (var item in result)
                dt.Rows.Add(item.FullName, item.Document, item.ApplicationTerm);

            dt.AcceptChanges();

            var fileName = $"Reporte de Estudiantes Sancionados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Postulantes Sancionados", null, 3);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpPost("cargar-formato")]
        public async Task<IActionResult> UploadFormat(IFormFile file)
        {
            var currentSanctionedPostulants = await _sanctionedPostulantService.GetAll();
            var terms = await _termService.GetAll();
            var applicationTerms = await _applicationTermService.GetAllApplicationTerms();
            var observations = new List<string>();

            var newSanctionedPostulants = new List<SanctionedPostulant>();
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

                        var document = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var names = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var paternalSurname = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        var maternalSurname = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                        var termName = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                        var applicationTermName = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                        var reason = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));

                        var postulant = currentSanctionedPostulants.FirstOrDefault(x => x.DNI.ToUpper() == document.ToUpper());
                        if (postulant != null)
                        {
                            observations.Add($"Error: el documento {document} ya esta registrado en personas sancionadas.");
                            continue;
                        }

                        var termId = (Guid?)null;
                        if (termName.ToUpper() != "NO APLICA")
                        {
                            var term = terms.FirstOrDefault(x => x.Name.ToUpper() == termName.ToUpper());
                            if (term == null)
                            {
                                observations.Add($"Error: el periodo {termName} no existe en el sistema");
                                continue;
                            }
                            termId = term.Id;
                        }

                        var applicationTermId = (Guid?)null;
                        if (termId.HasValue && applicationTermName.ToUpper() != "NO APLICA")
                        {
                            var applicationTerm = applicationTerms.FirstOrDefault(x => x.Name.ToUpper() == applicationTermName.ToUpper() && x.TermId == termId.Value);

                            if (applicationTerm == null)
                            {
                                observations.Add($"Error: el proceso de admisión {applicationTermName} no existe en el sistema");
                                continue;
                            }
                            applicationTermId = applicationTerm.Id;
                        }

                        var entity = new SanctionedPostulant
                        {
                            DNI = document,
                            MaternalSurname = maternalSurname,
                            PaternalSurname = paternalSurname,
                            Name = names,
                            ApplicationTermId = applicationTermId,
                            Reason = reason,
                            FullName = $"{(string.IsNullOrEmpty(paternalSurname) ? "" : $"{paternalSurname} ")}{(string.IsNullOrEmpty(maternalSurname) ? "" : $"{maternalSurname}")} {(string.IsNullOrEmpty(names) ? "" : $"{names}")}"
                        };
                        newSanctionedPostulants.Add(entity);
                    }
                }
            }
            await _sanctionedPostulantService.InsertRange(newSanctionedPostulants);

            return Ok(new { observations = observations, HasError = observations.Count() > 0 });
        }
    }
}
