// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.DisabilityViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Implementations;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{

    [Authorize(Roles =
    ConstantHelpers.ROLES.SUPERADMIN
    )]

    [Area("Admin")]
    [Route("admin/discapacidades")]
    public class DisabilityController : BaseController
    {

        private readonly IInstitutionalWelfareDisabilityService _institutionalWelfareDisabilityService;

        public DisabilityController(
     AkdemicContext context,
     IDataTablesService dataTablesService,
     IInstitutionalWelfareDisabilityService institutionalWelfareDisabilityService
        ) : base(context,dataTablesService)
        {
            _institutionalWelfareDisabilityService = institutionalWelfareDisabilityService;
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
            var result = await _institutionalWelfareDisabilityService.GetAllDisabilitiesDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega una institución
        /// </summary>
        /// <param name="viewModel">Modelo con la data de una una nueva Institucion</param>
        /// <returns>Devuelve ok o Badrequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(DisabilityViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimCode = viewModel.Code.Trim();

            if (await _institutionalWelfareDisabilityService.AnyByCode(trimCode)) return BadRequest("Ya existe una discapacidad con este Código");

            var disability = new Disability
            {
                Code = trimCode,
                Name = viewModel.Name,
            };

            await _institutionalWelfareDisabilityService.Insert(disability);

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
            var disability = await _institutionalWelfareDisabilityService.Get(id);

            if (disability == null) return BadRequest();

            var result = new
            {
                disability.Id,
                disability.Code,
                disability.Name,
            };
            return Ok(result);
        }

        /// <summary>
        /// Actualiza una institucion
        /// </summary>
        /// <param name="viewModel">Model de la institucion con los parametros a modificar</param>
        /// <returns></returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(DisabilityViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimCode = viewModel.Code.Trim();

            if (await _institutionalWelfareDisabilityService.AnyByCode(trimCode, viewModel.Id)) return BadRequest("Ya existe una discapacidad con este código");

            var disability = await _institutionalWelfareDisabilityService.Get(viewModel.Id);

            disability.Code = trimCode;
            disability.Name = viewModel.Name;

            await _institutionalWelfareDisabilityService.Update(disability);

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
            var disability = await _institutionalWelfareDisabilityService.Get(id);
            if (disability == null) return BadRequest("No se encontró la discapacidad");

            await _institutionalWelfareDisabilityService.Delete(disability);
            return Ok();
        }

        [HttpPost("carga-excel")]
        public async Task<IActionResult> UploadDisabilityExcel(IFormFile format)
        {
            var disabilitiesExcel = new List<DisabilityExcelViewModel>();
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

                        if (cells.Count() < 2)
                        {
                            errors.Add($"La fila {currentRow} tiene menos de 2 columnas de datos");
                            continue;
                        }


                        string code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        string name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                        //Agregamos el usuario a la lista
                        disabilitiesExcel.Add(new DisabilityExcelViewModel
                        {
                            Code = code,
                            Name = name,
                        });

                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            var disabilitiesDistinct = disabilitiesExcel.Select(x => x.Name).Distinct().ToList();

            if (disabilitiesDistinct.Count != disabilitiesExcel.Count)
                return BadRequest($"Existe al menos un código de Discapacidad duplicado en el excel");

            var disabilitiesDb = await _context.Disabilities.ToListAsync();
            var createdCount = 0;

            for (int i = 0; i < disabilitiesExcel.Count; i++)
            {
                var existsByName = disabilitiesDb.Any(x => x.Code == disabilitiesExcel[i].Code);

                if (!existsByName)
                {
                    var disability = new Disability
                    {
                        Code = disabilitiesExcel[i].Code,
                        Name = disabilitiesExcel[i].Name,
                    };

                    await _context.Disabilities.AddAsync(disability);
                    createdCount++;
                }
                else
                {
                    errors.Add($"Se encontro una discapacidad con el nombre {disabilitiesExcel[i].Code} ");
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

        [HttpGet("excel-template")]
        public IActionResult GetInstitutionTemplate()
        {
            var dt = new DataTable();

            dt.TableName = "Discapacidad";

            dt.Columns.Add("Código de la discapacidad");
            dt.Columns.Add("Nombre de la discapacidad");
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
