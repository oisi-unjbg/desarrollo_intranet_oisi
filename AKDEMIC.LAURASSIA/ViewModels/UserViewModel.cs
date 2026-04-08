using AKDEMIC.REPOSITORY.Data;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class UserViewModel
    {
        public List<AddUserViewModel> lstUsers { get; set; }

        private readonly AkdemicContext _context;

        public UserViewModel()
        {
        }

        public UserViewModel(AkdemicContext context)
        {
            _context = context;
        }
    }
}
