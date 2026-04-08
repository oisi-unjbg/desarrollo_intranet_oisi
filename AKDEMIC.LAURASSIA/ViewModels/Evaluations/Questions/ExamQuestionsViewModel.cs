using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Evaluations.Questions
{

    #region Question_ViewModel

    #region Types
    public class NumericViewModel
    {

    }
    public class DraggableImageViewModel
    {
        public Guid? DraggableImageId { get; set; } //DropZonesTextId
        public String DraggableImage { get; set; } //DropZonesTextId
        public Decimal? DraggableImageWidth { get; set; } //DropZonesTextId
        public Decimal? DraggableImageHeight { get; set; } //DropZonesTextId

    }
    public class DropZonesImageViewModel
    {
        public Guid? DropZonesImageId { get; set; } //DropZonesTextId
        public Decimal? DropZonesWidth { get; set; } //DropZonesTextId
        public Decimal? DropZonesHeight { get; set; } //DropZonesTextId

    }

    public class DraggableTextViewModel
    {
        public Guid? DraggableTextId { get; set; } //DropZonesTextId

        public String DraggableText { get; set; }
    }
    public class DropZonesTextViewModel
    {
        public Guid? DropZonesTextId { get; set; } //DropZonesTextId

    }

    #endregion Types

    public class QuestionTypeViewModel
    {
        public Guid? QuestionId { get; set; } //Idquestion
        public String Description { get; set; } //text  in the view is show for reference && its generated in the view
        public Decimal? QuestionScore { get; set; } //Score of Question
        
        public Boolean? Sort { get; set; }
        public String TypeQuestion { get; set; } //Type: MCO,CAL,NUM,VOF,EN,DDI,DDT,Pair,LW && DDT

        public String TextEssay { get; set; }

        #region Question_Type_DDI
        public String BackGroundImageSrc { get; set; }
        public List<DraggableImageViewModel> ListDraggableImages { get; set; }
        public List<DropZonesImageViewModel> ListDropZonesImages { get; set; }
        #endregion Question_Type_DDI

        #region Question_Type_DDT
        public List<DraggableTextViewModel> ListDraggableTexts { get; set; }
        public List<DropZonesTextViewModel> ListDropZonesTexts { get; set; }
        #endregion Question_Type_DDI
        
        #region Feedback
        public String BadFeedBack { get; set; }
        public String NotQuieteGoodFeedBack { get; set; }
        public String GoodFeedBack { get; set; }
        #endregion Feedback

        public List<AnswerViewModel> Answers { get; set; } //
        public List<SubQuestionViewModel> SubQuestions { get; set; } //

        public List<NumberViewModel> Numeric { get; set; } //

        public List<GroupChoiceViewModel> GroupChoices { get; set; } //
        
        public List<AlternativeCalculatedViewModel> AlternativesCalculated { get; set; }
    }

    #endregion Question_ViewModel
    public class FeedbackExanViewModel
    {
        public Decimal PorPuntaje { get; set; }
        public String Feedback { get; set; }

    }
    public class ExamQuestionsViewModel
    {
        public Guid? ExamQuestionsId { get; set; } 
        public String Description { get; set; } 

        public Decimal? MaxScore { get; set; } 
        public Decimal? ObtainedScore { get; set; } 


        public DateTime? DateStartExam { get; set; } 
        public DateTime? DateFinishtExam { get; set; } 

        public List<FeedbackExanViewModel> FeedBackExam { get; set; }

        public String Type { get; set; } 
        public Guid? ExamId { get; set; } 
        public String ImageRoute { get; set; }
        public String Formula { get; set; }
        public Decimal? Error { get; set; }
        public String TypeNumber { get; set; }
        public int? NumberDecimals { get; set; }
        public String Format { get; set; }
        public String Essay { get; set; }
        public String RetroAlimnetacionInCorrecta { get; set; }
        public String RetroAlimnetacionParcialmenteCorrecta { get; set; }
        public String RetroAlimnetacionCorrecta { get; set; }

        public List<AnswerViewModel> Answers { get; set; }
        public List<SubQuestionViewModel> SubQuestions { get; set; } 
        public List<NumberViewModel> Numbers { get; set; } 
        public List<GroupChoiceViewModel> GroupChoices { get; set; } 
        public List<SubImagenViewModel> SubImagens { get; set; }
        public List<AlternativeCalculatedViewModel> AlternativesCalculated { get; set; }

    }
}