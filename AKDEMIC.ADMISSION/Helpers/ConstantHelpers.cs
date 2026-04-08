using System.Collections.Generic;
using System.ComponentModel;

namespace AKDEMIC.ADMISSION.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const string NAME = "Admisión";
            public const int SYSTEM = AdmissionSystem.ADMISSION;
        }

        public class ImagesExtensionConstants
        {
            public const string JPG = ".jpg";
            public const string PNG = ".png";
            public const string JPEG = ".jpeg";

            public static Dictionary<string, string> VALUES = new Dictionary<string, string>()
            {
                { JPG, ".jpg" },
                { PNG, ".png" },
                { JPEG, ".jpeg" }
            };
        }


        public class OriginalLanguage
        {

            public const int ACHUAR = 1;
            public const int AIMARA = 2;
            public const int AMAHUACA = 3;
            public const int ARABELA = 4;
            public const int ASHANINKA = 5;
            public const int ASHENINKA = 6;
            public const int AWAJÚN = 7;
            public const int BORA = 8;
            public const int CASHINAHUA = 9;
            public const int CHAMICURO = 10;
            public const int CHAPRA = 11;
            public const int CHITONAHUA = 12;
            public const int ESEEJA = 13;
            public const int HARAKBUT = 14;
            public const int IKITU = 15;
            public const int IÑAPARI = 16;
            public const int ISKONAWA = 17;
            public const int JAQARU = 18;
            public const int JIBARO = 19;
            public const int KAKATAIBO = 20;
            public const int KAKINTE = 21;
            public const int KANDOZI = 22;
            public const int KAPANAWA = 23;
            public const int KICHWA = 24;
            public const int KUKAMAKUKAMIRIA = 25;
            public const int MADIJA = 26;
            public const int MAIJUNA = 27;
            public const int MARINAHUA = 28;
            public const int MASHCOPIRO = 29;
            public const int MASTANAHUA = 30;
            public const int MATSES = 31;
            public const int MATSIGENKA = 32;
            public const int MUNICHE = 33;
            public const int MURUIMUINANI = 34;
            public const int NAHUA = 35;
            public const int NANTI = 36;
            public const int NOMATSIGENGA = 37;
            public const int OCAINA = 38;
            public const int OMAGUA = 39;
            public const int QUECHUAS = 40;
            public const int RESIGARO = 41;
            public const int SECOYA = 42;
            public const int SHARANAHUA = 43;
            public const int SHAWI = 44;
            public const int SHIPIBO_KONIBO = 45;
            public const int SHIWILU = 46;
            public const int TICUNA = 47;
            public const int URARINA = 48;
            public const int URO = 49;
            public const int VACACOCHA = 50;
            public const int WAMPIS = 51;
            public const int YAGUA = 52;
            public const int YAMINAHUA = 53;
            public const int YANESHA = 54;
            public const int YINE = 55;


            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                { ACHUAR, "Achuar" },
                { AIMARA, "Aimara" },
                { AMAHUACA, "Amahuaca" },
                { ARABELA, "Arabela" },
                { ASHANINKA, "Ashaninka" },
                { ASHENINKA, "Asheninka" },
                { AWAJÚN, "Awajún" },
                { BORA, "Bora" },
                { CASHINAHUA, "Cashinahua" },
                { CHAMICURO, "Chamicuro" },
                { CHAPRA, "Chapra" },
                { CHITONAHUA, "Chitonahua" },
                { ESEEJA, "Ese Eja" },
                { HARAKBUT, "Harakbut" },
                { IKITU, "Ikitu" },
                { IÑAPARI, "Iñapari" },
                { ISKONAWA, "Iskonawa" },
                { JAQARU, "Jaqaru" },
                { JIBARO, "Jíbaro" },
                { KAKATAIBO, "Kakataibo" },
                { KAKINTE, "Kakinte" },
                { KANDOZI, "Kandozi" },
                { KAPANAWA, "Kapanawa" },
                { KICHWA, "Kichwa" },
                { KUKAMAKUKAMIRIA, "Kukama Kukamiria" },
                { MADIJA, "Madija" },
                { MAIJUNA, "Maijuna" },
                { MARINAHUA, "Marinahua" },
                { MASHCOPIRO, "Mashco Piro" },
                { MASTANAHUA, "Mastanahua" },
                { MATSES, "Matsés" },
                { MATSIGENKA, "Matsigenka" },
                { MUNICHE, "Muniche" },
                { MURUIMUINANI, "Murui-Muinanɨ" },
                { NAHUA, "Nahua" },
                { NANTI, "Nanti" },
                { NOMATSIGENGA, "Nomatsigenga" },
                { OCAINA, "Ocaina" },
                { OMAGUA, "Omagua" },
                { QUECHUAS, "Quechuas" },
                { RESIGARO, "Resígaro" },
                { SECOYA, "Secoya" },
                { SHARANAHUA, "Sharanahua" },
                { SHAWI, "Shawi" },
                { SHIPIBO_KONIBO, "Shipibo-Konibo" },
                { SHIWILU, "Shiwilu" },
                { TICUNA, "Ticuna" },
                { URARINA, "Urarina" },
                { URO, "Uro" },
                { VACACOCHA, "Vacacocha" },
                { WAMPIS, "Wampis" },
                { YAGUA, "Yagua" },
                { YAMINAHUA, "Yaminahua" },
                { YANESHA, "Yanesha" },
                { YINE, "Yine" }
            };

        }


        public class YesOrNoAnswer
        {
            public const bool YES = true;
            public const bool NO = false;

            public static Dictionary<bool, string> VALUES = new Dictionary<bool, string>()
            {
                { YES, "Sí" },
                { NO, "No" }
            };
        }



        public class OriginalLanguageLevel
        {
            public const int TALK = 1;
            public const int READ = 2;
            public const int WRITE = 3;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                { TALK, "Habla" },
                { READ, "Lee" },
                { WRITE, "Escribe" }
            };
        }


        public class AdmissionSystem
        {
            public const int ADMISSION = 1;
            public const int SECOND_SPECIALTY = 2;
            public const int POSGRADUATE_ADMISSION = 3;

            public static Dictionary<int, string> Names = new Dictionary<int, string>()
            {
                { ADMISSION, "Admisión" },
                { SECOND_SPECIALTY, "Admisión Segunda Especialidad" },
                { POSGRADUATE_ADMISSION, "Admisión Postgrado" }
            };
        }
        public static class PREVIOUS_PAYMENT_TYPE
        {
            public const int NO_VALIDATE = 0;
            public const int VALIDATE_DNI = 1;
            public const int VALIDATE_VOUCHER = 2;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                { NO_VALIDATE, "-" },
                { VALIDATE_DNI, "Con DNI" },
                { VALIDATE_VOUCHER, "Con voucher" },
            };
        }
        public static class Postulant
        {
            public static class AdmissionState
            {
                public const byte PENDING = 0;
                public const byte ADMITTED = 1;
                public const byte NOT_ADMITTED = 2;
                public const byte MANUAL_APPROVAL = 3;

                public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    {PENDING, "Pendiente" },
                    {ADMITTED, "Admitido" },
                    {NOT_ADMITTED, "No admitido" },
                    {MANUAL_APPROVAL, "Aprobación manu" },
                };
            }
        }
        public class EDUCATION_LEVEL
        {
            public const int FIRST_YEAR = 1;
            public const int SECOND_YEAR = 2;
            public const int THIRD_YEAR = 3;
            public const int FOURTH_YEAR = 4;
            public const int FIFTH_YEAR = 5;
            public const int SCHOOL_GRADUATE = 6;
            public const int IN_COLLEGE = 7;
            public const int OTHER = 8;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                { FIRST_YEAR, "Primer Año" },
                { SECOND_YEAR, "Segundo Año" },
                { THIRD_YEAR, "Tercer Año" },
                { FOURTH_YEAR, "Cuarto Año" },
                { FIFTH_YEAR, "Quinto Año" },
                { SCHOOL_GRADUATE, "Egresado del colegio" },
                { IN_COLLEGE, "En universidad" },
                { OTHER, "Otro" },
            };
        }
        public class ENROLLMENT
        {
            public const bool UNICA_MODE = false;
            public const int UNICA_CREDITS_LIMIT = 18;
            public const int DISPERSION = 0; //0 - UNICA / 3 - OTROS
        }

        public static class SIMULATION
        {
            public const int MAX_QUESTIONS = 5;
        }

        /* Corner of the to-be-removed enums */

        public enum MaritalStatus
        {
            [Description("Soltero")]
            SINGLE = MARITAL_STATUS.SINGLE,
            [Description("Casado")]
            MARRIED = MARITAL_STATUS.MARRIED,
            [Description("Divorciado")]
            DIVORCED = MARITAL_STATUS.DIVORCED,
            [Description("Viudo")]
            WIDOWED = MARITAL_STATUS.WIDOWED
        }

        public enum RepresentativeType
        {
            [Description("Ninguno")]
            NONE = REPRESENTATIVE_TYPE.NONE,
            [Description("Madre")]
            MOTHER = REPRESENTATIVE_TYPE.MOTHER,
            [Description("Padre")]
            FATHER = REPRESENTATIVE_TYPE.FATHER,
            [Description("Otro")]
            OTHER = REPRESENTATIVE_TYPE.OTHER
        }

        public enum SecondaryEducationType
        {
            [Description("Estatal")]
            PUBLIC = SECONDARY_EDUCATION_TYPE.PUBLIC,
            [Description("Particular")]
            PRIVATE = SECONDARY_EDUCATION_TYPE.PRIVATE,
            [Description("Parroquial")]
            PAROCHIAL = SECONDARY_EDUCATION_TYPE.PAROCHIAL,
            [Description("Otro")]
            OTHER = SECONDARY_EDUCATION_TYPE.OTHER
        }

        public enum FinishedSecondaryEducation
        {
            [Description("Sí")]
            YES = FINISHED_SECONDARY_EDUCATION.YES,
            [Description("No, cursando 5° año")]
            NOT_YET = FINISHED_SECONDARY_EDUCATION.NOT_YET,
            [Description("Otros casos")]
            ANOTHER_CASE = FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE
        }

        public enum BroadcastMedium
        {
            [Description("Internet")]
            INTERNET = BROADCAST_MEDIUM.INTERNET,
            [Description("Redes Sociales")]
            SOCIAL_NETWORKS = BROADCAST_MEDIUM.SOCIAL_NETWORKS,
            [Description("Familia y/o amigos")]
            FAMILY_AND_FRIENDS = BROADCAST_MEDIUM.FAMILY_AND_FRIENDS,
            [Description("Otro")]
            OTHER = BROADCAST_MEDIUM.OTHER
        }

        public static class DiscapacityFilter
        {
            public const byte ALL = 1;
            public const byte WITH = 2;
            public const byte WITHOUT = 3;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { ALL, "Todos" },
                    { WITH, "Con discapacidad" },
                    { WITHOUT, "Sin discapacidad" }
                };
        }

        public static class PhotoFilter
        {
            public const byte ALL = 1;
            public const byte WITH = 2;
            public const byte WITHOUT = 3;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                {
                    { ALL, "Todos" },
                    { WITH, "Con foto" },
                    { WITHOUT, "Sin foto" }
                };
        }

        public static class STUDENT_INFORMATION
        {
            public static class PERSONAL_INFORMATION
            {

                public static class TYPE_INSURANCE
                {
                    public const int PRIVATE = 1;
                    public const int SIS = 2;
                    public const int ESSALUD = 3;
                    public const int OTHER = 4;
                    public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                    {
                        { PRIVATE, "Privado" },
                        { SIS, "SIS"},
                        { ESSALUD, "ESSALUD" },
                        { OTHER ,"Otro"}
                    };
                }
                public static class PERSONAL_INFORMATION_TYPE_SCHOOL
                {
                    public const int STATE_SCHOOL = 0;
                    public const int PRIVATE_SCHOOL = 1;

                    public static Dictionary<int, string> TYPE_SCHOOL = new Dictionary<int, string>()
                    {
                        { STATE_SCHOOL,"Estatal"},
                        { PRIVATE_SCHOOL,"Particular"}
                    };
                }
                public static class PERSONAL_INFORMATION_LEVEL_EDUCATION
                {
                    public const int PRIMARY = 0;
                    public const int SECONDARY = 1;

                    public static Dictionary<int, string> LEVEL_EDUCATION = new Dictionary<int, string>()
                    {
                        { PRIMARY,"Primaria"},
                        { SECONDARY,"Secundaria"}
                    };
                }
                public static class PERSONAL_INFORMATION_CIVIL_STATUS
                {
                    public const int SINGLE = 0;
                    public const int DIVORCED = 1;
                    public const int MARRIED = 2;
                    public const int WIDOWED = 3;

                    public static Dictionary<int, string> CIVIL_STATUS = new Dictionary<int, string>()
                    {
                        { SINGLE, "Soltero(a)" },
                        { DIVORCED, "Divorciado(a)" },
                        { MARRIED, "Casado(a)" },
                        { WIDOWED, "Viudo(a)" },
                    };
                }
                public static class PERSONAL_INFORMATION_SEX
                {
                    public const int MAN = 0;
                    public const int WOMAN = 1;
                    public static Dictionary<int, string> SEX = new Dictionary<int, string>()
                    {
                        { MAN, "Masculino" },
                        { WOMAN, "Femenino"}
                    };
                }
                public static class PERSONAL_INFORMATION_INSURANCE
                {
                    public const bool NO = false;
                    public const bool YES = true;
                    public static Dictionary<bool, string> INSURANCE = new Dictionary<bool, string>()
                    {
                        { NO, "No" },
                        { YES, "Si"}
                    };
                }
                public static class PERSONAL_INFORMATION_UNIVERSITY_PREPARATION
                {
                    public const int CEPRE_TYPE_1 = 0;
                    public const int CEPRE_TYPE_2 = 1;
                    public const int CEPRE_TYPE_3 = 2;
                    public const int CEPRE_TYPE_4 = 3;
                    public const int CEPRE_TYPE_5 = 4;
                    public const int CEPRE_TYPE_6 = 5;
                    public const int CEPRE_TYPE_7 = 6;
                    public const int CEPRE_TYPE_8 = 7;
                    public const int PARTICULAR_ACADEMY_1 = 8;
                    public const int PARTICULAR_ACADEMY_2 = 9;
                    public const int PARTICULAR_ACADEMY_3 = 10;

                    public const int PARTICULAR_ACADEMY_4 = 11;
                    public const int MYSELF_1 = 12;
                    public const int MYSELF_2 = 13;
                    public const int PARTICULAR_TEACHER = 14;
                    public const int NONE = 15;
                    public static Dictionary<int, string> UNIVERSITY_PREPARATION = new Dictionary<int, string>()
                    {
                        { CEPRE_TYPE_1, $"CEPRE-{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]}, Academica particular, Autopreparación y profesor" },
                        { CEPRE_TYPE_2, $"CEPRE-{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]}, Academica particular, Autopreparación" },
                        { CEPRE_TYPE_3,  $"CEPRE-{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]}, Academica particular y profesor particular, círculo de estudios" },
                        { CEPRE_TYPE_4,  $"CEPRE-{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]} y Academica particular" },
                        { CEPRE_TYPE_5,  $"CEPRE-{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]}, Autopreparación y profesor particular , círculo de estudios" },
                        { CEPRE_TYPE_6,  $"CEPRE-{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]} y Autopreparación " },
                        { CEPRE_TYPE_7,  $"CEPRE-{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]} y profesor particular, círculo de estudios" },
                        { CEPRE_TYPE_8,  $"CEPRE-{ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]} solamente" },
                        { PARTICULAR_ACADEMY_1,  "Academia particular, Autopreparación y profesor particular" },
                        { PARTICULAR_ACADEMY_2,  "Academia particular y Autopreparación " },
                        { PARTICULAR_ACADEMY_3,  "Academia particular y profesor particular, círculo de estudios " },
                        { PARTICULAR_ACADEMY_4,  "Academia particular" },
                        { MYSELF_1,  "Autopreparación y profesor particular, círculo de estudios" },
                        { MYSELF_2,  "Autopreparación" },
                        { PARTICULAR_TEACHER,  "Profesor particular, círculo de estudios" },
                        { NONE,  "No tuvo preparación alguna" },
                    };
                }

            }


            public static class HEALTH
            {
                public static class HEALTH_HABITS
                {
                    public const int NO = 0;
                    public const int YES = 1;
                    public const int SOMETIMES = 2;

                    public static Dictionary<int, string> HABITS = new Dictionary<int, string>()
                    {
                        { NO, "No" },
                        { YES, "Si" },
                        { SOMETIMES, "A Veces" }
                    };
                }

                public static class HEALTH_PARENT_SICK
                {
                    public const int NO = 0;
                    public const int YES = 1;

                    public static Dictionary<int, string> PARENT_SICK = new Dictionary<int, string>()
                    {
                        { NO, "No" },
                        { YES, "Si" }
                    };
                }

                public static class HEALTH_INSURANCE
                {
                    public const int NO = 0;
                    public const int YES = 1;

                    public static Dictionary<int, string> INSURANCE = new Dictionary<int, string>()
                    {
                        { NO, "No" },
                        { YES, "Si" }
                    };
                }
                public static class HEALTH_PARENT_PARENT_SICK
                {
                    public const int NONE = 0;
                    public const int FATHER = 1;
                    public const int MOM = 2;
                    public const int BROTHER = 3;
                    public const int ANOTHERPARENT = 4;

                    public static Dictionary<int, string> PARENT_SICK_WHO = new Dictionary<int, string>()
                    {
                        { NONE, "---" },
                        { FATHER, "Padre" },
                        { MOM, "Madre" },
                        { BROTHER, "Hermano" },
                        { ANOTHERPARENT, "Otro familiar" }
                    };
                }

                public static class HEALTH_BLOODTYPE
                {
                    public const int AB_POSITIVE = 0;
                    public const int AB_NEGATIVE = 1;
                    public const int A_POSITIVE = 2;
                    public const int A_NEGATIVE = 3;
                    public const int B_POSITIVE = 4;
                    public const int B_NEGATIVE = 5;
                    public const int O_POSITIVE = 6;
                    public const int O_NEGATIVE = 7;

                    public static Dictionary<int, string> BLOODTYPE = new Dictionary<int, string>()
                    {
                        { AB_POSITIVE, "AB+" },
                        { AB_NEGATIVE, "AB-" },
                        { A_POSITIVE, "A+" },
                        { A_NEGATIVE, "A-" },
                        { B_POSITIVE, "B+" },
                        { B_NEGATIVE, "B-" },
                        { O_POSITIVE, "O+" },
                        { O_NEGATIVE, "O-" }
                    };
                }
            }

            public static class ECONOMY
            {
                public static class ECONOMY_WORK_DEDICATION
                {
                    public const int COMPLETE = 1;
                    public const int PARTIAL = 2;
                    public const int FOR_HOURS = 3;


                    public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
                    {
                        { COMPLETE, "Tiempo completo" },
                        { PARTIAL, "Tiempo parcial"},
                        { FOR_HOURS, "Por horas" }
                    };
                }
                public static class ECONOMY_PRINCIPAL_PERSON
                {
                    public const int FATHER_MOTHER = 0;
                    public const int FATHER = 1;
                    public const int MOTHER = 2;
                    public const int TUTOR = 3;
                    public const int MYSELF = 4;
                    public static Dictionary<int, string> PRINCIPAL_PERSON = new Dictionary<int, string>()
                    {
                        { FATHER_MOTHER, "Padre madre" },
                        { FATHER, "Padre"},
                        { MOTHER, "Madre" },
                        { TUTOR, "Familiar tutor" },
                        { MYSELF, "El mismo alumno "}
                    };
                }
                public static class ECONOMY_ECONOMIC_METHOD
                {
                    public const int MONTHLY = 0;
                    public const int BIWEEKLY = 1;
                    public const int WEEKLY = 2;
                    public const int DAILY = 3;
                    public static Dictionary<int, string> ECONOMIC_METHOD = new Dictionary<int, string>()
                    {
                        { MONTHLY, "Mensual" },
                        { BIWEEKLY, "Quincenal"},
                        { WEEKLY, "Semanal" },
                        { DAILY, "Diario" }
                    };
                }
                public static class ECONOMY_IS_WORK
                {
                    public const int YES = 0;
                    public const int NO = 1;
                    public static Dictionary<int, string> IS_WORK = new Dictionary<int, string>()
                    {
                        { YES, "Si" },
                        { NO, "No"}
                    };
                }
                public static class ECONOMY_D_SECTOR
                {
                    public const int NONE = 0;
                    public const int PUBLIC = 1;
                    public const int PRIVATE = 2;
                    public static Dictionary<int, string> D_SECTOR = new Dictionary<int, string>()
                    {
                        { NONE ,"---"},
                        { PUBLIC, "Público" },
                        { PRIVATE, "Privado"}
                    };
                }
                public static class ECONOMY_D_WORK_CONDITION
                {
                    public const int NONE = 0;
                    public const int APPOINTED = 1;
                    public const int HIRED = 2;
                    public static Dictionary<int, string> D_WORK_CONDITION = new Dictionary<int, string>()
                    {
                        { NONE ,"---"},
                        { APPOINTED, "Nombrado" },
                        { HIRED, "Contratado"}
                    };
                }
                public static class ECONOMY_BUSY
                {
                    public const int NONE = 0;
                    public const int YES = 1;
                    public const int NO = 2;
                    public static Dictionary<int, string> BUSY = new Dictionary<int, string>()
                    {
                        { NONE, "---" },
                        { YES, "Si" },
                        { NO, "No"}
                    };
                }
                public static class ECONOMY_I_SECTOR
                {
                    public const int NONE = 0;
                    public const int FORMAL_TRADE = 1;
                    public const int AMBULATORY_TRADE = 2;
                    public static Dictionary<int, string> I_SECTOR = new Dictionary<int, string>()
                    {
                        { NONE, "---" },
                        { FORMAL_TRADE, "Comercio formal" },
                        { AMBULATORY_TRADE, "Comercio ambulatorio"}
                    };
                }
                public static class ECONOMY_I_WORK_CONDITION
                {
                    public const int NONE = 0;
                    public const int BY_SERVICES = 1;
                    public const int OTHERS = 2;
                    public static Dictionary<int, string> I_WORK_CONDITION = new Dictionary<int, string>()
                    {
                        { NONE, "---" },
                        { BY_SERVICES, "Por servicios" },
                        { OTHERS, "Otros"}
                    };
                }
                public static class ECONOMY_STUDENT_DEPENDENCY
                {
                    public const int BY_PARENTS = 0;
                    public const int BY_MOTHER = 1;
                    public const int BY_FATHER = 2;
                    public const int UNIQUEPARENT = 3;
                    public const int MYSELF = 4;
                    public static Dictionary<int, string> STUDENT_DEPENDENCY = new Dictionary<int, string>()
                    {
                        { BY_PARENTS, "Depende de ambos padres" },
                        { BY_MOTHER, "Sólo de madre"},
                        { BY_FATHER, "Sólo de padre" },
                        { UNIQUEPARENT, "De un familiar"},
                        { MYSELF, "De si mismo"}
                    };
                }
                public static class ECONOMY_STUDENT_COEXISTENCE
                {
                    public const int WITH_PARENTS = 0;
                    public const int ONE_PARENT = 1;
                    public const int HOSTED = 2;
                    public const int CAUTION = 3;
                    public const int RENTED_ROOM = 4;
                    public static Dictionary<int, string> STUDENT_COEXISTENCE = new Dictionary<int, string>()
                    {
                        { WITH_PARENTS, "Con sus padres" },
                        { ONE_PARENT, "Con uno de sus padres"},
                        { HOSTED, "Como alojado" },
                        { CAUTION, "Como cuidante"},
                        { RENTED_ROOM, "Cuarto alquilado"}
                    };
                }
                public static class ECONOMY_STUDENT_RISK
                {
                    public const int LIVING_PARENTS = 0;
                    public const int DEAD_FATHER = 1;
                    public const int DEAD_MOTHER = 2;
                    public const int DEAD_FATHER_MOTHER = 3;
                    public const int ALONE = 4;
                    public static Dictionary<int, string> STUDENT_RISK = new Dictionary<int, string>()
                    {
                        { LIVING_PARENTS, "Hijo de padres vivos" },
                        { DEAD_FATHER, "Huérfano de padre"},
                        { DEAD_MOTHER, "Huérfano de madre" },
                        { DEAD_FATHER_MOTHER, "Huérfano de padre y madre"},
                        { ALONE, "Vive solo"}
                    };
                }

            }

            public static class LIVING_PLACE
            {
                public static class LIVING_PLACE_ZONE
                {
                    public const int RESIDENTIAL = 0;
                    public const int URBAN = 1;
                    public const int HUMAN_SETTLEMENTS = 2;
                    public const int INVASION = 3;

                    public static Dictionary<int, string> ZONE = new Dictionary<int, string>()
                    {
                        { RESIDENTIAL, "Residencial" },
                        { URBAN, "Urbana" },
                        { HUMAN_SETTLEMENTS, "AA.HH" },
                        { INVASION, "Invasión" }
                    };
                }

                public static class LIVING_PLACE_TYPE
                {
                    public const int HOME = 0;
                    public const int HOME_CONDOMINIUM = 1;
                    public const int APARTMENT_IN_BUILDING = 2;
                    public const int FIFTH_APARTMENT = 3;
                    public const int ROOM = 4;

                    public static Dictionary<int, string> TYPE = new Dictionary<int, string>()
                    {
                        { HOME, "Casa" },
                        { HOME_CONDOMINIUM, "Casa en condominio" },
                        { APARTMENT_IN_BUILDING, "Dpto. en edificio" },
                        { FIFTH_APARTMENT, "Dpto. en quinta" },
                        { ROOM, "Cuarto" }
                    };
                }

                public static class LIVING_PLACE_TENURE
                {
                    public const int OWN = 0;
                    public const int RENTAL_SALE = 1;
                    public const int RENTED = 2;
                    public const int BORROWED = 3;
                    public const int SHARED = 4;

                    public static Dictionary<int, string> TENURE = new Dictionary<int, string>()
                    {
                        { OWN, "Propia" },
                        { RENTAL_SALE, "Alquiler-Venta" },
                        { RENTED, "Alquilada" },
                        { BORROWED, "Prestada" },
                        { SHARED, "Compartida" }
                    };
                }

                public static class LIVINGPLACE_TYPEBUILD
                {
                    public const int BRICK_CONCRETE = 0;
                    public const int ADOBE = 1;
                    public const int QUINCHA = 2;
                    public const int WOOD = 3;
                    public const int MAT = 4;

                    public static Dictionary<int, string> TYPEBUILD = new Dictionary<int, string>()
                    {
                        { BRICK_CONCRETE, "Ladrillo y Concreto" },
                        { ADOBE, "Adobe" },
                        { QUINCHA, "Quincha" },
                        { WOOD, "Madera" },
                        { MAT, "Estera" }
                    };
                }

                public static class LIVINGPLACE_CONSTRUCTION_CONDITION
                {
                    public const int IN_CONSTRUCTION = 0;
                    public const int FINISHED = 1;

                    public static Dictionary<int, string> CONSTRUCTION_CONDITION = new Dictionary<int, string>()
                    {
                        { IN_CONSTRUCTION, "En Construcción" },
                        { FINISHED, "Acabada" }
                    };
                }

                public static class LIVINGPLACE_CONSTRUCTION_TYPE
                {
                    public const int NOBLE = 0;
                    public const int MIXED = 1;
                    public const int RUSTIC = 2;
                    public const int PRECARIUS = 3;

                    public static Dictionary<int, string> CONSTRUCTION_TYPE = new Dictionary<int, string>()
                    {
                        { NOBLE, "Noble" },
                        { MIXED, "Mixto" },
                        { RUSTIC, "Rústico" },
                        { PRECARIUS, "Precario" }
                    };

                }
            }
            public static class RELIGION
            {
                public static class RELIGION_TYPE
                {

                    public const int CATOLIC_RELIGION = 0;
                    public const int EVANGELICAL_RELIGION = 1;
                    public const int JEHOVAHS_WITNESS = 2;
                    public const int OTHER_RELIGION = 3;

                    public static Dictionary<int, string> TYPE = new Dictionary<int, string>()
                    {
                        { CATOLIC_RELIGION, "Católica" },
                        { EVANGELICAL_RELIGION, "Evangélica" },
                        { JEHOVAHS_WITNESS, "Testigo de Jehová" },
                        { OTHER_RELIGION, "Otra" },
                    };
                }
            }
        }
    }
}
