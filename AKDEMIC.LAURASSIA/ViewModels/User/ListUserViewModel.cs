using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.User
{
    public class ListUserViewModel
    {
        public List<ApplicationRole> Roles { get; set; }
    }
    public class SupervisorViewModel
    {
        public string UserId { get; set; }
        public Guid? CareerId { get; set; }
        public Guid? DepartmentId { get; set; }
    }
}
