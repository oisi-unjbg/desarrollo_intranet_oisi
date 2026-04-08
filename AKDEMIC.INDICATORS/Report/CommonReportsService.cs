using AKDEMIC.INDICATORS.Report.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report
{
    public abstract class CommonReportsService
    {
        protected string SystemUrl { get; set; }
        protected string SystemName { get; set; }
        protected string ReportUrl { get; set; }

        protected FileContentResult File(byte[] fileContents, string contentType, string fileDownloadName)
            => new FileContentResult(fileContents, contentType)
            {
                FileDownloadName = fileDownloadName
            };

        protected ViewResult View<T>(string viewName, T reportModel) where T : class
            => new ViewResult
            {
                ViewName = viewName,
                ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = new CommonReportServiceModel<T>(reportModel)
                    {
                        SystemUrl = SystemUrl,
                        SystemName = SystemName,
                        ReportUrl = ReportUrl,
                        ReportName = InformationSystems.SYSTEMS_REPORTS[SystemUrl][ReportUrl]
                    }
                }
            };

        protected OkObjectResult Ok(object value)
            => new OkObjectResult(value);

        protected DinkToPdf.HtmlToPdfDocument GetDinkCommonPortraitConfiguration(string renderedView, DinkToPdf.Orientation? orientation = DinkToPdf.Orientation.Portrait)
            => new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Grayscale,
                    Orientation = orientation,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
                },
                Objects = {
                    new DinkToPdf.ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = renderedView,
                        WebSettings = { DefaultEncoding = "utf-8" }
                    }
                }
            };
    }
}