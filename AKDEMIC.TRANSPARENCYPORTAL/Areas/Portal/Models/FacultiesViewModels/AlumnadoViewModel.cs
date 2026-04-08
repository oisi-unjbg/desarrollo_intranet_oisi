using System;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.FacultiesViewModels
{
    public class AlumnadoViewModel
    {
        public Guid Id { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string Curriculum { get; set; }
        public int QuantityStudents { get; set; }
    }
}
