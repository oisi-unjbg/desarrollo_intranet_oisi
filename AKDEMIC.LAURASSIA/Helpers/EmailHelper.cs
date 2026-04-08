using AKDEMIC.CORE.Helpers;
using System;
using System.Collections.Generic;
using System.Text.Encodings.Web;
namespace AKDEMIC.LAURASSIA.Helpers
{
    public static class EmailHelper
    {
        private static string Theme = GeneralHelpers.GetInstitutionAbbreviation();
        private static string Company = GeneralHelpers.GetInstitutionName();

        public static string Style_buttton = "display: inline-block; padding: 11px 30px; margin: 20px 0px 30px; font-size: 15px; color: #fff; background-color:" + THEME_PARAMETERS.COLORS[Theme] + "; border-radius: 5px;text-decoration:none";
        public static string TemplateEmail(string image, string link, string titleButton, string title, String body)
        {
            return "<div class='example-emails margin-bottom-50'>" +
                        "<div width = '100%' style='background: " + THEME_PARAMETERS.COLORS[Theme] + "; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style = 'max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='" + image + "' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                        "<td style = 'text-align: right; vertical-align: middle;' >" +
                                            "<span style='color: #a09bb9;'> Aula Virtual </span>" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style = 'padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody><tr>" +
                                            "<td>" +
                                                "<h5 style= 'margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 18px;margin-top: 15px;'>" + title + "</h5>" +
                                                "<p>" + body + "</p>" +
                                                "<div style = 'text-align: center'>" +
                                                    "<a href= '" + HtmlEncoder.Default.Encode(link) + "' style='" + Style_buttton + "'>" +
                                                        titleButton +
                                                    "</a>" +
                                                "</div>" +
                                                "<p style='margin-bottom: 5px;'>Gracias por usar nuestro sistema.</p>" +
                                                "<p style='font-size:12px;color:#d7d7d7;margin-top: 9px;'>" + Company + "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "</tbody>" +
                                    "</table>" +
                                "</div>" +
                                "<div style = 'text-align: center; font-size: 12px; color: #a09bb9; margin-top: 20px'>" +
                                    "<p style='line-height:17px;margin:0px'>" + Company + "</p>" +
                                    "<p style='line-height:17px;margin:0px'> Powered by Oficina de Tecnologías de Información </p>" +
                                "</div>" +
                            "</div>" +
                        "</div>" +
                    "</div>";
        }
        public static String TemplateEmail(string image, string title, string body)
        {
            return "<div class='example-emails margin-bottom-50'>" +
                        "<div width = '100%' style='background: " + THEME_PARAMETERS.COLORS[Theme] + "; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style = 'max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='" + image + "' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                        "<td style = 'text-align: right; vertical-align: middle;' >" +
                                            "<span style='color: #a09bb9;'> Aula Virtual </span>" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style = 'padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody><tr>" +
                                            "<td>" +
                                                "<h5 style= 'margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 18px;margin-top: 15px;'>" + title + "</h5>" +
                                                "<p>" + body + "</p>" +
                                                "<br>" +
                                                "<p style='margin-bottom: 5px;'>Gracias por usar nuestro sistema.</p>" +
                                                "<p style='font-size:12px;color:#d7d7d7;margin-top: 9px;'>" + Company + "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "</tbody>" +
                                    "</table>" +
                                "</div>" +
                                "<div style = 'text-align: center; font-size: 12px; color: #a09bb9; margin-top: 20px'>" +
                                    "<p style='line-height:17px;margin:0px'>" + Company + "</p>" +
                                    "<p style='line-height:17px;margin:0px'> Powered by Oficina de Tecnologías de Información </p>" +
                                "</div>" +
                            "</div>" +
                        "</div>" +
                    "</div>";
        }
        public static String TemplateEmailToUser(string image, String title, String body)
        {
            return "<div class='example-emails margin-bottom-50'>" +
                        "<div width = '100%' style='background: " + THEME_PARAMETERS.COLORS[Theme] + "; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style = 'max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='" + image + "' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                        "<td style = 'text-align: right; vertical-align: middle;' >" +
                                            "<span style='color: #a09bb9;'> Aula Virtual </span>" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style = 'padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody><tr>" +
                                            "<td>" +
                                                "<p style= 'margin-bottom: 20px;margin-top: 15px;'>" + title + "</p>" +
                                                "<p>" + body + "</p>" +
                                                "<br>" +
                                                "<p style='margin-bottom: 5px;'>Gracias por usar nuestro sistema.</p>" +
                                                "<p style='font-size:12px;color:#d7d7d7;margin-top: 9px;'>" + Company + "</p>" +
                                            "</td>" +
                                        "</tr>" +
                                        "</tbody>" +
                                    "</table>" +
                                "</div>" +
                                "<div style = 'text-align: center; font-size: 12px; color: #a09bb9; margin-top: 20px'>" +
                                    "<p style='line-height:17px;margin:0px'>" + Company + "</p>" +
                                    "<p style='line-height:17px;margin:0px'> Powered by Oficina de Tecnologías de Información </p>" +
                                "</div>" +
                            "</div>" +
                        "</div>" +
                    "</div>";
        }
    }
    public static class THEME_PARAMETERS
    {
        public static Dictionary<string, string> COLORS = new Dictionary<string, string>()
        {
            { "UNJBG", "#a40100" },
        };
    }
}
