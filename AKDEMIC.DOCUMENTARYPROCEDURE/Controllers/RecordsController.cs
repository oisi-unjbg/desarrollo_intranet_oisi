// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.PDF.Services.AcademicRecordGenerator;
using AKDEMIC.PDF.Services.CertificateGenerator;
using AKDEMIC.PDF.Services.CertificateMeritOrderGenerator;
using AKDEMIC.PDF.Services.CertificateOfStudiesGenerator;
using AKDEMIC.PDF.Services.CompleteCurriculumGenerator;
using AKDEMIC.PDF.Services.ReportCardGenerator;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Authorize]
    [Route("constancias")]
    public class RecordsController : Controller
    {
        private readonly AkdemicContext _context;
        private readonly IAcademicRecordGeneratorService _academicRecordGeneratorService;
        private readonly ICertificateOfStudiesGeneratorService _certificateOfStudiesGeneratorService;
        private readonly ICompleteCurriculumGeneratorService _completeCurriculumGeneratorService;
        private readonly IReportCardGeneratorService _reportCardGeneratorService;
        private readonly ICertificateGeneratorService _certificateGeneratorService;
        private readonly ICertificateMeritOrderGeneratorService _certificateMeritOrderGeneratorService;

        public RecordsController(
            AkdemicContext context,
            IAcademicRecordGeneratorService academicRecordGeneratorService,
            ICertificateOfStudiesGeneratorService certificateOfStudiesGeneratorService,
            ICompleteCurriculumGeneratorService completeCurriculumGeneratorService,
            IReportCardGeneratorService reportCardGeneratorService,
            ICertificateGeneratorService certificateGeneratorService,
            ICertificateMeritOrderGeneratorService certificateMeritOrderGeneratorService
            )
        {
            _context = context;
            _academicRecordGeneratorService = academicRecordGeneratorService;
            _certificateOfStudiesGeneratorService = certificateOfStudiesGeneratorService;
            _completeCurriculumGeneratorService = completeCurriculumGeneratorService;
            _reportCardGeneratorService = reportCardGeneratorService;
            _certificateGeneratorService = certificateGeneratorService;
            _certificateMeritOrderGeneratorService = certificateMeritOrderGeneratorService;
        }

        [HttpGet("imprimir/{userProcedureId}")]
        public async Task<IActionResult> PrintRecord(Guid userProcedureId)
        {
            var record = await _context.UserProcedures.Where(x => x.Id == userProcedureId)
                .Select(x => x.RecordHistory).FirstOrDefaultAsync();

            var result = new AKDEMIC.PDF.Models.Result();

            switch (record.Type)
            {
                case CORE.Helpers.ConstantHelpers.RECORDS.UPPERTHIRD:
                    {
                        result = await _certificateGeneratorService.GeneratePdf(ConstantHelpers.RECORDS.UPPERTHIRD,record.Id, userProcedureId);
                    }
                    break;

                case CORE.Helpers.ConstantHelpers.RECORDS.ACADEMICRECORD:
                    {
                        result = await _academicRecordGeneratorService.GetAcademicRecordPDF(record.StudentId.Value, userProcedureId, record.Id);
                    }
                    break;

                case CORE.Helpers.ConstantHelpers.RECORDS.CERTIFICATEOFSTUDIES:
                    {
                        result = await _certificateOfStudiesGeneratorService.GetCertificateOfStudiesPDF(record.StudentId.Value, userProcedureId);
                    }
                    break;
                case CORE.Helpers.ConstantHelpers.RECORDS.COMPLETE_CURRICULUM:
                    {
                        result = await _completeCurriculumGeneratorService.GetCompleteCurriculumPDF(record.StudentId.Value, userProcedureId);
                    }
                    break;

                case CORE.Helpers.ConstantHelpers.RECORDS.FIRST_ENROLLMENT:
                    {
                        result = await _certificateGeneratorService.GeneratePdf(ConstantHelpers.RECORDS.FIRST_ENROLLMENT, record.Id, userProcedureId);
                    }
                    break;

                case CORE.Helpers.ConstantHelpers.RECORDS.REPORT_CARD:
                    {
                        result = await _reportCardGeneratorService.GetReportCardPDF(record.StudentId.Value, record.RecordTermId.Value, userProcedureId);
                    }
                    break;

                case CORE.Helpers.ConstantHelpers.RECORDS.CERTIFICATE_MERIT_ORDER:
                    {
                        result = await _certificateMeritOrderGeneratorService.GetCertificateMeritOrderPDF(record.Id, userProcedureId);
                    }
                    break;
                default:
                    {

                        var url = $"{GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.Intranet, false)}registrosacademicos/solicitudes/imprimir/{record.Id}";
                        var httpClient = new HttpClient();
                        var response = await httpClient.GetAsync(url);
                        if (response.IsSuccessStatusCode)
                        {
                            System.Net.Http.HttpContent content = response.Content;
                            var contentStream = await content.ReadAsStreamAsync(); // get the actual content stream
                            return File(contentStream, "application/pdf", "documento.pdf");
                        }
                    }
                    break;
            }

            return File(result.Pdf, "application/pdf", $"{result.PdfName}.pdf");
        }
    }
}
