using System.Collections.Generic;

namespace AKDEMIC.INDICATORS.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const string NAME = "Gestión de Indicadores";
            public const string PUBLISHED_URL = "http://unica-indicadores.azurewebsites.net";
        }

        public static class FinancialExecution
        {
            public static class Type
            {
                public const byte GENERAL = 1;

                public const byte PROJECT = 2;

                public const byte BALANCE_SCORE_CARD = 3;
            }
        }

        public static class PARAMETERS
        {
            public const int ABSENTS = 1;
            public const int DURATION_PROCEDURE_DAYS = 2;
            public const int DEACTIVATED_NOTES = 3;
        }

        public static class InformationSystems
        {
            public static class Intranet
            {
                public const int CODE = 1;
                public const string URL = "intranet";
                public const string NAME = "Intranet";

                public const string CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS = "cantidad-total-de-alumnos-aprobados";
                public const string CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_ESCUELA = "cantidad-total-de-encuestas-de-evaluacion-del-docente-por-escuela";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS, "Cantidad total de alumnos aprobados" },
                    { CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_ESCUELA, "Cantidad total de encuestas de evaluación del docente por escuela" }
                };
            }

            public static class AulaVirtual
            {
                public const int CODE = 2;
                public const string URL = "aula";
                public const string NAME = "Aula Virtual";

                public const string CANTIDAD_TOTAL_DE_ACTIVIDADES = "cantidad-total-de-actividades";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_ACTIVIDADES, "Cantidad total de actividades" }
                };
            }

            public static class Biblioteca
            {
                public const int CODE = 3;
                public const string URL = "biblioteca";
                public const string NAME = "Biblioteca";

                public const string REPORTE_GENERAL_DE_BIBLIOTECA = "reporte-general-de-biblioteca";
                public const string CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS = "cantidad-total-de-prestamos-realizados";
                public const string CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS = "cantidad-total-de-titulos-adquiridos-por-bibliotecas";
                public const string CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES = "cantidad-total-de-titulos-disponibles";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { REPORTE_GENERAL_DE_BIBLIOTECA, "Reporte general de biblioteca" },
                    { CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS , "Cantidad total de prestamos realizados" },
                    { CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS , "Cantidad total de titulos adquiridos por bibliotecas" },
                    { CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES , "Cantidad total de titulos disponibles"}

                };


                public const string CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES = "CANTIDAD TOTAL DE EJEMPLARES DISPONIBLES";
                public const string CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA = "CANTIDAD TOTAL DE USUARIOS POR BIBLIOTECA";
                public const string CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA = "CANTIDAD TOTAL DE TITULOS POR CARRERA";

                public static Dictionary<string, string> REPORT_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES, $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/akdemic/quantity_title" },
                    { CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES, $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/akdemic/quantity_items" },
                    { CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA, $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/akdemic/quantity_users_library" },
                    { CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA, $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/akdemic/quantity_title_carees" },
                    { CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS, $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/akdemic/quantity_items_borrowings" },
                    { CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS, $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/akdemic/quantity_title" },
                };

                public static Dictionary<string, string> REPORT_DICTIONARY2 = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA, $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/akdemic/quantity_users_library" },
                    { CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA, $"{ConstantHelpers.QUIBUKAPIS.VALUES[ConstantHelpers.GENERAL.Institution.Value]}api/akdemic/quantity_title_carees" },
                };
            }

            public static class Degree
            {
                public const int CODE = 4;
                public const string URL = "grados";
                public const string NAME = "Grados";

                public const string CANTIDAD_TOTAL_DE_BACHILLERES = "cantidad-total-de-bachilleres";
                public const string CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE = "cantidad-total-de-titulados-segun-modalidad-de-tramite";
                public const string CANTIDAD_TOTAL_DE_EGRESADOS = "cantidad-total-de-egresados";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_BACHILLERES, "Cantidad total de bachilleres." },
                    { CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE, "Cantidad total de titulados según modalidad de trámite." },
                    { CANTIDAD_TOTAL_DE_EGRESADOS , "Cantidad total de egresados." }
                };
            }

            public static class EconomicManagement
            {
                public const int CODE = 12;
                public const string URL = "gestion-financiera";
                public const string NAME = "Gestión Financiera";

                public const string INGRESO_POR_CENTROS_DE_COSTO = "ingreso-por-centros-de-costo";
                public const string SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO = "saldo-presupuestal-por-centros-de-costo";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { INGRESO_POR_CENTROS_DE_COSTO, "Ingreso por centros de costo"},
                    { SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO, "Saldo presupuestal por centros de costo" }
                };
            }

            public static class Escalafon
            {
                public const int CODE = 5;
                public const string URL = "escalafon";
                public const string NAME = "Escalafón";

                public const string CANTIDAD_TOTAL_DE_DOCENTES = "cantidad-total-de-docentes";
                public const string CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS = "cantidad-total-de-docentes-contratados";
                public const string CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO = "cantidad-total-de-docentes-por-grado-academico";
                public const string CANTIDAD_TOTAL_DE_DOCENTES_POR_DEDICACION = "cantidad-total-de-docentes-por-dedicacion";
                public const string CANTIDAD_TOTAL_DE_DOCENTES_CON_ESTUDIOS_EN_INSTITUCIONES_TOP1000 = "docentes-con-estudios-en-instituciones-top-1000";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_DOCENTES, "Cantidad total de docentes" },
                    { CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS, "Cantidad total de docentes contratados" },
                    { CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO, "Cantidad total de docentes por grado académico" },
                    { CANTIDAD_TOTAL_DE_DOCENTES_POR_DEDICACION , "Cantidad total de docentes por dedicación"},
                    { CANTIDAD_TOTAL_DE_DOCENTES_CON_ESTUDIOS_EN_INSTITUCIONES_TOP1000 , "Cantidad total de docentes con estudios en instituciones top 1000"}
                };
            }

            public static class Investigation
            {
                public const int CODE = 6;
                public const string URL = "investigacion";
                public const string NAME = "Investigación";

                public const string CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION = "cantidad-total-de-investigaciones-en-ejecucion";
                //public const string CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS_AL_MOMENTO = "cantidad-total-de-investigadores-registrados-al-momento";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION , "Cantidad total de investigaciones en ejecución" },
                    //{ CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS_AL_MOMENTO , "Cantidad total de investigadores registrados al momento" },
                };
            }

            public static class Tutoring
            {
                public const int CODE = 8;
                public const string URL = "tutorias";
                public const string NAME = "Tutorías";

                public const string CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA = "cantidad-total-de-tutores-por-escuela";
                public const string CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL = "cantidad-total-de-tutorias-efectuadas-por-docentes-tutores-por-escuela-profesional";
                public const string CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA = "cantidad-total-de-tutorados-por-escuela";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA , "Cantidad total de tutores por escuela" },
                    { CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL, "Cantidad total de tutorias efectuadas por docentes tutores por escuela profesional" },
                    { CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA , "Cantidad total de tutorados por escuela" }
                };
            }

            public static class Bolsa
            {
                public const int CODE = 9;
                public const string URL = "bolsa";
                public const string NAME = "Bolsa";

                public const string CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA = "cantidad-total-de-ofertas-por-empresa";
                public const string CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO = "cantidad-total-de-alumnos-y-egresados-laborando";
                public const string CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS = "cantidad-total-de-estudiantes-egresados-y-titulados";
                public const string CANTIDAD_TOTAL_DE_ALUMNOS_EGRESADOS_EN_CINCO_ANIOS_O_MENOS = "cantidad-total-de-alumnos-egresados-en-cinco-anios-o-menos";
                public const string CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELAS = "cantidad-total-de-ofertas-laborales-por-escuelas";
                public const string CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU = "cantidad-total-de-bachilleres-y-titulados-sunedu";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA , "Cantidad total de ofertas por empresa" },
                    { CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO , "Cantidad total de alumnos y egresados laborando" },
                    { CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS , "Cantidad total de estudiantes, egresados y titulados" },
                    { CANTIDAD_TOTAL_DE_ALUMNOS_EGRESADOS_EN_CINCO_ANIOS_O_MENOS , "Cantidad total de alumnos egresados en 5 años o menos" },
                    { CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELAS , "Cantidad total de ofertas laborales por escuelas" },
                    { CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU , "Cantidad total de bachilleres y titulados SUNEDU" },
                };
            }

            public static class ProyeccionExtension
            {
                public const int CODE = 10;
                public const string URL = "proyeccion-y-extension";
                public const string NAME = "Proyección y Extensión";

                public const string CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO = "cantidad-total-de-proyectos-de-proyeccion-social-y-extension-universitaria-por-estado";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO , "Cantidad total de proyectos de proyección social y extensión universitaria por estado" },
                };
            }

            public static class InterestGroup
            {
                public const int CODE = 11;
                public const string URL = "grupos-de-interes";
                public const string NAME = "Grupos de Interés";

                public const string CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS = "cantidad-total-de-encuestas-aplicadas-a-los-usuarios";
                public const string CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS = "cantidad-total-de-videoconferencias";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS , "Cantidad total de encuestas aplicadas a los usuarios" },
                    { CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS , "Cantidad total de videoconferencias" },
                };
            }

            public static class Matricula
            {
                public const int CODE = 7;
                public const string URL = "matricula";
                public const string NAME = "Matrícula";

                public const string CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA = "cantidad-total-de-ingresantes-del-examen-de-admision-por-escuela-profesional";
                //public const string CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION = "cantidad-total-de-postulantes-inscritos-para-el-examen-de-admision";
                public const string CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_POR_PERIODO_ACADEMICO = "cantidad-total-de-alumnos-matriculados-por-escuela-por-periodo-academico";
                public const string CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_CICLO = "cantidad-total-de-alumnos-matriculados-por-ciclo";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA , "Cantidad total de ingresantes del examen de admisión por escuela profesional" },
                    //{ CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION , "Cantidad total de postulantes inscritos para el examen de admisión" },
                    { CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_POR_PERIODO_ACADEMICO , "Cantidad total de alumnos matriculados por escuela por periodo académico" },
                    { CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_CICLO , "Cantidad total de alumnos matriculados por ciclo"}
                };
            }

            public static class TeachingManagement
            {
                public const int CODE = 13;
                public const string URL = "gestion-docente";
                public const string NAME = "Gestión Docente";

                public const string CANTIDAD_TOTAL_DE_DOCENTES_POR_DEPARTAMENTO_ACADEMICO = "cantidad-total-de-docentes-por-departamento-academico";
                public const string CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO = "cantidad-total-de-informes-subidos-a-tiempo-por-tipo";
                //public const string CANTIDAD_TOTAL_DE_DOCENTES_A_TIEMPO_COMPLETO = "cantidad-total-de-docentes-a-tiempo-completo";
                //public const string CANTIDAD_TOTAL_DE_DOCENTES_CON_GRADO_ACADEMICO = "cantidad-total-de-docentes-con-grado-academico";

                public static Dictionary<string, string> MAIN_DICTIONARY = new Dictionary<string, string>
                {
                    { CANTIDAD_TOTAL_DE_DOCENTES_POR_DEPARTAMENTO_ACADEMICO , "Cantidad total de docentes por departamento académico" },
                    { CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO , "Cantidad total de informes subidos a tiempo por tipo" },
                    //{ CANTIDAD_TOTAL_DE_DOCENTES_A_TIEMPO_COMPLETO , "Cantidad total de docentes a tiempo completo" },
                    //{ CANTIDAD_TOTAL_DE_DOCENTES_CON_GRADO_ACADEMICO , "Cantidad total de docentes con grado academico"}
                };
            }

            public static Dictionary<int, Dictionary<int, string>> MAIN_DICTIONARY_CODE = new Dictionary<int, Dictionary<int, string>>
            {
                {
                    ConstantHelpers.Institution.UNJBG ,
                    new Dictionary<int, string>
                    {
                        { Intranet.CODE, Intranet.NAME },
                        { AulaVirtual.CODE, AulaVirtual.NAME },
                        { Biblioteca.CODE, Biblioteca.NAME },
                        { Degree.CODE, Degree.NAME },
                        { EconomicManagement.CODE, EconomicManagement.NAME },
                        { Escalafon.CODE, Escalafon.NAME },
                        { Investigation.CODE, Investigation.NAME },
                        { Tutoring.CODE, Tutoring.NAME },
                        { Bolsa.CODE, Bolsa.NAME },
                        { ProyeccionExtension.CODE, ProyeccionExtension.NAME },
                        { InterestGroup.CODE, InterestGroup.NAME },
                        { Matricula.CODE, Matricula.NAME },
                        { TeachingManagement.CODE , TeachingManagement.NAME}
                    }
                },
            };

            public static Dictionary<int, Dictionary<string, string>> MAIN_DICTIONARY = new Dictionary<int, Dictionary<string, string>>
            {
                {
                    ConstantHelpers.Institution.UNJBG ,
                    new Dictionary<string, string>
                    {
                        { Intranet.URL, Intranet.NAME },
                        { AulaVirtual.URL, AulaVirtual.NAME },
                        { Biblioteca.URL, Biblioteca.NAME },
                        { Degree.URL, Degree.NAME },
                        { EconomicManagement.URL, EconomicManagement.NAME },
                        { Escalafon.URL, Escalafon.NAME },
                        { Investigation.URL, Investigation.NAME },
                        { Tutoring.URL, Tutoring.NAME },
                        { Bolsa.URL, Bolsa.NAME },
                        { ProyeccionExtension.URL, ProyeccionExtension.NAME },
                        { InterestGroup.URL, InterestGroup.NAME },
                        { Matricula.URL, Matricula.NAME },
                        { TeachingManagement.URL , TeachingManagement.NAME}
                    }
                },
            };

            public static Dictionary<string, Dictionary<string, string>> SYSTEMS_REPORTS = new Dictionary<string, Dictionary<string, string>>
            {
                { Intranet.URL, Intranet.MAIN_DICTIONARY },
                { AulaVirtual.URL, AulaVirtual.MAIN_DICTIONARY },
                //{ Biblioteca.URL, Biblioteca.MAIN_DICTIONARY },
                { Degree.URL, Degree.MAIN_DICTIONARY },
                { EconomicManagement.URL, EconomicManagement.MAIN_DICTIONARY },
                { Escalafon.URL, Escalafon.MAIN_DICTIONARY },
                { Investigation.URL, Investigation.MAIN_DICTIONARY },
                { Tutoring.URL, Tutoring.MAIN_DICTIONARY },
                { Bolsa.URL, Bolsa.MAIN_DICTIONARY },
                { ProyeccionExtension.URL, ProyeccionExtension.MAIN_DICTIONARY },
                { InterestGroup.URL, InterestGroup.MAIN_DICTIONARY },
                { Matricula.URL, Matricula.MAIN_DICTIONARY },
                { TeachingManagement.URL , TeachingManagement.MAIN_DICTIONARY }
            };

            public static class Balance
            {
                public static class Main
                {
                    public const byte Dimension_1 = 0;
                    public const byte Dimension_2 = 1;
                    public const byte Dimension_3 = 2;
                    public const byte Dimension_4 = 3;

                    public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>()
                    {
                        { Dimension_1 , "Gestión Estratégica"},
                        { Dimension_2 , "Formación Integral"},
                        { Dimension_3 , "Soporte Institucional"},
                        { Dimension_4 , "Resultados"}
                    };

                    public static Dictionary<byte, Dictionary<byte, string>> DATA = new Dictionary<byte, Dictionary<byte, string>>()
                    {
                        { Dimension_1, Details.Dimension_1.VALUES },
                        { Dimension_2, Details.Dimension_2.VALUES },
                        { Dimension_3, Details.Dimension_3.VALUES },
                        { Dimension_4, Details.Dimension_4.VALUES },
                    };

                    public static Dictionary<byte, Dictionary<byte, string>> SYSTEMS = new Dictionary<byte, Dictionary<byte, string>>()
                    {
                        { Dimension_1, Details.Dimension_1.SYSTEMS },
                        { Dimension_2, Details.Dimension_2.SYSTEMS },
                        { Dimension_3, Details.Dimension_3.SYSTEMS },
                        { Dimension_4, Details.Dimension_4.SYSTEMS },
                    };
                }

                public static class Details
                {
                    public static class Dimension_1
                    {
                        public const byte CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS = 0;
                        public const byte CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS = 1;
                        public const byte INGRESO_POR_CENTRO_DE_COSTO = 2;
                        public const byte SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO = 3;
                        public const byte CANTIDAD_TOTAL_DE_BACHILLERES = 4;
                        public const byte CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE = 5;

                        public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>
                        {
                            { INGRESO_POR_CENTRO_DE_COSTO, "Ingreso por centro de costo"},
                            { CANTIDAD_TOTAL_DE_BACHILLERES, "Cantidad total de bachilleres" },
                            { CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS, "Cantidad total de videoconferencias" },
                            { SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO, "Saldo presupuestal por centro de costo"},
                            { CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS, "Cantidad total de Encuestas aplicadas a los usuarios"  },
                            { CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE, "Cantidad total de titulados según modalidad de trámite"  }
                        };

                        public static Dictionary<byte, string> SYSTEMS = new Dictionary<byte, string>
                        {
                            { INGRESO_POR_CENTRO_DE_COSTO, "Gestión Económica"},
                            { CANTIDAD_TOTAL_DE_BACHILLERES, "Grados" },
                            { CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS, "Grupos de Interés" },
                            { SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO, "Gestión Económica"},
                            { CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS, "Grupos de Interés"  },
                            { CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE, "Grados"  }
                        };
                    }

                    public static class Dimension_2
                    {
                        public const byte CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA = 0;
                        public const byte CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO = 1;
                        public const byte CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL = 2;
                        public const byte CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO = 3;
                        public const byte CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL = 4;
                        //public const byte CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION = 5;
                        public const byte CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO = 6;
                        public const byte CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS = 7;
                        public const byte CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS = 8;
                        public const byte CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO = 9;
                        public const byte CANTIDAD_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL = 10;
                        public const byte CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA = 11;
                        public const byte CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA = 12;
                        public const byte CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION = 13;
                        //public const byte CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS = 14;
                        public const byte CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO = 15;

                        public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>
                        {
                            { CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS, "Cantidad total de Alumnos aprobados"  },
                            { CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA, "Cantidad total de tutores por escuela"  },
                            { CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA, "Cantidad total de tutorados por escuela"  },
                            //{ CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS, "Cantidad total de Investigadores registrados"  },
                            { CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA, "Cantidad total de cursos por escuela profesional"  },
                            { CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION, "Cantidad total de investigaciones en ejecución"  },
                            { CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO, "Cantidad total de docentes con grado académico"  },
                            { CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL, "Cantidad total de docentes por escuela profesional"  },
                            { CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO, "Cantidad total de informes subidos a tiempo por tipo"  },
                            { CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS, "Cantidad total de alumnos graduados en 5 años o menos"  },
                            { CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO, "Cantidad total de Encuestas de evaluación del docente por curso"  },
                            //{ CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION, "Cantidad total de Postulantes inscritos para el examen de admisión"  },
                            { CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL, "Cantidad total de Ingresantes del examen de admisión por escuela profesional"  },
                            { CANTIDAD_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL, "Cantidad total de Tutorías efectuadas por docentes tutores por escuela profesional"  },
                            { CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO, "Cantidad total de alumnos matriculados por escuela profesional por periodo académico "  },
                            { CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO, "Cantidad total de Proyectos de proyección social y extensión universitaria por estado"  }
                        };

                        public static Dictionary<byte, string> SYSTEMS = new Dictionary<byte, string>
                        {
                            { CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS, "Intranet"  },
                            { CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA, "Tutoría"  },
                            { CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA, "Tutoría"  },
                            //{ CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS, "Investigación"  },
                            { CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA, "Gestión Docente"  },
                            { CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION, "Investigación"  },
                            { CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO, "Escalafón"  },
                            { CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL, "Gestión Docente"  },
                            { CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO, "Gestión Docente"  },
                            { CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS, "Bolsa de Trabajo"  },
                            { CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO, "Intranet"  },
                            //{ CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION, "Matrícula"  },
                            { CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL, "Matrícula"  },
                            { CANTIDAD_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL, "Intranet"  },
                            { CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO, "Matrícula"  },
                            { CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO, "Proyección/Extensión"  }
                        };
                    }

                    public static class Dimension_3
                    {
                        public const byte CANTIDAD_TOTAL_DE_ACTIVIDADES = 0;
                        public const byte TOTAL_DE_TIEMPO_DE_PERMANENCIA_DE_USUARIOS = 1;
                        public const byte CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES = 2;
                        public const byte CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES = 3;
                        public const byte CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA = 4;
                        public const byte CANTIDAD_TOTAL_DE_TITULOS_POR_ESCUELA = 5;
                        public const byte CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS = 6;
                        public const byte CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS = 7;
                        public const byte CANTIDAD_TOTAL_DE_DOCENTES = 8;
                        public const byte CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS = 9;

                        public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>
                        {
                            { CANTIDAD_TOTAL_DE_DOCENTES, "Cantidad total de docentes ordinarios por categoría"  },
                            { CANTIDAD_TOTAL_DE_ACTIVIDADES, "Cantidad total de actividades"  },
                            { CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES, "Cantidad total de títulos disponibles"  },
                            { CANTIDAD_TOTAL_DE_TITULOS_POR_ESCUELA, "Cantidad total de títulos por escuela"  },
                            { CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS, "Cantidad total de préstamos realizados"  },
                            { CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS, "Cantidad total de docentes a tiempo completo"  },
                            { CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES, "Cantidad total de ejemplares disponibles"  },
                            { CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA, "Cantidad total de Usuarios por biblioteca"  },
                            { TOTAL_DE_TIEMPO_DE_PERMANENCIA_DE_USUARIOS, "Total de Tiempo de permanencia de los usuarios en la plataforma"  },
                            { CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS, "Cantidad total de títulos adquiridos por biblioteca " },
                        };

                        public static Dictionary<byte, string> SYSTEMS = new Dictionary<byte, string>
                        {
                            { CANTIDAD_TOTAL_DE_DOCENTES, "Escalafón"  },
                            { CANTIDAD_TOTAL_DE_ACTIVIDADES, "Laurassia"  },
                            { CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES, "Biblioteca"  },
                            { CANTIDAD_TOTAL_DE_TITULOS_POR_ESCUELA, "Biblioteca"  },
                            { CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS, "Biblioteca"  },
                            { CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS, "Escalafón"  },
                            { CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES, "Biblioteca"  },
                            { CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA, "Biblioteca"  },
                            { TOTAL_DE_TIEMPO_DE_PERMANENCIA_DE_USUARIOS, "Total de Tiempo de permanencia de los usuarios en la plataforma"  },
                            { CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS, "Biblioteca " },
                        };
                    }

                    public static class Dimension_4
                    {
                        public const byte CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS = 0;
                        public const byte CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU = 1;
                        public const byte CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA = 2;
                        public const byte CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA = 3;
                        public const byte CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO = 4;

                        public static Dictionary<byte, string> VALUES = new Dictionary<byte, string>
                        {
                            { CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA, "Cantidad total de ofertas por empresa"  },
                            { CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO, "Cantidad total de alumnos y egresados laborando"  },
                            { CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA, "Cantidad total de ofertas laborales por escuela"  },
                            { CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU, "Cantidad total de bachilleres y titulados SUNEDU"  },
                            { CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS, "Cantidad total de estudiantes, egresados y titulados"  },
                        };

                        public static Dictionary<byte, string> SYSTEMS = new Dictionary<byte, string>
                        {
                            { CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA, "Bolsa"  },
                            { CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO, "Bolsa"  },
                            { CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA, "Bolsa"  },
                            { CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU, "Bolsa"  },
                            { CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS, "Bolsa"  },
                        };
                    }
                }
            }
        }
    }
}
