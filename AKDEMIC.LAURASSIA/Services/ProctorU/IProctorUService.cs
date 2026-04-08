// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.LAURASSIA.Services.ProctorU.Models;

namespace AKDEMIC.LAURASSIA.Services.ProctorU
{
    public interface IProctorUService
    {
        Task<EditTermExameResponse> EditTermExam(Guid termId, string termName, Guid examId, string description, string url, DateTime start, DateTime end, string teacher, string course, int attempts, int duration, bool active, string exam_no = null);
    }
}
