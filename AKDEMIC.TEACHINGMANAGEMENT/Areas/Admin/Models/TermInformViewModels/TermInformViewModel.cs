using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TermInformViewModels
{
    public class TermInformViewModel
    {
        public string DateStart { get; set; }
        public string DateEnd { get; set; }
        public byte Type { get; set; }
        public byte RequestType { get; set; }
    }
}
