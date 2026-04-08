using System.Collections.Generic;

namespace AKDEMIC.INSTITUTIONALWELFARE.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const int CONSTANT_CODE = ConstantHelpers.Solution.InstitutionalWelfare;
            //Estandar
            public const string NAME = "Bienestar Institucional";
            //UNFV?
            //public const string NAME = "Bienestar Universitario";
            public const bool NOTIFICATION = false;
            public const string URLBASE = "170.80.80.23:98";
            //public const string URLBASE = "http://localhost:50975/";
        }
        public class Actions
        {
            public const string Add = "Agregar";
            public const string Edit = "Editar";
            public const string Details = "Detalle";
        }
       
        public class INPUT_TYPE
        {
            public const int NONE = 0;
            public const int TEXT = 1;
            public const int NUMERIC = 2;
            public const int CALIFICATION = 3;
            public const int EMAIL = 4;
            public const int PHONENUMBER = 5;
            public const int MOBILENUMBER = 6;
            public const int DNI = 7;
            public const int DATETIME = 8;
            public const int CUSTOM_CAREERS = 9;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                {TEXT,"Texto" },
                {NUMERIC,"Númerico" },
                {DATETIME,"Fecha" }
            };
        }
        public class QUESTIONNAIRE
        {
            public const int TEXT_QUESTION = 1;
            public const int MULTIPLE_SELECTION_QUESTION = 2;
            public const int UNIQUE_SELECTION_QUESTION = 3;
            //public const byte ESCALE_SELECTION_QUESTION = 4;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                {TEXT_QUESTION,"Pregunta de Texto" },
                {MULTIPLE_SELECTION_QUESTION,"Pregunta de selección múltiple" },
                {UNIQUE_SELECTION_QUESTION,"Pregunta de selección única" },
                //{ESCALE_SELECTION_QUESTION,"Pregunta de selección de escala" }
            };
        }


        public static class NUTRITIONAL_RECORD {

            public static class PHYSICAL_ACTIVITY
            {
                public const bool NO = false;
                public const bool YES = true;
                public static Dictionary<bool, string> ACTIVITY = new Dictionary<bool, string>()
                    {
                        { NO, "No" },
                        { YES, "Si"}
                    };
            }

            public static class COLATIONS
            {
                public const bool NO = false;
                public const bool YES = true;
                public static Dictionary<bool, string> OPTIONS = new Dictionary<bool, string>()
                    {
                        { NO, "No" },
                        { YES, "Si"}
                    };
            }
            public static class ALIMENTATION
            {
                public const int NO = 1;
                public const int YES = 2;
                public const int OCCASIONALLY = 3;
                public static Dictionary<int, string> OPTIONS = new Dictionary<int, string>()
                    {
                        { NO, "No" },
                        { YES, "Si"},
                        { OCCASIONALLY, "Ocasionalmente"},
                    };
            }
        }

        public static class CLASS_RESCHEDULE
        {
            public static class STATUS
            {
                public const int IN_PROCESS = 1;
                public const int ACCEPTED = 2;
                public const int NOT_APPLICABLE = 3;

                public static Dictionary<string, int> INDICES = new Dictionary<string, int>()
                {
                    { "IN_PROCESS", IN_PROCESS },
                    { "ACCEPTED", ACCEPTED },
                    { "NOT_APPLICABLE", NOT_APPLICABLE }
                };

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { IN_PROCESS, "En Proceso" },
                    { ACCEPTED, "Aceptado" },
                    { NOT_APPLICABLE, "No Procede" }
                };
            }
        }

        public static class COURSES
        {
            public const int ATTENDANCE_MIN_PERCENTAGE = 70;
        }

        public static class GRADECORRECTION_STATES
        {
            public const int PENDING = 1;
            public const int APPROBED = 2;
            public const int DECLINED = 3;
        }

        public static class RECORD_HISTORY
        {
            public const string DEPENDENCY_NAME = "REGISTROS ACADÉMICOS";
            public const string DEPENDENCY_ACRONYM = "REGACADEMICOS";

            public const string CLASSIFIER_NAME = "REGISTROS ACADÉMICOS";
            public const string CLASSIFIER_CODE = "REGACADEMICOS";
        }

        public static class INSTITUTIONAL_ALERT
        {
            public static class ALERT_TYPES
            {
                public const int GREEN = 1;
                public const int YELLOW = 2; 
                public const int RED = 3;
                public static Dictionary<int, string> TYPES = new Dictionary<int, string>()
                {
                    {GREEN, "Verde" },
                    {YELLOW, "Amarillo" }, 
                    {RED, "Rojo" }
                };
            }
             public static class ALERT_STATUS
            {
                public const string ACTIVE = "Activo";
                public const string INACTIVE = "Inactivo"; 
            }
        }

        public static class STUDENTSECTION_STATES
        {
            public const int IN_PROCESS = 0;
            public const int WITHDRAWN = 3;
            public const int APPROVED = 1;
            public const int DISAPPROVED = 2;
        }

        public static class ACADEMIC_HISTORIES_STATES
        {
            public const byte DISAPPROVED = 0;
            public const byte APPROVED = 1;
            public const byte WITHDRAWN = 2;
        }

        public static class TREASURY
        {
            public static class INVOICE_PADLEFT
            {
                public const int SERIAL = 3;
                public const int CORRELATIVE = 8;
            }
        }

        public static class SEQUENCEORDER
        {
            public const byte FIRST = 1;
            public const byte SECOND = 2;
            public const byte THIRD = 3;
            public const byte FOURTH = 4;
            public const byte FIFTH = 5;
            public const byte SIXTH = 6;
            public const byte SEVENTH = 7;
            public const byte EIGHTH = 8;
            public const byte NINETH = 9;
            public const byte TENTH = 10;

            public static Dictionary<int, string> NAMES = new Dictionary<int, string>
            {
                { FIRST, "PRIMER" },
                { SECOND, "SEGUNDO" },
                { THIRD, "TERCERO" },
                { FOURTH, "CUARTO" },
                { FIFTH, "QUINTO" },
                { SIXTH, "SEXTO" },
                { SEVENTH, "SEPTIMO" },
                { EIGHTH, "OCTAVO" },
                { NINETH, "NOVENO" },
                { TENTH, "DECIMO" },
            };
        }

        public static class CONVOCATION_TYPE
        {
            public const byte CAFETERIA = 1;
            public const byte STUDENT_RESIDENCE = 2;
        }

        public static class CONVOCATION_POSTULATION_STATUS
        {
            public const byte PENDING = 1;
            public const byte ADMITTED = 2;
            public const byte REJECTED = 3;

            public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>
            {
                { PENDING, "Pendiente" },
                { ADMITTED, "Admitido" },
                { REJECTED, "Rechazado" },
            };
        }
    }
}
