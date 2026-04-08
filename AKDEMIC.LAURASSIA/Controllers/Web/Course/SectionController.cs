// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Utils;
using AKDEMIC.LAURASSIA.ViewModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/section")]
    public class SectionController : BaseController
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public SectionController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _roleManager = roleManager;
            _storageCredentials = storageCredentials;
        }

        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            var model = new SectionViewModel(_context);
            await model.LoadAllData(user);
            return View(model);
        }

        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        [HttpGet("manage/teacher")]
        public async Task<ActionResult> TeacherCourseManage(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var model = new TeacherCourseManage(_context);
                await model.CargarDatos(_context, _roleManager, s);
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return Redirect(HttpContext.Request.Scheme);
            }
        }
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        [HttpGet("manage/student")]
        public async Task<ActionResult> StudentCourseManage(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var model = new StudentCourseManage(_context);
                await model.CargarDatos(_context, _roleManager, s);
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return Redirect(HttpContext.Request.Scheme);
            }
        }

        [HttpGet("list/users")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListUsers(Guid s, String term)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return BadRequest();
                }

                var students = await _context.StudentSections.Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                {
                    id = x.Student.User.Id,
                    code = x.Student.User.UserName,
                    text = $"{x.Student.User.FullName} ",
                    lastname = x.Student.User.PaternalSurname,
                    email = x.Student.User.Email
                }).ToListAsync();
                var teachers = await _context.TeacherSections.Where(x => x.SectionId == s).Select(x => new
                {
                    id = x.Teacher.User.Id,
                    code = x.Teacher.User.UserName,
                    text = $"{x.Teacher.User.FullName} ",
                    lastname = x.Teacher.User.PaternalSurname,
                    email = x.Teacher.User.Email
                }).ToListAsync();
                var users = teachers.Union(students).OrderBy(x => x.lastname).ToList();
                return Ok(users);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }
        //~~~~~~~~~~~~~~~~~~~~ in-house services
        [HttpGet("get")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetSection(Guid? s)
        {
            if (!s.HasValue || s == Guid.Empty)
            {
                return BadRequest();
            }

            try
            {
                var section = await _context.Sections.Where(x => x.Id == s).Select(x => new
                {
                    code = x.Code,
                    career = x.CourseTerm.Course.Career.Name,
                    name = x.CourseTerm.Course.Name,
                    banner = x.CourseTerm.Course.BannerImage,
                    courseTermId = x.CourseTermId
                }).FirstOrDefaultAsync();

                var silabo = await _context.SyllabusTeachers.Where(x => x.CourseTermId == section.courseTermId).Select(x => x.Url).FirstOrDefaultAsync();

                var result = new
                {
                    sectionId = s,
                    career = section.career,
                    codigo = section.code,
                    name = section.name,
                    banner = section.banner,
                    silabo = silabo
                };
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("list/teachersbysection")]
        [Authorize]
        public async Task<IActionResult> ListTeachersDetailBySection(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (await IsNotInSectionAsync(user.Id, s) && !User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    return BadRequest();
                }

                var result = await _context.TeacherSections.Include(x => x.Teacher.User.UserRoles).Include(x => x.Section)
                                    .Where(x => x.SectionId == s)
                                    .Select(x => new
                                    {
                                        teacherId = x.TeacherId,
                                        sectionId = x.SectionId,
                                        name = $"{x.Teacher.User.FullName}",
                                        image = x.Teacher.User.Picture
                                    }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("downloadList")]
        public async Task<IActionResult> DownloadList(Guid sectionId)
        {
            try
            {
                const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                var students = await _context.StudentSections.Where(x => x.SectionId == sectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).AsNoTracking().OrderBy(x => x.Student.User.FullName).Select(x => new
                {
                    username = x.Student.User.UserName,
                    fullname = x.Student.User.FullName,
                    email = x.Student.User.Email,
                    number = x.Student.User.PhoneNumber,
                    @try = x.Try
                }).ToListAsync();

                var package = new ExcelPackage();

                var section = await _context.Sections.AsNoTracking().Where(x => x.Id == sectionId).Select(x => new
                {
                    x.Code,
                    x.CourseTerm.Course,
                    faculty = x.CourseTerm.Course.Career == null ? "" : x.CourseTerm.Course.Career.Faculty.Name
                }).FirstOrDefaultAsync();

                var ws = package.Workbook.Worksheets.Add($"{section.Code}-{section.Course.Code}");

                var nextRow = 3;
                var columns = 4;

                columns++;
                columns++;
                columns++;

                // TITLE
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 13;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "LISTADO DE ALUMNOS";
                nextRow += 4;

                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "CURSO";
                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = section.Course.Name.ToUpper() + "-" + section.Course.Code.ToUpper() + "-" + section.Code.ToUpper();
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;

                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FACULTAD";
                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = section.faculty.ToUpper();
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                if (students.Count > 0)
                {
                    ws.Cells[$"B{nextRow}"].Value = "#";
                    ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}"].Value = "Código";
                    ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"D{nextRow}"].Value = "Nombre Completo";
                    ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    ws.Cells[$"E{nextRow}"].Value = "Condición de Matrícula";
                    ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;


                    ws.Cells[$"F{nextRow}"].Value = "Correo";
                    ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"G{nextRow}"].Value = "Teléfono";
                    ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    nextRow++;

                    for (var i = 0; i < students.Count(); i++)
                    {
                        var student = students[i];
                        if (student != null)
                        {
                            ws.Cells[$"B{nextRow}"].Value = i + 1;
                            ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            ws.Cells[$"C{nextRow}"].Value = student.username;
                            ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            ws.Cells[$"D{nextRow}"].Value = student.fullname;
                            ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                            ws.Cells[$"E{nextRow}"].Value = CORE.Helpers.ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(student.@try) ? CORE.Helpers.ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[student.@try] : "";
                            ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                            ws.Cells[$"F{nextRow}"].Value = student.email;
                            ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            ws.Cells[$"G{nextRow}"].Value = student.number;
                            ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                            nextRow++;
                        }
                    }
                    nextRow++;
                }

                //Assign borders
                var modelCells = ws.Cells["B10"];
                var modelRows = students.Count + 10;
                var modelRange = "B10:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
                var modelTable = ws.Cells[modelRange];

                modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                //Autofit
                for (var i = 1; i <= columns; i++)
                {
                    ws.Column(i).AutoFit();
                }

                using (var range = ws.Cells[10, 2, 10, columns])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    range.AutoFilter = true;
                }
                return File(package.GetAsByteArray(), XlsxContentType, "Listado de alumnos.xlsx");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return StatusCode(500);
            }
        }

        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        [HttpGet("DownloadFiles")]
        public async Task<IActionResult> DownloadAllFiles(Guid s)
        {
            try
            {
                var section = await _context.Sections.Select(x => new
                {
                    id = x.Id,
                    Name = $"{x.CourseTerm.Course.Code}_{x.CourseTerm.Course.Name.Trim().Normalize()}_{x.Code}",
                }).FirstOrDefaultAsync(x => x.id == s);

                if (section == null) return BadRequest();

                byte[] archiveFile;

                var units = await _context.Resources.Where(x => x.Type == ConstantHelpers.Laurassia.Resource.File && x.Content.SectionId == s && x.Url != null && x.Name != null).Select(x => new
                {
                    fileReference = x.Url,
                    unit = x.Content.CourseUnit.Name.Replace("/", "_"),
                    content = x.Content.Name.Replace("/", "_"),
                    name = x.Name.Replace("/", "_"),
                    file = Path.GetFileName(x.Url)
                }).ToListAsync();

                var files = units.Select(x => new
                {
                    fileReference = x.fileReference,
                    fileName = $"{x.unit}/{x.content}/{x.name}/{x.file}"
                }).ToList();

                var storage = new CloudStorageService(_storageCredentials);

                var mUnitFiles = await storage.DownloadFilesInBulk(Helpers.ConstantHelpers.CONTENT_CONTENT, files.Select(x => x.fileReference).ToList(), files.Select(x => x.fileName).ToList());

                using (var archiveStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var file in mUnitFiles)
                        {
                            var zipArchiveEntry = archive.CreateEntry(file.Item1, System.IO.Compression.CompressionLevel.Fastest);
                            using (var zipStream = zipArchiveEntry.Open())
                                zipStream.Write(file.Item2.ToArray(), 0, file.Item2.ToArray().Length);
                        }
                    }
                    archiveFile = archiveStream.ToArray();
                }

                return File(archiveFile, "application/zip", $"{section.Name}.zip");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
