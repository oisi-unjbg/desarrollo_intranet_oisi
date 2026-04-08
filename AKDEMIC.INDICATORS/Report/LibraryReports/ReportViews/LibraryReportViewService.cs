using AKDEMIC.INDICATORS.Report.LibraryReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.LibraryReports.ReportViews
{
    public class LibraryReportViewService : CommonReportsService, ILibraryReportViewService
    {
        private readonly AkdemicContext _context;

        public LibraryReportViewService(AkdemicContext context)
        {
            _context = context;

            SystemUrl = InformationSystems.Biblioteca.URL;
            SystemName = InformationSystems.Biblioteca.NAME;
        }

        public IActionResult GetGeneralReportAsView()
        {
            ReportUrl = InformationSystems.Biblioteca.REPORTE_GENERAL_DE_BIBLIOTECA;

            var model = new LibraryReportViewModel();
            CultureInfo ci = Thread.CurrentThread.CurrentCulture;
            TextInfo text = ci.TextInfo; 

            //foreach (var item in InformationSystems.Biblioteca.REPORT_DICTIONARY2)
            //{
            //    HttpWebRequest WebReq = (HttpWebRequest)WebRequest.Create(string.Format(item.Value));
            //    WebReq.Method = "POST";
            //    HttpWebResponse WebResp = (HttpWebResponse)WebReq.GetResponse();

            //    string jsonString;
            //    if (item.Key == InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA)
            //    {
            //        using (Stream stream = WebResp.GetResponseStream())
            //        {
            //            StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
            //            jsonString = reader.ReadToEnd();
            //        }

            //        model.ReportLibrary =
            //            new ReportLibraryItems
            //            {
            //                ReportName = text.ToTitleCase(InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA.ToLower()),
            //            };
            //        ItemLibrary jsonitem = JsonConvert.DeserializeObject<ItemLibrary>(jsonString);
            //        model.ReportLibrary.ListLibrary = jsonitem.result;
            //    }
            //    else if (item.Key == InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA)
            //    {
            //        using (Stream stream = WebResp.GetResponseStream())
            //        {
            //            StreamReader reader = new StreamReader(stream, System.Text.Encoding.UTF8);
            //            jsonString = reader.ReadToEnd();
            //        }
            //        model.ReportCareer =
            //            new ReportCareerItems
            //            {
            //                ReportName = text.ToTitleCase(InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA.ToLower()),
            //            };
            //        ItemCareer jsonitem = JsonConvert.DeserializeObject<ItemCareer>(jsonString);
            //        model.ReportCareer.ListCareer = jsonitem.result;
            //    }
            //}
            return View("Report/Library/ReportViews/GeneralReport", model);
        }
    }
}
