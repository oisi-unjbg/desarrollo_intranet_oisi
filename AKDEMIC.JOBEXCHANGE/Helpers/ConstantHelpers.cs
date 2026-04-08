using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public static class Project
        {
            public const int CONSTANT_CODE = ConstantHelpers.Solution.JobExchange;
            //Estandar
            public const string NAME = "Sistema de Inserción Laboral";
            //Unica ?
            //public const string NAME = "Sistema de Seguimiento al Egresado";
            //Para UNFV
            //public const string NAME = "Sistema de Seguimiento al Egresado y Bolsa de Trabajo";
            public const string PUBLISHED_URL = "http://akdemic-bolsa.azurewebsites.net";
        }

        public class AcademicTrainingType
        {
            public const int PRIMARY = 1;
            public const int HIGH_SCHOOL = 2;
            public const int HIGHER_EDUCATION = 3;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { PRIMARY, "Primaria" },
                    { HIGH_SCHOOL, "Secundaria" },
                    { HIGHER_EDUCATION, "Estudios Superiores" }
                };
        }

        public class AbilityLevel
        {
            public const int BASIC = 1;
            public const int INTERMEDIATE = 2;
            public const int ADVANCE = 3;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { BASIC, "Básico" },
                    { INTERMEDIATE, "Intermedio" },
                    { ADVANCE, "Avanzado" }
                };
        }

        public class LanguageLevel
        {
            public const int BASIC = 1;
            public const int INTERMEDIATE = 2;
            public const int ADVANCE = 3;
            public const int NATIVE = 4;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { BASIC, "Básico" },
                    { INTERMEDIATE, "Intermedio" },
                    { ADVANCE, "Avanzado" },
                    { NATIVE, "Nativo" }
                };
        }
    

        public static class ChannelContact
        {
            public const byte FACEBOOK = 1;
            public const byte WEB = 2;
            public const byte TWITTER = 3;
            public const byte EMAIL = 4;
            public const byte LINKEDIN = 4;

            public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
                {
                    { FACEBOOK, "Facebook" },
                    { WEB, "Web" },
                    { TWITTER, "Twitter" },
                    { EMAIL, "Email" },
                    { LINKEDIN, "LinkedIn" }
                };
        }
    }
}
