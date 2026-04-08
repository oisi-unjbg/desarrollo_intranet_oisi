using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENTITIES.Models.Intranet
{
    public class TeacherEvaluationToken : Entity, ITimestamp
    {
        public int Id { get; set; }
        public string TeacherId { get; set; }
        public Teacher Teacher { get; set; }
        public Guid SectionId { get; set; }
        public Section Section { get; set; }
        public Guid? EvaluationId { get; set; }
        public Enrollment.Evaluation Evaluation { get; set; }
        public Guid? CourseUnitId { get; set; }
        public CourseUnit CourseUnit { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Email { get; set; }
        public string CodeHash { get; set; }
    }
}
