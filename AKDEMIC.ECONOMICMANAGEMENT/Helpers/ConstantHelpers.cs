using AKDEMIC.CORE.Helpers;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const string NAME = "Gestión Económica y Financiera";
            //public const string NAME = "Sistema de Caja y Tesorería";
        }

        public class Postgrade
        {
            public const string ApiUrl = "https://postgradoi.unsch.edu.pe";
            //public const string ApiUrl = "http://localhost:50975";
        }

        public class Efact
        {
            public static ServerTarget TARGET = ServerTarget.DEVELOPMENT;
            public static string AUTH_KEY = "MaTnEXW4Wj6Uf9CwtwS4";

            public const int AKDEMIC = 1;
            public const int UNAM = 2;
            public const int UNAMAD = 3;
            public const int UNICA = 4;
            public const int UNJBG = 5;

            public static Dictionary<int, string> USER_PASSWORD = new Dictionary<int, string>
            {
                { AKDEMIC, "SDA4qSanuAHG4TsPb2DzNyqxXyJTA86HLMLLpsGZJuQjcBkexT3cz7Q6z7xMQAGE" },
                { UNAM, "3q9bKbsVJ552X59FR2YGYSygnFUQCcXuJcnjK8EFSZkrdR93n25apGCSfDChVDpc" },
                { UNAMAD, "zBnMPewuB9YbrqMT4FVPdXsjfedqzchVK7Yhes4mhrnhXAGS5zfyweyPAV5wRjG4" },
                { UNICA, "DtdKQDJeMe8j67mqGcLhfhk3849sQrL7MC7xSA75AyqmZw8N8L46cZNjaf8tV2rR" },
                { UNJBG, "RzNj5QeQ3vWVesAf2mAyExTAQgDHecT6Mf28r3RumhQAJySX4GLVwAHuXTGxccrg" }
            };

            public enum ServerTarget
            {
                DEVELOPMENT = 1,
                PRODUCTION = 2
            }

            public enum DocumentStatus
            {
                SENT = 1,
                PENDING = 2,
                ERROR = 3,
                PENDING_TO_SEND = 4,
                CANCEL = 5
            }

            public class Uri
            {
                public const string BASE = "http://enchufate-efac.azurewebsites.net/";
                //public const string BASE = "https://localhost:5001/";

                public static readonly string AUTH_URI = $"{BASE}api/account/login?username={GeneralHelpers.GetInstitutionAbbreviation()}&password={USER_PASSWORD[GENERAL.Institution.Value]}";
                public static readonly string SEND_INVOICE = $"api/billing/send-invoice?serverTarget={(byte)TARGET}";
                public static readonly string SEND_BALLOT = $"api/billing/send-ballot?serverTarget={(byte)TARGET}";
                public static readonly string SEND_CREDITNOTE = $"api/billing/send-creditnote?serverTarget={(byte)TARGET}";
                public static readonly string QUERY_TICKETSTATUS = $"api/query/{{0}}/status?serverTarget={(byte)TARGET}";
                public static readonly string QUERY_GETCDR = $"api/query/{{0}}/cdr?serverTarget={(byte)TARGET}";
            }
        }

        public class Contasoft
        {
            public const string API_URL = "http://209.50.58.242:99";
            public const string CACHE_KEY = "token_contasoft";

            public class Credentials
            {
                public const string USERNAME = "ADMIN";
                public const string PASSWORD = "150861";
                public const string YEAR = "2023";
            }
        }
    }
}
