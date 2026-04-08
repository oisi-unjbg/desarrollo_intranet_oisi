// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel;
using System.Xml;
using System.Xml.Serialization;
using AKDEMIC.LAURASSIA.Services.Utility;

namespace AKDEMIC.LAURASSIA.Services.BigBlueButton.Models
{
    [Serializable]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(ElementName = "response", IsNullable = false, Namespace = "")]
    public class Response
    {
        [XmlElement("returncode")]
        public string ReturnCode { get; set; }
        [XmlElement("version")]
        public string Version { get; set; }
        [XmlElement("messageKey")]
        public string MessageKey { get; set; }
        [XmlElement("message")]
        public string Message { get; set; }

        public static T Parse<T>(string xml) where T : Response
        {
            return XmlSerializeHelper.Deserialize<T>(xml);
        }
    }
}
