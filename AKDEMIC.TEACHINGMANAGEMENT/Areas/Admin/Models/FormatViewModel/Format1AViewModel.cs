using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.FormatViewModel
{
    public class Format1AViewModel
    {
        public string Faculty { get; set; }

        public string Teacher { get; set; }

        public string Condition { get; set; }

        public string Dedication { get; set; }

        public string Term { get; set; }

        public double TL { get; set; }

        public double TNL { get; set; }

        public string Image { get; set; }

        public int WeekDay { get; set; }

        public List<Format1ARowViewModel> List { get; set; }
    }

    public class Format1ARowViewModel
    {
        public int NumberWeekDay { get; set; }

        public string ClassRoom { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public string Actividad { get; set; }

        public string Faculty { get; set; }

        public string Ubicacion { get; set; }
    }
}
