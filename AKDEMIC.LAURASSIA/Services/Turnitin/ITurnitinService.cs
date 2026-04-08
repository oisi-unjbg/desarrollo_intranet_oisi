// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.LAURASSIA.Services.Turnitin.Models;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.Services.Turnitin
{
    public interface ITurnitinService
    {
        Task<AcceptEULA> AcceptEULA(string userId);
        Task<CreateSubmissionResponse> CreateSubmission(string title, string userId, string email, string firstName, string lastName);
        Task<UploadSubmissionResponse> UploadSubmission(Guid submissionId, IFormFile file);
        Task<GetSubmissionInfoResponse> GetSumissionInfo(Guid submissionId);
        Task<GetSimilarityReportResponse> GenerateSimilarityReport(Guid submissionId);
        Task<GetSimilarityReportInfoResponse> GetSimilarityInfo(Guid submissionId);
        Task<CreateViewerLaunchResponse> CreateViewerLaunch(Guid submissionId, string currentUserId, string permission, string firstName, string lastName);
    }
}
