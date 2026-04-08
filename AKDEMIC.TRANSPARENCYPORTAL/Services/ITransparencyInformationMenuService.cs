using AKDEMIC.TRANSPARENCYPORTAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Services
{
    public interface ITransparencyInformationMenuService
    {
        Task<IEnumerable<TransparencyInformationViewModel>> GetPublicInformationMenu();
        Task<IEnumerable<TransparencyInformationViewModel>> GetResearchProjectsMenu();
    }
}
