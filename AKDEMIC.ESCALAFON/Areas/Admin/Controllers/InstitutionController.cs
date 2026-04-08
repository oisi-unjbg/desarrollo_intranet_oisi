using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.InstitutionViewModels;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.JobViewModels;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.ScaleReport;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    [Area("Admin")]
    [Route("admin/instituciones")]
    public class InstitutionController : BaseController
    {
        private readonly IInstitutionService _institutionService;

        public InstitutionController(
            AkdemicContext context,
            IDataTablesService dataTablesService,
            IInstitutionService institutionService
        ) : base(dataTablesService, context)
        {
            _institutionService = institutionService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los tipos de instituciones para mostrarlos en la tabla
        /// </summary>
        /// <param name="searchValue">Texto para filtrar</param>
        /// <returns>Devuelve un objeto con la data las instituciones para mostrar en la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _institutionService.GetAllInstitutionsDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega una institución
        /// </summary>
        /// <param name="viewModel">Modelo con la data de una una nueva Institucion</param>
        /// <returns>Devuelve ok o Badrequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(InstitutionViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Revise el formulario");

            string trimName = viewModel.Name.Trim();

            if (await _institutionService.AnyByName(trimName)) return BadRequest("Ya existe una insittucion con este Nombre");

            var institution = new Institution
            {
                Name = trimName,
                IsTop1000 = viewModel.IsTop1000,
                InstitutionType = viewModel.InstitutionType
            };

            await _institutionService.Insert(institution);

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de una institucion
        /// </summary>
        /// <param name="id">Identificador de la institucion</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var institution = await _institutionService.Get(id);

            if (institution == null) return BadRequest();

            var result = new
            {
                institution.Id,
                institution.Name,
                institution.IsTop1000,
                institution.InstitutionType
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza una institucion
        /// </summary>
        /// <param name="viewModel">Model de la institucion con los parametros a modificar</param>
        /// <returns></returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(InstitutionViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Revise el formulario");

            string trimName = viewModel.Name.Trim();

            if (await _institutionService.AnyByName(trimName, viewModel.Id)) return BadRequest("Ya existe una insittucion con este Nombre");

            var institution = await _institutionService.Get(viewModel.Id);

            institution.Name = trimName;
            institution.IsTop1000 = viewModel.IsTop1000;
            institution.InstitutionType = viewModel.InstitutionType;

            await _institutionService.Update(institution);

            return Ok();
        }

        /// <summary>
        /// elimina una institucion
        /// </summary>
        /// <param name="id">Identificador de la institucion</param>
        /// <returns></returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var institution = await _institutionService.Get(id);
            if (institution == null) return BadRequest("No se encontró la institución");

            await _institutionService.Delete(institution);
            return Ok();
        }

        [HttpPost("carga-excel")]
        public async Task<IActionResult> UploadInstitutionExcel(IFormFile format)
        {
            var institutionsExcel = new List<InstitutionExcelViewModel>();
            var errors = new List<string>();
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                int currentRow = 1;

                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        currentRow++;
                        var cells = row.Elements<Cell>();

                        if (cells.Count() < 3)
                        {
                            errors.Add($"La fila {currentRow} tiene menos de 3 columnas de datos");
                            continue;
                        }

                        var userscale = new UserScaleViewModel();

                        string institutionName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        string isTop1000 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        string institutionType = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));


                        byte institutionTypeKey = 0;

                        var parsed = byte.TryParse(institutionType, out institutionTypeKey);
                        if (!parsed)
                        {
                            errors.Add($"La fila {currentRow}, no pudo ser parseado el tipo de institución {institutionType}");
                            continue;
                        }

                        if (!ConstantHelpers.INSTITUTION_TYPES.VALUES.ContainsKey(institutionTypeKey))
                        {
                            errors.Add($"La fila {currentRow}, el valor del tipo de institución no es parte de nuestras constantes");
                            continue;
                        }

                        bool isTop1000Bool = false;
                        if (!(isTop1000 == "0" || isTop1000 == "1"))
                        {
                            errors.Add($"La fila {currentRow}, debe escribir el valor 0 si la institución NO esta entre las top 1000 , o escribir el valor 1 si la institucion SI se encuentra entre las top 1000");
                            continue;
                        }

                        if (isTop1000 == "1")
                        {
                            isTop1000Bool = true;
                        }

                        //Agregamos el usuario a la lista
                        institutionsExcel.Add(new InstitutionExcelViewModel
                        {
                            Name = institutionName,
                            InstitutionType = institutionTypeKey,
                            IsTop1000 = isTop1000Bool
                        });

                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            var institutionsDistinct = institutionsExcel.Select(x => x.Name).Distinct().ToList();

            if (institutionsDistinct.Count != institutionsExcel.Count)
                return BadRequest($"Existe al menos un nombre de Institución duplicado en el excel");

            var institutionsDb = await _context.Institutions.ToListAsync();
            var createdCount = 0;

            for (int i = 0; i < institutionsExcel.Count; i++)
            {
                var existsByName = institutionsDb.Any(x => x.Name == institutionsExcel[i].Name);

                if (!existsByName)
                {
                    var institution = new Institution
                    {
                        Name = institutionsExcel[i].Name,
                        InstitutionType = institutionsExcel[i].InstitutionType,
                        IsTop1000 = institutionsExcel[i].IsTop1000
                    };

                    await _context.Institutions.AddAsync(institution);
                    createdCount++;
                }
                else
                {
                    errors.Add($"Se encontro una institución con el nombre {institutionsExcel[i].Name} ");
                }
            }

            if (createdCount > 0)
                await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = $"Se crearon {createdCount} nuevos registros",
                errores = errors
            });
        }

        /// <summary>
        /// Obtiene un excel con el template de subida de institutos en excel
        /// </summary>
        /// <returns></returns>
        [HttpGet("excel-template")]
        public IActionResult GetInstitutionTemplate()
        {
            var dt = new DataTable();

            dt.TableName = "Instituciones";

            dt.Columns.Add("Nombre de la Institución");
            dt.Columns.Add("EsTop1000(Escribir los valores / 1 = en caso SI ; 0 = en caso NO)");
            dt.Columns.Add("Tipo(Escribir los valores / 1 = en caso sea PUBLICO ; 2 = en caso sea PRIVADO)");
            dt.AcceptChanges();

            string fileName = "template.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
