using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Generals
{
    public class RoleManual
    {
        public Guid Id { get; set; }

        public string RoleId { get; set; }

        public int Solution { get; set; }

        public string FileUrl { get; set; }

        public ApplicationRole Role { get; set; }
    }
}
