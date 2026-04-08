
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.UploadStudentExperiencesViewModels.UploadStudentExperienceViewModel;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/subida-de-experiencias-laborales")]
    public class UploadStudentExperiencesController : BaseController
    {
        private readonly AkdemicContext _context;

        public UploadStudentExperiencesController(AkdemicContext context)
        {
            _context = context;
        }
        /// <summary>
        /// Obtiene la vista inicial para cargar experiencias laborales
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Actuaiza la experiencias laborales de estudiantes mediante un archivo excel
        /// </summary>
        /// <param name="file">Archivo Excel</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cargar")]
        public async Task<ActionResult> LoadArchive(IFormFile file)
        {
            var studenExperiencesUpdate = new List<StudentExperience>();
            //var errors = new List<UInt32>();
            var errors = new List<UploadStudentExperienceErrors>();
            var countRows = 0;
            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(4))
                        {
                            var rowIndex = row.RowIndex;

                            var cells = row.Elements<Cell>();
                            if (cells.Count() != 7)
                            {
                                continue;
                            }                           
                            else
                            {
                                if (cells.Count() <= 7)
                                {
                                    var isError = false;
                                    for (int i = 0; i <= 5; i++)
                                    {
                                        var valueCell = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(i));
                                        if (String.IsNullOrEmpty(valueCell))
                                        {
                                            errors.Add(new UploadStudentExperienceErrors
                                            {
                                                CareerName = "No se encontró datos",
                                                FullName = "No se encontró datos",
                                                UserName = "No se encontró datos",
                                                Error = $"Revisar celdas de la fila que son obligatorias(*)",
                                                IndexRow = rowIndex.ToString()
                                            });
                                            isError = true;
                                            break;
                                        }

                                    }
                                    if (isError)
                                    {
                                        continue;
                                    }
                                }

                                var isPublic = false;
                                DateTime? endDate = null;
                                var username = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)).Trim();
                                var student = await _context.Students.Include(x => x.Career).Include(x => x.User).Where(x => x.User.UserName == username).FirstOrDefaultAsync();

                                if (student is null)
                                {
                                    errors.Add(new UploadStudentExperienceErrors
                                    {
                                        CareerName = "No se encontró datos",
                                        FullName = "No se encontró datos",
                                        UserName = "No se encontró datos",
                                        Error = $"No se pudo encontrar al estudiante con código {username}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }
                                var companyName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1)).Trim();
                                var position = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)).Trim();
                                var area = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)).Trim();
                                var sector = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)).Trim();

                                if (!String.IsNullOrEmpty(sector))
                                {
                                    if (sector.ToLower() == "si" || sector.ToLower() == "sí")
                                    {
                                        isPublic = true;
                                    }
                                    else if (sector.ToLower() == "no")
                                    {
                                        isPublic = false;
                                    }
                                    else
                                    {
                                        errors.Add(new UploadStudentExperienceErrors
                                        {
                                            CareerName = student.Career.Name,
                                            FullName = student.User.FullName,
                                            UserName = student.User.UserName,
                                            Error = $"Revisar los valores predeterminados de la celda para la columna 'Sector Público'",
                                            IndexRow = rowIndex.ToString()
                                        });
                                        continue;
                                    }
                                }
                                var starDateValue = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                                var startDate = DateTime.ParseExact(starDateValue, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                var endDateValidate = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                                if (endDateValidate != null)
                                {
                                    var dateEndPrev = DateTime.ParseExact(endDateValidate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    if (startDate.Date > DateTime.UtcNow.Date)
                                    {
                                        errors.Add(new UploadStudentExperienceErrors
                                        {
                                            CareerName = student.Career.Name,
                                            FullName = student.User.FullName,
                                            UserName = student.User.UserName,
                                            Error = $"La fecha de inicio no puede sobrepasar el día actual",
                                            IndexRow = rowIndex.ToString()
                                        });
                                        continue;
                                    }
                                    if (startDate.Date > dateEndPrev.Date)
                                    {
                                        errors.Add(new UploadStudentExperienceErrors
                                        {
                                            CareerName = student.Career.Name,
                                            FullName = student.User.FullName,
                                            UserName = student.User.UserName,
                                            Error = $"La fecha de inicio no puede sobrepasar la fecha final de la experiencia laboral",
                                            IndexRow = rowIndex.ToString()
                                        });
                                        continue;
                                    }
                                    var dateEndShort = dateEndPrev.ToShortDateString();
                                    endDate = ConvertHelpers.DatepickerToUtcDateTime(dateEndShort);

                                }

                                var studentExperienceModel = new StudentExperience();

                                studentExperienceModel.CompanyName = companyName;
                                studentExperienceModel.StudentId = student.Id;
                                studentExperienceModel.Position = position;
                                studentExperienceModel.Area = area;
                                studentExperienceModel.StartDate = ConvertHelpers.DatepickerToUtcDateTime(startDate.ToShortDateString());
                                studentExperienceModel.IsPrivate = isPublic;
                                studentExperienceModel.EndDate = endDate;
                                studentExperienceModel.CurrentWork = endDateValidate == null ? true : false;
                                studentExperienceModel.Description = "";
                                await _context.StudentExperiences.AddRangeAsync(studentExperienceModel);
                                countRows++;
                            }
                        }
                    }
                    await _context.SaveChangesAsync();
                    var result = new UploadStudentExperienceTemplate();
                    result.ErrorList = errors;
                    result.UploadRows = countRows;
                    return Ok(result);
                }

            }
            catch (Exception e)
            {
                return BadRequest("Por favor valide el formato.");
            }

        }
    }
}
