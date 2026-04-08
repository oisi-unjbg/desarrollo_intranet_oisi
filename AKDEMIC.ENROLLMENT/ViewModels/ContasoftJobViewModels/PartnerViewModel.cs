// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AKDEMIC.ENROLLMENT.ViewModels.ContasoftJobViewModels
{

    [BsonIgnoreExtraElements]
    public class PartnerViewModel
    {
        [BsonId]
        public string Id{ get; set; }
        [BsonElement("_idCompania")]
        public string CompanyId { get; set; }
        [BsonElement("razonSocial")]
        public string BusinessName { get; set; }
        [BsonElement("tipo")]
        public string Type { get; set; }
        [BsonElement("numeroDocumento")]
        public string Document { get; set; }
        [BsonElement("tipoDocumento")]
        public string DocumentType { get; set; }
        [BsonElement("facturacionConIgv")]
        public bool BillingWithIgv { get; set; }
        [BsonElement("codigoAkdemic")]
        public string[] Usernames { get; set; }
    }
}
