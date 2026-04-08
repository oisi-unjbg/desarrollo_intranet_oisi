using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.GroupViewModels
{
    public class GroupViewModel
    {
        public Guid courseId { get; set; }
        public byte vacants { get; set; }
    }
}
