using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class GeneralAnnouncementViewModel
    {
        public Guid? GeneralAnnouncementId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(200, ErrorMessage = "FieldMaxLength")]
        public String Title { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(1000, ErrorMessage = "FieldMaxLength")]
        public String Content { get; set; }

        public String Type { get; set; }

        public DateTime DateBegin { get; set; }

        public DateTime DateEnd { get; set; }

        public bool State { get; set; }

        public List<GeneralAnnouncement> LstAnnouncement { get; set; }

        private readonly AkdemicContext _context;


        public GeneralAnnouncementViewModel()
        {
        }

        public GeneralAnnouncementViewModel(AkdemicContext context)
        {
            _context = context;
            LstAnnouncement = new List<GeneralAnnouncement>();
        }

        public async Task LoadAllData()
        {

            LstAnnouncement = await _context.GeneralAnnouncements.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }

        public async Task LoadData(Guid GeneralAnnouncementId)
        {
            GeneralAnnouncement Announcement = await _context.GeneralAnnouncements.FirstOrDefaultAsync(x => x.Id == GeneralAnnouncementId);
            Title = Announcement.Title;
            Content = Announcement.Content;
            DateBegin = Announcement.DateBegin;
            DateEnd = Announcement.DateEnd;
            Type = Announcement.Type;
            State = Announcement.State == "ACT";
        }
    }
}
