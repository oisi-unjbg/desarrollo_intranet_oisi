// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Linq;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;

namespace AKDEMIC.COMPLAINTSBOOK.Helpers
{
    public class EmailHelpers
    {
        public static string theme = GeneralHelpers.GetInstitutionAbbreviation().ToLower();
        public static string logo_company = "/images/themes/" + theme.ToLower() + "/logo.png";
        public string EmailFormat(string systemUrl, byte status, string response, string code, List<ComplaintFile> complaintFiles)
        {
            var files = new List<string>();
            foreach (var item in complaintFiles)
            {
                files.Add($"<li><a target='_blank' href='{Flurl.Url.Combine(systemUrl, "descargar", item.FileUrl)}'>{item.Name}</a</li>");
            }

            string a = "<div class='example-emails margin-bottom-50'>" +
          "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
              "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                  "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                      "<tr>" +
                          "<td style = 'vertical-align: top;'>" +
                              "<img src='" + Flurl.Url.Combine(systemUrl, logo_company) + "' style='height:65px; margin-top:-17px' />" +
                          "</td>" +
                      "</tr>" +
                  "</table>" +
                  "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                      "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                          "<tbody>" +
                              "<tr>" +
                                  "<td>" +
                                      "<div style='text-align: center'>" +
                                          "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>" +
                                                $"Estimado Usuario, el reclamo con código {code} ha sido {ConstantHelpers.COMPLAINT_BOOK.STATUS.VALUES[status]}" +
                                          "</h4>" +
                                      "</div>" +
                                      "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                          $"{response}" +
                                      "</div>" +
                                      "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                        "<ul>" +
                                        $"{string.Join(" ",files)}" +
                                        "</ul>" +
                                      "</div>" +
                                      "<div style='text-align: center;color:#a09bb9'>" +
                                      //"<p style='line-height:17px;margin:0px'> Powered by Oficina de Tecnologías de Información </p>" +
                                      "</div>" +
                                  "</td>" +
                              "</tr>" +
                          "</tbody>" +
                      "</table>" +
                  "</div>" +
              "</div>" +
          "</div>" +
      "</div>";
            return a;
        }
    }
}
