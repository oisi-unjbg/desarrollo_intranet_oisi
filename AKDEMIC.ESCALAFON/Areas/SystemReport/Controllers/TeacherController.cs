using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/docentes")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class TeacherController : BaseController
    {
        private readonly ITeacherService _teacherService;

        public TeacherController(
            IDataTablesService dataTablesService,
            IUserService userService,
            ITeacherService teacherService
        ) : base(dataTablesService, userService)
        {
            _teacherService = teacherService;
        }
        /// <summary>
        /// Obtiene la vista inicial de los reportes de docente
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de docentes por filtros
        /// </summary>
        /// <param name="academicDepartmentId">Identificador de departamento academico</param>
        /// <param name="conditionId">Identificador de codicion</param>
        /// <param name="dedicationId">Identificador de dedicacion</param>
        /// <param name="categoryId">Identificador de categoria</param>
        /// <param name="capPositionId">Identificador de Posicion CAP</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetTeachers(Guid? academicDepartmentId = null, Guid? conditionId = null, Guid? dedicationId = null, Guid? categoryId = null, Guid? capPositionId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetAllEscalafonReportDatatable(sentParameters, academicDepartmentId, conditionId, dedicationId, categoryId, capPositionId);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista inicial para el reporte de docentes destituidos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("destitucion")]
        public IActionResult DismissalTeacher() => View();

        /// <summary>
        /// Obtiene una lista de destituciones con docentes
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("destitucion-get")]
        public async Task<IActionResult> GetDismissalTeacherDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetDismissalTeacherDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de docentes por edad
        /// </summary>
        /// <returns></returns>
        [HttpGet("por-edad")]
        public IActionResult TeacherByAge() => View();

        /// <summary>
        /// obtiene una tabla de docentes por edad segun filtros
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="minAge">Edad minima</param>
        /// <param name="maxAge">Edad maxima</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("por-edad/datatable/get")]
        public async Task<IActionResult> TeacherByAgeDatatable(string searchValue, int minAge, int maxAge)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeacherByAgeRange(sentParameters, searchValue, minAge,maxAge);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de docentes por estudios
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("por-estudios")]
        public IActionResult TeacherStudies() => View();

        /// <summary>
        /// Obtiene una lista de docentes por estudios segun filtros
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="expeditionDate">Fecha de expedición</param>
        /// <param name="studylevel">Nivel de estudio</param>
        /// <param name="countryId">Identificador de Pais</param>
        /// <param name="institutionId">Identificador de Institucion</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("por-estudios/datatable/get")]
        public async Task<IActionResult> TeacherStudiesDatatable(string searchValue, string expeditionDate, int? studylevel = 0, Guid? countryId = null, Guid? institutionId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetStudiesByStudyLevelDatatable(sentParameters, searchValue, studylevel, null , expeditionDate, countryId, institutionId);
            return Ok(result);
        }

        /// <summary>
        /// Reporte excel de docentes por estudios
        /// </summary>
        /// <param name="studylevel">Nivel de estudio</param>
        /// <returns>Retorna un reporte excel</returns>
        [HttpGet("por-estudios/reporte-excel")]
        public async Task<IActionResult> GetStudiesReportExcel(int? studylevel = 0)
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
