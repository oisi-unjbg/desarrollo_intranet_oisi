namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ReportViewModel
{
    public class StudentDetailViewModel
    {
        public Principal Principal { get; set; }
        public Bachiller Bachiller { get; set; }
        public Titulo Titulo { get; set; }
    }
    public class Principal
    {
        public string Escuela { get; set; }
        public string Estudios { get; set; }
        public string Promedio { get; set; }
        public string Estado { get; set; }
        public string Codigo { get; set; }
        public string DNI { get; set; }
        public string Nombres { get; set; }
        public string Image { get; set; }
        public string Email { get; set; }
        public string DegreeYear { get; set; }
    }
    public class Bachiller
    {
        public string Año { get; set; }
        public string Resolucion { get; set; }
        public string FechaResolucion { get; set; }
        public string Diploma { get; set; }
        public string DiplomaFecha { get; set; }
    }
    public class Titulo
    {
        public string Año { get; set; }
        public string Resolucion { get; set; }
        public string FechaResolucion { get; set; }
        public string Diploma { get; set; }
        public string DiplomaFecha { get; set; }
    }
}
