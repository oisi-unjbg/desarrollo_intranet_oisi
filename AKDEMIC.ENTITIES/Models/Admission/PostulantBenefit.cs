using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Generals;
using System;

namespace AKDEMIC.ENTITIES.Models.Admission
{
    public class PostulantBenefit : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Document { get; set; }

        public string ParentUserId { get; set; }
        public ApplicationUser ParentUser { get; set; }

        public Guid ApplicationTermId { get; set; }
        public ApplicationTerm ApplicationTerm { get; set; }
    }
}
