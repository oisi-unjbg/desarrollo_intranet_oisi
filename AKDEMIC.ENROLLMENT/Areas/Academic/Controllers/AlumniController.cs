using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN+","+ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Academic")]
    [Route("academico/egresados")]
    public class AlumniController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly ICareerService _careerService;
        public AlumniController( UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IStudentService studentService, ICareerService careerService) : base( userManager, dataTablesService)
        {
            _studentService = studentService;
            _careerService = careerService;
        }
        /// <summary>
        /// Vista inicial del reporte de egresados
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes egresados filtrados según parámetros del usuario
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Listado de estudiantes filtrado</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid faculty, Guid career, string search)
        {
            var sentParameter = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsAcademicHistoryDatatable(sentParameter, User, faculty, career, search);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte Excel de estudiantes egresados
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Documento Excel de egresados</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> Excel(Guid faculty, Guid career, string search)
        {
            var students = await _studentService.GetStudentToExcelAlumni(faculty, career, User);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Nota");

            foreach (var item in students)
            {
                dt.Rows.Add(item.Faculty, item.Career, item.Code, item.Name, item.Grade);
            }

            dt.AcceptChanges();

            string fileName = "Egresados.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
