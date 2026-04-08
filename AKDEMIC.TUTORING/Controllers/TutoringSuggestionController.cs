using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.ViewModels.TutoringSuggestionsViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AKDEMIC.TUTORING.Controllers
{
    [Authorize(Roles =ConstantHelpers.ROLES.SUPERADMIN+","+ConstantHelpers.ROLES.TUTORING_ADMIN+","+ConstantHelpers.ROLES.TUTORING_COORDINATOR+","+ConstantHelpers.ROLES.STUDENTS+","+ConstantHelpers.ROLES.TUTOR + "," + ConstantHelpers.ROLES.SUPPORT_OFFICE_USER + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN) ]
    [Route("sugerencias")]
    public class TutoringSuggestionController : BaseController
    {
        private readonly ITutoringSuggestionService _tutoringSuggestionService;

        public TutoringSuggestionController(IUserService userService, ITutoringSuggestionService tutoringSuggestionService)
            : base(userService)
        {
            _tutoringSuggestionService = tutoringSuggestionService;
        }

        /// <summary>
        /// Obtiene la vista inicial de sugerencias
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Crea una nueva sugerencia
        /// </summary>
        /// <param name="model">Modelo que contiene la sugerencia</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("enviar/post")]
        public async Task<IActionResult> Create(TutoringSuggestionViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await GetCurrentUserAsync();
            var tutoringSuggestion = new TutoringSuggestion
            {
                UserId = user.Id,
                Title = model.Title,
                Message = model.Message,
                Status = ConstantHelpers.TUTORING.STATUSSUGGESTION.UNREAD
            };
            await _tutoringSuggestionService.Insert(tutoringSuggestion);
            return Ok();
        }
    }
}
