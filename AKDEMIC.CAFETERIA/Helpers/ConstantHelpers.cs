using System.Collections.Generic;

namespace AKDEMIC.CAFETERIA.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const string NAME = "Comedor";
        }
        public class Actions
        {
            public const string Add = "Agregar";
            public const string Edit = "Editar";
        }
        public class CAFETERIA_KARDEX
        {
            public const int INPUT = 1;
            public const int OUTPUT = 2;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { INPUT, "Entrada" },
                    { OUTPUT, "Salida" }
                };
        }

        public static class COURSE
        {
            public static class ACTIVITY
            {
                public const int THEME = 1;
                public const int EVALUATION = 2;
                public const int RESOURCE = 3;

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { THEME, "Tema" },
                    { EVALUATION, "Evaluación" },
                    { RESOURCE, "Recurso" },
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

        public static class FILES
        {
            public const int MAX_CONTENTLENGTH = 20971520;
            public const int MAX_CONTENTLENGTHMB = 20;
        }

        public static class STUDENTSECTION_STATES
        {
            public const int FINISHED = 1;
            public const int IN_PROGRESS = 0;
            public const int WITHDRAWN = 2;
        }

        public static class CLASS_STATES
        {
            public const int WAITING = 0;
            public const int TAKEN = 1;
            public const int NOT_TAKEN = 2;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                { WAITING, "En espera" },
                { TAKEN, "Tomado" },
                { NOT_TAKEN, "No tomado" }
            };
        }

        public static class TREASURY
        {
            public static class INVOICE_PADLEFT
            {
                public const int SERIAL = 3;
                public const int CORRELATIVE = 8;
            }
        }

        public static class TEACHER
        {

            public static class TEACHER_CONDITIONS
            {
                public const int DOPPREDOUT = 1;
                public const int PENDING = 2;
                public const int NOMINATED = 3;
                public const int HIRED = 4;

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { DOPPREDOUT, "De baja" },
                    { PENDING, "Pendiente" },
                    { NOMINATED, "Nombrado" },
                    { HIRED, "Contratado" },
                };

                public static Dictionary<int, string> PUBLIC_VALUES = new Dictionary<int, string>()
                {
                    { NOMINATED, "Nombrado" },
                    { HIRED, "Contratado" },
                };
            };

            public static class TEACHER_LABOR_TYPES
            {
                public const int TEACHER = 1;
                public const int ADMINISTRATIVE = 2;

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { TEACHER, "Docente" },
                    { ADMINISTRATIVE, "Administrativo" },
                };
            };

            public static class TEACHER_STATES
            {
                public const bool STATE = true;
                public const bool NOTSTATE = false;

                public static Dictionary<bool, string> VALUES = new Dictionary<bool, string>()
                {
                    { STATE, "Estatal" },
                    { NOTSTATE, "No Estatal" },
                };
            };

            public static class TEACHER_REGIME
            {
                public const int REGIMEN1 = 1;
                public const int REGIMEN2 = 2;

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { REGIMEN1, "Regimen 1" },
                    { REGIMEN2, "Regimen 2" },
                };

            };

            public static class TEACHER_LABOR_CONDITIONS
            {
                public const int HIRED = 1;
                public const int ORDINARY = 2;
                public const int WITHOUTCONDITION = 3;

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { HIRED, "Contratado" },
                    { ORDINARY, "Ordinario" },
                    { WITHOUTCONDITION, "Sin condición" },
                };
            };

            public static class TEACHER_CATEGORIES
            {
                public const int ASSISTANT = 1;
                public const int ASSOCIATED = 2;
                public const int PRINCIPAL = 3;

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { ASSISTANT, "Auxiliar" },
                    { ASSOCIATED, "Asociado" },
                    { PRINCIPAL, "Principal" },
                };
            };
            public static class TEACHER_DEDICATIONS
            {
                public const int FULLTIME = 1;
                public const int PARTIME = 2;

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { FULLTIME, "Tiempo Completo" },
                    { PARTIME, "Tiempo parcial" },
                };
            };

        }

        public static class STORAGE_CONTAINERS
        {
            public const string SYLLABUS = "syllabus";
        }

        public static class TEACHER_ASSISTANCE
        {
            public const int ATTENDED = 0;
            public const int DELAY = 1;
            public const int MISS = 2;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { ATTENDED, "Asistió" },
                    { DELAY, "Tardanza" },
                    { MISS, "Faltó" }
                };
        }
    }
}

