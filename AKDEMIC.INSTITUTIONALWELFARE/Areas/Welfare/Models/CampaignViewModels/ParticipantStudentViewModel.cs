using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.CampaignViewModels
{
    public class ParticipantStudentViewModel
    {
        public string Fullname { get; set; }
        public string Dni { get; set; }
        public string Phone { get; set; }
        public string Comment { get; set; }
        public int type { get; set; }
        public Guid GuIdStudent { get; set; }
    }

    public class ParticipantViewModel
    {
        public Guid Id { get; set; }
        public string Fullname { get; set; }
        public string Dni { get; set; }
        public string Phone { get; set; }
        public string Comment { get; set; }
        public int type { get; set; }
    }
}
