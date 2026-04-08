using System.Collections.Generic;

namespace AKDEMIC.ESCALAFON.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public static class Project
        {
            public const string NAME = "Escalafón";
        }

        public static class DEFAULT_PATH
        {
            public const string PROFILE_PICTURE = "/images/demo/user.png";
            public const string PDF_PICTURE = "/images/demo/pdf.svg";
            public const string IMAGE_PICTURE = "/images/demo/image.svg";
        }

        public class DEFAULT_RESOURCE_MESSAGES
        {
            public const string PROCESS_ERROR_RESOURCE_MESSAGE = "ProcessError";
            public const string PROCESS_SUCCESS_RESOURCE_MESSAGE = "ProcessSuccess";
            public const string RECORD_NOT_FOUND = "RecordNotFound";
            public const string DOCUMENT_REQUIRED = "DocumentRequired";
            public const string RELATED_INFO = "RelatedInfo";
            public const string NAME_REGISTERED = "NameRegistered";
            public const string CODE_REGISTERED = "CodeRegistered";
            public const string DATE_GREATER_THAN = "DateGreaterThan";
            public const string COMPLETED = "Completed";
        }

        public static class DINA
        {
            public static class THESIS_SUPPORT_MEMBER_TYPE
            {
                public const byte PRESIDENT = 1;
                public const byte SECRETARY = 2;
                public const byte JURY1 = 3;
                public const byte JURY2 = 4;
                public const byte ACCESSORY = 5;

                public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
                {
                    { PRESIDENT, "Presidente" },
                    { SECRETARY, "Secretario" },
                    { JURY1, "Primer Jurado" },
                    { JURY2, "Segundo Jurado" },
                    { ACCESSORY, "Accesitario" }
                };
            }
        }

        public static class BLOOD_TYPE
        {
            public const byte A_MINUS = 1;
            public const byte A_PLUS = 2;
            public const byte B_MINUS = 3;
            public const byte B_PLUS = 4;
            public const byte AB_MINUS = 5;
            public const byte AB_PLUS = 6;
            public const byte O_MINUS = 7;
            public const byte O_PLUS = 8;


            public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
            {
                { A_MINUS, "A-" },
                { A_PLUS, "A+" },
                { B_MINUS, "B-" },
                { B_PLUS, "B+" },
                { AB_MINUS, "AB-" },
                { AB_PLUS, "AB+" },
                { O_MINUS, "O-" },
                { O_PLUS, "O+" },
            };
        };    
    }
}
