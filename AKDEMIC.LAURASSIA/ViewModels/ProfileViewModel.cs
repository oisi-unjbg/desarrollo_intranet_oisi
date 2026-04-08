using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class ProfileViewModel
    {
        public IFormFile Image { get; set; }

        public Guid SectionId { get; set; }
    }
}
