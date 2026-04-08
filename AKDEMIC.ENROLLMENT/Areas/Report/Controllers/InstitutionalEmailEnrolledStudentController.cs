// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.InstitutionalEmailEnrolledStudentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Report")]
    [Route("reporte/matriculados-sin-correo-institucional")]
    public class InstitutionalEmailEnrolledStudentController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        private readonly IStudentService _studentService;
        private readonly IStudentObservationService _studentObservationService;

        public InstitutionalEmailEnrolledStudentController(
            IUserService userService,
            IStudentService studentService,
            IStudentObservationService studentObservationService,
            IDataTablesService dataTablesService,
            ITermService termService,
            UserManager<ApplicationUser> userManager,
            IStudentSectionService studentSectionService
        ) : base(dataTablesService, userManager, termService, userService)
        {
            _studentObservationService = studentObservationService;
            _studentService = studentService;
            _studentSectionService = studentSectionService;
        }

        /// <summary>
        /// Retorna la vista inicial del reporte de estudiantes matriculados sin correo institucional
        /// </summary>
        /// <returns>Vista del reporte de estudiantes matriculados sin correo</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Importa los correos institucionales y contraseñas de activacion, de los alumnos que estan en el excel
        /// Con el formato del Template
        /// Usuario | InstitutionalEmail | InstitutionalEmailPassword
        /// </summary>
        /// <param name="file">Archivo excel</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("excel/importar")]
        public async Task<IActionResult> ImportInstitutionalEmailStudent(IFormFile file)
        {
            var currentUser = _userManager.GetUserId(User);
            var errors = new List<dynamic>();
            var studenntsInstitutionalEmail = new List<InstitutionalEmailStudentViewModel>();
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                var currentRow = 2;
                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;
                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        try
                        {
                            var cells = row.Elements<Cell>();
                            var username = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            var email = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            //Contraseña inicial de activacion del correo
                            var password = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            studenntsInstitutionalEmail.Add(new InstitutionalEmailStudentViewModel
                            {
                                UserName = username,
                                InstitutionalEmail = email,
                                InstitutionalEmailPassword = password
                            });
                            currentRow++;
                        }
                        catch (Exception)
                        {
                            errors.Add(new
                            {
                                error = $"ERROR EN Fila : {currentRow}"
                            });
                            currentRow++;
                            continue;
                        }
                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            //no deberian existir usuarios repetidos
            var excelGroupedData = studenntsInstitutionalEmail
                .GroupBy(x => x.UserName)
                .Select(x => new
                {
                    UserName = x.Key,
                    Count = x.Count()
                })
                .ToList();

            var userDuplicated = excelGroupedData.Where(x => x.Count > 1).ToList();

            for (int i = 0; i < userDuplicated.Count; i++)
            {
                errors.Add(new
                {
                    error = $"Usuario:{userDuplicated[i].UserName}|Repetido:{userDuplicated.Count} veces en el excel"
                });
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            var studentsDb = await _studentService.GetAllWithUser();
            var studentObservationsDb = await _studentObservationService.GetAllByType(ConstantHelpers.OBSERVATION_TYPES.EMAIL_INSTITUTIONAL);

            int dataChanged = 0;
            //Logica para insertar
            for (int i = 0; i < studenntsInstitutionalEmail.Count; i++)
            {
                var currentStudent = studentsDb.Where(x => x.User.UserName == studenntsInstitutionalEmail[i].UserName).FirstOrDefault();

                //Si existe el estudiante
                if (currentStudent != null)
                {
                    currentStudent.User.Email = studenntsInstitutionalEmail[i].InstitutionalEmail;
                    currentStudent.User.NormalizedEmail = (studenntsInstitutionalEmail[i].InstitutionalEmail).ToUpper();

                    var currentStudentObservation = studentObservationsDb.Where(x => x.StudentId == currentStudent.Id).FirstOrDefault();

                    //Si existe la observacion con la clave inicial, la editamos
                    if (currentStudentObservation != null)
                    {
                        currentStudentObservation.UserId = currentUser;
                        currentStudentObservation.Observation = studenntsInstitutionalEmail[i].InstitutionalEmailPassword;
                    }
                    else
                    {
                        var term = await _termService.GetActiveTerm();
                        //Si no creamos una nueva
                        var studentObservation = new StudentObservation
                        {
                            StudentId = currentStudent.Id,
                            UserId = currentUser,
                            Observation = studenntsInstitutionalEmail[i].InstitutionalEmailPassword,
                            Type = ConstantHelpers.OBSERVATION_TYPES.EMAIL_INSTITUTIONAL,
                            TermId = term != null ? term.Id : (Guid?)null
                        };
                        await _studentObservationService.Add(studentObservation);
                    }
                    dataChanged++;
                }
                else
                {
                    //Estudiante no encontrado
                }
            }

            if (dataChanged > 0)
            {
                await _studentObservationService.SaveChanges();
            }

            return Ok();
        }

        /// <summary>
        /// Descarga un archivo excel que sirve de template para la subida de correos institucionales
        /// </summary>
        /// <returns>Template en formato Excel</returns>
        [HttpGet("excel/template/get")]
        public IActionResult GetStudentsEnrolledWithOutInstitutionalEmailTemplate()
        {


            var tableName = "estudiantes";

            string fileName = $"SubirCorreoInstitucional.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(tableName);

                var ws = wb.Worksheet(tableName);

                ws.Column(1).Cell(1).Value = "Usuario";
                ws.Column(1).Cell(1).Style.Font.Bold = true;
                ws.Column(1).Cell(1).DataType = XLDataType.Text;
                ws.Column(1).Width = 20;

                ws.Column(2).Cell(1).Value = "CorreoInstitucional";
                ws.Column(2).Cell(1).Style.Font.Bold = true;
                ws.Column(2).Cell(1).DataType = XLDataType.Text;
                ws.Column(2).Width = 45;

                ws.Column(3).Cell(1).Value = "ContraseñaCorreo";
                ws.Column(3).Cell(1).Style.Font.Bold = true;
                ws.Column(3).Cell(1).DataType = XLDataType.Text;
                ws.Column(3).Width = 30;
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Exporta un archivo excel que contiene la lista de alumnos que no tienen correo institucional 
        /// y estan matriculados en el periodo especificado
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("excel/exportar")]
        public async Task<IActionResult> GetStudentsEnrolledWithOutInstitutionalEmail(Guid termId)
        {
            var term = await _termService.Get(termId);

            if (term == null)
                return BadRequest("Periodo no existe");

            var dt = new DataTable();
            var data = await _studentSectionService.GetEnrolledStudentWithOutInstitutionalEmailData(termId);

            dt.TableName = "estudiantes";

            dt.Columns.Add("Codigo");
            dt.Columns.Add("Paterno");
            dt.Columns.Add("Materno");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Escuela Profesional");

            foreach (var item in data)
            {
                dt.Rows.Add(item.UserName, item.PaternalSurname, item.MaternalSurname, item.Name, item.DNI, item.Career);
            }
            dt.AcceptChanges();

            string fileName = $"reporte.xlsx";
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

        [HttpGet("buscar-correo")]
        public async Task<IActionResult> SearchInstitutionalEmail(string search)
        {
            var data = await _userService.SearchByEmail(search);
            return PartialView(data);
        }
    }
}
