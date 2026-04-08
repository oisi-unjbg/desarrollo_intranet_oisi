// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringFacultyCoordinatorViewModels;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;
using Spire.Xls;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN)]
    [Area("Admin")]
    [Route("admin/coordinadores-facultad")]
    public class TutoringFacultyCoordinatorController : BaseController
    {
        private readonly ITutoringFacultyCoordinatorService _tutoringFacultyCoordinatorService;
        private readonly IFacultyService _facultyService;
        private readonly IUserRoleService _userRoleService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        public TutoringFacultyCoordinatorController(
            IUserService userService,
            IRoleService roleService,
            IUserRoleService userRoleService,
            IDataTablesService dataTablesService,
            ITutoringFacultyCoordinatorService tutoringFacultyCoordinatorService,
            IFacultyService facultyService,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager
        ) : base(userManager, userService, dataTablesService, roleService)
        {
            _tutoringFacultyCoordinatorService = tutoringFacultyCoordinatorService;
            _facultyService = facultyService;
            _userRoleService = userRoleService;
            _roleManager = roleManager;
        }


        public IActionResult Index() => View();


        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringFacultyCoordinatorService.GetAllFacultyCoordinatorsDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(TutoringFacultyCoordinatorViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Revise el formulario");

            var user = await _userService.Get(viewModel.UserId);
            var faculty = await _facultyService.Get(viewModel.FacultyId);

            if (user == null || faculty == null)
                return BadRequest("Sucedio un error");

            if (await _tutoringFacultyCoordinatorService.AnyByFaculty(faculty.Id))
                return BadRequest("Ya existe un coordinador asignado a esta Facultad");

            if (await _tutoringFacultyCoordinatorService.AnyByUser(user.Id))
                return BadRequest("Este usuario ya fue asignado en otra Facultad");

            //Agregar el rol si no existe
            var role = await _roleService.GetByName(ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR);
            if (role == null)
            {
                role = new ApplicationRole
                {
                    Name = ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR,
                };

                await _roleManager.CreateAsync(role);
            }

            var userInRole = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR);
            if (!userInRole)
            {
                var userRole = new ApplicationUserRole
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                };
                await _userRoleService.Add(userRole);
            }

            var tutoringFacultyCoordinator = new TutoringFacultyCoordinator
            {
                UserId = user.Id,
                FacultyId = faculty.Id,
            };

            //Agregar el rol de coordinador de Facultad
            await _tutoringFacultyCoordinatorService.Insert(tutoringFacultyCoordinator);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var tutoringFacultyCoordinator = await _tutoringFacultyCoordinatorService.GetWithIncludes(id);

            if (tutoringFacultyCoordinator == null) return BadRequest();

            var result = new
            {
                tutoringFacultyCoordinator.Id,
                tutoringFacultyCoordinator.UserId,
                tutoringFacultyCoordinator.User.FullName,
                tutoringFacultyCoordinator.FacultyId,
                FacultyName = tutoringFacultyCoordinator.Faculty.Name
            };

            return Ok(result);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(TutoringFacultyCoordinatorEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Revise el formulario");

            var user = await _userService.Get(viewModel.UserId);
            var faculty = await _facultyService.Get(viewModel.FacultyId);
            var tutoringFacultyCoordinator = await _tutoringFacultyCoordinatorService.Get(viewModel.Id);

            if (user == null || faculty == null || tutoringFacultyCoordinator == null)
                return BadRequest("Sucedio un error");

            var oldUser = await _userService.Get(tutoringFacultyCoordinator.UserId);

            if (await _tutoringFacultyCoordinatorService.AnyByFaculty(faculty.Id, tutoringFacultyCoordinator.Id))
                return BadRequest("Ya existe un coordinador asignado a esta Facultad");

            if (await _tutoringFacultyCoordinatorService.AnyByUser(user.Id, tutoringFacultyCoordinator.Id))
                return BadRequest("Este usuario ya fue asignado en otra Facultad");

            //Agregar el rol si no existe
            var role = await _roleService.GetByName(ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR);
            if (role == null)
            {
                role = new ApplicationRole
                {
                    Name = ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR,
                };

                await _roleManager.CreateAsync(role);
            }

            var userInRole = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR);
            if (!userInRole)
            {
                var userRole = new ApplicationUserRole
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                };
                await _userRoleService.Add(userRole);
            }

            //Si el usuario antiguo ya no será Coordinador de Facultad
            if (!await _tutoringFacultyCoordinatorService.AnyByUser(oldUser.Id, tutoringFacultyCoordinator.Id) && oldUser.Id != user.Id)
            {
                await _userManager.RemoveFromRoleAsync(oldUser, ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR);
            }

            tutoringFacultyCoordinator.UserId = user.Id;
            //A pedido de UNCPOP-101 solo se actualizará el usuario, mas no la facultad
            //tutoringFacultyCoordinator.FacultyId = faculty.Id;

            await _tutoringFacultyCoordinatorService.Update(tutoringFacultyCoordinator);

            return Ok();
        }

        /// <summary>
        /// elimina una institucion
        /// </summary>
        /// <param name="id">Identificador de la institucion</param>
        /// <returns></returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var tutoringFacultyCoordinator = await _tutoringFacultyCoordinatorService.Get(id);
            if (tutoringFacultyCoordinator == null) return BadRequest("No se encontró el coordinador de facultad");

            var user = await _userService.Get(tutoringFacultyCoordinator.UserId);

            //Si el usuario ya no será Coordinador de Facultad
            if (!await _tutoringFacultyCoordinatorService.AnyByUser(user.Id, tutoringFacultyCoordinator.Id))
            {
                await _userManager.RemoveFromRoleAsync(user, ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR);
            }

            await _tutoringFacultyCoordinatorService.Delete(tutoringFacultyCoordinator);
            return Ok();
        }

    }
}
