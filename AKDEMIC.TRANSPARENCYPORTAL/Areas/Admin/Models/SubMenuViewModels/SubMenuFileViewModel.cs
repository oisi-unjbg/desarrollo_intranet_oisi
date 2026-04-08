using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.SubMenuViewModels
{
    public class SubMenuFileViewModel
    {
        public string Name { get; set; }
        public IFormFile File { get; set; }
    }
}
