using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels
{
    public class PostulantListRow
    {
        public string Document { get; set; }
        public string FullName { get; set; }
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Classroom { get; set; }
        public string Campus { get; set; }
        public int Seat { get; set; }
    }

    public class PostulantListPdfViewModel
    {
        public string Image { get; set; }
        public List<PostulantListRow> Postulants { get; set; }
    }

    public class ClassroomPostulantListPdfViewModel
    {
        public string Exam { get; set; }
        public string Image { get; set; }
        public string Campus { get; set; }
        public string Classroom { get; set; }
        public List<PostulantListRow> Postulants { get; set; } = new List<PostulantListRow>();
    }
}
