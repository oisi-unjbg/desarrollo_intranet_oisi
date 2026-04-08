using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Generals.Templates.User
{
    public class UserUNCPideInformationTemplate
    {
        public UNCPConsultarResponse ConsultarResponse { get; set; }
    }

    public class UNCPConsultarResponse
    {
        public UNCPReturn Return {get; set;}
    }

    public class UNCPReturn
    {
        public string CoResultado { get; set; }

        public UNCPDatosPersona DatosPersona { get; set; }
    }

    public class UNCPDatosPersona
    {
        public string Direccion { get; set; }
        public string ApPrimer { get; set; }

        public string ApSegundo { get; set; }

        public string Prenombres { get; set; }

        public string Foto { get; set; }
    }
}
