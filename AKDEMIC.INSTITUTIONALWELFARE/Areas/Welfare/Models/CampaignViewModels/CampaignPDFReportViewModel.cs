using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.CampaignViewModels
{
    public class CampaignPDFReportViewModel
    {
        public string PersonInCharge { get; set; }
        public string Topic { get; set; }
        public string Place { get; set; }
        public string DateInitTime { get; set; }
        public string DateFinishTime { get; set; }
        public List<ParticipantPDFReportViewModel> Participants { get; set; }
        public string ImagePathLogo { get; set; }
    }

    public class ParticipantPDFReportViewModel
    {
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Dni { get; set; }
        public string PhoneNumber { get; set; }
        public string Commentary { get; set; }
    }
}
