// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.ViewModels.Evaluations
{
    public class AnswerViewModel
    {
        public Guid? AlternativeId { get; set; }
        public bool? IsValid { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        //public IFormFile File { get; set; }
        //public bool DeleteFile { get; set; }
        public decimal Percentage { get; set; }
    }
    public class SubQuestionViewModel
    {
        public Guid? SubQuestionId { get; set; }
        public string Description { get; set; }
        public string Answer { get; set; }
        public bool IsDistractor { get; set; }

    }
    public class NumberViewModel
    {
        public Guid? NumberId { get; set; }
        public decimal? Answer { get; set; }
        public decimal? Error { get; set; }
        public decimal? Value { get; set; }
    }
    public class NumberViewModel2
    {
        public Guid? NumberId { get; set; }
        public string Answer { get; set; }
        public string Error { get; set; }
        public string Value { get; set; }
    }
    public class ChoiceViewModel
    {
        public Guid? ChoiceId { get; set; }
        public string Description { get; set; }
        public bool Selected { get; set; }
    }
    public class GroupChoiceViewModel
    {
        public Guid? GroupChoiceId { get; set; }
        public List<ChoiceViewModel> Choices { get; set; }
    }
    public class SubImagenViewModel
    {
        public Guid? SubImageId { get; set; }
        public string ImageRoute { get; set; }
        public decimal X { get; set; }
        public decimal Y { get; set; }
        public decimal W { get; set; }
        public decimal H { get; set; }
        public decimal A { get; set; }
    }
    public class SubInputsViewModel
    {
        public Guid? SubInputId { get; set; }
        public string Answer { get; set; }
        public decimal X { get; set; }
        public decimal Y { get; set; }
        public decimal W { get; set; }
        public decimal H { get; set; }
        public decimal A { get; set; }
    }


    public class AlternativeCalculatedViewModel
    {
        public Guid? CalculadaId { get; set; }
        public Guid? QuestionId { get; set; }
        public string Formula { get; set; }
        public decimal Calification { get; set; }
        public decimal Error { get; set; }
    }
    public class VariableViewModel
    {
        public Guid? QuestionId { get; set; }
        public Guid? VariableId { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public string Name { get; set; }
    }
    public class AddQuestionTypeViewModel
    {
        public Guid? QuestionId { get; set; }
        public string Description { get; set; }
        public byte RubricType { get; set; }
        public decimal? Value { get; set; }
        public int? Duration { get; set; }
        public string Type { get; set; }
        public Guid? ExamId { get; set; }
        public string ImageRoute { get; set; }
        public decimal W { get; set; }
        public decimal H { get; set; }
        public decimal A { get; set; }
        public IFormFile File { get; set; }
        public bool FileNeeded { get; set; }
        public bool Valedpercentage { get; set; }
        public string StringFile { get; set; }
        public string FeedbackLow { get; set; }
        public string FeedbackMedium { get; set; }
        public string FeedbackHigh { get; set; }
        public List<AnswerViewModel> Alternatives { get; set; }
        public List<SubQuestionViewModel> SubQuestions { get; set; }
        public List<NumberViewModel> Numbers { get; set; }
        public List<GroupChoiceViewModel> GroupChoices { get; set; }
        public List<SubImagenViewModel> SubImagens { get; set; }
        public List<SubInputsViewModel> SubInputs { get; set; }
        #region Calculated
        public string Format { get; set; } //Used Calc
        public int? Count { get; set; } //Used Calc
        public List<AlternativeCalculatedViewModel> AlternativesCalc { get; set; } //calculated
        public List<VariableViewModel> Variables { get; set; } //calculated
        #endregion Calculated
        public List<RubricItemViewModel> Rubrics { get; set; }
    }

    public class RubricItemViewModel
    {
        public Guid? Id { get; set; }
        public string Description { get; set; }
        public string Score { get; set; }
        public bool Deleted { get; set; }
        public List<RubricDetailViewModel> Details { get; set; }
    }

    public class RubricDetailViewModel
    {
        public Guid? Id { get; set; }
        public string Description { get; set; }
        public string Score { get; set; }
        public bool Deleted { get; set; }
    }
}
