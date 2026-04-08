using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherViewModels
{
    public class TeacherViewModel
    {
        public String Id { get; set; }

        public TeacherFieldsViewModel Fields { get; set; }
    }
    public class TeacherPdfViewModel
    {
        public List<TeacherItemViewModel> teachers{ get; set; }
        public string Image { get; set; }
        public string condition { get;  set; }
        public string dedication { get;  set; }
        public string academicDepartment { get;  set; }
        public string category { get;  set; }
    }
    public class TeacherItemViewModel
    {
        public string WorkerCode { get; set; }
        public string PlaceCode { get; set; }
        public string Picture { get; set; }
        public string id { get; set; }
        public string names { get; set; }
        public string paternalSurname { get; set; }
        public string maternalSurname { get; set; }
        public string userName { get; set; }
        public string Dni { get; set; }
        public string career { get; set; }
        public string fullname { get; set; }
        public string condition { get; set; }
        public string regime { get; set; }
        public string dedication { get; set; }
        public string email { get; set; }
        public string phoneNumber { get; set; }
        public DateTime? createdAt { get; set; }
        public string category { get; set; }
        public string AcademicDepartment { get; set; }
    }
}
