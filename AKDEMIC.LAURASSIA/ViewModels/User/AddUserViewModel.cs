using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class AddUserViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [EmailAddress(ErrorMessage = "InvalidEmailAddress")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [StringLength(100, ErrorMessage = "LenghtPassword", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "PasswordFieldDoesntMatch")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String UserName { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String FirstName { get; set; }

        public String MiddleName { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String LastName { get; set; }

        public String MLastName { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Code { get; set; }

        public Boolean State { get; set; } = true;

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Rol { get; set; }

        public List<ModelRole> ListRoles { get; set; }

        public ApplicationUser user;
        
        public AddUserViewModel()
        {
         
        }

        public ApplicationUser GetUser()
        {
            return user;
        }
    }

    public class ModelRole
    {
        public string key { get; set; }
        public string value { get; set; }
    }
}
