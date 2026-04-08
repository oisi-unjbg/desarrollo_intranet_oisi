using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/usuarios")]
    public class UserController : Controller
    {
        private readonly IExternalUserService _externalUserService;
        private readonly IUserService _userService;
        private readonly ISelect2Service _select2Service;

        public UserController(IExternalUserService externalUserService, IUserService userService, ISelect2Service select2Service)
        {
            _externalUserService = externalUserService;
            _userService = userService;
            _select2Service = select2Service;
        }

        /// <summary>
        /// Método para obtener el listado de usuarios
        /// </summary>
        /// <returns>Listado de usuarios</returns>
        [Route("get")]
        public async Task<IActionResult> GetUsers()
        {
            var result = await _userService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de usuarios para ser usado en select
        /// </summary>
        /// <param name="term">Texto de búsqueda</param>
        /// <returns>Listado de usuarios</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetSelect2Users(string term)
        {
            var users = await _userService.GetAll();
            string[] termSplits = null;
            var result = new List<object>();

            if (!string.IsNullOrEmpty(term))
            {
                termSplits = term.ToLower().Split(" ", StringSplitOptions.RemoveEmptyEntries);
            }

            foreach (var user in users)
            {
                if (termSplits != null)
                {
                    for (var i = 0; i < termSplits.Length; i++)
                    {
                        var termSplit = termSplits[i];

                        if (
                            user.Name.ToLower().Contains(termSplit) ||
                            (user.MaternalSurname != null && user.MaternalSurname.ToLower().Contains(termSplit)) ||
                            (user.PaternalSurname != null && user.PaternalSurname.ToLower().Contains(termSplit)) ||
                            (user.UserName != null && user.UserName.ToLower().Contains(termSplit)) ||
                            user.Dni.Contains(termSplit))
                        {
                            result.Add(new
                            {
                                id = user.Id,
                                text = $"DNI: {user.Dni} - {user.FullName}"
                            });
                        }
                    }
                }
                else
                {
                    result.Add(new
                    {
                        id = user.Id,
                        text = $"DNI: {user.Dni} - {user.FullName}"
                    });
                }
            }

            return Ok(new
            {
                results = result
            });
        }

        /// <summary>
        /// Método para obtener el listado de usuarios externos
        /// </summary>
        /// <param name="term">Texto de búsqueda</param>
        /// <param name="type">Tipo de usuario</param>
        /// <returns>Listado de usuarios</returns>
        [Route("externos2/get")]
        public async Task<IActionResult> GetExternalUsers(string term, int type)
        {
            var data = await _externalUserService.GetExternalUsersOrStudentBySearchValue(term, type);

            return Ok(new
            {
                results = data
            });
        }
    }
}
