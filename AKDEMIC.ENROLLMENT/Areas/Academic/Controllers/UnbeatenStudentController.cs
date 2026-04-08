using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Academic")]
    [Route("academico/alumnos-invictos")]
    public class UnbeatenStudentController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly ICareerService _careerService;
        public UnbeatenStudentController( UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService, ICareerService careerService,
            IStudentService studentService) : base(userManager, dataTablesService) {
            _studentService = studentService;
            _careerService = careerService;
        }
        /// <summary>
        /// Vista inicial del reporte de estudiantes invictos
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes invictos según los filtros del usuario
        /// </summary>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Lista de estudiantes invictos filtrada</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid faculty, Guid career, string search)
        {

            var sentParameter = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);

            var result = await _studentService.GetStudentsUnbeatenDatatable(sentParameter, User, userId, faculty, career, search);

            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte Excel de estudiantes invictos según los filtros indicados
        /// </summary>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Documento Excel de estudiantes</returns>
        [HttpGet("excel")]
        public async Task<IActionResult> Excel(Guid faculty, Guid career, string search)
        {
            var students = await _studentService.GetStudentToExcelUnbeaten(faculty, career, User);

            var dt = new DataTable
            {
                TableName = "Generación de data"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Ciclo");

            foreach (var item in students)
            {
                dt.Rows.Add(item.Code, item.Name, item.Career, item.Faculty, item.AcademicYear);
            }

            dt.AcceptChanges();

            string fileName = "estudiantes invictos.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
