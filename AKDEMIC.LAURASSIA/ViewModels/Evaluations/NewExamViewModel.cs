using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels.Evaluations
{
    public class FeedBackExam
    {
        public Guid? FeedBackExamId { get; set; }
        public decimal? Start { get; set; }
        public decimal? End { get; set; }
        public string Text { get; set; }
    }

    public class NewExamViewModel
    {
        public Guid? ExamId { get; set; }

        public Guid SectionId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MaxLength(100, ErrorMessage = "FieldMaxLength")]
        [Display(Name = "EvaluationsAddEvaluationLabelTitle")]
        public string Title { get; set; }

        //[MaxLength(149, ErrorMessage = "FieldMaxLength")]
        [Display(Name = "EvaluationsAddEvaluationLabelDescription")]
        public string Description { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [Display(Name = "EvaluationsAddEvaluationLabelUnit")]
        public Guid ContentId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public string DateBegin { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public string DateEnd { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "EvaluationsAddEvaluationErrorMessageInt")]
        public int Minutes { get; set; }
        public int Attempts { get; set; }
        //public decimal Calification { get; set; }
        public bool Show { get; set; }
        //public bool ShowAll { get; set; }
        //public bool IsPublished { get; set; }
        public List<FeedBackExam> FeedBacksExam { get; set; }
        public bool IsShuffle { get; set; }
        public bool QuestionPaging { get; set; }
        public bool TimePerQuestion { get; set; }
        public bool GoBack { get; set; }
        public bool IsRecovery { get; set; }
        public bool CanEditDates { get; set; }
        public bool CanEdit { get; set; }
        public byte? QuestionLimit { get; set; }
        public List<Guid> RecoveryStudents { get; set; }
    }
}
