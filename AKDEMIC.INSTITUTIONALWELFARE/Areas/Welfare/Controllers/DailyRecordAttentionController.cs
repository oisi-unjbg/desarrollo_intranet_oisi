using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using System.Linq.Expressions;
using AKDEMIC.ENTITIES.Models.Intranet;
using ClosedXML.Excel;
using System.IO;
using System.Data;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," +
        ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
        ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Welfare")]
    [Route("welfare/registro-diario-de-atenciones")]
    public class DailyRecordAttentionController : BaseController
    {
        public DailyRecordAttentionController(
            AkdemicContext context,
            IDataTablesService dataTablesService
        ) : base(context, dataTablesService)
        {

        }

        /// <summary>
        /// Obtiene la vista inicial del registro diario de atenciones
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene las citas medicas atendidas
        /// </summary>
        /// <param name="searchValue">Texto para filtrar</param>
        /// <returns>Devuelve un objeto con la data las instituciones para mostrar en la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string startSearchDate = null, string endSearchDate = null, Guid? facultyId = null, Guid? careerId = null, Guid? academicDepartmentId = null, int userType = - 1, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            Expression<Func<MedicalAppointment, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.StartTimeMedicalCare);
                    break;
                case "1":
                    orderByPredicate = (x) => x.StartTimeMedicalCare;
                    break;
                case "2":
                    orderByPredicate = (x) => x.User.Type;
                    break;
                case "3":
                    orderByPredicate = ((x) => x.User.FullName);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.User.BirthDate);
                    break;
                case "5":
                    orderByPredicate = ((x) => x.Doctor.FullName);
                    break;
            }

            var query = _context.MedicalAppointments.Where(x => x.Attended && 
                            (x.User.Type == ConstantHelpers.USER_TYPES.STUDENT ||
                             x.User.Type == ConstantHelpers.USER_TYPES.TEACHER ||
                             x.User.Type == ConstantHelpers.USER_TYPES.ADMINISTRATIVE))
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchTrim = searchValue.Trim();
                query = query.Where(x => x.User.FullName.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.PaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.MaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.Name.ToUpper().Contains(searchTrim.ToUpper()));
            }

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToDatetime(startSearchDate);
                query = query.Where(x => x.StartTimeMedicalCare.AddHours(-5).Date >= startDate.Date);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToDatetime(endSearchDate);
                query = query.Where(x => x.StartTimeMedicalCare.AddHours(-5).Date <= endDate.Date);
            }

            if (userType == ConstantHelpers.USER_TYPES.STUDENT)
            {
                query = query.Where(x => x.User.Type == ConstantHelpers.USER_TYPES.STUDENT);

                if (facultyId != null)
                    query = query.Where(x => x.User.Students.Any(y => y.Career.FacultyId == facultyId));

                if (careerId != null)
                    query = query.Where(x => x.User.Students.Any(y => y.CareerId == careerId));
            }
            else if (userType == ConstantHelpers.USER_TYPES.TEACHER)
            {
                query = query.Where(x => x.User.Type == ConstantHelpers.USER_TYPES.TEACHER);

                if (academicDepartmentId != null)
                    query = query.Where(x => x.User.Teachers.Any(y => y.AcademicDepartmentId == academicDepartmentId));
            }
            else if (userType != -1)
            {
                query = query.Where(x => x.User.Type == userType);
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    date = x.StartTimeMedicalCare.ToLocalDateFormat(),
                    hour = x.StartTimeMedicalCare.ToLocalTime().ToString("hh:mm tt") + " - " + x.EndTimeMedicalCare.ToLocalTime().ToString("hh:mm tt"),
                    fullName = x.User.FullName,
                    age = x.User.Age,
                    doctor = x.Doctor.FullName,
                    userType = ConstantHelpers.USER_TYPES.VALUES.ContainsKey(x.User.Type) ?
                        ConstantHelpers.USER_TYPES.VALUES[x.User.Type] : ""
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("reporte-excel/get")]
        public async Task<IActionResult> GetReportExcel(string startSearchDate = null, string endSearchDate = null, Guid? facultyId = null, Guid? careerId = null, Guid? academicDepartmentId = null, int userType = -1, string searchValue = null)
        {
            var query = _context.MedicalAppointments.Where(x => x.Attended &&
                            (x.User.Type == ConstantHelpers.USER_TYPES.STUDENT ||
                             x.User.Type == ConstantHelpers.USER_TYPES.TEACHER ||
                             x.User.Type == ConstantHelpers.USER_TYPES.ADMINISTRATIVE))
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchTrim = searchValue.Trim();
                query = query.Where(x => x.User.FullName.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.PaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.MaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                    x.User.Name.ToUpper().Contains(searchTrim.ToUpper()));
            }

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToDatetime(startSearchDate);
                query = query.Where(x => x.StartTimeMedicalCare.AddHours(-5).Date >= startDate.Date);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToDatetime(endSearchDate);
                query = query.Where(x => x.StartTimeMedicalCare.AddHours(-5).Date <= endDate.Date);
            }

            if (userType == ConstantHelpers.USER_TYPES.STUDENT)
            {
                query = query.Where(x => x.User.Type == ConstantHelpers.USER_TYPES.STUDENT);

                if (facultyId != null)
                    query = query.Where(x => x.User.Students.Any(y => y.Career.FacultyId == facultyId));

                if (careerId != null)
                    query = query.Where(x => x.User.Students.Any(y => y.CareerId == careerId));
            }
            else if (userType == ConstantHelpers.USER_TYPES.TEACHER)
            {
                query = query.Where(x => x.User.Type == ConstantHelpers.USER_TYPES.TEACHER);

                if (academicDepartmentId != null)
                    query = query.Where(x => x.User.Teachers.Any(y => y.AcademicDepartmentId == academicDepartmentId));
            }
            else if (userType != -1)
            {
                query = query.Where(x => x.User.Type == userType);
            }

            var data = await query
                .Select(x => new
                {
                    date = x.StartTimeMedicalCare.ToLocalDateFormat(),
                    hour = x.StartTimeMedicalCare.ToLocalTime().ToString("hh:mm tt") + " - " + x.EndTimeMedicalCare.ToLocalTime().ToString("hh:mm tt"),
                    fullName = x.User.FullName,
                    age = x.User.Age,
                    doctor = x.Doctor.FullName,
                    userType = ConstantHelpers.USER_TYPES.VALUES.ContainsKey(x.User.Type) ?
                        ConstantHelpers.USER_TYPES.VALUES[x.User.Type] : ""
                })
                .ToListAsync();


            var dt = new DataTable
            {
                TableName = "Reporte de Citas Atendidas"
            };

            dt.Columns.Add("Fecha");
            dt.Columns.Add("Horario");
            dt.Columns.Add("Tipo de Usuario");
            dt.Columns.Add("Paciente");
            dt.Columns.Add("Edad");
            dt.Columns.Add("Responsable");

            foreach (var item in data)
            {
                dt.Rows.Add(item.date, item.hour, item.userType, item.fullName, item.age, item.doctor);
            }


            dt.AcceptChanges();

            var fileName = $"ReporteDeCitasAtendidas.xlsx";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
