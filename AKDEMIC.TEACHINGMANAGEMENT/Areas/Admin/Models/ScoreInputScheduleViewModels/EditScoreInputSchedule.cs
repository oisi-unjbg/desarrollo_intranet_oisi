using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ScoreInputScheduleViewModels
{
    public class EditScoreInputSchedule
    {
        public Guid Id { get; set; }
        public Guid TermId { get; set; }
        public Guid? CourseComponentId { get; set; }
        public EditScoreInputScheduleDetail[] Details { get; set; }
    }

    public class EditScoreInputScheduleDetail
    {
        public Guid Id { get; set; }
        public int Unit { get; set; }
        public string InputDateTime { get; set; }
    }
}
