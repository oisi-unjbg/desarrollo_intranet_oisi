using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ExternalUserViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.CASHIER + "," + ConstantHelpers.ROLES.TREASURY)]
    [Area("Admin")]
    [Route("admin/usuarios-externos")]
    public class ExternalUserController : BaseController
    {
        private readonly IExternalUserService _externalUserService;

        public ExternalUserController(
            IDataTablesService dataTablesService,
            IExternalUserService externalUserService
        ) : base(dataTablesService)
        {
            _externalUserService = externalUserService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Método para obtener el listado de usuarios externos para ser usado en tablas
        /// </summary>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Listado de usuarios externos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetExternalUsers(string search, int documentType, bool publicSector)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _externalUserService.GetExternalUsersDatatable(sentParameters, search, documentType: documentType, onlyPublicSector: publicSector);
            return Ok(result);
        }

        /// <summary>
        /// Método para añadir un usuario externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(ExternalUserViewModel model)
        {
            if (await _externalUserService.IsDniDuplicated(model.DocumentNumber) && model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI)
                return BadRequest("El DNI ingresado ya existe");

            var externalUser = new ExternalUser
            {
                Name = model.Name.ToUpper(),
                Email = model.Email,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                DocumentNumber = model.DocumentNumber,
                DocumentType = model.DocumentType,
                //PaternalSurname = model.PaternalSurname,
                //MaternalSurname = model.MaternalSurname,
            };

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
            {
                externalUser.BusinessName = model.Name.ToUpper();
                externalUser.FullName = model.Name.ToUpper();
                externalUser.IsPublicSector = model.IsPublicSector;
            }
            else
            {
                externalUser.PaternalSurname = string.IsNullOrEmpty(model.PaternalSurname) ? null : model.PaternalSurname.ToUpper();
                externalUser.MaternalSurname = string.IsNullOrEmpty(model.MaternalSurname) ? null : model.MaternalSurname.ToUpper();
                externalUser.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";
                externalUser.IsPublicSector = false;
            }

            await _externalUserService.Insert(externalUser);

            var result = new
            {
                id = externalUser.Id,
                fullName = externalUser.FullName
            };

            return Ok(result);
        }

        /// <summary>
        /// Método para editar un usuario externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos actualizados del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ExternalUserViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            if (await _externalUserService.IsDniDuplicated(model.DocumentNumber, model.Id) && model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI)
                return BadRequest("El DNI ingresado ya existe");

            var externalUser = await _externalUserService.Get(model.Id);
            if (externalUser == null) return BadRequest("No se encontro el usuario extenro");

            externalUser.Name = model.Name.ToUpper();
            externalUser.Email = model.Email;
            externalUser.Address = model.Address;
            externalUser.PhoneNumber = model.PhoneNumber;
            externalUser.DocumentNumber = model.DocumentNumber;
            externalUser.DocumentType = model.DocumentType;

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
            {
                externalUser.PaternalSurname = string.Empty;
                externalUser.MaternalSurname = string.Empty;
                externalUser.BusinessName = model.Name.ToUpper();
                externalUser.FullName = model.Name.ToUpper();
                externalUser.IsPublicSector = model.IsPublicSector;
            }
            else
            {
                externalUser.PaternalSurname = string.IsNullOrEmpty(model.PaternalSurname) ? null : model.PaternalSurname.ToUpper();
                externalUser.MaternalSurname = string.IsNullOrEmpty(model.MaternalSurname) ? null : model.MaternalSurname.ToUpper();
                externalUser.BusinessName = null;
                externalUser.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";
                externalUser.IsPublicSector = false;
            }

            await _externalUserService.Update(externalUser);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un usuario externo
        /// </summary>
        /// <param name="id">Identificador del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteExternalUser(Guid id)
        {
            var externalUser = await _externalUserService.Get(id);
            if (externalUser == null) return BadRequest("No se encontro el usuario extenro");

            var hasAnyUserExternalProcedure = await _externalUserService.HasAnyUserExternalProcedure(externalUser.Id);
            if (hasAnyUserExternalProcedure)
                return BadRequest("El usuario externo presenta información relacionada");

            await _externalUserService.Delete(externalUser);
            return Ok();
        }

        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
        [HttpGet("excel-template")]
        public IActionResult GetUserExcelTemplate()
        {
            string fileName = "plantilla-usuarios-externos.xlsx";
            using (var wb = new XLWorkbook())
            {
                #region Plantilla
                //Agregamos la hoja de plantilla
                wb.Worksheets.Add("Plantilla");
                //Obtenemos la hoja de plantilla para manipularla
                var ws = wb.Worksheet("Plantilla");
                ws.Column(1).Width = 30.0; //Tipo de Documento de Identificación
                ws.Column(2).Width = 25.0; //Documento de Identificación
                ws.Column(3).Width = 35.0; //Nombre
                ws.Column(4).Width = 30.0; //Apellido Paterno
                ws.Column(5).Width = 30.0; //Apellido Materno
                ws.Column(6).Width = 30.0; //Correo electronico
                ws.Column(7).Width = 25.0; //Teléfono
                ws.Column(8).Width = 50.0; //Dirección


                ws.Cell(1, 1).Value = "Instrucciones:";
                ws.Cell(1, 1).Style.Font.FontSize = 12;
                ws.Cell(1, 1).Style.Font.Bold = true;

                ws.Cell(1, 2).Value = "Configurar el formato de las celdas a \"Texto\" ";
                ws.Cell(2, 2).Value = "No dejar espacios al inicio o fin de la información llenada en el excel";
                ws.Cell(3, 2).Value = "En la columna de \"Documento de Identificación\" se validará la longitud de 8 para \"DNI\" y de 11 para \"RUC\" ";
                ws.Cell(4, 2).Value = "En caso de ser un RUC, debera escribir \"-\" en los campos de \"Apellido Paterno\" y \"Apellido Materno\" ";
                ws.Cell(5, 2).Value = "La fila 9 y 10 son ejemplos de llenado y no serán tomadas en consideración. Empiece a llenar los datos desde la fila 11";
                ws.Cell(6, 2).Value = "Si ya existe un usuario externo con el mismo \"Documento de Identificación\" en nuestra base de datos, no se tomará en cuenta ";
                ws.Cell(7, 2).Value = "Se validará que todos los campos hayan sido llenados conformé a las reglas";

                ws.Range($"B1:E1").Merge();
                ws.Range($"B2:E2").Merge();
                ws.Range($"B3:E3").Merge();
                ws.Range($"B4:E4").Merge();
                ws.Range($"B5:E5").Merge();
                ws.Range($"B6:E6").Merge();



                ws.Cell(8, 1).Value = "Tipo de Documento de Identificación (DNI/RUC)";
                ws.Cell(8, 2).Value = "Documento de Identificación";
                ws.Cell(8, 3).Value = "Nombre/Empresa";
                ws.Cell(8, 4).Value = "Apellido Paterno";
                ws.Cell(8, 5).Value = "Apellido Materno";
                ws.Cell(8, 6).Value = "Correo electronico";
                ws.Cell(8, 7).Value = "Teléfono";
                ws.Cell(8, 8).Value = "Dirección";

                ws.Range($"A8:H8").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range($"A8:H8").Style.Border.OutsideBorderColor = XLColor.Black;
                ws.Range($"A8:H8").Style.Font.Bold = true;
                ws.Range($"A8:H8").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range($"A8:H8").Style.Alignment.WrapText = true;


                //Ejemplo de Usuario DNI
                ws.Cell(9, 1).Value = "DNI";
                ws.Cell(9, 2).Value = "84875555";
                ws.Cell(9, 3).Value = "Wilmer";
                ws.Cell(9, 4).Value = "Bracho";
                ws.Cell(9, 5).Value = "Nemenza";
                ws.Cell(9, 6).Value = "84875555@prueba.test";
                ws.Cell(9, 7).Value = "999888777";
                ws.Cell(9, 8).Value = "Jr. San Francisco de Asis 784, Urb Lucyana";
                ws.Range($"A9:H9").Style.Fill.BackgroundColor = XLColor.LightGray;

                //Ejemplo de Empresa DNI
                ws.Cell(10, 1).Value = "RUC";
                ws.Cell(10, 2).Value = "20133334444";
                ws.Cell(10, 3).Value = "La tiendita de Pedro SAC";
                ws.Cell(10, 4).Value = "-";
                ws.Cell(10, 5).Value = "-";
                ws.Cell(10, 6).Value = "20133334444@prueba.test";
                ws.Cell(10, 7).Value = "999888000";
                ws.Cell(10, 8).Value = "Av. Jose Carlos 877, Urb Santa Isabel";
                ws.Range($"A10:H10").Style.Fill.BackgroundColor = XLColor.LightGray;

                #endregion

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
        [HttpPost("subir-excel")]
        public async Task<IActionResult> UploadExternalUsersExcel(IFormFile file)
        {
            var errors = new List<dynamic>();
            var excelData = new List<ExternalUserExcelViewModel>();

            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                int currentRow = 10;

                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(10))
                    {
                        currentRow++;
                        var cells = row.Elements<Cell>();

                        if (cells.Count() < 8)
                        {
                            errors.Add(new
                            {
                                error = $"La fila {currentRow} tiene menos de 8 campos llenos"
                            });
                            continue;
                        }


                        string documentType = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)).Trim().ToUpper();
                        string document = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1)).Trim();
                        string name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        string paternalSurName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                        string maternalSurName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                        string email = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                        string phone = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                        string address = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7));

                        if (!(documentType == "RUC" || documentType == "DNI"))
                        {
                            errors.Add(new
                            {
                                error = $"Debe especificar el tipo de documento como \"RUC\" o \"DNI\" en la fila {currentRow}"
                            });
                            return BadRequest(errors);
                        }

                        if (documentType == "RUC" && document.Length != 11)
                        {
                            errors.Add(new
                            {
                                error = $"El RUC debe tener una longitud de 11 en la fila {currentRow}"
                            });
                            return BadRequest(errors);
                        }


                        if (documentType == "DNI" && document.Length != 8)
                        {
                            errors.Add(new
                            {
                                error = $"El DNI debe tener una longitud de 8 en la fila {currentRow}"
                            });
                            return BadRequest(errors);
                        }


                        excelData.Add(new ExternalUserExcelViewModel
                        {
                            DocumentType = documentType,
                            DocumentNumber = document,
                            Name = name,
                            PaternalSurname = paternalSurName,
                            MaternalSurname = maternalSurName,
                            Email = email,
                            PhoneNumber = phone,
                            Address = address
                        });
                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            //Revisar si existen duplicados de documentos
            var excelDocumentFiltered = excelData.Select(x => x.DocumentNumber).Distinct().ToList();

            if (excelDocumentFiltered.Count != excelData.Count)
            {
                errors.Add(new
                {
                    error = "Revise su excel en busca de \"Documento de Identificación\" duplicados"
                });
                return BadRequest(errors);
            }

            var externalUsersDb = (await _externalUserService.GetAll()).ToList();
            int createdCount = 0;
            for (int i = 0; i < excelData.Count; i++)
            {
                var currentExternalUser = externalUsersDb.Where(x => x.DocumentNumber == excelData[i].DocumentNumber).FirstOrDefault();

                //Si no existe un usuario con este documento
                if (currentExternalUser == null)
                {
                    var externalUser = new ExternalUser
                    {
                        DocumentNumber = excelData[i].DocumentNumber,
                        Name = excelData[i].Name,
                    };

                    if (excelData[i].PhoneNumber != "-") externalUser.PhoneNumber = excelData[i].PhoneNumber;
                    if (excelData[i].Address != "-") externalUser.Address = excelData[i].Address;
                    if (excelData[i].Email != "-") externalUser.Email = excelData[i].Email;

                    if (excelData[i].DocumentType == "RUC")
                    {
                        externalUser.DocumentType = ConstantHelpers.DOCUMENT_TYPES.RUC;
                        externalUser.BusinessName = excelData[i].Name;
                        externalUser.FullName = excelData[i].Name;
                    }
                    else if (excelData[i].DocumentType == "DNI")
                    {
                        externalUser.DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI;
                        externalUser.PaternalSurname = string.Empty;
                        externalUser.MaternalSurname = string.Empty;

                        if (excelData[i].PaternalSurname != "-") externalUser.PaternalSurname = excelData[i].PaternalSurname;
                        if (excelData[i].MaternalSurname != "-") externalUser.MaternalSurname = excelData[i].MaternalSurname;
                        externalUser.FullName = $"{(string.IsNullOrEmpty(externalUser.PaternalSurname) ? "" : $"{externalUser.PaternalSurname} ")}{(string.IsNullOrEmpty(externalUser.MaternalSurname) ? "" : $"{externalUser.MaternalSurname}")} {(string.IsNullOrEmpty(excelData[i].Name) ? "" : $"{excelData[i].Name}")}";
                    }

                    await _externalUserService.Add(externalUser);
                    createdCount++;
                }
            }

            if (createdCount > 0)
            {
                await _externalUserService.SaveChanges();
            }

            return Ok("Se han cargado los registros");
        }
    }
}
