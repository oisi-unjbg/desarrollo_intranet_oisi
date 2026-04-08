using System.Collections.Generic;

namespace AKDEMIC.PREUNIVERSITARY.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const string NAME = "Gestión del Sistema Preuniversitario";
            public const string PUBLISHED_URL = "http://unica-preuniversitario.azurewebsites.net";
        }
        public class MARITAL_STATUS
        {
            public const int SINGLE = 1;
            public const int MARRIED = 2;
            public const int DIVORCED = 3;
            public const int WIDOWED = 4;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                { SINGLE, "Soltero" },
                { MARRIED, "Casado" },
                { DIVORCED, "Divorciado" },
                { WIDOWED, "Viudo" }
            };
        }
        public class REPRESENTATIVE_TYPE
        {
            public const int NONE = 1;
            public const int MOTHER = 2;
            public const int FATHER = 3;
            public const int OTHER = 4;
            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                { NONE, "Ninguno" },
                { MOTHER, "Madre" },
                { FATHER, "Padre" },
                { OTHER, "Otro" }
            };
        }
        public class SECONDARY_EDUCATION_TYPE
        {
            public const int PUBLIC = 1;
            public const int PRIVATE = 2;
            public const int PAROCHIAL = 3;
            public const int OTHER = 4;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                {PUBLIC, "Público"},
                {PRIVATE, "Privado"},
                {PAROCHIAL, "Parroquial"},
                {OTHER, "Otros"}
            };
        }

        public class FINISHED_SECONDARY_EDUCATION
        {
            public const int YES = 1;
            public const int NOT_YET = 2;
            public const int ANOTHER_CASE = 3;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                {YES, "Sí"},
                {NOT_YET, "No, cursando 5° año"},
                {ANOTHER_CASE, "Otros casos"},
               
            };
        }

        public class BROADCAST_MEDIUM
        {
            public const int INTERNET = 1;
            public const int SOCIAL_NETWORKS = 2;
            public const int FAMILY_AND_FRIENDS = 3;
            public const int OTHER = 4;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                {INTERNET, "Internet"},
                {SOCIAL_NETWORKS, "Redes Sociales"},
                {FAMILY_AND_FRIENDS, "Familia y/o amigos"},
                {OTHER, "Otro"}

            };
        }

    }
}
