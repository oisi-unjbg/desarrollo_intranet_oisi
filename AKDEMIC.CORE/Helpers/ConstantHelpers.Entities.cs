using System.Collections.Generic;

namespace AKDEMIC.CORE.Helpers
{
    public partial class ConstantHelpers
    {

        #region Connections

        public static class Connections
        {
            public static string Get(bool isDev)
            {
                switch (GENERAL.Institution.Value)
                {
                    case Institution.UNJBG:
                        return isDev ? "Server=181.176.223.33;Database=UNJBG.AKDEMIC.DB;User Id=sa;Password=Ubnt$2019;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Connection Timeout=60;" :
                                       "Server=172.16.1.3;Database=UNJBG.AKDEMIC.DB;User Id=sa;Password=Ubnt$2019;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Connection Timeout=60;";
                    default:
                        return null;
                }
            }
        }

        #endregion

        #region CHAT

        public static class Chat
        {
            public static class System
            {
                public const byte Laurassia = 0;
                public const byte Enrollment = 1;
                public const byte JobExchange = 2;
                public const byte Admission = 3;

                public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
                {
                    { Laurassia, "Aula Virtual" },
                    { Enrollment, "Matrícula" },
                    { JobExchange, "Bolsa de Trabajo" },
                    { Admission, "Admisión" },
                };
            }
            public static class Messages
            {
                public const string Success = "Tarea realizada satisfactoriamente";
                public const string Error = "Ocurrió un problema al procesar su consulta.";
            }
        }

        #endregion

        #region LAURASSIA

        public static class Laurassia
        {
            public static class Resource
            {

                public const byte File = 0;
                public const byte Link = 1;
            }

            public static class Reading
            {
                public const byte Required = 0;
                public const byte NonRequired = 1;
            }

            public static class VirtualClass
            {
                public static class Integration
                {
                    public const byte NONE = 0;
                    public const byte ZOOM = 1;
                    public const byte WEBEX = 2;
                    public const byte MEET = 3;
                    public const byte BBB = 4;
                    public const byte TEAMS = 5;

                    public static bool HasZoom()
                    {
                        return false;
                    }
                    public static bool HasWebex()
                    {
                        return false;
                    }
                    public static bool HasMeet()
                    {
                        return false;
                    }
                    public static bool HasBBB()
                    {
                        return false;
                    }
                    public static bool HasTeams()
                    {
                        return false;
                    }
                    public static bool HasCredentials()
                    {
                        return HasZoom() || HasWebex() || HasMeet() || HasTeams();
                    }
                    public static bool HasIntegration()
                    {
                        return HasZoom() || HasWebex() || HasMeet() || HasBBB() || HasTeams();
                    }
                }
            }
        }

        #endregion
    }
}
