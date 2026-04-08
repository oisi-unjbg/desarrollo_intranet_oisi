using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Indicators;
using AKDEMIC.INDICATORS.Areas.Admin.Models.ScoreCardViewModels;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.INDICATORS.Report.LibraryReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;
using static AKDEMIC.INDICATORS.Helpers.ScoreCardHelper;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-calidad")]
    public class ScoreCardController : BaseController
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public ScoreCardController(
            AkdemicContext _context
        ) : base(_context)
        {
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetScores()
        {
            try
            {
                return Ok(await _context.ScoreCards.OrderBy(x => x.Balance).ThenBy(x => x.Detail).Select(x => new
                {
                    id = x.Id,
                    balance = Helpers.ConstantHelpers.InformationSystems.Balance.Main.VALUES[x.Balance],
                    detail = Helpers.ConstantHelpers.InformationSystems.Balance.Main.DATA[x.Balance][x.Detail],
                    value = x.Value,
                    quantity = x.Quantity
                }).ToListAsync());
            }
            catch (Exception)
            {
                return BadRequest("Error al obtener los datos");
            }
        }

        [HttpGet("get/detalle/{system}")]
        public async Task<IActionResult> GetScoresDetail(int system)
        {
            try
            {
                List<ScoreCard> indicators = await _context.ScoreCards.ToListAsync();
                var scoreCards = (await _context.ScoreCards.OrderBy(x => x.Balance).ThenBy(x => x.Detail).Select(x => new
                {
                    id = x.Id,
                    balance = x.Balance,
                    balanceName = Helpers.ConstantHelpers.InformationSystems.Balance.Main.VALUES[x.Balance],
                    detail = x.Detail,
                    detailName = Helpers.ConstantHelpers.InformationSystems.Balance.Main.DATA[x.Balance][x.Detail],
                    x.Value
                }).ToListAsync());

                if (system != 0)
                {
                    switch (system)
                    {
                        case 1:
                            scoreCards = scoreCards.Where(x => (x.balance == 1 && x.detail == 7) || (x.balance == 1 && x.detail == 9) || (x.balance == 1 && x.detail == 10)).ToList();
                            break;
                        case 2:
                            scoreCards = scoreCards.Where(x => (x.balance == 2 && x.detail == 0) || (x.balance == 2 && x.detail == 1)).ToList();
                            break;
                        case 3:
                            scoreCards = scoreCards.Where(x => (x.balance == 2 && x.detail == 2) || (x.balance == 2 && x.detail == 3) || (x.balance == 2 && x.detail == 4) || (x.balance == 2 && x.detail == 5) || (x.balance == 2 && x.detail == 6) || (x.balance == 2 && x.detail == 7)).ToList();
                            break;
                        case 4:
                            scoreCards = scoreCards.Where(x => (x.balance == 0 && x.detail == 4) || (x.balance == 0 && x.detail == 5)).ToList();
                            break;
                        case 5:
                            scoreCards = scoreCards.Where(x => (x.balance == 1 && x.detail == 3) || (x.balance == 2 && x.detail == 8) || (x.balance == 2 && x.detail == 9)).ToList();
                            break;
                        case 6:
                            scoreCards = scoreCards.Where(x => (x.balance == 1 && x.detail == 13) || (x.balance == 1 && x.detail == 14)).ToList();
                            break;
                        case 7:
                            scoreCards = scoreCards.Where(x => (x.balance == 1 && x.detail == 4) || (x.balance == 1 && x.detail == 6)).ToList();
                            break;
                        case 8:
                            scoreCards = scoreCards.Where(x => (x.balance == 1 && x.detail == 11) || (x.balance == 1 && x.detail == 12)).ToList();
                            break;
                        case 9:
                            scoreCards = scoreCards.Where(x => (x.balance == 1 && x.detail == 8) || (x.balance == 3 && x.detail == 0) || (x.balance == 3 && x.detail == 1) || (x.balance == 3 && x.detail == 2) || (x.balance == 3 && x.detail == 3) || (x.balance == 3 && x.detail == 4)).ToList();
                            break;
                        case 10:
                            scoreCards = scoreCards.Where(x => (x.balance == 1 && x.detail == 15)).ToList();
                            break;
                        case 11:
                            scoreCards = scoreCards.Where(x => (x.balance == 0 && x.detail == 0) || (x.balance == 0 && x.detail == 1)).ToList();
                            break;
                        case 12:
                            scoreCards = scoreCards.Where(x => (x.balance == 0 && x.detail == 2) || (x.balance == 0 && x.detail == 3)).ToList();
                            break;
                        case 13:
                            scoreCards = scoreCards.Where(x => (x.balance == 1 && x.detail == 0) || (x.balance == 1 && x.detail == 1) || (x.balance == 1 && x.detail == 2)).ToList();
                            break;
                    }
                }

                var result = scoreCards.Select(x => new
                {
                    id = x.id,
                    balance = x.balanceName,
                    standard = GetStandard(x.balance, x.detail),
                    system = AKDEMIC.INDICATORS.Helpers.ConstantHelpers.InformationSystems.Balance.Main.SYSTEMS[x.balance][x.detail],
                    detail = x.detailName,
                    value = $"{GetValue(x.balance, x.detail, indicators).Result.ToString("0.00")}%",
                    advance = $"{GetAdvance(x.balance, x.detail).Result.ToString("0.00")}/{x.Value.ToString("0.00")}"
                }).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener los datos {ex}");
            }
        }

        private string GetStandard(byte dimension, byte type)
        {
            switch (dimension)
            {
                case 0:
                    switch (type)
                    {
                        case 0:
                        case 1:
                            return "Participación de los grupos de interés";
                        case 2:
                        case 3:
                            return "Sostenibilidad";
                        case 4:
                        case 5:
                            return "Revisión del perfil de egreso";
                        default:
                            return "";
                    }
                case 1:
                    switch (type)
                    {
                        case 0:
                        case 1:
                            return "Plan de estudios";
                        case 2:
                            return "Plana docente adecuada";
                        case 3:
                            return "Plan de desarrollo académico del docente.";
                        case 4:
                        case 5:
                        case 6:
                            return "Admisión al programa de estudios";
                        case 7:
                        case 8:
                            return "Seguimiento al desempeño de los estudiantes";
                        case 9:
                        case 10:
                        case 11:
                        case 12:
                            return "Actividades extracurriculares";
                        case 13:
                        case 14:
                            return "Gestión y calidad de la I+D+i realizada por docentes";
                        case 15:
                            return "Responsabilidad Social";
                        default:
                            return "";
                    }
                case 2:
                    switch (type)
                    {
                        case 0:
                        case 1:
                            return "Equipamiento y uso de la infraestructura";
                        case 2:
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                        case 7:
                            return "Centros de información y referencia";
                        case 8:
                        case 9:
                            return "Recursos humanos para la gestión del programa de estudios";
                        default:
                            return "";
                    }
                case 3:
                    switch (type)
                    {
                        case 0:
                        case 1:
                            return "Logro de competencias";
                        case 2:
                        case 3:
                        case 4:
                            return "Seguimiento a egresados y objetivos educacionales";
                        default:
                            return "";
                    }
                default:
                    return "";
            }
        }

        private async Task<decimal> GetValue(byte dimension, byte type, List<ScoreCard> indicators)
        {
            switch (dimension)
            {
                case 0:
                    switch (type)
                    {
                        case 0:
                            return await INTEREST_CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS(indicators);
                        case 1:
                            return await INTEREST_CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS(indicators);
                        case 2:
                            return await ECONOMIC_MANAGEMENT_INGRESO_POR_CENTRO_DE_COSTO(indicators);
                        case 3:
                            return await ECONOMIC_MANAGEMENT_SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO(indicators);
                        case 4:
                            return await DEGREE_CANTIDAD_TOTAL_DE_BACHILLERES(indicators);
                        case 5:
                            return await DEGREE_CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE(indicators);
                        default:
                            return 0;
                    }
                case 1:
                    switch (type)
                    {
                        case 0:
                            return await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA(indicators);
                        case 1:
                            return await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO(indicators);
                        case 2:
                            return await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL(indicators);
                        case 3:
                            return await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO(indicators);
                        case 4:
                            return await ENROLLMENT_CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL(indicators);
                        //case 5:
                        //    return await ENROLLMENT_CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION(indicators);
                        case 6:
                            return await ENROLLMENT_CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO(indicators);
                        case 7:
                            return await INTRANET_CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS(indicators);
                        case 8:
                            return await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS(indicators);
                        case 9:
                            return await INTRANET_CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO(indicators);
                        case 10:
                            return await TUTORING_CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL(indicators);
                        case 11:
                            return await TUTORING_CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA(indicators);
                        case 12:
                            return await TUTORING_CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA(indicators);
                        case 13:
                            return await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION(indicators);
                        //case 14:
                        //    return await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS(indicators);
                        case 15:
                            return await PROYECCION_EXTENSION_CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO(indicators);
                        default:
                            return 0;
                    }
                case 2:
                    switch (type)
                    {
                        case 0:
                            return await LAURASSIA_CANTIDAD_TOTAL_DE_ACTIVIDADES(indicators);
                        case 1:
                            return LAURASSIA_TOTAL_TIEMPO_PERMANENCIA(indicators);
                        case 2:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES(indicators);
                        case 3:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES(indicators);
                        case 4:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA(indicators);
                        case 5:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA(indicators);
                        case 6:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS(indicators);
                        case 7:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS(indicators);
                        case 8:
                            return await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES(indicators);
                        case 9:
                            return await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS(indicators);
                        default:
                            return 0;
                    }
                case 3:
                    switch (type)
                    {
                        case 0:
                            return await BOLSA_CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS(indicators);            
                        case 1:
                            return await BOLSA_CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU(indicators); 
                        case 2:
                            return await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA(indicators);
                        case 3:
                            return await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA(indicators);
                        case 4:
                            return await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO(indicators);
                        default:
                            return 0;
                    }
                default:
                    return 0;
            }
        }
        private async Task<decimal> GetAdvance(byte dimension, byte type)
        {
            switch (dimension)
            {
                case 0:
                    switch (type)
                    {
                        case 0:
                            return await INTEREST_CANTIDAD_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS();
                        case 1:
                            return await INTEREST_CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS();
                        case 2:
                            return await ECONOMIC_MANAGEMENT_INGRESO_POR_CENTRO_DE_COSTO();
                        case 3:
                            return await ECONOMIC_MANAGEMENT_SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO();
                        case 4:
                            return await DEGREE_CANTIDAD_TOTAL_DE_BACHILLERES();
                        case 5:
                            return await DEGREE_CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE();
                        default:
                            return 0;
                    }
                case 1:
                    switch (type)
                    {
                        case 0:
                            return await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA();
                        case 1:
                            return await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO();
                        case 2:
                            return await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL();
                        case 3:
                            return await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO();
                        case 4:
                            return await ENROLLMENT_CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL();
                        //case 5:
                        //    return await ENROLLMENT_CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION();
                        case 6:
                            return await ENROLLMENT_CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO();
                        case 7:
                            return await INTRANET_CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS();
                        case 8:
                            return await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS();
                        case 9:
                            return await INTRANET_CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO();
                        case 10:
                            return await TUTORING_CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL();
                        case 11:
                            return await TUTORING_CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA();
                        case 12:
                            return await TUTORING_CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA();
                        case 13:
                            return await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION();
                        //case 14:
                        //    return await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS();
                        case 15:
                            return await PROYECCION_EXTENSION_CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO();
                        default:
                            return 0;
                    }
                case 2:
                    switch (type)
                    {
                        case 0:
                            return await LAURASSIA_CANTIDAD_TOTAL_DE_ACTIVIDADES();
                        case 1:
                            return 0;//LAURASSIA_TOTAL_TIEMPO_PERMANENCIA();
                        case 2:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES();
                        case 3:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES();
                        case 4:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA();
                        case 5:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA();
                        case 6:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS();
                        case 7:
                            return await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS();
                        case 8:
                            return await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES();
                        case 9:
                            return await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS();
                        default:
                            return 0;
                    }
                case 3:
                    switch (type)
                    {
                        case 0:
                            return await BOLSA_CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS();                           
                        case 1:
                            return await BOLSA_CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU();                          
                        case 2:
                            return await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA();
                        case 3:
                            return await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA();
                        case 4:
                            return await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO();
                        default:
                            return 0;
                    }
                default:
                    return 0;
            }
        }

        [HttpPost("guardar")]
        public async Task<IActionResult> Save(ScoreCardViewModel viewModel)
        {
            try
            {
                List<ScoreCard> cards = await _context.ScoreCards.ToListAsync();
                for (int i = 0; i < viewModel.Cards.Count; i++)
                {
                    ScoreCard card = cards.First(x => x.Id == viewModel.Cards[i].Id);
                    card.Value = viewModel.Cards[i].Value;
                    card.Quantity = viewModel.Cards[i].Quantity;
                }
                await _context.SaveChangesAsync();
                SuccessToastMessage();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ErrorToastMessage();
                return RedirectToAction("Index");
            }
        }

        [HttpGet("dashboard")]
        public ActionResult Dashboard() => View();

        [HttpGet("resumen")]
        public ActionResult Summary() => View();

        [HttpGet("resumen/{type}")]
        public async Task<IActionResult> GetData(int type)
        {
            try
            {
                var indicators = await _context.ScoreCards.ToListAsync();
                decimal d1 = 0;
                decimal d2 = 0;
                decimal d3 = 0;
                decimal d4 = 0;
                if (indicators.Count > 0)
                {
                    switch (type)
                    {
                        //all
                        case 0:
                            if (InformationSystems.MAIN_DICTIONARY_CODE[ConstantHelpers.GENERAL.Institution.Value].ContainsKey(InformationSystems.InterestGroup.CODE))
                            {
                                d1 += await INTEREST_CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS(indicators);
                                d1 += await INTEREST_CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS(indicators);
                            }
                            d1 += await ECONOMIC_MANAGEMENT_INGRESO_POR_CENTRO_DE_COSTO(indicators);
                            d1 += await ECONOMIC_MANAGEMENT_SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO(indicators);
                            d1 += await DEGREE_CANTIDAD_TOTAL_DE_BACHILLERES(indicators);
                            d1 += await DEGREE_CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE(indicators);

                            d2 += await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA(indicators);
                            d2 += await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO(indicators);
                            d2 += await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL(indicators);
                            d2 += await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO(indicators);
                            //d2 += await ENROLLMENT_CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION(indicators);
                            d2 += await ENROLLMENT_CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO(indicators);
                            d2 += await ENROLLMENT_CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL(indicators);
                            d2 += await INTRANET_CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS(indicators);
                            d2 += await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS(indicators);
                            d2 += await INTRANET_CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO(indicators);
                            d2 += await TUTORING_CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL(indicators);
                            d2 += await TUTORING_CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA(indicators);
                            d2 += await TUTORING_CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA(indicators);
                            d2 += await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION(indicators);
                            //d2 += await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS(indicators);
                            d2 += await PROYECCION_EXTENSION_CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO(indicators);
                            if (InformationSystems.MAIN_DICTIONARY_CODE[ConstantHelpers.GENERAL.Institution.Value].ContainsKey(InformationSystems.Biblioteca.CODE))
                            {
                                d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES(indicators);
                                d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES(indicators);
                                d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA(indicators);
                                d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA(indicators);
                                d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS(indicators);
                                d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS(indicators);
                            }
                            d3 += await LAURASSIA_CANTIDAD_TOTAL_DE_ACTIVIDADES(indicators);
                            d3 += LAURASSIA_TOTAL_TIEMPO_PERMANENCIA(indicators);
                            d3 += await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES(indicators);
                            d3 += await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS(indicators);

                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU(indicators);

                            d1 = SubTotal(d1, 6);
                            d2 = SubTotal(d2, 16);
                            d3 = SubTotal(d3, 10);
                            d4 = SubTotal(d4, 5);
                            break;
                        //intranet
                        case 1:
                            d2 += await INTRANET_CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS(indicators);
                            d2 += await INTRANET_CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO(indicators);
                            d2 += await TUTORING_CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 3);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        //aula
                        case 2:
                            d3 += await LAURASSIA_CANTIDAD_TOTAL_DE_ACTIVIDADES(indicators);
                            d3 += LAURASSIA_TOTAL_TIEMPO_PERMANENCIA(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 0);
                            d3 = SubTotal(d3, 2);
                            d4 = SubTotal(d4, 0);
                            break;
                        //biblioteca
                        case 3:
                            d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES(indicators);
                            d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES(indicators);
                            d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA(indicators);
                            d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA(indicators);
                            d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS(indicators);
                            d3 += await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 0);
                            d3 = SubTotal(d3, 6);
                            d4 = SubTotal(d4, 0);
                            break;
                        //grados
                        case 4:
                            d1 += await DEGREE_CANTIDAD_TOTAL_DE_BACHILLERES(indicators);
                            d1 += await DEGREE_CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE(indicators);

                            d1 = SubTotal(d1, 2);
                            d2 = SubTotal(d2, 0);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        //escalafon
                        case 5:
                            d2 += await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO(indicators);
                            d3 += await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES(indicators);
                            d3 += await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 1);
                            d3 = SubTotal(d3, 2);
                            d4 = SubTotal(d4, 0);
                            break;
                        //investigacion
                        case 6:
                            d2 += await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION(indicators);
                            //d2 += await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 2);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        //matricula
                        case 7:
                            //d2 += await ENROLLMENT_CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION(indicators);
                            d2 += await ENROLLMENT_CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO(indicators);
                            d2 += await ENROLLMENT_CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 3);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        //tutoria
                        case 8:
                            d2 += await TUTORING_CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA(indicators);
                            d2 += await TUTORING_CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 2);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        //bolsa
                        case 9:
                            d2 += await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA(indicators);
                            d4 += await BOLSA_CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 2);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 5);
                            break;
                        //proyeccion
                        case 10:
                            d2 += await PROYECCION_EXTENSION_CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 1);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        //grupos
                        case 11:
                            d1 += await INTEREST_CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS(indicators);
                            d1 += await INTEREST_CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS(indicators);

                            d1 = SubTotal(d1, 2);
                            d2 = SubTotal(d2, 0);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        //gestión economica
                        case 12:
                            d1 += await ECONOMIC_MANAGEMENT_INGRESO_POR_CENTRO_DE_COSTO(indicators);
                            d1 += await ECONOMIC_MANAGEMENT_SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO(indicators);

                            d1 = SubTotal(d1, 2);
                            d2 = SubTotal(d2, 0);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        //gestion docente
                        case 13:
                            d2 += await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA(indicators);
                            d2 += await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO(indicators);
                            d2 += await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL(indicators);

                            d1 = SubTotal(d1, 0);
                            d2 = SubTotal(d2, 2);
                            d3 = SubTotal(d3, 0);
                            d4 = SubTotal(d4, 0);
                            break;
                        default:
                            return BadRequest("Parámetro no válido");
                    }
                }
                return Ok(new
                {
                    d1,
                    d2,
                    d3,
                    d4
                });
            }
            catch (Exception)
            {
                return BadRequest("Error al obtener los datos");
            }
        }
        #region INTRANET
        private async Task<decimal> INTRANET_CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS).Value;
            var approved = await INTRANET_CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS();
            //int disapproved = await _context.AcademicSummaries.CountAsync(x => x.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE && x.WeightedAverageGrade < x.Term.MinGrade);
            return Result(approved, score);
        }

        private async Task<int> INTRANET_CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS()
        {
            return await _context.StudentSections
                .Where(x => x.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE &&
                        x.FinalGrade >= x.Section.CourseTerm.Term.MinGrade &&
                        x.Status != ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN)
                .Select(x => x.StudentId)
                .Distinct()
                .CountAsync();
        }

        private async Task<decimal> INTRANET_CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO).Value;
            var surveys = await INTRANET_CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO();
            return Result(surveys, score);
        }

        private async Task<int> INTRANET_CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_CURSO()
        {
            return await _context.Survey.CountAsync(x => x.System == ConstantHelpers.Solution.TeachingManagement);
        }

        private async Task<decimal> TUTORING_CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL).Value;
            var tutoringSessions = await TUTORING_CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL();
            return Result(tutoringSessions, score);
        }

        private async Task<int> TUTORING_CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL()
        {
            var term = _context.Terms.Where(x => x.Status == Helpers.ConstantHelpers.TERM_STATES.ACTIVE).FirstOrDefault();
            if (term == null)
                return 0;
            return await _context.TutoringSessions.Where(x => x.TermId == term.Id).CountAsync();
        }
        #endregion
        #region LAURASSIA
        private async Task<decimal> LAURASSIA_CANTIDAD_TOTAL_DE_ACTIVIDADES(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_ACTIVIDADES).Value;
            var total = await LAURASSIA_CANTIDAD_TOTAL_DE_ACTIVIDADES();
            return Result(total, score);
        }

        private async Task<int> LAURASSIA_CANTIDAD_TOTAL_DE_ACTIVIDADES()
        {
            int forums = await _context.VForums.CountAsync(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            int exams = await _context.VExams.CountAsync(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            //int units = await _context.Units.CountAsync(x => x.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE && (x.Type == "File" || x.Type == "Url"));
            var units = 0;
            int homeworks = await _context.Homeworks.CountAsync(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            int readings = await _context.Readings.CountAsync(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            var total = forums + exams + units + homeworks + readings;
            return total;
        }

        private decimal LAURASSIA_TOTAL_TIEMPO_PERMANENCIA(List<ScoreCard> indicators)
        {
            return 0;
        }
        #endregion
        #region BIBLIOTECA
        private async Task<decimal> BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES).Value;
            var result = await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES();

            return Result(result, score);
        }

        private static async Task<int> BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES()
        {
            var dateNow = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var requestUrl = InformationSystems.Biblioteca.REPORT_DICTIONARY[Helpers.ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES];
            var httpContentForm = new MultipartFormDataContent
            {
                { new StringContent("2010-01-01") , "date_start" },
                { new StringContent(dateNow) , "date_end" }
            };
            var result = 0;
            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var jsReponse = await response.Content.ReadAsStringAsync();
                    var jsonitem = JsonConvert.DeserializeObject<ItemJsonResult>(jsReponse);
                    result = jsonitem.result;
                }
                catch (Exception)
                {
                    result = 0;
                }
            }

            return result;
        }

        private async Task<decimal> BIBLIOTECA_CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES).Value;
            var result = await BIBLIOTECA_CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES();

            return Result(result, score);
        }

        private static async Task<int> BIBLIOTECA_CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES()
        {
            var dateNow = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var requestUrl = InformationSystems.Biblioteca.REPORT_DICTIONARY[Helpers.ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_EJEMPLARES_DISPONIBLES];
            var httpContentForm = new MultipartFormDataContent
            {
                { new StringContent("2010-01-01") , "date_start" },
                { new StringContent(dateNow) , "date_end" }
            };
            var result = 0;
            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var jsReponse = await response.Content.ReadAsStringAsync();
                    var jsonitem = JsonConvert.DeserializeObject<ItemJsonResult>(jsReponse);
                    result = jsonitem.result;
                }
                catch (Exception)
                {
                    result = 0;
                }
            }

            return result;
        }

        private async Task<decimal> BIBLIOTECA_CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA).Value;
            var total = await BIBLIOTECA_CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA();
            return Result(total, score);
        }

        private static async Task<int> BIBLIOTECA_CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA()
        {
            var requestUrl = InformationSystems.Biblioteca.REPORT_DICTIONARY[Helpers.ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_USUARIOS_POR_BIBLIOTECA];
            var httpContentForm = new MultipartFormDataContent
            {

            };
            int total = 0;

            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var jsReponse = await response.Content.ReadAsStringAsync();
                    var jsonitem = JsonConvert.DeserializeObject<RootObject_3>(jsReponse);

                    for (int i = 0; i < jsonitem.result.Count; i++)
                    {
                        total += Int32.Parse(jsonitem.result[i].cantidad);
                    }
                }
                catch (Exception)
                {
                    total = 0;
                }
            }

            return total;
        }

        private async Task<decimal> BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_TITULOS_POR_ESCUELA).Value;
            var total = await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA();
            return Result(total, score);
        }

        private static async Task<int> BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA()
        {
            var requestUrl = InformationSystems.Biblioteca.REPORT_DICTIONARY[Helpers.ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_POR_CARRERA];
            var httpContentForm = new MultipartFormDataContent
            {

            };
            int total = 0;

            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var jsReponse = await response.Content.ReadAsStringAsync();
                    var jsonitem = JsonConvert.DeserializeObject<RootObject_4>(jsReponse);

                    for (int i = 0; i < jsonitem.result.Count; i++)
                    {
                        total += Int32.Parse(jsonitem.result[i].cantidad);
                    }
                }
                catch (Exception)
                {
                    total = 0;
                }
            }

            return total;
        }

        private async Task<decimal> BIBLIOTECA_CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS).Value;
            var result = await BIBLIOTECA_CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS();

            return Result(result, score);
        }

        private static async Task<int> BIBLIOTECA_CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS()
        {
            var dateNow = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var requestUrl = InformationSystems.Biblioteca.REPORT_DICTIONARY[Helpers.ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS];
            var careers = "[]";
            var librarys = "[]";
            var httpContentForm = new MultipartFormDataContent
            {
                { new StringContent("2010-01-01") , "date_start" },
                { new StringContent(dateNow) , "date_end" },
                { new StringContent(careers), "careers"},
                { new StringContent(librarys), "librarys"},
            };
            int result = 0;
            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var jsReponse = await response.Content.ReadAsStringAsync();
                    var jsonitem = JsonConvert.DeserializeObject<ItemJsonResult>(jsReponse);
                    result = jsonitem.result;
                }
                catch (Exception)
                {
                    result = 0;
                }
            }

            return result;
        }

        private async Task<decimal> BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS).Value;

            var result = await BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS();

            return Result(result, score);
        }

        private static async Task<int> BIBLIOTECA_CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS()
        {
            var dateNow = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var requestUrl = InformationSystems.Biblioteca.REPORT_DICTIONARY[Helpers.ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS];
            var httpContentForm = new MultipartFormDataContent
            {
                { new StringContent("2010-01-01") , "date_start" },
                { new StringContent(dateNow) , "date_end" }
            };
            int result = 0;
            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var jsReponse = await response.Content.ReadAsStringAsync();
                    var jsonitem = JsonConvert.DeserializeObject<ItemJsonResult>(jsReponse);
                    result = jsonitem.result;
                }
                catch (Exception)
                {
                    result = 0;
                }
            }

            return result;
        }
        #endregion
        #region DEGREE
        private async Task<decimal> DEGREE_CANTIDAD_TOTAL_DE_BACHILLERES(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_1 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_1.CANTIDAD_TOTAL_DE_BACHILLERES).Value;
            var bachelors = await DEGREE_CANTIDAD_TOTAL_DE_BACHILLERES(); return Result(bachelors, score);
        }

        private async Task<int> DEGREE_CANTIDAD_TOTAL_DE_BACHILLERES()
        {
            return await _context.Students.CountAsync(x => x.Status == ConstantHelpers.Student.States.BACHELOR);
        }

        private async Task<decimal> DEGREE_CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_1 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_1.CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE).Value;
            var degrees = await DEGREE_CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE(); return Result(degrees, score);
        }

        private async Task<int> DEGREE_CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE()
        {
            return await _context.Students.CountAsync(x => x.Status == ConstantHelpers.Student.States.QUALIFIED);
        }
        #endregion
        #region ESCALAFON
        private async Task<decimal> ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_DOCENTES).Value;
            var teachers = await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES();
            return Result(teachers, score);
        }
        private async Task<int> ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES()
        {
            return await _context.Teachers.Where(x => x.User.State == ConstantHelpers.USER_STATES.ACTIVE || x.User.State == ConstantHelpers.USER_STATES.TEMPORARY).CountAsync();
        }

        private async Task<decimal> ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_3 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_3.CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS).Value;
            var teachers = await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS();
            return Result(teachers, score);
        }

        private async Task<int> ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS()
        {
            return await _context.Teachers.Where(x => x.TeacherDedication.MaxLessonHours + x.TeacherDedication.MaxNoLessonHours >= 40).CountAsync();
        }

        private async Task<decimal> ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO).Value;
            var teachers = await ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO();
            return Result(teachers, score);
        }

        private async Task<int> ESCALAFON_CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO()
        {
            var query = _context.Teachers
                .Where(x => x.User.State == ConstantHelpers.USER_STATES.ACTIVE || x.User.State == ConstantHelpers.USER_STATES.TEMPORARY).AsNoTracking();

            query = query.Where(x => x.User.WorkerDoctoralDegrees.Any(y => y.UserId == x.UserId) ||
                                x.User.WorkerMasterDegrees.Any(y => y.UserId == x.UserId) ||
                                x.User.WorkerProfessionalTitles.Any(y => y.UserId == x.UserId) ||
                                x.User.WorkerBachelorDegrees.Any(y => y.UserId == x.UserId));

            var teacherCount = await query.Select(x => x.UserId).Distinct().DefaultIfEmpty().CountAsync();

            return teacherCount;
        }
        #endregion
        #region INVESTIGATION
        private async Task<decimal> INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION).Value;
            var projects = await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION();
            return Result(projects, score);
        }

        private async Task<int> INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION()
        {
            return await _context.InvestigationProjects.CountAsync(x => x.Status == 2);
        }

        //private async Task<decimal> INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS(List<ScoreCard> indicators)
        //{
        //    decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS).Value;
        //    var sumProjects = await INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS();
        //    return Result(sumProjects, score);
        //}

        //private async Task<int> INVESTIGATION_CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS()
        //{
        //    int projectResponsables = await _context.InvestigationProjects.CountAsync(x => x.Coordinator != null);
        //    int projectMembers = await _context.InvestigationProjectMembers.CountAsync();
        //    var sumProjects = projectMembers + projectResponsables;
        //    return sumProjects;
        //}
        #endregion
        #region TUTORING
        private async Task<decimal> TUTORING_CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA).Value;
            var tutors = await TUTORING_CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA();
            return Result(tutors, score);
        }

        private async Task<int> TUTORING_CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA()
        {
            var term = _context.Terms.Where(x => x.Status == Helpers.ConstantHelpers.TERM_STATES.ACTIVE).FirstOrDefault();
            if (term == null)
                return 0;
            return await _context.Tutors.Where(x => x.TutorTutoringStudents.Any(tts => tts.TutoringStudentTermId == term.Id)).CountAsync();
        }

        private async Task<decimal> TUTORING_CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA).Value;
            var tutoringSessions = await TUTORING_CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA();
            return Result(tutoringSessions, score);
        }

        private async Task<int> TUTORING_CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA()
        {
            var term = _context.Terms.Where(x => x.Status == Helpers.ConstantHelpers.TERM_STATES.ACTIVE).FirstOrDefault();
            if (term == null)
                return 0;
            return await _context.TutoringStudents.Where(x => x.TutorTutoringStudents.Any(tss => tss.TutoringStudentTermId == term.Id)).CountAsync();
        }
        #endregion
        #region BOLSA
        private async Task<decimal> BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_4 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_4.CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA).Value;
            var jobOffers = await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA();
            return Result(jobOffers, score);
        }

        private async Task<int> BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA()
        {
            return await _context.JobOffers.CountAsync(); 
        }

        private async Task<decimal> BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_4 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_4.CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO).Value;
            var employees = await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO();
            return Result(employees, score);
        }

        private async Task<int> BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO()
        {
            return await _context.StudentExperiences.Where(x => x.CurrentWork).Select(x => x.StudentId).Distinct().CountAsync();
        }

        private async Task<decimal> BOLSA_CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_4 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_4.CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS).Value;
            var students = await BOLSA_CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS();
            return Result(students, score);
        }

        private async Task<int> BOLSA_CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS()
        {
            return await _context.Students
                .Where(x => x.Status == ConstantHelpers.Student.States.QUALIFIED || x.Status == ConstantHelpers.Student.States.GRADUATED)
                .Select(x => x.Id).Distinct().CountAsync();
        }

        private async Task<decimal> BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS).Value;
            var students = await BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS();
            return Result(students, score);
        }

        private async Task<int> BOLSA_CANTIDAD_TOTAL_DE_ALUMNOS_GRADUADOS_EN_CINCO_ANIOS_O_MENOS()
        {
            return await _context.Students
                .Where(x => /*x.GraduationTerm.Status == ConstantHelpers.TERM_STATES.ACTIVE &&*/
                            x.GraduationTerm.EndDate.Year <= x.FirstEnrollmentTerm.StartDate.Year + 5)
                            .CountAsync();
        }

        private async Task<decimal> BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_4 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_4.CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA).Value;
            var jobOffers = await BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA();
            return Result(jobOffers, score);
        }

        private async Task<int> BOLSA_CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELA()
        {
            var careersCount = await _context.JobOfferCareers.Select(x => x.CareerId).Distinct().CountAsync();
            var jobOffers = await _context.JobOffers.CountAsync();

            if (careersCount == 0)
                return 0;

            return jobOffers / careersCount;
        }

        private async Task<decimal> BOLSA_CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_4 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_4.CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU).Value;
            var students = await BOLSA_CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU();
            return Result(students, score);
        }

        private async Task<int> BOLSA_CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU()
        {
            //return await _context.Students
            //    .Where(x => x.Status == ConstantHelpers.Student.States.BACHELOR || x.Status == ConstantHelpers.Student.States.QUALIFIED)
            //    .Select(x => x.Id).Distinct().CountAsync();
            return await _context.RegistryPatterns.Where(x => x.ReadyToSunedu).CountAsync();
        }
        #endregion
        #region PROYECCION EXTENSION
        private async Task<decimal> PROYECCION_EXTENSION_CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO).Value;
            var projects = await PROYECCION_EXTENSION_CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO();
            return Result(projects, score);
        }

        private async Task<int> PROYECCION_EXTENSION_CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO()
        {
            return await _context.EvaluationProjects.CountAsync(x => x.Status == 2);
        }
        #endregion
        #region INTEREST GROUP
        private async Task<decimal> INTEREST_CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_1 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_1.CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS).Value;
            var surveys = await INTEREST_CANTIDAD_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS();
            return Result(surveys, score);
        }

        private async Task<int> INTEREST_CANTIDAD_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS()
        {
            return await _context.InterestGroupSurveys
                .Where(x => x.InterestGroup.StartDate.Date <= DateTime.UtcNow.Date && x.InterestGroup.EndDate.Date >= DateTime.UtcNow.Date)
                .Select(x => x.InterestGroup.InterestGroupUsers.Count()).DefaultIfEmpty().CountAsync();
        }

        private async Task<decimal> INTEREST_CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_1 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_1.CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS).Value;
            var meetings = await INTEREST_CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS();
            return Result(meetings, score);
        }

        private async Task<int> INTEREST_CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS()
        {
            return await _context.Conferences.CountAsync();
        }
        #endregion
        #region ENROLLMENT
        private async Task<decimal> ENROLLMENT_CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL).Value;
            var accepteds = await ENROLLMENT_CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL();
            return Result(accepteds, score);
        }

        private async Task<int> ENROLLMENT_CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA_PROFESIONAL()
        {
            return await _context.Students.CountAsync(x => x.AdmissionTerm.Status == ConstantHelpers.TERM_STATES.ACTIVE);
        }

        //private async Task<decimal> ENROLLMENT_CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION(List<ScoreCard> indicators)
        //{
        //    decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION).Value;
        //    var postulants = await ENROLLMENT_CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION();
        //    return Result(postulants, score);
        //}

        //private async Task<int> ENROLLMENT_CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION()
        //{
        //    return await _context.Postulants.CountAsync(x => x.ApplicationTerm.Status == ConstantHelpers.TERM_STATES.ACTIVE);
        //}

        private async Task<decimal> ENROLLMENT_CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO).Value;
            var students = await ENROLLMENT_CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO();
            return Result(students, score);
        }

        private async Task<int> ENROLLMENT_CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_PROFESIONAL_POR_PERIODO_ACADEMICO()
        {
            return await _context.StudentSections.Where(x => x.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE && x.Status != ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.StudentId).Distinct().DefaultIfEmpty().CountAsync();
        }
        #endregion
        #region ECONOMIC MANAGEMENT
        private async Task<decimal> ECONOMIC_MANAGEMENT_INGRESO_POR_CENTRO_DE_COSTO(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_1 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_1.INGRESO_POR_CENTRO_DE_COSTO).Value;
            var payments = await ECONOMIC_MANAGEMENT_INGRESO_POR_CENTRO_DE_COSTO();
            return Result(payments, score);
        }

        private async Task<decimal> ECONOMIC_MANAGEMENT_INGRESO_POR_CENTRO_DE_COSTO()
        {
            return await _context.Incomes.Where(x => x.Date.Year == DateTime.Now.Year).DefaultIfEmpty().SumAsync(x => x.Amount);
        }

        private async Task<decimal> ECONOMIC_MANAGEMENT_SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_1 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_1.SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO).Value;
            //var dependencies = await _context.Dependencies.Select(x => x.Id).ToListAsync();

            //var payments = await _context.Payments
            //    .Where(x => dependencies.Any(y => y == x.EntityId)).ToListAsync();

            var result = await ECONOMIC_MANAGEMENT_SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO();
            return Result(result, score);
        }

        private async Task<decimal> ECONOMIC_MANAGEMENT_SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO()
        {
            //var paymentData = _context.Payments
            //    .GroupBy(x => x.EntityId)
            //    .Select(x => new
            //    {
            //        DependencyId = x.Key,
            //        Total = x.Sum(y => y.Total)
            //    }).AsQueryable();

            var data = await _context.Dependencies.Select(x => new
            {
                incomes = x.Incomes.Where(y => y.Date.Year == DateTime.Now.Year).Sum(y => y.Amount),
                //income = paymentData.Where(y => y.DependencyId == x.Id).Select(y => y.Total).DefaultIfEmpty().Sum(),
                //income = payments.Where(y => x.Concepts.Any(c => c.Id == y.EntityId)).Sum(c => c.Total),
                expenses = x.Expenses.Where(e => e.Date.Year ==  DateTime.Now.Year).Sum(e => e.Amount),
                provision = x.ExpenditureProvisions.Where(p => p.Status == ConstantHelpers.ExpenditureProvision.Status.PENDING && p.Date.Year == DateTime.Now.Year).Sum(p => p.Amount)
            }).ToListAsync();

            var result = data.Select(x => x.incomes - x.expenses - x.provision).Sum();
            return result;
        }
        #endregion
        #region TEACHING MANAGEMENT
        private async Task<decimal> TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA).Value;
            var groups = await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA();
            return Result(groups, score);
        }

        private async Task<int> TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_GRUPOS_DE_CURSO_POR_ESCUELA()
        {
            return await _context.Sections.Where(x => x.CourseTerm.Term.Status == Helpers.ConstantHelpers.TERM_STATES.ACTIVE).CountAsync();
        }

        private async Task<decimal> TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO).Value;
            var reports = await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO();
            return Result(reports, score);
        }

        private async Task<int> TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO()
        {
            return await _context.EvaluationReports.Where(x => x.Status == Helpers.ConstantHelpers.Intranet.EvaluationReport.RECEIVED).CountAsync();
        }

        private async Task<decimal> TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL(List<ScoreCard> indicators)
        {
            decimal score = indicators.First(x => x.Balance == Helpers.ConstantHelpers.InformationSystems.Balance.Main.Dimension_2 && x.Detail == Helpers.ConstantHelpers.InformationSystems.Balance.Details.Dimension_2.CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL).Value;
            var teachers = await TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL();
            return Result(teachers, score); ;
        }

        private async Task<int> TEACHING_MANAGEMENT_CANTIDAD_TOTAL_DE_DOCENTES_POR_ESCUELA_PROFESIONAL()
        {
            return await _context.TeacherSections.Where(x => x.Teacher.CareerId != null && x.Section.CourseTerm.Term.Status == Helpers.ConstantHelpers.TERM_STATES.ACTIVE).CountAsync();
        }
        #endregion
    }
}
