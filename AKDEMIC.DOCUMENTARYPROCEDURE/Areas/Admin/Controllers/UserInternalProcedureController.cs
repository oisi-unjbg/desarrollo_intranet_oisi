using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.DEPENDENCY + "," +
        ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," +
        ConstantHelpers.ROLES.OFFICE + "," +
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN
        )]
    [Area("Admin")]
    [Route("admin/tramites/internos/usuarios")]
    public class UserInternalProcedureController : Controller
    {
        private readonly IUserInternalProcedureService _userInternalProcedureService;
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public UserInternalProcedureController(
            IUserInternalProcedureService userInternalProcedureService,
            AkdemicContext context,
            IDataTablesService dataTablesService
            )
        {
            _userInternalProcedureService = userInternalProcedureService;
            _context = context;
            _dataTablesService = dataTablesService;
        }

        [HttpGet("cambiar-usuario-asignado")]
        public IActionResult ChangeUser()
            => View();


        [HttpGet("cambiar-usuario-asignado/get-datatable")]
        public async Task<IActionResult> GetChangeUserDatatable(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.UserInternalProcedures
                .Where(x => x.Status == ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.DISPATCHED)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Dependency.Name.ToLower().Contains(search.ToLower().Trim()) || x.User.FullName.ToLower().Contains(search.ToLower().Trim()));

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    CreatedAt = x.CreatedAt.ToLocalDateTimeFormat(),
                    x.Id,
                    Dependency = x.Dependency.Name,
                    User = x.User.FullName,
                    x.InternalProcedure.Code,
                    x.InternalProcedure.Subject
                })
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        public IActionResult Index()
            => View();


        [HttpPost("cambiar-usuario-asignado/cambiar")]
        public async Task<IActionResult> ChangeUserPost(Guid id, Guid dependencyId)
        {
            var entity = await _context.UserInternalProcedures.Where(x => x.Id == id).FirstOrDefaultAsync();
            entity.DependencyId = dependencyId;
            entity.UserId = null;
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Obtiene el listado de los tramites internos por usuarios
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [Route("get")]
        public async Task<IActionResult> GetUserInternalProcedures()
        {
            var userInternalProcedures = await _userInternalProcedureService.GetUserInternalProcedures();

            return Ok(userInternalProcedures);
        }

        /// <summary>
        /// Obtiene el listado de los tramites internos por usuarios en base a los siguientes parámetros
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un Ok</returns>
        [Route("dependencias/{did}/get")]
        public async Task<IActionResult> GetUserInternalProceduresByDependency(Guid did, byte? status)
        {
            var userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByDependency(did, status);

            return Ok(userInternalProcedures);
        }
    }
}
