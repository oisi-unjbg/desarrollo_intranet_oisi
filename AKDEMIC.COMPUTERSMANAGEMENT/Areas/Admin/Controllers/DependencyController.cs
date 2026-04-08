using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/dependencias")]
    public class DependencyController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _cloudStorageCredentials;
        private readonly ISelect2Service _select2Service;
        private readonly IDependencyService _dependencyService;
        private readonly IUserDependencyService _userDependencyService;

        public DependencyController(
            IOptions<CloudStorageCredentials> cloudStorageCredentials,
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IDependencyService dependencyService,
            IUserDependencyService userDependencyService,
            UserManager<ApplicationUser> userManager
        ):base(dataTablesService)
        {
            _cloudStorageCredentials = cloudStorageCredentials;
            _select2Service = select2Service;
            _dependencyService = dependencyService;
            _userManager = userManager;
            _userDependencyService = userDependencyService;
        }

        //public IActionResult Index() => View();

        //[HttpGet("users/{did}")]
        //public async Task<IActionResult> DependencyUsers(Guid did)
        //{
        //    var dependency = await _context.Dependencies
        //                                   .Select(x => new { x.Name, x.Id })
        //                                   .FirstOrDefaultAsync(x => x.Id == did);

        //    return View(new UsersDependencyViewModel { DependencyName = dependency.Name ?? "" });
        //}




        //[HttpPost("users/{did}/create/post")]
        //public async Task<IActionResult> CreateUserDependency(Guid did, UsersDependencyViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest();
        //    }

        //    var dependencyAny = await _context.Dependencies.AnyAsync(x => x.Id == did);

        //    if (!dependencyAny)
        //    {
        //        return BadRequest("Error, no se pudo encontrar la dependencia en el sistema.");
        //    }

        //    var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == model.UserId);

        //    if (user == null)
        //    {
        //        return BadRequest("No se pudo encontrar el usuario en el sistema.");
        //    }

        //    var userDependecy = await _context.UserDependencies.FirstOrDefaultAsync(x => x.UserId == model.UserId);

        //    if (userDependecy == null)
        //    {
        //        userDependecy = new UserDependency
        //        {
        //            DependencyId = did,
        //            UserId = model.UserId,
        //        };

        //        await _context.UserDependencies.AddAsync(userDependecy);
        //    }

        //    user.PersonalEmail = model.PersonalEmail;
        //    user.PhoneNumber = model.Phone;


        //    await _context.SaveChangesAsync();

        //    return Ok();
        //}


        //[HttpGet("users/{did}/datatable/get")]
        //public async Task<IActionResult> GetUserDependenciesDatatable(Guid did, string searchValue)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();

        //    var result = await _userDependencyService.GetUsersInDependenciesDatatable(sentParameters,did,searchValue);

        //    return Ok(result);
        //}

        //[Route("select2/get")]
        //public async Task<IActionResult> GetDependenciesSelect2(string searchValue)
        //{
        //    var requestParameters = _select2Service.GetRequestParameters();
        //    var result = await _dependencyService.GetDependenciesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

        //    return Ok(result);
        //}

        //[Route("datatable/get")]
        //public async Task<IActionResult> GetDependenciesDatatable(string searchValue, string userId)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    DataTablesStructs.ReturnedData<Dependency> result;

        //    if (userId != null)
        //    {
        //        result = await _dependencyService.GetDependenciesDatatableByUser(sentParameters, userId, searchValue);
        //    }
        //    else
        //    {
        //        result = await _dependencyService.GetDependenciesDatatable(sentParameters, searchValue);
        //    }

        //    return Ok(result);
        //}

        //[Route("users/{did}/user/get")]
        //public async Task<IActionResult> GetUserDetail(string searchUser, Guid did)
        //{
        //    var user = await _context.Users
        //                             .FirstOrDefaultAsync(x => x.UserName.Contains(searchUser));

        //    if (user == null) return BadRequest();

        //    var isInRole = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.STUDENTS);

        //    if (isInRole) return BadRequest();

        //    var userDependencyAny = await _context.UserDependencies.AnyAsync(x => x.UserId == user.Id && x.DependencyId == did);

        //    if (userDependencyAny) return BadRequest();

        //    return Ok(new
        //    {
        //        UserId = user.Id,
        //        user.UserName,
        //        Names = user.Name,
        //        user.PaternalSurname,
        //        user.MaternalSurname,
        //        IntitutionalEmail = user.Email,
        //        user.PersonalEmail,
        //        Phone = user.PhoneNumber
        //    });
        //}

        //[Route("users/{did}/user/{uid}/get")]
        //public async Task<IActionResult> GetUserByIdDetail(string uid, Guid did)
        //{
        //    var user = await _userManager.FindByIdAsync(uid);

        //    if (user == null) return BadRequest();

        //    var isInRole = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.STUDENTS);

        //    if (isInRole) return BadRequest();

        //    var userDependencyAny = await _context.UserDependencies.AnyAsync(x => x.UserId == user.Id && x.DependencyId == did);

        //    if (!userDependencyAny) return BadRequest();

        //    return Ok(new
        //    {
        //        UserId = user.Id,
        //        user.UserName,
        //        Names = user.Name,
        //        user.PaternalSurname,
        //        user.MaternalSurname,
        //        IntitutionalEmail = user.Email,
        //        user.PersonalEmail,
        //        Phone = user.PhoneNumber
        //    });
        //}

        //[HttpPost("users/{did}/user/delete/post")]
        //public async Task<IActionResult> DeleteUserByIdFromDependency(string userId, Guid did)
        //{
        //    var user = await _userManager.FindByIdAsync(userId);

        //    if (user == null) return BadRequest();

        //    var userDependency = await _context.UserDependencies.FirstOrDefaultAsync(x => x.UserId == userId && x.DependencyId == did);

        //    _context.UserDependencies.Remove(userDependency);
        //    await _context.SaveChangesAsync();

        //    return Ok();
        //}
    }
}