using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ProfileViewModels
{
    public class PictureViewModel
    {
        public string Id { get; set; }
        [Display(Name = "Imagen de perfil", Prompt = "Imagen de perfil")]
        public IFormFile Picture { get; set; }
    }
}
