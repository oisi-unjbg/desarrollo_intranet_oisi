using Microsoft.AspNetCore.Hosting;
using HtmlAgilityPack;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using Tesseract;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.Sunat
{
    public class SunatService : ISunatService
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public SunatService(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }

        public QueryByRucResponse GetResponse(string ruc)
        {
            var cookie = new CookieContainer();

            var hasSucced = 0;

            var request = (HttpWebRequest)WebRequest.Create("http://e-consultaruc.sunat.gob.pe/cl-ti-itmrconsruc/captcha?accion=image");
            request.CookieContainer = cookie;

            var attempts = 0;

            QueryByRucResponse response = null;
            do
            {
                try
                {
                    var captcha = "";

                    using (var engine = new TesseractEngine(Path.Combine(_hostingEnvironment.WebRootPath, "tessdata"), "eng", EngineMode.Default))
                    {
                        using (var image = new Bitmap(((HttpWebResponse)request.GetResponse()).GetResponseStream()))
                        {
                            using (var page = engine.Process(image))
                            {
                                captcha = page.GetText();
                            }
                        }
                    }
                    //DNI : http://e-consultaruc.sunat.gob.pe/cl-ti-itmrconsruc/jcrS00Alias?accion=consPorTipdoc&nrodoc=70184949&codigo=GCJN&tipdoc=1
                    var queryRequest = (HttpWebRequest)WebRequest.Create(String.Format("http://e-consultaruc.sunat.gob.pe/cl-ti-itmrconsruc/jcrS00Alias?accion=consPorRuc&nroRuc={0}&codigo={1}&tipdoc=1", ruc.Trim(), captcha));
                    queryRequest.CookieContainer = cookie;

                    using (var sr = new StreamReader(((HttpWebResponse)queryRequest.GetResponse()).GetResponseStream(), Encoding.UTF8))
                    {
                        response = new QueryByRucResponse();
                        response.Ruc = ruc;

                        var line = "";
                        var sb = new StringBuilder();

                        while ((line = sr.ReadLine()) != null)
                        {
                            sb.Append(line);
                        }

                        var htmlDoc = new HtmlDocument();
                        htmlDoc.LoadHtml(sb.ToString());
                        var node = htmlDoc.DocumentNode.SelectNodes("//table[@class='form-table']").First();
                        var tds = node.SelectNodes("//tr//td").ToList();

                        for (var i = 0; i < 36; i++)
                        {
                            if (tds[i].InnerText.Contains("RUC:"))
                                response.RazSoc = getText(tds[i + 1].InnerText.Trim()).Split('-')[1].Trim();
                            if (tds[i].InnerText.Contains("Tipo de Documento"))
                                response.NaturalOptional = getText(tds[i + 1].InnerText.Trim());
                            if (tds[i].InnerText.Contains("Estado "))
                                response.Estado = getText(tds[i + 1].InnerText.Trim());
                            if (tds[i].InnerText.Contains("Condici"))
                                response.Condicion = getText(tds[i + 1].InnerText.Trim());
                            if (tds[i].InnerText.Contains("Domicilio Fiscal:"))
                                response.Domicilio = getText(tds[i + 1].InnerText.Trim());
                        }
                        hasSucced = 1;
                        attempts = 0;
                    }

                }
                catch (Exception)
                {
                    hasSucced = -1;
                    attempts++;
                }
            } while (hasSucced != 1 && attempts < 5);

            if (hasSucced == 1 && attempts < 5) return response;

            throw new Exception("No se pudo obtener datos, intente otra vez.");
        }

        private static string getText(string data)
        {
            while (data.Contains("  "))
            {
                data = data.Replace("  ", " ");
            }
            return data;
        }
    }
}
