using System;

namespace AKDEMIC.LAURASSIA.ViewModels.Unit
{
    public class ActivityViewModel
    {
        public Guid Id { get; set; }
        public string Url { get; set; }
        public byte Type { get; set; }
        public string Name { get; set; }
        public Guid SectionId { get; set; }
        public Guid? ContentId { get; set; }
        public string Activity { get; set; }
        public bool Show { get; set; }
        public string GoogleId { get; set; }
        public DateTime? Date { get; set; }
        public bool Owner { get; set; }
    }
}
