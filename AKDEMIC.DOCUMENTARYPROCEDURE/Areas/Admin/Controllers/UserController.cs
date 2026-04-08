using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/usuarios")]
    public class UserController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly IUserService _userService;

        public UserController(IDataTablesService dataTablesService, ISelect2Service select2Service, IUserService userService)
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene el listado de usuarios
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [Route("get")]
        public async Task<IActionResult> GetUsers()
        {
            var result = await _userService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de usuarios que tengan el rol de dependencia
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [Route("dependencias/get")]
        public async Task<IActionResult> GetDependencyUsers()
        {
            var result = await _userService.GetDependencyUsers();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de usuarios para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un OK</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetUsersDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetUsersDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de usuarios para ser usado en select
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetUsersSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _userService.GetUsersSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(users);
        }

        /// <summary>
        /// Obtiene el listado de usuarios que tengan el rol de dependencia
        /// </summary>
        /// <param name="id">Identificador de la dependencia</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("user-dependencias/select2/get/{id}")]
        public async Task<IActionResult> GetDependencyUsersSelect2ByDependency(Guid id, string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _userService.GetDependencyUsersSelect2ByDependency(requestParameters, id, searchValue ?? requestParameters.SearchTerm);

            return Ok(users);
        }

        /// <summary>
        /// Obtiene el listado de usuarios que tengan el rol de dependencia
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [Route("dependencias/select2/get")]
        public async Task<IActionResult> GetDependencyUsersSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _userService.GetDependencyUsersSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(users);
        }

        /// <summary>
        /// Obtiene el listado de usuarios para ser usado en select
        /// </summary>
        /// <param name="term">Texto de búsqueda</param>
        /// <returns></returns>
        [Route("select2/get/2")]
        public async Task<IActionResult> GetSelect2Users(string term/*, string q, string _type, string page*/)
        {
            var users = await _userService.GetAll();
            string[] termSplits = null;
            List<object> result = new List<object>();

            if (!string.IsNullOrEmpty(term))
            {
                termSplits = term.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            }

            foreach (var user in users)
            {
                if (termSplits != null)
                {
                    for (var i = 0; i < termSplits.Length; i++)
                    {
                        var termSplit = termSplits[i];

                        if (
                            user.Name.Contains(termSplit) ||
                            (user.MaternalSurname != null && user.MaternalSurname.Contains(termSplit)) ||
                            (user.PaternalSurname != null && user.PaternalSurname.Contains(termSplit)) ||
                            (user.UserName != null && user.UserName.Contains(termSplit)) ||
                            user.Dni.Contains(termSplit))
                        {
                            result.Add(new
                            {
                                id = user.Id,
                                text = user.FullName
                            });
                        }
                    }
                }
                else
                {
                    result.Add(new
                    {
                        id = user.Id,
                        text = user.FullName
                    });
                }
            }

            return Ok(new
            {
                results = result
            });
        }
    }
}
