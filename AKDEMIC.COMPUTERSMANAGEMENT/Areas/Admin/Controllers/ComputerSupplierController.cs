using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.ComputerSupplier;
using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.COMPUTERSMANAGEMENT.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.ComputersManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/proveedores")]
    public class ComputerSupplierController : BaseController
    {
        private readonly IComputerSupplierService _computerSupplierService;
        private readonly AkdemicContext _context;

        public ComputerSupplierController(
            IDataTablesService dataTablesService,
            IComputerSupplierService computerSupplierService,
            AkdemicContext context
        ) :base(dataTablesService)
        {
            _computerSupplierService = computerSupplierService;
            _context = context;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetComputerSuppliers(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _computerSupplierService.GetComputerSupplierDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AddComputerSupplier(ComputerSupplierViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var computerSupplier = new ComputerSupplier
            {
                Name = viewModel.Name,
                Ruc = viewModel.Ruc,
                ContactName = viewModel.ContactName,
                ContactPhone = viewModel.ContactPhone,
                Email = viewModel.Email,
                PhoneNumber = viewModel.PhoneNumber
            };

            await _computerSupplierService.Insert(computerSupplier);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetComputerSupplierDetail(Guid id)
        {
            var computerSupplier = await _computerSupplierService.Get(id);
            return Ok(computerSupplier);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateComputerSupplier(ComputerSupplierViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var computerSupplier = await _computerSupplierService.Get(viewModel.Id);

            computerSupplier.Name = viewModel.Name;
            computerSupplier.Ruc = viewModel.Ruc;
            computerSupplier.Email = viewModel.Email;
            computerSupplier.ContactName = viewModel.ContactName;
            computerSupplier.ContactPhone = viewModel.ContactPhone;
            computerSupplier.PhoneNumber = viewModel.PhoneNumber;

            await _computerSupplierService.Update(computerSupplier);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteComputerSupplier(Guid id)
        {
            var computerSupplier = await _computerSupplierService.Get(id);
            await _computerSupplierService.Delete(computerSupplier);
            return Ok();
        }

        [HttpPost("carga-excel")]
        public async Task<IActionResult> BulkLoadSupliers(IFormFile format)
        {
            try
            {
                List<ComputerSupplier> list = new List<ComputerSupplier>();
                int currentRow = 2;

                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
                {
                    WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            IEnumerable<Cell> cells = row.Elements<Cell>();

                            string suplierSocial = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            string suplierRUC = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            string suplierPhone = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            string suplierEmail = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            string suplierContact = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            string suplierCellPhoneContact = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));

                            var exist = await _context.ComputerSuppliers.FirstOrDefaultAsync(x => x.Name == suplierSocial);

                            if (exist != null)
                                return BadRequest("Fila: " + currentRow + " | El Proveedor " + suplierSocial + " ya se encuentra registrado " + Environment.NewLine);


                            var computerSupplier = new ComputerSupplier
                            {
                                Ruc = suplierRUC,
                                Name = suplierSocial,
                                PhoneNumber = suplierPhone,
                                Email = suplierEmail,
                                ContactName = suplierContact,
                                ContactPhone = suplierCellPhoneContact
                            };

                            list.Add(computerSupplier);
                            currentRow++;
                        }
                    }
                }

                await _context.ComputerSuppliers.AddRangeAsync(list);
                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest("Documento inválido de PROVEEDORES. Por favor valide el formato. | " + e);
            }
        }
    }
}