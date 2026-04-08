// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AKDEMIC.ENROLLMENT.ViewModels.ContasoftJobViewModels
{
    [BsonIgnoreExtraElements]
    public class CompanyViewModel
    {
        [BsonId]
        public string Id { get; set; }
        [BsonElement("razonSocial")]
        public string BusinessName { get; set; }
        [BsonElement("ruc")]
        public string RUC { get; set; }
    }
}
