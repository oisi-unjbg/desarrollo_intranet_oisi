using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/postulaciones")]
    public class PostulationsController : BaseController
    {
        private readonly IPostulantService _postulantService;

        public PostulationsController(IPostulantService postulantService) : base()
        {
            _postulantService = postulantService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetGraph1(Guid? facultyId, Guid? careerId, Guid? termId)
        {
            var result = await _postulantService.GetAllByFacultyAndCareerAndTerm(facultyId, careerId, termId);
            return Ok(new {data = result});
        }

        [HttpGet("descargar/get")]
        public async Task GetExcel(Guid? facultyId, Guid? careerId, Guid? termId)
        {
            using (var mem = new MemoryStream())
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Registro de Postulaciones");
                    worksheet.Cell("A1").Value = "Nombre";
                    worksheet.Cell("B1").Value = "Apellido Paterno";
                    worksheet.Cell("C1").Value = "Apellido Materno";
                    worksheet.Cell("D1").Value = "DNI";
                    worksheet.Cell("E1").Value = "Escuela Profesional";
                    worksheet.Cell("F1").Value = "Facultad";
                    worksheet.Cell("G1").Value = "Fecha de Nacimiento";
                    worksheet.Cell("H1").Value = "Sexo";
                    worksheet.Cell("I1").Value = "Tipo de Admisión";
                    worksheet.Cell("J1").Value = "Departamento";
                    worksheet.Cell("K1").Value = "Provincia";
                    worksheet.Cell("L1").Value = "Distrito";
                    worksheet.Cell("M1").Value = "Periodo Académico";
                    worksheet.Cell("N1").Value = "Aprobado";

                    worksheet.Row(1).Style.Font.Bold = true;

                    var list = await _postulantService.GetReportByFacultyAndCareerAndTerm(facultyId, careerId, termId);
                    var counter = 2;
                    list.ToList().ForEach(p =>
                    {
                        worksheet.Cell($"A{counter}").Value = p.Name;
                        worksheet.Cell($"B{counter}").Value = p.PaternalSurname;
                        worksheet.Cell($"C{counter}").Value = p.MaternalSurname;
                        worksheet.Cell($"D{counter}").Value = p.Document;
                        worksheet.Cell($"E{counter}").Value = p.Career.Name;
                        worksheet.Cell($"F{counter}").Value = p.Career.Faculty.Name;
                        worksheet.Cell($"G{counter}").Value = p.BirthDate.ToLocalDateFormat();
                        worksheet.Cell($"H{counter}").Value = ConstantHelpers.SEX.VALUES[p.Sex];
                        worksheet.Cell($"I{counter}").Value = p.AdmissionType.Name;
                        worksheet.Cell($"J{counter}").Value = p.BirthDepartment.Name;
                        worksheet.Cell($"K{counter}").Value = p.BirthProvince.Name;
                        worksheet.Cell($"L{counter}").Value = p.BirthDistrict.Name;
                        worksheet.Cell($"M{counter}").Value = p.ApplicationTerm.Term.Name;
                        worksheet.Cell($"N{counter}").Value = p.Accepted ? "Sí" : "No";
                        ++counter;
                    });

                    worksheet.Columns(1, 14).AdjustToContents();
                    workbook.SaveAs(mem);
                }

                // Download file                
                const string text = "attachment;filename=\"Registro de Postulaciones.xlsx\"";
                Response.Headers["Content-Disposition"] = text;
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}