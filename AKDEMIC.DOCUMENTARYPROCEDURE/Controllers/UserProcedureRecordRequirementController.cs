using System;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("tramites/usuarios/expedientes/requisitos")]
    public class UserProcedureRecordRequirementController : Controller
    {
        private readonly IUserProcedureRecordRequirementService _userProcedureRecordRequirementService;

        public UserProcedureRecordRequirementController(IUserProcedureRecordRequirementService userProcedureRecordRequirementService)
        {
            _userProcedureRecordRequirementService = userProcedureRecordRequirementService;
        }

        /// <summary>
        /// Obtiene el listado de requerimientos de un expediente
        /// </summary>
        /// <param name="uprid">Identificador del expediente</param>
        /// <returns>Listado de requerimientos</returns>
        [Route("{uprid}/get")]
        public async Task<IActionResult> GetUserProcedureRecordRequirementByUserProcedureRecord(Guid uprid)
        {
            var result = await _userProcedureRecordRequirementService.GetUserProcedureRecordRequirementByUserProcedureRecord(uprid);

            return Ok(result);
        }
    }
}
