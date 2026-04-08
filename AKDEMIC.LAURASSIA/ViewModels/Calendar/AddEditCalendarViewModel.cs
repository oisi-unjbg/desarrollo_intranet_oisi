using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels.Calendar
{
    public class AddEditCalendarViewModel
    {
        public Guid CalendarId { get; set; }

        [Required]
        public String Title { get; set; }

        [Required]
        public DateTime DateBegin { get; set; }

        public DateTime? DateEnd { get; set; }

        public String GEventId { get; set; }

        public String HangoutLink { get; set; }

        public Boolean SyncWGoogle { get; set; }

        public Guid? s { get; set; }

        public String UserId { get; set; }
    }
}
