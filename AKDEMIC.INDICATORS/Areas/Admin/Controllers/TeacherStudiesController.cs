using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/docentes-estudios")]
    public class TeacherStudiesController : BaseController
    {
        private readonly ITeacherService _teacherService;

        public TeacherStudiesController(
            IDataTablesService dataTablesService,
            ITeacherService teacherService
        ) : base(dataTablesService)
        {
            _teacherService = teacherService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetTeacherStudiesDatatable(string searchValue, int? studylevel = 0)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetStudiesByStudyLevelDatatable(sentParameters, searchValue, studylevel);
            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetReportExcel(int? studylevel = 0)
        {
            var dt = new DataTable();

            int study = 0;

            if (studylevel.HasValue) study = studylevel.Value;

            var studyLevel = ConstantHelpers.STUDIES_LEVEL.VALUES.ContainsKey(study) ?
                            ConstantHelpers.STUDIES_LEVEL.VALUES[study] : "-";

            var data = await _teacherService.GetAllUserGenericStudies(studylevel);

            dt.TableName = $"Reporte-{studyLevel.ToUpper()}";

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Especialidad");
            dt.Columns.Add("Institución");
            dt.Columns.Add("Tipo de Institución");

            foreach (var item in data)
            {
                dt.Rows.Add(item.UserName, item.FullName, item.Email, item.Specialty, item.Institution, item.InstitutionType);
            }
            dt.AcceptChanges();
            string fileName = $"reporte-{studyLevel.ToUpper()}.xlsx";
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