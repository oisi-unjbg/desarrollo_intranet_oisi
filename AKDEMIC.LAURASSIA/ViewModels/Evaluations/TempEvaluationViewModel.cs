using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Evaluations
{
    public class Typegroupchoices
    {
        public Guid? groupid;
        public Guid? choiceid;
    }
    public class Listarepuestaerror
    {
        public Boolean? Elegido { get; set; }
        public Boolean? Mustbechoose { get; set; }
        public Decimal? Respuesta { get; set; }
        public Decimal? Error { get; set; }
        public Decimal? Ppercent { get; set; }
    }
    public class Calculadapreview
    {
        public String Enunciado { get; set; }
        public Decimal? Answer { get; set; }
        public Decimal? Numdecilmals { get; set; }
        public List<Listarepuestaerror> ListaRepuestaserror { get; set; }
    }
    public class TempEvaluationViewModel
    {
        public Guid? Idquestion { get; set; }
        public Decimal? Num { get; set; }
        public String Textessay { get; set; }
        public String Type { get; set; }
        public String Option { get; set; }
        public List<string> Elements { get; set; }
        public List<IFormFile> Files { get; set; }
    }
    public class Alldata
    {
        public bool Mode { get; set; }
        public Guid? e { get; set; }
        public Guid? r { get; set; }
        public List<TempEvaluationViewModel> data { get; set; }
    }
}
