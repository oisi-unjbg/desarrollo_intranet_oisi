using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.COMPLAINTSBOOK.ViewModels.ComplaintViewModels;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.COMPLAINTSBOOK.Controllers
{
    [Route("/")]
    public class ComplaintController : BaseController
    {
        private readonly AkdemicContext _context;

        public ComplaintController(
            AkdemicContext context
            )
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost("guardar")]
        public async Task<IActionResult> Save(ComplaintViewModel model)
        {

            var count = await _context.Complaints.CountAsync();
            var abrev = GeneralHelpers.GetInstitutionAbbreviation();

            var externalUser = await _context.ExternalUsers.Where(x => x.DocumentNumber == model.Document).FirstOrDefaultAsync();

            if (externalUser == null)
            {
                externalUser = new ExternalUser();
                await _context.ExternalUsers.AddAsync(externalUser);
            }

            externalUser.Name = model.Name;
            externalUser.PaternalSurname = model.PaternalSurname;
            externalUser.MaternalSurname = model.MaternalSurname;
            externalUser.Address = model.Address;
            externalUser.DocumentNumber = model.Document;
            externalUser.PhoneNumber = model.PhoneNumber;
            externalUser.Email = model.Email;
            externalUser.FullName = $"{model.Name} {model.PaternalSurname} {model.MaternalSurname}";

            var entity = new Complaint
            {
                Code = $"{abrev.ToUpper()}-INC-{(count + 1):000000}",
                ExternalUserId = externalUser.Id,
                HiredType = model.HiredType,
                ReclaimedAmount = model.ReclaimedAmount,
                Description = model.Description,
                UnitName = model.UnitName,
                CampusId = model.CampusId,
                DependencyId = model.DependencyId,

                ComplaintTypeId = model.ComplaintTypeId,
                Detail = model.Detail,
                Request = model.Request,

                Status = ConstantHelpers.COMPLAINT_BOOK.STATUS.PENDING
            };

            await _context.Complaints.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
