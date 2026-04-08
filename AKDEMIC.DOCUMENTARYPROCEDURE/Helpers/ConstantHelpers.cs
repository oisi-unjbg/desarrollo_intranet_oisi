using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const string NAME = "Trámites Documentarios";
            //public const string NAME = "Libro de Reclamaciones";
            public const bool NOTIFICATION = false;
        }

        public class ACADEMIC_YEARS
        {
            public const int FIRST = 1;
            public const int SECOND = 2;
            public const int THIRD = 3;
            public const int FOURTH = 4;
            public const int FIFTH = 5;
            public const int SIXTH = 6;
            public const int SEVENTH = 7;
            public const int EIGHTH = 8;
            public const int NINTH = 9;
            public const int TENTH = 10;


            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                {FIRST ,"PRIMER CICLO ACADÉMICO" },
                { SECOND ,"SEGUNDO CICLO ACADÉMICO" },
                { THIRD , "TERCER CICLO ACADÉMICO" },
                { FOURTH , "CUARTO CICLO ACADÉMICO" },
                { FIFTH , "QUINTO CICLO ACADÉMICO" },
                { SIXTH ,"SEXTO CICLO ACADÉMICO" },
                { SEVENTH ,"SEPTIMO CICLO ACADÉMICO" },
                { EIGHTH , "OCTAVO CICLO ACADÉMICO" },
                { NINTH , "NOVENO CICLO ACADÉMICO" },
                { TENTH , "DECIMO CICLO ACADÉMICO" }
            };
        }

        public class REQUESTS_AND_RECORDS
        {
            public const int FIRST = 1;
            public const int SECOND = 2;
            public const int THIRD = 3;
            public const int FOURTH = 4;
            public const int FIFTH = 5;
            public const int SIXTH = 6;
            public const int SEVENTH = 7;
            public const int EIGHTH = 8;
            public const int NINTH = 9;
            public const int TENTH = 10;


            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                {FIRST ,"PRIMER CICLO ACADÉMICO" },
                { SECOND ,"SEGUNDO CICLO ACADÉMICO" },
                { THIRD , "TERCER CICLO ACADÉMICO" },
                { FOURTH , "CUARTO CICLO ACADÉMICO" },
                { FIFTH , "QUINTO CICLO ACADÉMICO" },
                { SIXTH ,"SEXTO CICLO ACADÉMICO" },
                { SEVENTH ,"SEPTIMO CICLO ACADÉMICO" },
                { EIGHTH , "OCTAVO CICLO ACADÉMICO" },
                { NINTH , "NOVENO CICLO ACADÉMICO" },
                { TENTH , "DECIMO CICLO ACADÉMICO" }
            };
        }

        public class DEPENDENCY_FILE_TYPE
        {
            public const byte FORMAT1 = 1;
            public const byte FORMAT2 = 2;

            public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
            {
                {FORMAT1 ,"Formato1.xls" },
                { FORMAT2 ,"Formato2.xlsx" },
            };
        }

        public static class DIGITAL_SIGNATURE
        {
            public static bool ENABLED = false;
        }
    }
}
