using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.ProfileViewModels
{
    public class ChannelTypeViewModel
    {

        public class DataTypeChannelViewModel
        {
            public byte Channel { get; set; }
            public string Description { get; set; }
        }

        public class TypeChannelViewModel
        {
            public List<DataTypeChannelViewModel> ListRendered { get; set; }
        }
    }
}
