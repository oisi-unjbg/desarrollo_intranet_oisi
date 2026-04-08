using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Nutrition.Models
{
    public class StudentNutritionalRecord
    {
        public Guid Id { get; set; }
        public Guid Nutritionalrecordid { get; set; }
        public string Username { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Faculty { get; set; }
        public bool Iscreatednutritionalrecord { get; set; }
    }
}
