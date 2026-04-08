using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;


namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{

    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.INTRANET_ADMIN + "," + 
        ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
        ConstantHelpers.ROLES.ADMIN_SOCIAL_WORKER + "," +
        ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Admin")]
    [Route("admin/reporte_alumnos_datos_personales")]
    public class ReportStudentPersonalDateController : BaseController
    {
        private readonly ISelect2Service _select2Service;
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;

        public ReportStudentPersonalDateController(
                         IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IStudentService studentService)
        {
            _select2Service = select2Service;
            _dataTablesService = dataTablesService;
            _studentService = studentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los datos personales del alumno
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la informacion personale del estudiante segun los filtros 
        /// </summary>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <param name="departmentId">Identificador de Departamento</param>
        /// <param name="provinceId">Identificador de Provincia</param>
        /// <param name="districtId">Identificador de Distrito</param>
        /// <param name="sex">Indicador del sexo</param>
        /// <param name="schoolType">Indicador del tipo de escuela</param>
        /// <param name="universityPreparation">Indicador de la preparacion Universitaria</param>
        /// <param name="admissionTypeId">Identificador del tipo de Admision</param>
        /// <param name="startAge">Año de inicio</param>
        /// <param name="endAge">Año de fin</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("datatable-get")]
        public async Task<IActionResult> GetReportPersonalInformation(Guid? careerId = null, Guid? departmentId = null, Guid? provinceId = null, Guid? districtId = null, int? sex = null, int? schoolType = null, int? universityPreparation = null, Guid? admissionTypeId = null, int? startAge = null, int? endAge = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetReportPersonalInformation(parameters, careerId, departmentId, provinceId, districtId, sex, schoolType, universityPreparation, admissionTypeId, startAge, endAge);
            return Ok(result);
        }


        /// <summary>
        /// Obtiene el reporte de los datos de los estudiantes
        /// </summary>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <param name="departmentId">Identificador de Departamento</param>
        /// <param name="provinceId">Identificador de Provincia</param>
        /// <param name="districtId">Identificador de Distrito</param>
        /// <param name="sex">Indicador del sexo</param>
        /// <param name="schoolType">Indicador del tipo de escuela</param>
        /// <param name="universityPreparation">Indicador de la preparacion Universitaria</param>
        /// <param name="admissionTypeId">Identificador del tipo de Admision</param>
        /// <param name="startAge">Año de inicio</param>
        /// <param name="endAge">Año de fin</param>
        /// <returns>Retorna un reporte en formato excel</returns>
        [HttpGet("excel")]
        public async Task<IActionResult> GetExcel(Guid? careerId = null, Guid? departmentId = null, Guid? provinceId = null, Guid? districtId = null, int? sex = null, int? schoolType = null, int? universityPreparation = null, Guid? admissionTypeId = null, int? startAge = null, int? endAge = null)
        {

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");
                try
                {
                    await _studentService.DownloadExcelStudentInformationData(worksheet, careerId, departmentId, provinceId, districtId, sex, schoolType, universityPreparation, admissionTypeId, startAge, endAge);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";


                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "reporte_datos_estudiantes.xlsx");
                }
            }
        }


        /// <summary>
        /// Obtiene el reporte de los datos familiares del estudiante
        /// </summary>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <param name="departmentId">Identificador de Departamento</param>
        /// <param name="provinceId">Identificador de Provincia</param>
        /// <param name="districtId">Identificador de Distrito</param>
        /// <param name="sex">Indicador del sexo</param>
        /// <param name="schoolType">Indicador del tipo de escuela</param>
        /// <param name="universityPreparation">Indicador de la preparacion Universitaria</param>
        /// <param name="admissionTypeId">Identificador del tipo de Admision</param>
        /// <param name="startAge">Año de inicio</param>
        /// <param name="endAge">Año de fin</param>
        /// <returns>Retorna un reporte en formato excel</returns>
        [HttpGet("excel-datos-familia")]
        public async Task<IActionResult> GetExcelFamilyInformation(Guid? careerId = null, Guid? departmentId = null, Guid? provinceId = null, Guid? districtId = null, int? sex = null, int? schoolType = null, int? universityPreparation = null, Guid? admissionTypeId = null, int? startAge = null, int? endAge = null)
        {

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");
                try
                {
                    await _studentService.DownloadExcelStudentFamilyInformationData(worksheet, careerId, departmentId, provinceId, districtId, sex, schoolType, universityPreparation, admissionTypeId, startAge, endAge);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed().SetAutoFilter();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";


                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "reporte_datos_estudiantes_familia.xlsx");
                }
            }
        }
    }
}
