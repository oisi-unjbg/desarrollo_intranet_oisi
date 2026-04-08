using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CompentencieViewModels
{
    public class CompetencieViewModel
    {
        public Guid? Id { get; set; }
        public byte Type { get; set; }
        public string Name { get; set; }
    }
}
