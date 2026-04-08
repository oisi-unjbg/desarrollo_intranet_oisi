using System;
using System.Collections.Generic;

namespace AKDEMIC.INSTITUTIONALAGENDA.Services.DynamicMenu
{
    public interface IDynamicMenuService
    {
        List<Tuple<Guid, string, string, string, bool>> GetMenu();
    }
}