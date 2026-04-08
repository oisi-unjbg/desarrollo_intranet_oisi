using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const string NAME = "Gestión de Cooperación Internacional e Intercambio Académico";
        }

        public class Status
        {
            public const byte CURRENT = 1;
            public const byte PENDING = 2;
            public const byte CLOSETOEXPIRE = 3;
            public const byte EXPIRED = 4;

            public static Dictionary<int, string> VALUES = new Dictionary<int, string>()
            {
                { CURRENT, "Vigente" },
                { PENDING, "Pendiente" },
                { CLOSETOEXPIRE, "Próximo a vencer" },
                { EXPIRED, "Vencido" },
            };
        }

        public class Actions
        {
            public const string Add = "Agregar";
            public const string Edit = "Editar";
            public const string Details = "Detalle";
            public const string Renovate = "Renovar";
        }

        public class AgreementFileType
        {
            public const byte FILE = 1;
            public const byte URL = 2;
        }

        public class AGREEMENT_ADMISSION_TYPE
        {
            public const string NAME = "Cooperación Internacional e Intercambio Académico";
            public const string ABR = "CIIA";
        }

        //public class AgreementType
        //{
        //    public const byte MOBILITY = 1;
        //    public const byte INVESTIGATION = 2;
        //    public const byte ASSOCIATION = 3;
        //    public const byte ACADEMICS = 4;
        //    public const byte SOCIALRESPONSABILITY = 5;
        //    public const byte OTHERS = 6;

        //    public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
        //    {
        //        {MOBILITY,"Movilidad"},
        //        {INVESTIGATION, "Investigación"},
        //        {ASSOCIATION,"Asociación" },
        //        {ACADEMICS,"Académicos" },
        //        {SOCIALRESPONSABILITY,"Académicos" },
        //        {OTHERS, "Otros" }
        //    };
        //}

        public class PROGRAMS
        {
            public const byte BECA = 1;
            public const byte CONVENIO = 2;


            public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
            {
                { BECA, "BECA"},
                { CONVENIO, "CONVENIO"},
            };
        }

        public class INPUT_TYPE
        {
            public const byte NONE = 0;
            public const byte TEXT = 1;
            public const byte NUMERIC = 2;
            public const byte CALIFICATION = 3;
            public const byte EMAIL = 4;
            public const byte PHONENUMBER = 5;
            public const byte MOBILENUMBER = 6;
            public const byte DNI = 7;
            public const byte DATETIME = 8;
            public const byte CUSTOM_CAREERS = 9;

            public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
            {
                {TEXT,"Texto" },
                {NUMERIC,"Númerico" },
                {DATETIME,"Fecha" }
            };
        }

        public class COORDINATOR_DATA
        {
            public const string NAME = "Dra.Silvia Cristina Quispe Prieto";
            public const string CHARGE = "Jefa de la Oficina de Cooperación Nacional e Internacional";
            public const string PHONENUMBER = "052-583000";
            public const string ANEX = "2430";
            public const string EMAIL = "ocni@unjbg.edu.pe";
        }

        public class QUESTIONNAIRE
        {
            public const byte TEXT_QUESTION = 1;
            public const int MULTIPLE_SELECTION_QUESTION = 2;
            public const byte UNIQUE_SELECTION_QUESTION = 3;
            public const byte ESCALE_SELECTION_QUESTION = 4;

            public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
            {
                {TEXT_QUESTION,"Pregunta de Texto" },
                {MULTIPLE_SELECTION_QUESTION,"Pregunta de selección múltiple" },
                {UNIQUE_SELECTION_QUESTION,"Pregunta de selección única" },
                {ESCALE_SELECTION_QUESTION,"Pregunta de selección de escala" }
            };

            public class QUESTIONS
            {
                public class STUDENT
                {
                    public class SECTIONS
                    {
                        public const string PERSONAL_INFORMATION = "DATOS PERSONALES";
                        public const string CONTACT_PERSON = "PERSONA DE CONTACTO EN CASO DE EMERGENCIA";
                        public const string ACADEMIC_DATA = "DATOS ACADÉMICOS";
                        public const string COORDINATOR_DATA = "DATOS DEL COORDINADOR DE INTERNACIONALIZACIÓN DE LA UNIVERSIDAD DE ORIGEN";

                        public static readonly List<string> NAMES = new List<string>()
                        {
                            PERSONAL_INFORMATION,CONTACT_PERSON,ACADEMIC_DATA,COORDINATOR_DATA
                        };

                        public static List<string> GETLISTBYSECTIONNAME(string sectionName)
                        {
                            if (sectionName == PERSONAL_INFORMATION) return PERSONAL_INFORMATION_SECTION.PERSONAL_INFORMATION_LIST;
                            if (sectionName == CONTACT_PERSON) return CONTACT_PERSON_SECTION.CONTACT_PERSON_LIST;
                            if (sectionName == ACADEMIC_DATA) return ACADEMIC_DATA_SECTION.ACADEMIC_DATA_LIST;
                            if (sectionName == COORDINATOR_DATA) return COORDINATOR_DATA_SECTION.COORDINATOR_DATA_LIST;
                            return null;
                        }

                        public static List<byte> GETLISTTYPEBYSECTIONNAME(string sectionName)
                        {
                            if (sectionName == PERSONAL_INFORMATION) return PERSONAL_INFORMATION_SECTION.PERSONAL_INFORMATION_TYPE_LIST;
                            if (sectionName == CONTACT_PERSON) return CONTACT_PERSON_SECTION.CONTACT_PERSON_TYPE_LIST;
                            if (sectionName == ACADEMIC_DATA) return ACADEMIC_DATA_SECTION.ACADEMIC_DATA_TYPE_LIST;
                            if (sectionName == COORDINATOR_DATA) return COORDINATOR_DATA_SECTION.COORDINATOR_DATA_TYPE_LIST;
                            return null;
                        }
                    }

                    public class PERSONAL_INFORMATION_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.PERSONAL_INFORMATION;
                        public const string NAMES = "Nombre/s";
                        public const string SURNAMES = "Apellido/s";
                        public const string DNI = "Numero de Documento Nacional de Identidad";
                        public const string BIRTHDATE = "Fecha de Nacimiento";
                        public const string NACIONALITY = "Nacionalidad";
                        public const string REGION_CITY = "Región/Ciudad";
                        public const string ADDRESS = "Domicilio/Dirección Actual";
                        public const string MOBILENUMBER = "Celular";
                        public const string PHONENUMBER = "Teléfono";
                        public const string EMAIL = "E-mail";
                        public const string FACEBOOK = "Perfil Facebook";

                        public static readonly List<string> PERSONAL_INFORMATION_LIST = new List<string>()
                        {
                            NAMES,SURNAMES,DNI,BIRTHDATE,NACIONALITY,REGION_CITY,ADDRESS,
                            MOBILENUMBER,PHONENUMBER,EMAIL,FACEBOOK
                        };

                        public static readonly List<byte> PERSONAL_INFORMATION_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.DNI,INPUT_TYPE.DATETIME,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,
                            INPUT_TYPE.MOBILENUMBER,INPUT_TYPE.PHONENUMBER,INPUT_TYPE.EMAIL,INPUT_TYPE.TEXT
                        };
                    }

                    public class CONTACT_PERSON_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.CONTACT_PERSON;
                        public const string NAMES = "Nombre/s y Apellido/s";
                        public const string KINSHIP_DEGREE = "Grado de Parentesco";
                        public const string ADDRESS = "Domicilio/Dirección Actual";
                        public const string EMAIL = "E-mail";
                        public const string PHONENUMBER = "Teléfono";
                        public const string MOBILENUMBER = "Celular";
                        public const string COUNTRY_CITY = "País/Ciudad";

                        public static readonly List<string> CONTACT_PERSON_LIST = new List<string>()
                        {
                            NAMES,KINSHIP_DEGREE,ADDRESS,EMAIL,PHONENUMBER,MOBILENUMBER,COUNTRY_CITY
                        };

                        public static readonly List<byte> CONTACT_PERSON_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.EMAIL,INPUT_TYPE.PHONENUMBER,INPUT_TYPE.MOBILENUMBER,INPUT_TYPE.TEXT
                        };
                    }

                    public class ACADEMIC_DATA_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.ACADEMIC_DATA;
                        public const string HOMEUNIVERSITY = "Universidad de Origen";
                        public const string UNIVERSITY_ADDRESS = "Dirección";
                        public const string WEBSITE = "Página Web";
                        public const string FACULTY = "Facultad";
                        public const string CAREER = "Carrera";
                        public const string LASTACADEMICYEAR = "Ultimo ciclo cursado/semestre";
                        public const string GRADE_AVERAGE = "Promedio de Notas";
                        public const string CAREER_APPLY = "Escuela profesional a la que Postula";

                        public static readonly List<string> ACADEMIC_DATA_LIST = new List<string>()
                        {
                            HOMEUNIVERSITY,UNIVERSITY_ADDRESS,WEBSITE,FACULTY,CAREER
                            ,LASTACADEMICYEAR,GRADE_AVERAGE,CAREER_APPLY
                        };

                        public static readonly List<byte> ACADEMIC_DATA_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,
                            INPUT_TYPE.NUMERIC,INPUT_TYPE.CALIFICATION,INPUT_TYPE.CUSTOM_CAREERS
                        };
                    }

                    public class COORDINATOR_DATA_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.COORDINATOR_DATA;
                        public const string COORDINATORNAME = "Nombre/s Apellidos/s";
                        public const string CHARGE = "Cargo";
                        public const string COORDINATOR_PHONENUMBER = "Teléfono";
                        public const string ANEXO = "Anexo";
                        public const string EMAIL = "E-mail";

                        public static readonly List<string> COORDINATOR_DATA_LIST = new List<string>()
                        {
                            COORDINATORNAME,CHARGE,COORDINATOR_PHONENUMBER,ANEXO,EMAIL
                        };

                        public static readonly List<byte> COORDINATOR_DATA_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.NUMERIC,INPUT_TYPE.NUMERIC,INPUT_TYPE.EMAIL

                        };
                    }
                }

                public class TEACHER_ADMINISTRATIVE
                {
                    public class SECTIONS
                    {
                        public const string PERSONAL_INFORMATION = "DATOS PERSONALES";
                        public const string CONTACT_PERSON = "PERSONA DE CONTACTO EN CASO DE EMERGENCIA";
                        public const string ORIGIN_UNIVERSITY = "DATOS ACADÉMICOS UNIVERSIDAD DE ORIGEN";
                        public const string DESTINATION_UNIVERSITY = "DATOS ACADÉMICOS UNIVERSIDAD DE DESTINO";
                        public const string COORDINATOR_DATA = "DATOS DEL COORDINADOR DE INTERNACIONALIZACIÓN DE LA UNIVERSIDAD DE ORIGEN";

                        public static readonly List<string> NAMES = new List<string>()
                        {
                            PERSONAL_INFORMATION,CONTACT_PERSON,ORIGIN_UNIVERSITY,DESTINATION_UNIVERSITY,COORDINATOR_DATA
                        };

                        public static List<string> GETLISTBYSECTIONNAME(string sectionName)
                        {
                            if (sectionName == PERSONAL_INFORMATION) return PERSONAL_INFORMATION_SECTION.PERSONAL_INFORMATION_LIST;
                            if (sectionName == CONTACT_PERSON) return CONTACT_PERSON_SECTION.CONTACT_PERSON_LIST;
                            if (sectionName == ORIGIN_UNIVERSITY) return ORIGIN_UNIVERSITY_SECTION.ORIGIN_UNIVERSITY_LIST;
                            if (sectionName == DESTINATION_UNIVERSITY) return DESTINATION_UNIVERSITY_SECTION.DESTINATION_UNIVERSITY_LIST;
                            if (sectionName == COORDINATOR_DATA) return COORDINATOR_DATA_SECTION.COORDINATOR_DATA_LIST;
                            return null;
                        }

                        public static List<byte> GETLISTTYPEBYSECTIONNAME(string sectionName)
                        {
                            if (sectionName == PERSONAL_INFORMATION) return PERSONAL_INFORMATION_SECTION.PERSONAL_INFORMATION_TYPE_LIST;
                            if (sectionName == CONTACT_PERSON) return CONTACT_PERSON_SECTION.CONTACT_PERSON_TYPE_LIST;
                            if (sectionName == ORIGIN_UNIVERSITY) return ORIGIN_UNIVERSITY_SECTION.ORIGIN_UNIVERSITY_TYPE_LIST;
                            if (sectionName == DESTINATION_UNIVERSITY) return DESTINATION_UNIVERSITY_SECTION.DESTINATION_UNIVERSITY_TYPE_LIST;
                            if (sectionName == COORDINATOR_DATA) return COORDINATOR_DATA_SECTION.COORDINATOR_DATA_TYPE_LIST;
                            return null;
                        }
                    }

                    public class PERSONAL_INFORMATION_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.PERSONAL_INFORMATION;
                        public const string NAMES = "Nombre/s";
                        public const string SURNAMES = "Apellido/s";
                        public const string DNI = "Numero de Documento Nacional de Identidad";
                        public const string BIRTHDATE = "Fecha de Nacimiento";
                        public const string NACIONALITY = "Nacionalidad";
                        public const string ADDRESS = "Domicilio Actual";
                        public const string UBIGEO = "Departamento/Provincio/Region";
                        public const string MOBILENUMBER = "Celular";
                        public const string PHONENUMBER = "Teléfono";
                        public const string EMAIL = "E-mail";

                        public static readonly List<string> PERSONAL_INFORMATION_LIST = new List<string>()
                        {
                            NAMES,SURNAMES,DNI,BIRTHDATE,NACIONALITY,ADDRESS,UBIGEO,MOBILENUMBER,PHONENUMBER,EMAIL
                        };

                        public static readonly List<byte> PERSONAL_INFORMATION_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.DNI,INPUT_TYPE.DATETIME,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,
                            INPUT_TYPE.TEXT,INPUT_TYPE.MOBILENUMBER,INPUT_TYPE.PHONENUMBER,INPUT_TYPE.EMAIL
                        };
                    }

                    public class CONTACT_PERSON_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.CONTACT_PERSON;
                        public const string NAMES = "Nombre/s y Apellido/s";
                        public const string ADDRESS = "Docimilio";
                        public const string COUNTRY = "País";
                        public const string UBIGEO = "Departamento/Provincia/Región";
                        public const string KINSHIP_DEGREE = "Grado de Parentesco";
                        public const string PHONENUMBER = "Teléfono";
                        public const string MOBILENUMBER = "Celular";
                        public const string EMAIL = "E-mail";

                        public static readonly List<string> CONTACT_PERSON_LIST = new List<string>()
                        {
                            NAMES,ADDRESS,COUNTRY,UBIGEO,KINSHIP_DEGREE,PHONENUMBER,MOBILENUMBER,EMAIL
                        };

                        public static readonly List<byte> CONTACT_PERSON_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.PHONENUMBER,INPUT_TYPE.MOBILENUMBER,INPUT_TYPE.EMAIL
                        };
                    }

                    public class ORIGIN_UNIVERSITY_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.ORIGIN_UNIVERSITY;
                        public const string UNIVERSITY = "Universidad";
                        public const string FACULTY_DEPARTMENT_OFFICE = "Facultad/Departamento/Oficina";
                        public const string CAREER_STUDIES = "Carrera/Estudios";
                        public const string CONTRACT_TYPE = "Tipo de Contrato";
                        public const string TIME = "Tiempo que lleva en el puesto actual";
                        public const string STARTDATE = "Fecha desde la cual pertenece a la institución";

                        public static readonly List<string> ORIGIN_UNIVERSITY_LIST = new List<string>()
                        {
                            UNIVERSITY,FACULTY_DEPARTMENT_OFFICE,CAREER_STUDIES,CONTRACT_TYPE,TIME,STARTDATE
                        };

                        public static readonly List<byte> ORIGIN_UNIVERSITY_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.DATETIME
                        };
                    }

                    public class DESTINATION_UNIVERSITY_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.DESTINATION_UNIVERSITY;
                        public const string MOBILITY = "Movilidad a la que postula (docente, investigador, administrativo)";
                        public const string FIRST_OPTION = "Primera opción Universidad : Facultad/Escuela o Area Administrativa";
                        public const string SECOND_OPTION = "Segunda opción Universidad : Facultad/Escuela o Area Administrativa";

                        public static readonly List<string> DESTINATION_UNIVERSITY_LIST = new List<string>()
                        {
                            MOBILITY,FIRST_OPTION,SECOND_OPTION
                        };

                        public static readonly List<byte> DESTINATION_UNIVERSITY_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT
                        };
                    }

                    public class COORDINATOR_DATA_SECTION
                    {
                        public const string SECTION_NAME = SECTIONS.COORDINATOR_DATA;
                        public const string COORDINATORNAME = "Nombre/s Apellidos/s";
                        public const string CHARGE = "Cargo";
                        public const string COORDINATOR_PHONENUMBER = "Teléfono";
                        public const string ANEXO = "Anexo";
                        public const string EMAIL = "E-mail";

                        public static readonly List<string> COORDINATOR_DATA_LIST = new List<string>()
                        {
                            COORDINATORNAME,CHARGE,COORDINATOR_PHONENUMBER,ANEXO,EMAIL
                        };

                        public static readonly List<byte> COORDINATOR_DATA_TYPE_LIST = new List<byte>()
                        {
                            INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.TEXT,INPUT_TYPE.NUMERIC,INPUT_TYPE.EMAIL
                        };
                    }
                }
            }
        }

        public class SCHOLARSHIPTARGET
        {
            public const byte STUDENT = 1;
            public const byte TEACHER = 2;
            public const byte ADMINISTRATIVE = 3;

            public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
            {
                {STUDENT,"Alumnos" },
                {TEACHER,"Docentes" },
                {ADMINISTRATIVE,"Administrativos" }
            };
        }
    }
}
