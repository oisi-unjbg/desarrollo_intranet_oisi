using AKDEMIC.CORE.Extensions;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.UserProcedureSearchViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("tramites/usuarios/buscar")]
    public class UserProcedureSearchController : Controller
    {
        public UserProcedureSearchController()
        {
        }

        /// <summary>
        /// Vista donde se buscan los trámites externos de usuario
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public IActionResult Index()
        {
            var userProcedureSearchViewModel = new UserProcedureSearchViewModel
            {
                UserExternalProcedureStatusValues = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.VALUES.ToStringString(),
                UserProcedureStatusValues = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES.ToStringString(),
                UserInternalProcedureStatusValues = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            return View(userProcedureSearchViewModel);
        }
    }
}
