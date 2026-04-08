// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Xml.Serialization;

namespace AKDEMIC.LAURASSIA.Services.BigBlueButton.Models
{
    [Serializable]
    public class Attendee
    {
        [XmlElement("userID")]
        public string UserId { get; set; }

        [XmlElement("fullName")]
        public string FullName { get; set; }

        [XmlElement("role")]
        public string Role { get; set; }

        [XmlElement("isPresenter")]
        public bool IsPresenter { get; set; }

        [XmlElement("isListeningOnly")]
        public bool IsListeningOnly { get; set; }

        [XmlElement("hasJoinedVoice")]
        public bool HasJoinedVoice { get; set; }
        [XmlElement("hasVideo")]
        public bool HasVideo { get; set; }
        [XmlElement("clientType")]
        public object CustomData { get; set; }
    }
}
