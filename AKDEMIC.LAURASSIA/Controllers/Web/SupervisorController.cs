// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.ViewModels.User;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    //[EnableCors("CorsPolicy")]
    [Route("web/supervisor")]
    public class SupervisorController : BaseController
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        public SupervisorController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            RoleManager<ApplicationRole> roleManager,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _roleManager = roleManager;
        }

        #region career
        [HttpGet("escuelas")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public ActionResult Career() => View();

        [HttpGet("escuelas/listar")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> CareerList()
        {
            var list = await _context.Careers.Select(x => new
            {
                x.Id,
                x.Name
            }).ToListAsync();

            return Ok(list);
        }

        [HttpPost("escuelas/guardar")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> CareerSave(SupervisorViewModel model)
        {
            try
            {
                var exists = _context.SupervisorCareers.Any(x => (x.UserId == model.UserId && x.CareerId == model.CareerId) || (x.UserId == model.UserId && !x.CareerId.HasValue));
                if (exists)
                {
                    return BadRequest(new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Body = _sharedLocalizer["ExistSupervisorCareer"].Value,
                        Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                    });
                }

                if (model.CareerId == Guid.Empty)
                {
                    var careeers = await _context.SupervisorCareers.Where(x => x.UserId == model.UserId).ToListAsync();
                    _context.SupervisorCareers.RemoveRange(careeers);
                }
                var supervisor = new SupervisorCareer
                {
                    CareerId = (model.CareerId == Guid.Empty ? null : model.CareerId),
                    UserId = model.UserId
                };

                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == model.UserId);
                await _roleManager.CreateAsync(new ApplicationRole { Name = Helpers.ConstantHelpers.ROLE_SUPERVISOR });
                await _userManager.AddToRoleAsync(user, Helpers.ConstantHelpers.ROLE_SUPERVISOR);

                await _context.SupervisorCareers.AddAsync(supervisor);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["UnitSuccess"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [HttpGet("escuelas/usuarios")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> CareerUsers(int draw, int start, int length)
        {
            try
            {
                var username = Request.Query["columns[1][search][value]"][0];
                var name = Request.Query["columns[2][search][value]"][0];

                var query = _context.SupervisorCareers.AsQueryable();

                if (!string.IsNullOrEmpty(username))
                {
                    query = query.Where(x => x.User.UserName.ToUpper().Contains(username));
                }

                if (!string.IsNullOrEmpty(name))
                {
                    query = query.Where(x => x.User.FullName.ToUpper().Contains(name));
                }

                var recordsFiltered = await query.CountAsync();

                var data = await query.Select(x => new
                {
                    x.Id,
                    username = x.User.UserName,
                    userFullname = x.User.FullName,
                    career = !x.CareerId.HasValue ? _sharedLocalizer["All"].Value : _context.Careers.FirstOrDefault(y => y.Id == x.CareerId).Name
                }).ToListAsync();

                data = data.Distinct().Skip(start).Take(length).ToList();

                var recordsTotal = data.Count;

                return Ok(new { draw, data, recordsTotal, recordsFiltered });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("escuelas/eliminar")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> CareerDelete(Guid id)
        {
            try
            {
                var supervisor = await _context.SupervisorCareers.Where(x => x.Id == id).FirstOrDefaultAsync();
                var other = await _context.SupervisorCareers.Where(x => x.UserId == supervisor.UserId && x.Id != id).FirstOrDefaultAsync();
                var other2 = await _context.SupervisorDepartments.Where(x => x.UserId == supervisor.UserId).FirstOrDefaultAsync();
                if (other == null && other2 == null)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == supervisor.UserId);
                    await _userManager.RemoveFromRoleAsync(user, Helpers.ConstantHelpers.ROLE_SUPERVISOR);
                }
                _context.SupervisorCareers.Remove(supervisor);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Body = _sharedLocalizer["DeleteConfirm"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        #endregion


        [HttpGet("departamentos")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public ActionResult Department() => View();

        [HttpGet("departamentos/listar")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> DepartmentList()
        {
            var list = await _context.AcademicDepartments.Select(x => new
            {
                x.Id,
                x.Name
            }).ToListAsync();

            return Ok(list);
        }

        [HttpPost("departamentos/guardar")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> DepartmentSave(SupervisorViewModel model)
        {
            try
            {
                var exists = _context.SupervisorDepartments.Any(x => (x.UserId == model.UserId && x.AcademicDepartmentId == model.DepartmentId) || (x.UserId == model.UserId && !x.AcademicDepartmentId.HasValue));
                if (exists)
                {
                    return BadRequest(new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Body = _sharedLocalizer["ExistSupervisorCareer"].Value,
                        Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                    });
                }

                if (model.DepartmentId == Guid.Empty)
                {
                    var departments = await _context.SupervisorDepartments.Where(x => x.UserId == model.UserId).ToListAsync();
                    _context.SupervisorDepartments.RemoveRange(departments);
                }
                var supervisor = new SupervisorDepartment
                {
                    AcademicDepartmentId = (model.DepartmentId == Guid.Empty ? null : model.DepartmentId),
                    UserId = model.UserId
                };

                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == model.UserId);
                await _roleManager.CreateAsync(new ApplicationRole { Name = Helpers.ConstantHelpers.ROLE_SUPERVISOR });
                await _userManager.AddToRoleAsync(user, Helpers.ConstantHelpers.ROLE_SUPERVISOR);

                await _context.SupervisorDepartments.AddAsync(supervisor);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["UnitSuccess"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [HttpGet("departamentos/usuarios")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> DepartmentUsers(int draw, int start, int length)
        {
            try
            {
                var username = Request.Query["columns[1][search][value]"][0];
                var name = Request.Query["columns[2][search][value]"][0];

                var query = _context.SupervisorDepartments.AsQueryable();

                if (!string.IsNullOrEmpty(username))
                {
                    query = query.Where(x => x.User.UserName.ToUpper().Contains(username));
                }

                if (!string.IsNullOrEmpty(name))
                {
                    query = query.Where(x => x.User.FullName.ToUpper().Contains(name));
                }

                var recordsFiltered = await query.CountAsync();

                var data = await query.Select(x => new
                {
                    x.Id,
                    username = x.User.UserName,
                    userFullname = x.User.FullName,
                    department = !x.AcademicDepartmentId.HasValue ? _sharedLocalizer["All"].Value : _context.AcademicDepartments.FirstOrDefault(y => y.Id == x.AcademicDepartmentId).Name
                }).ToListAsync();

                data = data.Distinct().Skip(start).Take(length).ToList();

                var recordsTotal = data.Count;

                return Ok(new { draw, data, recordsTotal, recordsFiltered });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("departamentos/eliminar")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> DepartmentDelete(Guid id)
        {
            try
            {
                var supervisor = await _context.SupervisorDepartments.Where(x => x.Id == id).FirstOrDefaultAsync();
                var other = await _context.SupervisorDepartments.Where(x => x.UserId == supervisor.UserId && x.Id != id).FirstOrDefaultAsync();
                var other2 = await _context.SupervisorCareers.Where(x => x.UserId == supervisor.UserId).FirstOrDefaultAsync();
                if (other == null && other2 == null)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == supervisor.UserId);
                    await _userManager.RemoveFromRoleAsync(user, Helpers.ConstantHelpers.ROLE_SUPERVISOR);
                }
                _context.SupervisorDepartments.Remove(supervisor);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Body = _sharedLocalizer["DeleteConfirm"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }
    }
}
