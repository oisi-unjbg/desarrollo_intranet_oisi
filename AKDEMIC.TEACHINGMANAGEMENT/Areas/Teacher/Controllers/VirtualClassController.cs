// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.TEACHINGMANAGEMENT.Services;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Teams;
using AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx;
using AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Models;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    [Area("Teacher")]
    [Route("docente/clases-virtuales")]
    public class VirtualClassController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;
        private readonly IZoomService _zoomService;
        private readonly ITeamService _teamService;
        private readonly IWebExService _webexService;

        public VirtualClassController(
            UserManager<ApplicationUser> userManager,
            AkdemicContext context,
            IZoomService zoomService,
            ITeamService teamService,
            IWebExService webexService,
            IDataTablesService dataTablesService) : base(userManager)
        {
            _context = context;
            _teamService = teamService;
            _webexService = webexService;
            _zoomService = zoomService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista principal de las clases virtuales
        /// </summary>
        /// <returns>Retorna la Vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de periodos academicos
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [HttpGet("periodos")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _context.Terms.AsNoTracking().OrderByDescending(x => x.StartDate).Select(x => new
            {
                id = x.Id,
                text = x.Name,
                selected = x.IsActive ? true : false
            }).ToListAsync();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de clases virtuales
        /// </summary>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <param name="startQ">Fec Inicio</param>
        /// <param name="endQ">Fec Fin</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? termId, string startQ, string endQ, Guid? courseId, Guid? sectionId)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var user = await GetCurrentUserAsync();

            var teacherId = user.Id;

            var virtualCredentialId = await _context.VirtualClassCredentials.Where(x => x.TeacherId == teacherId).Select(x => x.Id).FirstOrDefaultAsync();

            var query = _context.VirtualClass.AsNoTracking().Where(x => x.VirtualClassCredentialId == virtualCredentialId).AsQueryable();

            if (termId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            if (courseId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.CourseId == courseId);
            }

            if (sectionId.HasValue)
            {
                query = query.Where(x => x.Content.SectionId == sectionId);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(startQ))
            {
                dateStart = DateTime.ParseExact(startQ, "dd/MM/yyyy", null);
                query = query.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(endQ))
            {
                dateEnd = DateTime.ParseExact(endQ, "dd/MM/yyyy", null);
                query = query.Where(x => x.End <= dateEnd);
            }

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            query = query.Where(x => x.End <= now).OrderBy(x => x.Start);

            var list = query.Select(x => new
            {
                name = x.Name,
                start = x.Start.ToString("dd/MM/yyyy HH:mm"),
                end = x.End.ToString("dd/MM/yyyy HH:mm"),
                duration = x.End.Subtract(x.Start) + " min",
                section = x.Content.Section.Code,
                course = x.Content.Section.CourseTerm.Course.Name,
                id = x.Id
            });

            var filteredcount = await list.CountAsync();

            var data = await list.Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).ToListAsync();

            var recordsTotal = data.Count();

            var result = new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = filteredcount,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte de las asistencias
        /// </summary>
        /// <param name="cfr">Identificador de la videocoferencia</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("videoconferencias/asistencia/{id}")]
        public async Task<IActionResult> VideoconferenceReport(Guid id)
        {
            VirtualClassDetail virtualClassDetail;

            var report = new VirtualClassReport();

            var virtualClass = await _context.VirtualClass.Include(x => x.VirtualClassCredential.Teacher.User).Where(x => x.Id == id).FirstOrDefaultAsync();
            var credential = virtualClass.VirtualClassCredential;

            if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX)
            {
                var config = new WebExCredential()
                {
                    Password = credential?.Password,
                    WebExId = credential?.Email
                };

                report = await _webexService.GetAttendeeHistory(config, virtualClass.Identifier);

                if (report == null)
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = new DateTime(),
                        Start = new DateTime()
                    };
                }
                else
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = report.End,
                        Start = report.Start
                    };
                }

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM)
            {

                report = await _zoomService.GetReport(virtualClass.Identifier, virtualClass.UserId, virtualClass.Start);

                if (report == null)
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = new DateTime(),
                        Start = new DateTime()
                    };
                }
                else
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = report.End,
                        Start = report.Start
                    };
                }

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
            {
                var start = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Start).Select(x => x.Start).FirstOrDefaultAsync();
                var end = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderByDescending(x => x.End).Select(x => x.End).FirstOrDefaultAsync();

                virtualClassDetail = new VirtualClassDetail()
                {
                    End = end,
                    Start = start
                };

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            //else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
            //{
            //    report = await _teamService.GetReport(credential.Email, credential.Password, virtualClass.Identifier);

            //    if (report == null)
            //    {
            //        return BadRequest("No se encontraron registros");
            //    }

            //    virtualClassDetail = new VirtualClassDetail()
            //    {
            //        End = report.End,
            //        Start = report.Start
            //    };

            //    virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            //}
            else
            {
                virtualClassDetail = new VirtualClassDetail()
                {
                    End = new DateTime(),
                    Start = new DateTime(),
                    Duration = 0
                };
            }

            var result = _context.VirtualClass.AsNoTracking().Select(x => new
            {
                id = x.Id,
                title = x.Name,
                startTime = virtualClassDetail.Start == new DateTime() ? "Clase no iniciada o credenciales incorrectos" : virtualClassDetail.Start.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                endTime = virtualClassDetail.Start == new DateTime() ? "Clase no iniciada o credenciales incorrectos" : virtualClassDetail.End.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                classid = x.Identifier,
                sectionId = x.Content.SectionId,
                section = x.Content.Section.Code,
                course = $"{x.Content.Section.CourseTerm.Course.Code} {x.Content.Section.CourseTerm.Course.Name}",
                faculty = $"{x.Content.Section.CourseTerm.Course.Career.Faculty.Name.Trim()} / {x.Content.Section.CourseTerm.Course.Career.Name.Trim()}",
                term = x.Content.Section.CourseTerm.Term.Name,
                name = x.Name
            }).FirstOrDefault(x => x.id == id);

            var teacherName = await _context.TeacherSections.Where(x => x.SectionId == result.sectionId).Select(x => x.Teacher.User.FullName).FirstOrDefaultAsync();

            byte[] reportBytes;
            var XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            #region detailed
            {
                ExcelWorksheet ws = package.Workbook.Worksheets.Add("Detalle de Asistencia");
                //string file = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
                //Image img = Bitmap.FromFile(file);
                //OfficeOpenXml.Drawing.ExcelPicture pic = ws.Drawings.AddPicture("logo", img);
                //pic.SetPosition(20, 0);

                int nextRow = 3;

                // TITLE
                ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "REPORTE DETALLADO DE ASISTENCIA A VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow += 3;

                // TEACHER AND COURSE
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.term;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = credential.Teacher.User.FullName;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.name}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "INICIO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.startTime}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FIN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.endTime}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.End.Subtract(virtualClassDetail.Start).ToString(@"hh\:mm\:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "SECCIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.section}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.course}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.faculty}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CORREO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Value = "USUARIO";
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"J{nextRow}:J{nextRow}"].Value = "INICIO";
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"K{nextRow}:K{nextRow}"].Value = "FIN";
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                nextRow++;

                if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX || 
                    virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM
                    /*virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS*/)
                {
                    if (report != null && report.Participants.Count != 0)
                    {
                        var participants = report.Participants;

                        for (var i = 0; i < participants.Count; i++)
                        {
                            var x = participants[i];
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = x.Email;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.Duration.ToString(@"hh\:mm\:ss");
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Value = x.Start.ToString("dd/MM/yyyy HH:mm:ss");
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Value = x.End.ToString("dd/MM/yyyy HH:mm:ss");
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            nextRow++;
                        }
                    }

                    else
                    {
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "No se encontraron registros";
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    var participants = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Name).Select(x => new
                    {
                        Name = x.Name,
                        Duration = x.Duration,
                        Start = x.Start,
                        End = x.End
                    }).ToListAsync();

                    for (var i = 0; i < participants.Count; i++)
                    {
                        var x = participants[i];
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "";
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.Duration.ToString(@"hh\:mm\:ss");
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Value = x.Start.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Value = x.End.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        nextRow++;
                    }
                }
                else
                {
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "No se encontraron registros";
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                ws.Column(1).Width = 15;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 10;
                ws.Column(4).Width = 10;
                ws.Column(5).Width = 10;
                ws.Column(6).Width = 10;
                ws.Column(7).Width = 10;
                ws.Column(8).Width = 10;
                ws.Column(9).Width = 10;
                ws.Column(10).Width = 20;
                ws.Column(11).Width = 20;
            }
            #endregion*

            #region consolidated
            {
                var ws = package.Workbook.Worksheets.Add("Consolidado de Asistencia");
                //string file = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
                //Image img = Bitmap.FromFile(file);
                //OfficeOpenXml.Drawing.ExcelPicture pic = ws.Drawings.AddPicture("logo", img);
                //pic.SetPosition(20, 0);

                int nextRow = 3;

                // TITLE
                ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "REPORTE CONSOLIDADO DE ASISTENCIA A VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow += 3;

                // TEACHER AND COURSE
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.term;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{teacherName}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.name}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "INICIO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.startTime}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FIN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.endTime}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.End.Subtract(virtualClassDetail.Start).ToString(@"hh\:mm\:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "SECCIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.section}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.course}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.faculty}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CORREO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Value = "USUARIO";
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Value = "TIEMPO";
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"J{nextRow}:K{nextRow}"].Value = "PORCENTAJE";
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                nextRow++;

                if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX ||
                    virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM 
                    /*virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS*/)
                {
                    if (report != null && report.Participants.Count != 0)
                    {
                        var participants = report.Participants;

                        var consolidated = participants.GroupBy(x => x.Email).ToList();

                        for (var i = 0; i < consolidated.Count; i++)
                        {
                            var x = consolidated[i].OrderBy(x => x.Start).ToList();
                            var times = x.Select(y => new
                            {
                                end = y.End,
                                start = y.Start
                            }).OrderBy(y => y.start).ToList();

                            var datesStart = new List<DateTime>();
                            var datesEnd = new List<DateTime>();

                            for (var j = 0; j < x.Count(); j++)
                            {
                                var date = x.ElementAt(j);
                                if (date.Start < report.Start)
                                    date.Start = report.Start;
                                if (date.End > report.End)
                                    date.End = report.End;

                                var collission = false;

                                for (var k = 0; k < datesStart.Count(); k++)
                                {
                                    if (date.Start >= datesStart[k] && date.End <= datesEnd[k])
                                    {
                                        collission = true;
                                    }
                                    if (date.Start >= datesStart[k] && date.End >= datesEnd[k])
                                    {
                                        collission = true;
                                        datesEnd[k] = date.End;
                                    }
                                }

                                if (!collission)
                                {
                                    datesStart.Add(date.Start);
                                    datesEnd.Add(date.End);
                                }
                            }

                            var times2 = new List<TimeSpan>();

                            for (var j = 0; j < datesStart.Count(); j++)
                            {
                                times2.Add(datesEnd[j].Subtract(datesStart[j]));
                            }

                            var time = new TimeSpan();

                            for (var j = 0; j < times2.Count; j++)
                            {
                                time = time.Add(times2[j]);
                            }

                            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = x.First().Email;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.First().Name;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Value = time.ToString(@"hh\:mm\:ss");
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Value = (time.TotalSeconds / virtualClassDetail.Duration).ToString("00.00%");
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            nextRow++;
                        }
                    }
                    else
                    {
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "No se encontraron registros";
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    var participants = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Name).Select(x => new
                    {
                        Name = x.Name,
                        time = x.Duration,
                        start = x.Start,
                        end = x.End
                    }).ToListAsync();

                    for (var i = 0; i < participants.Count; i++)
                    {
                        var x = participants[i];

                        ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "";
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.time.ToString(@"hh\:mm\:ss");
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Value = (x.time.TotalSeconds / virtualClassDetail.Duration).ToString("00.00%");
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        nextRow++;
                    }
                }

                else
                {
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "No se encontraron registros";
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                ws.Column(1).Width = 15;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 10;
                ws.Column(4).Width = 10;
                ws.Column(5).Width = 10;
                ws.Column(6).Width = 10;
                ws.Column(7).Width = 10;
                ws.Column(8).Width = 10;
                ws.Column(9).Width = 10;
                ws.Column(10).Width = 20;
                ws.Column(11).Width = 20;
            }

            #endregion

            using (ExcelPackage pack = package)
            {
                reportBytes = pack.GetAsByteArray();
            }

            return File(reportBytes, XlsxContentType, "Relación de Asistencia.xlsx");
        }

        [HttpGet("get-excel")]
        public async Task<IActionResult> GetExcel(Guid? termId, string startQ, string endQ, Guid? courseId, Guid? sectionId)
        {
            var user = await GetCurrentUserAsync();

            var teacherId = user.Id;

            //var virtualCredentialId = await _context.VirtualClassCredentials.Where(x => x.TeacherId == teacherId).Select(x => x.Id).FirstOrDefaultAsync();

            var query = _context.VirtualClass.AsNoTracking().Where(x => x.VirtualClassCredential.TeacherId == teacherId).AsQueryable();

            if (termId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            if (courseId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.CourseId == courseId);
            }

            if (sectionId.HasValue)
            {
                query = query.Where(x => x.Content.SectionId == sectionId);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(startQ))
            {
                dateStart = DateTime.ParseExact(startQ, "dd/MM/yyyy", null);
                query = query.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(endQ))
            {
                dateEnd = DateTime.ParseExact(endQ, "dd/MM/yyyy", null);
                query = query.Where(x => x.End <= dateEnd);
            }

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            query = query.Where(x => x.End <= now).OrderBy(x => x.Start);

            var list = query.Select(x => new
            {
                name = x.Name,
                start = x.Start.ToString("dd/MM/yyyy HH:mm"),
                end = x.End.ToString("dd/MM/yyyy HH:mm"),
                duration = x.End.Subtract(x.Start) + " min",
                section = x.Content.Section.Code,
                course = x.Content.Section.CourseTerm.Course.Name,
                cfr = x.Identifier
            });

            var data = await list.ToListAsync();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Curso");
            dt.Columns.Add("Grupo");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Inicio");
            dt.Columns.Add("Fin");

            foreach (var item in data)
            {
                dt.Rows.Add(item.course, item.section, item.name, item.start, item.end);
            }

            dt.AcceptChanges();

            string fileName = $"Reporte de Clases Virtuales.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Reporte de Clases Virtuales", null /*img*/);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
