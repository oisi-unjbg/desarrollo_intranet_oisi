using System;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Models.StudentDataViewModels
{
    public class IndexViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }//
        public string PaternalSurname { get; set; }//
        public string MaternalSurname { get; set; }//
        public string DNI { get; set; }//
        public string UserName { get; set; }//
        public string Career { get; set; }//
        public string Birthdate { get; set; }//
        public int Sex { get; set; }//
        public string Email { get; set; }//

        public Guid? CurrentDistrictId { get; set; }//
        public Guid? CurrentProvinceId { get; set; }//
        public Guid? CurrentDepartmentId { get; set; }//

        public Guid? OriginDistrictId { get; set; }//
        public Guid? OriginProvinceId { get; set; }//
        public Guid? OriginDepartmentId { get; set; }//

        public Guid? PlaceOriginDistrictId { get; set; }//
        public Guid? PlaceOriginProvinceId { get; set; }//
        public Guid? PlaceOriginDepartmentId { get; set; }//

        public string Age { get; set; }//

        public byte CivilStatus { get; set; }//

        public string OriginAddress { get; set; }//

        public string CurrentAddress { get; set; }//

        public string OriginPhoneNumber { get; set; }//

        public string CurrentPhoneNumber { get; set; }//

        public string FullNameExternalPerson { get; set; }//

        public string AddressExternalPerson { get; set; }//

        public string EmailExternalPerson { get; set; }//

        public string PhoneExternalPerson { get; set; }//

        public int CurrentAcademicYear { get; internal set; }//
    }
}