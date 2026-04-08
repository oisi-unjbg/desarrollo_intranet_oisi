using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.TRANSPARENCYPORTAL.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TRANSPARENCYPORTAL.Services
{
    public class TransparencyInformationMenuService : ITransparencyInformationMenuService
    {
        private readonly AkdemicContext _context;

        public TransparencyInformationMenuService(AkdemicContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TransparencyInformationViewModel>> GetPublicInformationMenu()
            => await _context.TransparencyPublicInformation
                .Select(x => new TransparencyInformationViewModel
                {
                    Title = x.Title,
                    Slug = x.Slug
                }).ToListAsync();

        public async Task<IEnumerable<TransparencyInformationViewModel>> GetResearchProjectsMenu()
            => await _context.TransparencyResearchProjects
            .Select(x => new TransparencyInformationViewModel
            {
                Title = x.Title,
                Slug = x.Slug
            }).ToListAsync();
    }
}
