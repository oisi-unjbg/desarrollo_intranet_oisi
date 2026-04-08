using System;
using System.Collections.Generic;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.Admin.ViewModels.HomeViewModels
{
    public class EditMenuViewModel
    {
        public List<ItemMenuViewModel> Items { get; set; }
    }

    public class ItemMenuViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool ToShow { get; set; }
    }
}