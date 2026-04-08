// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace AKDEMIC.LAURASSIA.Services.BigBlueButton.Models
{
    /// <remarks />
    [Serializable]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "response", IsNullable = false, Namespace = "")]
    public class IsMeetingRunningResponse : Response
    {
        [XmlElement("running")]
        public bool Running { get; set; }
    }
}
