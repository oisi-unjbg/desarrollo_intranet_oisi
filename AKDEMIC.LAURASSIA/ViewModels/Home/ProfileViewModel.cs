using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.ViewModels.Home
{
    public class ProfileViewModel
    {
        [Phone(ErrorMessage = "ErrorCharacters")]
        public string PhoneNumber { get; set; }
        public String Address { get; set; }
        public IFormFile Picture { get; set; }

        public String CurrentPassword { get; set; }

        [StringLength(100, ErrorMessage = "LenghtPassword")]
        [DataType(DataType.Password)]
        public String Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "PasswordFieldDoesntMatch")]
        public String ConfirmPassword { get; set; }

        public String Name { get; set; }
        public String PaternalSurname { get; set; }
        public String MaternalSurname { get; set; }
        public String Email { get; set; }
        public String UserName { get; set; }
        public String Sex { get; set; }
        public String BirthDate { get; set; }

        public void LoadData(ApplicationUser user)
        {
            Name = user.Name;
            PaternalSurname = user.PaternalSurname;
            MaternalSurname = user.MaternalSurname;
            Email = user.Email;
            UserName = user.UserName;
            BirthDate = user.BirthDate.Date.ToString();
            Address = user.Address;
            PhoneNumber = user.PhoneNumber;
        }
    }
}
