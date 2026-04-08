using System;
using System.Collections.Generic;

namespace AKDEMIC.INDICATORS.ViewModels.JsonViewModels
{
    public class QuibukLibraryViewModels
    {
        public List<LibrarySpecial> result { get; set; }
    }

    public class LibrarySpecial
    {
        public int ident { get; set; }
        public string nombre { get; set; }
    }

    public class JsonDefaultModel
    {
        public string Id { get; set; }
        public string Text { get; set; }
    }

    public class TutoringTypeViewModel
    {
        public Guid CareerId { get; set; }
    }

}
