using AKDEMIC.REPOSITORY.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AKDEMIC.INSTITUTIONALAGENDA.Services.DynamicMenu
{
    public class DynamicMenuService : IDynamicMenuService
    {
        private readonly AkdemicContext context;

        public DynamicMenuService(AkdemicContext context)
        {
            this.context = context;
        }

        public List<Tuple<Guid, string, string, string, bool>> GetMenu()
        {
            var icons = new[] { "la-comment", "la-users", "la-bullhorn", "la-share-alt" };

            var menuOptions = context.MenuOptions
                .Where(x => x.ToShow)
                .ToList();

            var menu = new List<Tuple<Guid, string, string, string, bool>> ();

            for (int i = 0; i < menuOptions.Count; i++)
            {
                menu.Add(new Tuple<Guid, string, string, string, bool>(menuOptions[i].Id, menuOptions[i].Name, menuOptions[i].ValidUrl, icons[i], menuOptions[i].ToShow));
            }

            return menu;
        }
    }
}