using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.HomeViewModels
{
    public class HomeViewModel
    {
        public Dictionary<string,int> UserInternalProcedureByDepedencies { get; set; }

        public int DocumentaryPendiing{ get; set; }
        //despachados en la tabla es pendientes
        public int DocumentaryDerived { get; set; }
        //
        //archivados
        public int DocumentaryArchived { get; set; }
        //finalizados
        public int DocumentaryFinalized { get; set; }
        public int DocumentaryTotality { get; set; }
        public int DocumentaryPass { get; set; }

        //
        public int TUPAPendingDocuments { get; set; }
        public int TUPADocumentPass { get; set; }
        public int TUPADocumentFinalized { get; set; }

    }
}
