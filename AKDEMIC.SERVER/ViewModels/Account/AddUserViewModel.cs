using System.ComponentModel.DataAnnotations;

namespace AK.WEB.API.ViewModels.Account
{
    public class AddUserViewModel
    {
        public string Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }
        [MaxLength(100)]
        public string MiddleName { get; set; }
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }
        [MaxLength(50)]
        public string SecondSurname { get; set; }
        [MaxLength(30)]
        public string Identification { get; set; }
        [MaxLength(30)]
        public string SystemOrigen { get; set; }
        [MaxLength(50)]
        [Required]
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

    }
}
