using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Services.Email;

namespace AKDEMIC.LAURASSIA.Services
{
    public static class EmailSenderExtensions
    {
        //public static Task SendEmailResetPasswordAsync(this IEmailSender emailSender, string image, string email, string link)
        //{
        //    return emailSender.SendEmailAsync(email, "Recuperar Contraseña", EmailHelper.TemplateEmail(image, link, "Recuperar", "Recuperar Contraseña", "Continúe dando click al botón para proceder a restaurar tu contraseña."));
        //}

        public static Task SendEmailResetDefaultPasswordAsync(this IEmailSender emailSender, string image, string email, string link)
        {
            return emailSender.SendEmailAsync(email, "Crear Contraseña", EmailHelper.TemplateEmail(image, link, "Continuar", "Crear Contraseña", "Por favor da click al siguiente botón para poder establecer tu contraseña en el sistema."));
        }

        public static Task SendEmailResponseConsultAsync(this IEmailSender emailSender, string image, string email, string subject, string student, string messsage)
        {
            return emailSender.SendEmailAsync(email, subject, EmailHelper.TemplateEmail(image, $"Hola <strong>{ student }</strong>", $"Respuesta a tu consulta: { messsage }. <br> Fecha de respuesta : { (DateTime.UtcNow.ToDefaultTimeZone()): dd-MM-yyyy HH:mm}"));
        }

        public static Task SendEmailConsultUserToUserAsync(this IEmailSender emailSender, string image, List<string> email, string subject, string student, string messsage, string from, string emailFrom)
        {
            return emailSender.SendEmailAsync(email, subject, from, emailFrom, EmailHelper.TemplateEmailToUser(image, $"Mensaje de <strong> { student } </strong> :", $" { messsage }. <br> Fecha de envío : { (DateTime.UtcNow.ToDefaultTimeZone()): dd-MM-yyyy HH:mm}"));
        }
    }
}
