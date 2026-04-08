using AKDEMIC.TRANSPARENCYPORTAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Services
{
    public interface IActivityMenuService
    {
        Task<IEnumerable<ActivityViewModel>> GetActivityMenu();

        Task<IEnumerable<MenuViewModel>> GetSessionRecordMenu();

        Task<IEnumerable<MenuViewModel>> GetFinancialStatementMenu();
    }
}
