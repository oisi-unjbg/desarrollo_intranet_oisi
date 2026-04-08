using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.Provider
{
    public class ProviderViewModel
    {
        //user
        public Guid Id { get; set; }
        public string Document { get; set; }
        public string BusinessName { get; set; }
        //public string PaternalSurName { get; set; }
        //public string MaternalSurName { get; set; }
        //public string Name { get; set; }
        public int Sex { get; set; }
        public string Birthday { get; set; }
        public byte CivilStatus { get; set; }
        public byte DocumentType { get; set; }
        //public string DNI { get; set; }
        public string Email { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? ProvinceId { get; set; }
        public Guid? DistrictId { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ConfirmedPassword { get; set; }

        public string ContactName { get; set; }
        public string ContactPhoneNumber { get; set; }
        //career
        public Guid? CareerId { get; set; }

        //provider
        public byte ScholarshipType { get; set; }
        public decimal Cost { get; set; }
        public bool Group { get; set; }
        public string Code { get; set; }






    }
}
