// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Forum
{
    public class ForumViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public Guid ContentId { get; set; }
        public List<ForumFilesViewModel> Files { get; set; }
        public Guid SectionId { get; set; }
        public byte? MaxComments { get; set; }
        public bool Show { get; set; }
        public bool Qualification { get; set; }
    }
    public class ForumFilesViewModel
    {
        public Guid? Id { get; set; }
        public string Url { get; set; }
        public string Name { get; set; }
        public bool Deleted { get; set; }
    }
}
