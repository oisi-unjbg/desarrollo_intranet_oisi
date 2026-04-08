using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.FormatViewModel
{
    public class Format1BViewModel
    {
        public string Career { get; set; }

        public string Teacher { get; set; }

        public string Condition { get; set; }

        public string Dedication { get; set; }

        public string Term { get; set; }

        public double TL { get; set; }

        public double TNL { get; set; }

        public string Image { get; set; }

        public int WeekDay { get; set; }

        public List<Format1BRowViewModel> List { get; set; }
    }

    public class Format1BRowViewModel
    {
        public string Career { get; set; }

        public string ClassRoom { get; set; }

        public string Course { get; set; }

        public string Resolution { get; set; }

        public double HT { get; set; }

        public double HP { get; set; }

        public double TH { get; set; }
    }
}
