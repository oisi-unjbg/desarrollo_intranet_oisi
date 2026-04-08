using System;

namespace AKDEMIC.LAURASSIA.ViewModels.Unit
{
    public class ContentViewModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid SectionId { get; set; }
        public Guid CourseUnitId { get; set; }
    }
}
