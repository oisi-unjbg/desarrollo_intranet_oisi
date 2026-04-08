using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.ViewModels.Home
{
    public class NewViewModel
    {
        private readonly AkdemicContext _context;
        public Guid NewId { get; set; }
        public IFormFile URL { get; set; }
        public bool State { get; set; }

        public List<BeginningAnnouncement> BeginningAnnouncements { get; set; }
        public List<New>? ListNew { get; set; }
        public string Alt { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MaxLength(200, ErrorMessage = "FieldMaxLength")]
        public string Name { get; set; }

        public NewViewModel()
        {
        }

        public NewViewModel(AkdemicContext context)
        {
            _context = context;
        }

        public async Task LoadData()
        {
            ListNew = await _context.News.Where(x => x.State == "ACT").ToListAsync();
            BeginningAnnouncements = await _context.BeginningAnnouncements.Where(x => x.StartDate <= DateTime.UtcNow && x.EndDate >= DateTime.UtcNow && x.AppearsIn == CORE.Helpers.ConstantHelpers.ANNOUNCEMENT.APPEARS_IN.HOME).Include(x => x.BeginningAnnouncementRoles).ThenInclude(x => x.Role).ToListAsync();
        }

        public async Task LoadAllNews(ApplicationUser user)
        {
            ListNew = await _context.News.Select(x => new New
            {
                Alt = x.Alt,
                State = x.State,
                Name = x.Name,
                Id = x.Id,
                URL = x.URL.Replace("\\", "/")
            }).ToListAsync();
            BeginningAnnouncements = await _context.BeginningAnnouncements.Where(x => x.StartDate <= DateTime.UtcNow && x.EndDate >= DateTime.UtcNow && x.AppearsIn == CORE.Helpers.ConstantHelpers.ANNOUNCEMENT.APPEARS_IN.HOME).Include(x => x.BeginningAnnouncementRoles).ThenInclude(x => x.Role).ToListAsync();
        }

        public async Task LoadNew(Guid NewId)
        {
            var New = await _context.News.FirstOrDefaultAsync(x => x.Id == NewId);
            Name = New.Name;
            NewId = New.Id;
            Alt = New.Alt;
            State = New.State == ConstantHelpers.STATE_ACTIVE ? true : false;
            BeginningAnnouncements = await _context.BeginningAnnouncements.Where(x => x.StartDate <= DateTime.UtcNow && x.EndDate >= DateTime.UtcNow && x.AppearsIn == CORE.Helpers.ConstantHelpers.ANNOUNCEMENT.APPEARS_IN.HOME).Include(x => x.BeginningAnnouncementRoles).ThenInclude(x => x.Role).ToListAsync();
        }
    }
}
