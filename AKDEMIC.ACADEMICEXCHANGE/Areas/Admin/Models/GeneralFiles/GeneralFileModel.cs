// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.GeneralFiles
{
    public class GeneralFileModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public IFormFile File { get; set; }

        public string PublicationDate { get; set; }

        public byte Status { get; set; }
        public byte Number { get; set; }

        public string FilePath { get; set; }
    }
}
