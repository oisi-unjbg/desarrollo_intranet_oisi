using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicProgramViewModel
{
    public class NewAcademicProgramViewModel
    {
        public Guid CareerId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsProgram { get; set; }
        public string SuneduCode { get; set; }
        public byte Type { get; set; }
    }
}
