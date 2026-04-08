// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

//using BigBlueButtonApi.Responses;

using System.Collections.Generic;
using AKDEMIC.LAURASSIA.Services.BigBlueButton.Models;

namespace AKDEMIC.LAURASSIA.Services.BigBlueButton
{
    public interface IBigBlueButtonService
    {
        MeetingCreateResponse Create(string meetingId, string name, string welcome, double duration, string logoutUrl, bool record = true, bool allowStartStopRecording = true, bool autoStartRecording = false, string meetingEndUrl = null, string recordingEndUrl = null);
        string Join(string meetingId, string name, string userId, string password, bool redirect = true);
        Response End(string meetingId, string password);
        //MeetingInfoResponse GetMeetingInfo(string meetingId, string password);
        //GetMeetingResponse GetMeetings();
        List<RecordingsResult> GetRecordings(string meetingId = null, string recordId = null);
        //IsMeetingRunningResponse IsMeetingRunning(string meetingId);
    }
}
