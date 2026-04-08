// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Report.ViewModels.StatisticalReportViewModels;
using AKDEMIC.REPOSITORY.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Report.Controllers
{
    [Authorize]
    [Area("Report")]
    [Route("reportes/estadistica-anual")]
    public class StatisticalReportController : Controller
    {
        private readonly AkdemicContext _context;

        public StatisticalReportController(
            AkdemicContext context
            )
        {
            _context = context;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> ReportByYear(int year, Guid? dependencyId)
        {
            var userProcedureQuery = _context.UserProcedures.Where(x => x.CreatedAt.HasValue && x.CreatedAt.Value.Year == year);

            if (dependencyId.HasValue)
            {
                userProcedureQuery = userProcedureQuery.Where(x => x.DependencyId == dependencyId);
            }

            var userProcedures = await userProcedureQuery
                .Select(x => new
                {
                    x.Status,
                    createdAt = x.CreatedAt.ToDefaultTimeZone()
                })
                .ToListAsync();


            var userInternalprocedureQuery = _context.UserInternalProcedures.Where(x => x.CreatedAt.HasValue && x.CreatedAt.Value.Year == year);

            if (dependencyId.HasValue)
            {
                userInternalprocedureQuery = userInternalprocedureQuery.Where(x => x.DependencyId == dependencyId);
            }

            var userInternalProcedures = await userInternalprocedureQuery
                .Select(x => new
                {
                    x.Status,
                    createdAt = x.CreatedAt.ToDefaultTimeZone()
                })
                .ToListAsync();


            var result = new ReportViewModel
            {
                Year = year,
                Months = new List<ReportByMonthViewModel>()
            };


            for (int i = 1; i <= 12; i++)
            {
                result.Months.Add(new ReportByMonthViewModel
                {
                    Month = i,

                    TupaInProgress = userProcedures.Where(x => x.createdAt.Value.Month == i && x.Status != ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED).Count(),
                    TupaFinished = userProcedures.Where(x => x.createdAt.Value.Month == i && x.Status == ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED).Count(),

                    ProcedureFinished = userInternalProcedures.Where(x => x.createdAt.Value.Month == i && x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED).Count(),
                    ProcedureInProgress = userInternalProcedures.Where(x => x.createdAt.Value.Month == i && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED).Count()
                });
            }

            result.Finished = result.Months.Sum(x => x.TupaFinished + x.ProcedureFinished);
            result.InProgress = result.Months.Sum(x => x.ProcedureInProgress + x.TupaInProgress);
            result.Total = result.Months.Sum(x => x.ProcedureFinished + x.ProcedureInProgress + x.TupaInProgress + x.TupaFinished);

            return PartialView("Partials/_Report", result);
        }

        [HttpGet("excel")]
        public async Task<IActionResult> ReportByYearExcel(int year, Guid? dependencyId)
        {
            var userProcedureQuery = _context.UserProcedures.Where(x => x.CreatedAt.HasValue && x.CreatedAt.Value.Year == year);

            if (dependencyId.HasValue)
            {
                userProcedureQuery = userProcedureQuery.Where(x => x.DependencyId == dependencyId);
            }

            var userProcedures = await userProcedureQuery
                .Select(x => new
                {
                    x.Status,
                    createdAt = x.CreatedAt.ToDefaultTimeZone()
                })
                .ToListAsync();


            var userInternalprocedureQuery = _context.UserInternalProcedures.Where(x => x.CreatedAt.HasValue && x.CreatedAt.Value.Year == year);

            if (dependencyId.HasValue)
            {
                userInternalprocedureQuery = userInternalprocedureQuery.Where(x => x.DependencyId == dependencyId);
            }

            var userInternalProcedures = await userInternalprocedureQuery
                .Select(x => new
                {
                    x.Status,
                    createdAt = x.CreatedAt.ToDefaultTimeZone()
                })
                .ToListAsync();


            var result = new ReportViewModel
            {
                Year = year,
                Months = new List<ReportByMonthViewModel>()
            };


            for (int i = 1; i <= 12; i++)
            {
                result.Months.Add(new ReportByMonthViewModel
                {
                    Month = i,

                    TupaInProgress = userProcedures.Where(x => x.createdAt.Value.Month == i && x.Status != ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED).Count(),
                    TupaFinished = userProcedures.Where(x => x.createdAt.Value.Month == i && x.Status == ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED).Count(),

                    ProcedureFinished = userInternalProcedures.Where(x => x.createdAt.Value.Month == i && x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED).Count(),
                    ProcedureInProgress = userInternalProcedures.Where(x => x.createdAt.Value.Month == i && x.Status != ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.FINALIZED).Count()
                });
            }

            result.Finished = result.Months.Sum(x => x.TupaFinished + x.ProcedureFinished);
            result.InProgress = result.Months.Sum(x => x.ProcedureInProgress + x.TupaInProgress);
            result.Total = result.Months.Sum(x => x.ProcedureFinished + x.ProcedureInProgress + x.TupaInProgress + x.TupaFinished);

            var dt = new DataTable
            {
                TableName = "Estudiantes Condicionados"
            };

            dt.Columns.Add("Nombre");

            for (int i = 1; i <= 12; i++)
            {
                dt.Columns.Add(ConstantHelpers.MONTHS.VALUES[i]);
            }

            dt.Rows.Add(
                "EXPEDIENTES TUPA FINALIZADOS",
                result.Months.Where(x => x.Month == 1).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 2).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 3).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 4).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 5).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 6).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 7).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 8).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 9).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 10).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 11).Select(x => x.TupaFinished).FirstOrDefault(),
                result.Months.Where(x => x.Month == 12).Select(x => x.TupaFinished).FirstOrDefault()
                );

            dt.Rows.Add(
               "EXPERIENTES TUPA EN TRAMITE",
               result.Months.Where(x => x.Month == 1).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 2).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 3).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 4).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 5).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 6).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 7).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 8).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 9).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 10).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 11).Select(x => x.TupaInProgress).FirstOrDefault(),
               result.Months.Where(x => x.Month == 12).Select(x => x.TupaInProgress).FirstOrDefault()
               );

            dt.Rows.Add(
               "EXPEDIENTES INT FINALIZADOS",
               result.Months.Where(x => x.Month == 1).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 2).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 3).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 4).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 5).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 6).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 7).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 8).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 9).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 10).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 11).Select(x => x.ProcedureFinished).FirstOrDefault(),
               result.Months.Where(x => x.Month == 12).Select(x => x.ProcedureFinished).FirstOrDefault()
               );

            dt.Rows.Add(
             "EXPEDIENTES INT. EN TRAMITE",
             result.Months.Where(x => x.Month == 1).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 2).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 3).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 4).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 5).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 6).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 7).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 8).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 9).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 10).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 11).Select(x => x.ProcedureInProgress).FirstOrDefault(),
             result.Months.Where(x => x.Month == 12).Select(x => x.ProcedureInProgress).FirstOrDefault()
             );

            dt.Rows.Add(
             "TOTAL DE TRÁMITES",
             result.Months.Where(x => x.Month == 1).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 2).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 3).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 4).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 5).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 6).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 7).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 8).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 9).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 10).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 11).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished),
             result.Months.Where(x => x.Month == 12).Sum(x => x.TupaFinished + x.TupaInProgress + x.ProcedureInProgress + x.ProcedureFinished)
             );


            dt.AcceptChanges();

            string fileName = $"Reporte Estadístico Anual {year}.xlsx";

            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Reporte Estadístico Anual {year}", null, 6);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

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
