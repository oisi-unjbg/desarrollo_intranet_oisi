using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.InstitutionalAgenda;
using AKDEMIC.INSTITUTIONALAGENDA.Areas.User.ViewModels.SubscriptionViewModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.User.Controllers
{
    [Area("User")]
    [Route("portal/suscribirme")]
    public class SubscriptionController : Controller
    {
        private readonly AkdemicContext _context;

        public SubscriptionController(AkdemicContext context)
        {
            _context = context;
        }

        public IActionResult Index() => View();

        [HttpPost("post")]
        public async Task<IActionResult> Subscribe(SubscribeViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var subscription = new Subscription
            {
                DocumentOfIdentification = model.DocumentOfIdentification,
                Email = model.Email,
                Names = model.Names,
                PhoneNumber = model.PhoneNumber,
                Surnames = model.SurNames
            };

            await _context.Subscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}