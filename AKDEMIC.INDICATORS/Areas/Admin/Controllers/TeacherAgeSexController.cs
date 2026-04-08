using System.Threading.Tasks;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Services;
using System.Data;
using ClosedXML.Excel;
using System.IO;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/profesor-edad-sexo")]
    public class TeacherAgeSexController : BaseController
    {
        private readonly ITeacherService _teacherService;

        public TeacherAgeSexController(
            ITeacherService teacherService,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _teacherService = teacherService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetTeachers(int? ageRange = null, int? sex = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeacherDatatableByAgeSex(sentParameters,ageRange,sex, searchValue);
            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetReportExcel(int? ageRange = null, int? sex = null)
        {
            var dt = new DataTable();

            var data = await _teacherService.GetAllTeacherBySexAge(ageRange, sex);

            dt.TableName = "Reporte-Docentes";

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Sexo");
            dt.Columns.Add("Fecha de Nacimiento");
            dt.Columns.Add("Edad");

            foreach (var item in data)
            {
                dt.Rows.Add(item.UserName, item.FullName, item.Email, item.Dni, item.Sex, item.BirthDate , item.Age);
            }
            dt.AcceptChanges();
            string fileName = "reporte-docentes-edad-sexo.xlsx";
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

        [HttpGet("grafico1")]
        public async Task<IActionResult> Graph1()
        {
            var result = await _teacherService.CountByAgeRangeAndSex();
            return Ok(result);
        }

        [HttpGet("grafico2")]
        public async Task<IActionResult> Graph2(int? ageRange)
        {
            var result = await _teacherService.CountByAgeRangeAndSex(ageRange);
            return Ok(result);
        }

        [HttpGet("grafico3")]
        public async Task<IActionResult> Graph3(int? sex)
        {
            var result = await _teacherService.CountByAgeRangeAndSex(null, sex);
            return Ok(result);
        }
    }
}