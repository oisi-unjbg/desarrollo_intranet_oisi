using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.HomeViewModels
{
    public class HomeViewModel
    {
        public List<BeginningAnnouncement> BeginningAnnouncements { get; set; }
        public UserAnnouncement UserAnnouncement { get; set; }
        public string HomeMessage { get; set; }
    }
    public class ApplicationUserViewModel
    {
        public bool? FirstTime { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
    public class ProfileViewModel
    {
        public ProfileViewModel(bool? firstTime, string email, string phoneNumber)
        {
            UserViewModel = new ApplicationUserViewModel
            {
                FirstTime = firstTime,
                Email = email,
                PhoneNumber = phoneNumber
            };
        }
        public ApplicationUserViewModel UserViewModel { get; set; }
    }
}
