// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Homework
{
    public class HomeworkViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public byte Attempts { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public Guid ContentId { get; set; }
        public bool Turnitin { get; set; }
        public bool Show { get; set; }
        public List<HomeworkFilesViewModel> Files { get; set; }
        public Guid SectionId { get; set; }
        public bool IsGroup { get; set; }
        public bool IsRecovery { get; set; }
        public byte FileExtension { get; set; }
        public byte RubricType { get; set; }
        public List<RubricItemViewModel> Rubrics { get; set; }
        public List<Guid> RecoveryStudents { get; set; }
    }

    public class HomeworkFilesViewModel
    {
        public Guid? Id { get; set; }
        public string Url { get; set; }
        public string Name { get; set; }
        public bool Deleted { get; set; }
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
