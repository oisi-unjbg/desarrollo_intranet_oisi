using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class EditUserViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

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
        
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String LastName { get; set; }

        public String MLastName { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Rol { get; set; }

        public List<ModelRole> ListRoles { get; set; }

        public ApplicationUser user;        

        public EditUserViewModel()
        {
         
        }

        public ApplicationUser GetUser()
        {
            return user;
        }
    }
}