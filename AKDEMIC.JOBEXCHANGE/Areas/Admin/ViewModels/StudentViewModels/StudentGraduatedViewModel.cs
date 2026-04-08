using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.StudentViewModels
{
    public class StudentGraduatedViewModel
    {
        public Guid StudentId { get; set; }
        public Guid GradeReportId { get; set; }
        public string DegreeTitleCommision { get; set; } //comisión de grados y títulos
        public string CommisionInform { get; set; } // Informe de la Comisión.
        public string CommisionInformDate { get; set; } // Fecha de Informe de la comisión.

        public string GraduatedResolution { get; set; } //Resolución de egreso
        public string GraduatedResolutionDate { get; set; } //Fecha de Resolución

        public IFormFile GraduatedResolutionFile { get; set; } //Resolucion en digital archivo
        public string GraduatedResolutionPath { get; set; } //Resolución en digital

        public IFormFile GraduatedCertificateFile{ get; set; } //Constancia de Egreso en Digital archivo
        public string GraduatedCertificatePath { get; set; } //Constancia de Egreso en Digital
    }
}
