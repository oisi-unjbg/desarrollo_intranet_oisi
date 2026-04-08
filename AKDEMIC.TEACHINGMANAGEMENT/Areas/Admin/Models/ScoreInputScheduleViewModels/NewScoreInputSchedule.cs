using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ScoreInputScheduleViewModels
{
    public class NewScoreInputSchedule
    {
        public Guid TermId { get; set; }
        public Guid? CourseComponentId { get; set; }
        public NewScoreInputScheduleDetail[] Details { get; set; }
    }

    public class NewScoreInputScheduleDetail
    {
        public int Unit { get; set; }
        public string InputDateTime { get; set; }
    }
}
