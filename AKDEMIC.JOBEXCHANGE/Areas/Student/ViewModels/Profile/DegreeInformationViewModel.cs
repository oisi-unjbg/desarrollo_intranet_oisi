using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile
{
    public class DataDegreeViewModel
    {        
        public string DescriptionDegree { get; set; }
        public string InstitutionDegree { get; set; }
        public bool ToSend { get; set; }
    }

    public class DegreeInformationViewModel
    {
        public List<DataDegreeViewModel> ListRendered { get; set; }
    }

    public class DataToReturnPost
    {
        public string Institution { get; set; }
        public string Description { get; set; }
        public Guid StudentId { get; set; }

    }
}


