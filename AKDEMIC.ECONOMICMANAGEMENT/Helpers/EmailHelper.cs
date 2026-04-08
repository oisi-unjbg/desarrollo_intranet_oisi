using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Helpers
{
    public static class EmailHelper
    {
        public static string theme = CORE.Helpers.GeneralHelpers.GetInstitutionAbbreviation();
        public static string projectName = ConstantHelpers.Project.NAME;
        public static string logo_company = "https://akdemic-ginteres.azurewebsites.net/images/themes/" + theme.ToLower() + "/logo.png";
        public static string logo_enchufate = "https://akdemic-ginteres.azurewebsites.net/images/login/logo.svg";
        public static string buttonColor = @THEME_PARAMETERS.COLORS[CORE.Helpers.GeneralHelpers.GetInstitutionAbbreviation()];

        public static string InterestGroupEmail(string member,string interestGroup,string callbackUrl)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
                        "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='" + logo_company + "' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody>" +
                                            "<tr>" +
                                                "<td>" +
                                                    "<div style='text-align: center'>" +
                                                        "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>Hola, " + member + " ha sido invitado a participar en el grupo de interés " + interestGroup.ToUpper() + "</h4>" +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Ahora podras participar en las convocatorias, foros, encuestas y estar al tanto de todo." +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Podrás acceder al sistema al hacer click en el botón que te enviamos en este correo, <b>te recordamos que este es un mensaje automático y no es necesario responder a este correo.</b> " +
                                                    "</div>" +
                                                    "<div style='text-align: center'>" +
                                                        $"<a href='{callbackUrl}' style='display:inline-block;padding:11px 30px;margin:20px 0px 30px;font-size: 15px; color: #1100BB; background-color:'" + buttonColor + "';border-radius: 5px;text-decoration:none'>" +
                                                            "Acceder al Sistema" +
                                                        "</a>" +
                                                    "</div>" +
                                                    "<div style='text-align: center'>" +
                                                        //"<img src='" + logo_enchufate + "' style='max-width:18vw;max-height:8vh;'/>" +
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

        public static string RecoveryPasswordEmail(string member, string callbackUrl)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
                        "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='" + logo_company + "' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody>" +
                                            "<tr>" +
                                                "<td>" +
                                                    "<div style='text-align: center'>" +
                                                        "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>Hola, " + member + " solicitaste el cambio de contraseña.</h4>" +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Recibimos una solicitud de cambio de contraseña a través del sistema de " + projectName + "." +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Este enlace expirará en 24 horas. Si no solicitaste un cambio de contraseña, ignore este correo y no se realizarán cambios en su cuenta. Es posible que otro usuario haya ingresado su nombre de usuario por error.</b> " +
                                                    "</div>" +
                                                    "<div style='text-align: center'>" +
                                                        $"<a href='{callbackUrl}' style='display:inline-block;padding:11px 30px;margin:20px 0px 30px;font-size: 15px; color: #1100BB; background-color:'" + buttonColor + "';border-radius: 5px;text-decoration:none'>" +
                                                            "Cambiar Contraseña" +
                                                        "</a>" +
                                                    "</div>" +
                                                    "<div style='text-align: center'>" +
                                                    //"<img src='" + logo_enchufate + "' style='max-width:18vw;max-height:8vh;'/>" +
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

        public static string SurveyEmail(string member, string callbackUrl)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
                        "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='" + logo_company + "' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody>" +
                                            "<tr>" +
                                                "<td>" +
                                                    "<div style='text-align: center'>" +
                                                        "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>Hola, " + member + " Haz recibido una encuesta..</h4>" +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Te invitamos a responder la encuesta en el sistema de " + projectName + "." +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Podrá ingresar al sistema a travéz del siguiente enlace.</b> " +
                                                    "</div>" +
                                                    "<div style='text-align: center'>" +
                                                        $"<a href='{callbackUrl}' style='display:inline-block;padding:11px 30px;margin:20px 0px 30px;font-size: 15px; color: #1100BB; background-color:'" + buttonColor + "';border-radius: 5px;text-decoration:none'>" +
                                                            "Responder Encuesta" +
                                                        "</a>" +
                                                    "</div>" +
                                                    "<div style='text-align: center'>" +
                                                    //"<img src='" + logo_enchufate + "' style='max-width:18vw;max-height:8vh;'/>" +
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

        public static string ConfirmUserEmail(string callbackUrl)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
                        "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='" + logo_company + "' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody>" +
                                            "<tr>" +
                                                "<td>" +
                                                    "<div style='text-align: center'>" +
                                                        "<h4 style='margin-bottom: 20px; color: #24222f; font-weight: 600;font-size: 24px;margin-top: 15px;'>Confirma tu correo electrònico.</h4>" +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Se ha registrado un usuario a través del sistema de " + projectName + "." +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                        "Por favor, confirmar el correo electrónico ingresando al siguiente enlace.</b> " +
                                                    "</div>" +
                                                    "<div style='text-align: center'>" +
                                                        $"<a href='{callbackUrl}' style='display:inline-block;padding:11px 30px;margin:20px 0px 30px;font-size: 15px; color: #1100BB; background-color:'" + buttonColor + "';border-radius: 5px;text-decoration:none'>" +
                                                            "Confirmar Correo Electrónico" +
                                                        "</a>" +
                                                    "</div>" +
                                                    "<div style='text-align: center'>" +
                                                    //"<img src='" + logo_enchufate + "' style='max-width:18vw;max-height:8vh;'/>" +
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

        public static string TutorToTutoringStudent(string tutoring, string tutor, string message)
        {
            string a = "<div class='example-emails margin-bottom-50'>" +
                        "<div width='100%' style='background:#ebedf2; padding: 50px 20px; color: #514d6a;'>" +
                            "<div style='max-width: 1000px; margin: 0px auto; font-size: 14px'>" +
                                "<table border='0' cellpadding='0' cellspacing='0' style='width: 100%; margin-bottom: 20px'>" +
                                    "<tr>" +
                                        "<td style = 'vertical-align: top;'>" +
                                            "<img src='" + logo_company + "' style='height:65px; margin-top:-17px' />" +
                                        "</td>" +
                                    "</tr>" +
                                "</table>" +
                                "<div style='padding: 40px 40px 20px 40px; background: #fff;'>" +
                                    "<table border= '0' cellpadding= '0' cellspacing= '0' style= 'width: 100%;'>" +
                                        "<tbody>" +
                                            "<tr>" +
                                                "<td>" +
                                                    "<div style='text-align: center'>" +
                                                        "Estimado " + tutoring + ", tu Tutor(ra), " + tutor + ", desea comunicarse contigo con el siguiente mensaje:" +
                                                    "</div>" +
                                                    "<div style='text-align: center ; margin-top:27px ; margin-bottom:20px'>" +
                                                         "<h4 style = 'margin-bottom: 20px; color: #24222f; font-weight: 400;font-size: 24px;margin-top: 15px;' > "+ message + "</h4>" +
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

    public static class THEME_PARAMETERS
    {
        public static Dictionary<string, string> COLORS = new Dictionary<string, string>()
        {
            { "AKDEMIC", "#0757ad" },
            { "UNAM", "#1c3d6c" },
            { "UNAMAD", "#072d3e" },
            { "UNICA", "#333333" },
            { "UNJBG", "#a40100" },
        };
    }
}

