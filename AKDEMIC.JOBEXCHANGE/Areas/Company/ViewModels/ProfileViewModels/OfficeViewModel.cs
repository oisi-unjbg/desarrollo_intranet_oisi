using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.ProfileViewModels
{
    public class OfficeViewModel
    {
        public class DataOfficelViewModel
        {
            public Guid DistrictId { get; set; }
            public string Description { get; set; }
            public string Address { get; set; }
        }

        public class LstOfficeViewModel
        {
            public List<DataOfficelViewModel> ListRendered { get; set; }
        }
    }
}
