// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.ViewModels.Homework
{
    public class StudentHomeworkScore
    {
        public Guid HomeworkStudentId { get; set; }
        public Guid S { get; set; }
        public Guid H { get; set; }
        public decimal Score { get; set; }
        public string Feedback { get; set; }
        public List<Rubric> Scores { get; set; }
        public Feedback File { get; set; }
    }
    public class Rubric
    {
        public Guid? RubricDetailId { get; set; }
        public decimal Value { get; set; }
        public Guid Id { get; set; }
    }
    public class Feedback
    {
        public Guid? Id { get; set; }
        public IFormFile File { get; set; }
        public string Name { get; set; }
    }
}
