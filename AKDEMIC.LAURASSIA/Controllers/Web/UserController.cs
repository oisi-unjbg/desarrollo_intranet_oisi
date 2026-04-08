// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Utils;
using AKDEMIC.LAURASSIA.ViewModels;
using AKDEMIC.LAURASSIA.ViewModels.User;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    //[EnableCors("CorsPolicy")]
    [Route("web/user")]
    public class UserController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public UserController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _storageCredentials = storageCredentials;
        }

        [HttpGet("studentsbysection")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> ListStudentsBySection(Guid SectionId)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_STUDENT))
                {
                    var result = await _context.StudentSections.Include(x => x.Student).Where(x => x.SectionId == SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).
                        Select(x => new
                        {
                            id = x.Student.User.Id,
                            name = x.Student.User.Name,
                            lastName = x.Student.User.PaternalSurname,
                            mLastName = x.Student.User.MaternalSurname,
                            email = x.Student.User.Email,
                            code = x.Student.User.UserName
                        }).OrderBy(x => x.lastName).ThenBy(x => x.mLastName).ThenBy(x => x.name).ToListAsync();

                    return Ok(result);
                }
                else
                {
                    var result = await _context.StudentSections.Include(x => x.Student).Where(x => x.SectionId == SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).
                        Select(x => new
                        {
                            id = x.Student.User.Id,
                            name = x.Student.User.Name,
                            lastName = x.Student.User.PaternalSurname,
                            mLastName = x.Student.User.MaternalSurname,
                            email = x.Student.User.Email,
                            code = x.Student.User.UserName
                        }).OrderBy(x => x.lastName).ThenBy(x => x.mLastName).ThenBy(x => x.name).ToListAsync();

                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest("");
            }
        }

        [HttpGet("list")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> Index()
        {
            var model = new ListUserViewModel
            {
                Roles = await _context.Roles
                        .Where(x => x.Name == Helpers.ConstantHelpers.ROLE_STUDENT || x.Name == Helpers.ConstantHelpers.ROLE_TEACHER)
                        .OrderBy(x => x.Name).ToListAsync()
            };
            return View(model);
        }

        [HttpGet("section")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> Sections(string userId)
        {
            try
            {
                var user = await _context.UserRoles.Include(x => x.Role).Where(x => x.UserId == userId).FirstOrDefaultAsync(x => x.Role.Name == CORE.Helpers.ConstantHelpers.ROLES.TEACHERS || x.Role.Name == CORE.Helpers.ConstantHelpers.ROLES.STUDENTS);
                if (user == null)
                {
                    return BadRequest();
                }

                if (user.Role.Name == Helpers.ConstantHelpers.ROLE_TEACHER)
                {
                    var result = await _context.TeacherSections.Where(x => x.TeacherId == userId && x.Section.CourseTerm.Term.Status == 1).Select(x => new
                    {
                        id = x.SectionId,
                        course = $"{x.Section.CourseTerm.Course.Name} - {x.Section.CourseTerm.Course.Code}",
                        section = x.Section.Code,
                        term = x.Section.CourseTerm.TermId
                    }).ToListAsync();

                    return Ok(result);
                }
                else if (user.Role.Name == Helpers.ConstantHelpers.ROLE_STUDENT)
                {
                    var result = await _context.StudentSections.Where(x => x.Student.UserId == userId && x.Section.CourseTerm.Term.Status == 1 && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                    {
                        id = x.SectionId,
                        course = $"{x.Section.CourseTerm.Course.Name} - {x.Section.CourseTerm.Course.Code}",
                        section = x.Section.Code,
                        term = x.Section.CourseTerm.TermId
                    }).ToListAsync();
                    return Ok(result);
                }
                else
                {
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("listUsers")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> ListUsers(int draw, int start, int length)
        {
            try
            {
                var username = Request.Query["columns[1][search][value]"][0];
                var name = Request.Query["columns[2][search][value]"][0];
                var type = Request.Query["columns[3][search][value]"][0];
                var mail = Request.Query["columns[4][search][value]"][0];
                //string last = Request.Query["columns[5][search][value]"][0];

                var query = _context.UserRoles.AsNoTracking().Select(x => new
                {
                    id = x.UserId,
                    name = x.User.FullName,
                    username = x.User.UserName,
                    email = x.User.Email,
                    rol = x.Role.Name,
                    //lastLogin = x.User.Logins.Select(y => y.DateLogin).OrderBy(y => y).FirstOrDefault()
                }).AsQueryable();

                query = query.Where(x => x.rol == Helpers.ConstantHelpers.ROLE_STUDENT || x.rol == Helpers.ConstantHelpers.ROLE_TEACHER);

                if (!string.IsNullOrEmpty(type))
                {
                    query = query.Where(x => x.rol == type);
                }

                if (!string.IsNullOrEmpty(mail))
                {
                    query = query.Where(x => x.email.ToUpper().Contains(mail));
                }

                if (!string.IsNullOrEmpty(username))
                {
                    query = query.Where(x => x.username.ToUpper().Contains(username));
                }

                if (!string.IsNullOrEmpty(name))
                {
                    query = query.Where(x => x.name.ToUpper().Contains(name));
                }

                var filteredcount = await query.CountAsync();

                var result = await query.Select(x => new
                {
                    x.id,
                    x.username,
                    x.name,
                    x.email,
                    x.rol,
                    //lastlogin = x.lastLogin == null ? _sharedLocalizer["DidNotLogged"] : x.lastLogin.ToString("dd/MM/yyyy HH:mm")
                }).Skip(start).Take(length).ToListAsync();

                var total = result.Count;

                return Ok(new { draw, data = result, recordsTotal = total, recordsFiltered = filteredcount });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("add")]
        public async Task<IActionResult> AddUser()
        {
            var model = new AddUserViewModel();
            var roles = await _context.Roles.Where(x => x.Name != AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_SUPPORT).Select(x => new ModelRole
            {
                key = x.Name,
                value = x.Name
            }).ToListAsync();
            model.ListRoles = roles;
            return View(model);
        }

        [HttpPost("add")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddUser(AddUserViewModel model)
        {
            var _user = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Email == model.Email || x.UserName == model.UserName);

            if (_user != null && _user.DeletedAt == null)
            {
                SweetMessage(MessageType.Error, _sharedLocalizer["Error"], _sharedLocalizer["UserOrEmailDuplicated"]);
                var roles = await _context.Roles.Where(x => x.Name != AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_SUPPORT).Select(x => new ModelRole
                {
                    key = x.Name,
                    value = x.Name
                }).ToListAsync();
                model.ListRoles = roles;
                return View(model);
            }

            if (_user != null && _user.DeletedAt != null)
            {
                _user.Name = model.FirstName.Trim();
                _user.PaternalSurname = model.LastName.Trim();
                _user.MaternalSurname = model.MLastName?.Trim();
                _user.CreatedAt = DateTime.UtcNow;
                _user.EmailConfirmed = true;

                await _context.SaveChangesAsync();

                await _userManager.RemoveFromRolesAsync(_user, new[] { Helpers.ConstantHelpers.ROLE_MANAGER, Helpers.ConstantHelpers.ROLE_STUDENT, Helpers.ConstantHelpers.ROLE_TEACHER, Helpers.ConstantHelpers.ROLE_SUPER, Helpers.ConstantHelpers.ROLE_SUPERVISOR });
                await _userManager.AddToRoleAsync(_user, model.Rol);

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SuccessMessageBody"]);
                return RedirectToAction(nameof(Index));
            }

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                NormalizedEmail = model.Email.ToUpper(),
                Name = model.FirstName.Trim(),
                PaternalSurname = model.LastName.Trim(),
                MaternalSurname = model.MLastName?.Trim(),
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                result = await _userManager.AddToRoleAsync(user, model.Rol);
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SuccessMessageBody"]);
                return RedirectToAction(nameof(Index));
            }
            model.Password = "";
            model.ConfirmPassword = "";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("edit")]
        public async Task<IActionResult> EditUser(string u)
        {
            var user = _context.Users.IgnoreQueryFilters().FirstOrDefault(x => x.Id == u);
            var model = new EditUserViewModel
            {
                Email = user.Email,
                FirstName = user.Name,
                Id = user.Id,
                LastName = user.PaternalSurname,
                MLastName = user.MaternalSurname,
                UserName = user.UserName
            };

            var roles = await _context.Roles.Where(x => x.Name != AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_SUPPORT).Select(x => new ModelRole
            {
                key = x.Name,
                value = x.Name
            }).OrderBy(x => x.value).ToListAsync();

            model.ListRoles = roles;
            model.Rol = _context.Roles.FirstOrDefault(x => x.Id == _context.UserRoles.FirstOrDefault(y => y.UserId == user.Id).RoleId)?.Name;
            model.ListRoles = roles;
            return View(model);
        }

        [HttpPost("edit")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            var user = _context.Users.IgnoreQueryFilters().FirstOrDefault(x => x.Id == model.Id);
            if (user == null)
            {
                SweetMessage(MessageType.Error, _sharedLocalizer["Error"], _sharedLocalizer["UserOrEmailDuplicated"]);
                var roles = await _context.Roles.Select(x => new ModelRole
                {
                    key = x.Name,
                    value = x.Name
                }).ToListAsync();
                model.ListRoles = roles;
                return View(model);
            }
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.NormalizedEmail = model.Email.ToUpper();
            user.Name = model.FirstName;
            user.PaternalSurname = model.LastName;
            user.MaternalSurname = model.MLastName;

            string code = await _userManager.GeneratePasswordResetTokenAsync(user);
            if (!string.IsNullOrEmpty(model.Password))
            {
                var resetresult = await _userManager.ResetPasswordAsync(user, code, model.Password);
            }

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                var _user_roles = await _context.Roles.Where(x => x.Name == model.Rol).ToListAsync();
                var _roles = await _context.Roles.ToListAsync();
                var roles_to_delete = new List<string>();

                foreach (var _urol in _user_roles)
                {
                    foreach (var _rol in _roles)
                    {
                        if (_rol.Id == _urol.Id)
                        {
                            roles_to_delete.Add(_rol.Name);
                            break;
                        }
                    }
                }

                await _userManager.RemoveFromRolesAsync(user, roles_to_delete);
                await _userManager.AddToRoleAsync(user, model.Rol);

                var rol = model.Rol;
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SuccessMessageBody"]);
                return RedirectToAction(nameof(Index));
            }
            else
            {
                model.Password = "";
                model.ConfirmPassword = "";
                var roles = await _context.Roles.Select(x => new ModelRole
                {
                    key = x.Name,
                    value = x.Name
                }).ToListAsync();
                model.ListRoles = roles;
                return View(model);
            }
        }

        [HttpGet("ReportUsers")]
        public async Task<IActionResult> ReportUsers(string username, string name, string type, string mail, string last)
        {
            try
            {
                var query = _context.UserRoles.AsNoTracking().Select(x => new
                {
                    name = x.User.Name,
                    username = x.User.UserName,
                    surname = $"{x.User.PaternalSurname} {x.User.MaternalSurname}",
                    email = x.User.Email,
                    role = x.Role.Name,
                    fullname = x.User.FullName,
                    //lastLogin = x.User.Logins.Select(y => y.DateLogin).OrderByDescending(y => y).FirstOrDefault()
                }).AsQueryable();

                var url = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

                query = query.Where(x => x.role == Helpers.ConstantHelpers.ROLE_STUDENT || x.role == Helpers.ConstantHelpers.ROLE_TEACHER);

                if (!string.IsNullOrEmpty(type))
                {
                    query = query.Where(x => x.role == type);
                }

                if (!string.IsNullOrEmpty(mail))
                {
                    query = query.Where(x => x.email.ToUpper().Contains(mail.ToUpper()));
                }

                if (!string.IsNullOrEmpty(username))
                {
                    query = query.Where(x => x.username.ToUpper().Contains(username.ToUpper()));
                }

                if (!string.IsNullOrEmpty(name))
                {
                    query = query.Where(x => x.fullname.ToUpper().Contains(name.ToUpper()));
                }
                var users = await query.ToListAsync();

                if (users.Count <= 0)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["Error"], _sharedLocalizer["EmptyFilterResult"]);
                    return RedirectToAction(nameof(Index));
                }

                var package = new ExcelPackage();
                byte[] reportBytes;
                const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                var ws = package.Workbook.Worksheets.Add("Usuarios Registrados");

                var nextRow = 4;

                // SUBTITLE           
                ws.Cells[$"B{nextRow}:F{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:F{nextRow}"].Style.Font.Size = 18;
                ws.Cells[$"B{nextRow}:F{nextRow}"].Value = "Reporte de Usuarios";
                ws.Cells[$"B{nextRow}:F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow += 2;

                // TABLE HEADER
                ws.Cells[$"B{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}"].Value = "APELLIDOS";
                ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}"].Value = "NOMBRES";
                ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"D{nextRow}"].Merge = true;
                ws.Cells[$"D{nextRow}"].Value = "EMAIL";
                ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"E{nextRow}"].Merge = true;
                ws.Cells[$"E{nextRow}"].Value = "ROL";
                ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"F{nextRow}"].Merge = true;
                ws.Cells[$"F{nextRow}"].Value = "ÚLTIMA CONEXION";
                ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                nextRow++;

                foreach (var item in users)
                {
                    ws.Cells[$"B{nextRow}"].Merge = true;
                    ws.Cells[$"B{nextRow}"].Value = item.surname;
                    ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}"].Value = item.name;
                    ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"D{nextRow}"].Merge = true;
                    ws.Cells[$"D{nextRow}"].Value = item.email;
                    ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"E{nextRow}"].Merge = true;
                    ws.Cells[$"E{nextRow}"].Value = item.role;
                    ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    nextRow++;
                }

                ws.Column(1).Width = 5;
                for (var i = 2; i <= 6; i++)
                {
                    ws.Column(i).Width = 38;
                }

                using (var range = ws.Cells[6, 2, 6, 6])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    range.AutoFilter = true;
                }

                var modelCells = ws.Cells["B6"];
                var modelRows = users.Count + 6;
                var modelRange = "B6:" + EpPlusExtension.GetWord(6) + modelRows.ToString();
                var modelTable = ws.Cells[modelRange];

                modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                using (package)
                {
                    reportBytes = package.GetAsByteArray();
                }
                return File(reportBytes, XlsxContentType, "Reporte de Usuarios Registrados.xlsx");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return StatusCode(500);
            }
        }

        [HttpGet("biblioteca")]
        //[Authorize(Roles = ConstantHelpers.ROLE_STUDENT)]
        public async Task<IActionResult> Library()
        {
            var user = await GetCurrentUserAsync();
            return Ok(null);
        }

        [HttpGet("foto/{id}")]
        public async Task Picture(string id)
        {
            var source = await _context.Users.Where(x => x.Id == id).Select(x => new
            {
                fileReference = x.Picture,
                fileName = x.Picture
            }).FirstOrDefaultAsync();

            using var mem = new MemoryStream();
            var storage = new CloudStorageService(_storageCredentials);
            await storage.TryDownload(mem, Helpers.ConstantHelpers.CONTENT_USER_PROFILE, source.fileReference);
            var fileName = Path.GetFileName(source.fileName);
            var text = $"inline;filename=\"{fileName.FileFormat()}\"";

            HttpContext.Features.Get<IHttpBodyControlFeature>().AllowSynchronousIO = true;

            HttpContext.Response.Headers["Content-Disposition"] = text;
            mem.Position = 0;
            mem.CopyTo(HttpContext.Response.Body);
        }
    }
}
