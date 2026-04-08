using AKDEMIC.CORE.Helpers;
using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Helpers
{
    public static class EmailHelper
    {
        public static string theme = GeneralHelpers.GetInstitutionAbbreviation().ToLower();
        public static string projectName = ConstantHelpers.Project.NAME;
        public static string logo_company = "https://akdemic-bolsa2.azurewebsites.net/images/themes/" + theme.ToLower() + "/logo.png";
        //public static string logo_enchufate = "https://akdemic-bolsa2.azurewebsites.net/images/login/enchufate.png";
        //public static string buttonColor = @THEME_PARAMETERS.COLORS[GeneralHelpers.GetInstitutionAbbreviation()];

        public static String SurveyEmail(string url)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
                        "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='"+url+"/images/themes/"+ theme+"/logo.png' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody>" +
                                            "<tr>" +
                                                "<td>" +
                                                    "<div style='text-align: center'>" +
                                                        "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>Estimado usuario, se ha generado una encuesta en el "+ projectName + "</h4>" +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Recuerda que es muy importante que respondas tu encuesta en el plazo indicado, ya que esta nos ayuda a mejorar el servicio que brindamos a todos nuestros usuarios." +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Podrás acceder al sistema al hacer click en el botón que te enviamos en este correo, <b>te recordamos que este es un mensaje automático y no es necesario responder a este correo.</b> "+
                                                    "</div>" +
                                                    "<div style='text-align: center'>"+
                                                        "<a href='"+url+ "' style='display:inline-block;padding:11px 30px;margin:20px 0px 30px;font-size:15px;color:#fff;background-color:#2c2e49;border-radius:5px;text-decoration:none'>" +
                                                            "Acceder al Sistema" +
                                                        "</a>" +
                                                    "</div>" +
                                                    "<div style='text-align: center;color:#a09bb9'>" +
                                                        "<p style='line-height:17px;margin:0px'> Powered by Oficina de Tecnologías de Información </p>" +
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

        public static String ForgotPassword(string url, string recoveryLink)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
            "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                    "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                        "<tr>" +
                            "<td style = 'vertical-align: top;'>" +
                                "<img src='" + url + "/images/themes/" + theme + "/logo.png' style='height:65px; margin-top:-17px' />" +
                            "</td>" +
                        "</tr>" +
                    "</table>" +
                    "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                        "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                            "<tbody>" +
                                "<tr>" +
                                    "<td>" +
                                        "<div style='text-align: center'>" +
                                            "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>Estimado Usuario, has solicitado un cambio de contraseña en el " + projectName + "</h4>" +
                                        "</div>" +
                                        "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                            "Si no fuiste tú, comunicate con la oficina de tecnología de la Universidad." +
                                        "</div>" +
                                        "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                            "Podrás recuperar tu contraseña al hacer click en el botón que te enviamos en este correo, <b>te recordamos que este es un mensaje automático y no es necesario responder a este correo.</b> " +
                                        "</div>" +
                                        "<div style='text-align: center'>" +
                                            "<a href='" + recoveryLink + "' style='display:inline-block;padding:11px 30px;margin:20px 0px 30px;font-size:15px;color:#fff;background-color:#2c2e49;border-radius:5px;text-decoration:none'>" +
                                                "Recuperar Contraseña" +
                                            "</a>" +
                                        "</div>" +
                                        "<div style='text-align: center;color:#a09bb9'>" +
                                            "<p style='line-height:17px;margin:0px'> Powered by Oficina de Tecnologías de Información </p>" +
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

        public static String CompanyRegisterConfirmation(string url)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
            "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                    "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                        "<tr>" +
                            "<td style = 'vertical-align: top;'>" +
                                "<img src='" + url + "/images/themes/" + theme + "/logo.png' style='height:65px; margin-top:-17px' />" +
                            "</td>" +
                        "</tr>" +
                    "</table>" +
                    "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                        "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                            "<tbody>" +
                                "<tr>" +
                                    "<td>" +
                                        "<div style='text-align: center'>" +
                                            "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>Estimado Usuario, se ha registrado como Empresa en el " + projectName + "</h4>" +
                                        "</div>" +
                                        "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                            "Gracias por registrarte, Ahora podrás crear ofertas laborales en nuestro sistema." +
                                        "</div>" +
                                        "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                            "Podrás acceder al sistema al hacer click en el botón que te enviamos en este correo, <b>te recordamos que este es un mensaje automático y no es necesario responder a este correo.</b> " +
                                        "</div>" +
                                        "<div style='text-align: center'>" +
                                            "<a href='" + url + "' style='display:inline-block;padding:11px 30px;margin:20px 0px 30px;font-size:15px;color:#fff;background-color:#2c2e49;border-radius:5px;text-decoration:none'>" +
                                                "Acceder al Sistema" +
                                            "</a>" +
                                        "</div>" +
                                        "<div style='text-align: center;color:#a09bb9'>" +
                                            "<p style='line-height:17px;margin:0px'> Powered by Oficina de Tecnologías de Información </p>" +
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

        public static String CompanyRegister(string url, string registerLink)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
            "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                    "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                        "<tr>" +
                            "<td style = 'vertical-align: top;'>" +
                                "<img src='" + url + "/images/themes/" + theme + "/logo.png' style='height:65px; margin-top:-17px' />" +
                            "</td>" +
                        "</tr>" +
                    "</table>" +
                    "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                        "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                            "<tbody>" +
                                "<tr>" +
                                    "<td>" +
                                        "<div style='text-align: center'>" +
                                            "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>Estimado, has recibido una invitación a crearte un usuario en el " + projectName + "</h4>" +
                                        "</div>" +
                                        "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                            "En nuestro sistema, podrás crear ofertas laborales, para potenciar tu negocio con alumnos de la más alta calidad educativa." +
                                        "</div>" +
                                        "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                            "Podrás registrarte en el sistema al hacer click en el boton que te enviamos, <b>te recordamos que este es un mensaje automático y no es necesario responder a este correo.</b> " +
                                        "</div>" +
                                        "<div style='text-align: center'>" +
                                            "<a href='" + registerLink + "' style='display:inline-block;padding:11px 30px;margin:20px 0px 30px;font-size:15px;color:#fff;background-color:#2c2e49;border-radius:5px;text-decoration:none'>" +
                                                "Registrarse" +
                                            "</a>" +
                                        "</div>" +
                                        "<div style='text-align: center;color:#a09bb9'>" +
                                            "<p style='line-height:17px;margin:0px'> Powered by Oficina de Tecnologías de Información </p>" +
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
