using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.SubMenuViewModels
{
    public class SubMenuViewModel
    {
        public string Name { get; set; }
        public byte Menu { get; set; }
        public string Content { get; set; }
        public Guid? Id { get; set; }
        public List<SubMenuFileViewModel> Files { get; set; }
    }
}
