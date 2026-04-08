using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.CampaignViewModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Newtonsoft.Json;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Structs;
using System.Linq.Expressions;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using DinkToPdf;
using DinkToPdf.Contracts;
using AKDEMIC.CORE.Services;
using ClosedXML.Excel;
using System.Data;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PSYCHOLOGY + "," + ConstantHelpers.ROLES.INFIRMARY + "," + ConstantHelpers.ROLES.NUTRITION+","+ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Welfare")]
    [Route("welfare/campania")]
    public class CampaignController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public CampaignController(
            AkdemicContext context, UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostingEnvironment,
            IConverter dinkConverter,
            IViewRenderService viewRenderService
        ) : base(context, userManager)
        {
            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
        }

        /// <summary>
        /// Obtiene la vista inicial de la campaña
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la lista de campañas creadas
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("lista")]
        public async Task<IActionResult> ListCampaign()
        {
            var listCampaign = await _context.Campaigns
                .Select(x => new CampaignViewModel
                {
                    Id = x.Id,
                    Topic = x.Topic,
                    Place = x.Place,
                    DateInitTime = x.DateInitTime.ToLocalDateTimeFormat(),
                    DateFinishTime = x.DateFinishTime.ToLocalDateTimeFormat(),
                }).ToListAsync();

            return Ok(listCampaign);
        }

        /// <summary>
        /// Obtiene una lista de los usuarios encargadas con los siguientes roles
        /// Tópico, Psicología o Nutrición
        /// </summary>
        /// <returns>Retorna una lista con el formato de select</returns>
        [HttpGet("encargados")]
        public async Task<IActionResult> GetUsers()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            var result = await _context.Users
                .Where(x => x.UserRoles
                .Any(ur => (ur.Role.Name == ConstantHelpers.ROLES.INFIRMARY || ur.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || ur.Role.Name == ConstantHelpers.ROLES.NUTRITION))).Select(x => new
                {
                    id = x.Id,
                    text = x.FullName
                }).ToListAsync();

            return Ok(new
            {
                items = result
            });
        }

        /// <summary>
        /// obtiene la vista para una nueva campaña
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("crear")]
        public IActionResult CreateCampaign()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la informacion del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-alumno/{id}")]
        public async Task<IActionResult> GetStudentInformation(Guid id)
        {
            var result = await _context.Students
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    id = x.Id,
                    fullName = x.User.FullName,
                    dni = x.User.Dni,
                    phone = x.User.PhoneNumber
                }).FirstOrDefaultAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los estudiantes
        /// </summary>
        /// <returns>Retorna una lista de estudiantes para el formato de Select</returns>
        [HttpGet("student")]
        public async Task<IActionResult> GetStudent()
        {
            var result = await _context.Students.Select(x => new
            {
                id = x.Id,
                text = x.User.FullName
            }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Crea una nueva camapaña con los participantes
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion para la camapaña</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateCampaignList(CampaignViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.Participants == null)
                return BadRequest("Debe agregar participantes");

            var listParticipants = JsonConvert.DeserializeObject<IEnumerable<ParticipantStudentViewModel>>(model.Participants);

            if (string.IsNullOrEmpty(model.DateInitTime) ||
                string.IsNullOrEmpty(model.DateFinishTime))
            {
                return BadRequest("Debe especificar las fechas");
            }

            var dateInitTime = ConvertHelpers.DatetimepickerToUtcDateTime(model.DateInitTime);
            var dateFinishTime = ConvertHelpers.DatetimepickerToUtcDateTime(model.DateFinishTime);

            if (dateInitTime > dateFinishTime)
            {
                return BadRequest("Hora de inicio no puede ser mayor a hora fin");
            }


            var campaign = new Campaign
            {
                ApplicationUserId = model.UserId,
                Topic = model.Topic,
                Place = model.Place,
                DateInitTime = dateInitTime,
                DateFinishTime = dateFinishTime
            };

            await _context.Campaigns.AddAsync(campaign);

            foreach (var entity in listParticipants)
            {
                if (entity.type == 2)
                {
                    var currentExternalPerson = await _context.ExternalPersons
                        .Where(x => x.Dni == entity.Dni)
                        .FirstOrDefaultAsync();

                    if (currentExternalPerson == null)
                    {
                        var externalPerson = new ExternalPerson
                        {
                            FullName = entity.Fullname,
                            Dni = entity.Dni,
                            Phone = entity.Phone
                        };
                        await _context.ExternalPersons.AddAsync(externalPerson);
                        var campaignPerson = new CampaignPerson
                        {
                            CampaignId = campaign.Id,
                            ExternalPersonId = externalPerson.Id,
                            Commentary = entity.Comment,
                        };
                        await _context.CampaignPersons.AddAsync(campaignPerson);
                    }
                    else
                    {
                        var campaignPerson = new CampaignPerson
                        {
                            CampaignId = campaign.Id,
                            ExternalPersonId = currentExternalPerson.Id,
                            Commentary = entity.Comment,
                        };

                        await _context.CampaignPersons.AddAsync(campaignPerson);
                    }

                }
                else
                {
                    var campaignperson = new CampaignPerson
                    {
                        CampaignId = campaign.Id,
                        StudentId = entity.GuIdStudent,
                        Commentary = entity.Comment,
                    };
                    await _context.CampaignPersons.AddAsync(campaignperson);
                }
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Obtiene la información de la campaña
        /// </summary>
        /// <param name="id">Identificador de la camapaña</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> EditCampaign(Guid id)
        {
            var campaign = await _context.Campaigns.FirstOrDefaultAsync(x => x.Id == id);

            var model = new CampaignEditViewModel
            {
                Id = campaign.Id,
                DateFinishTime = campaign.DateFinishTime.ToLocalDateTimeFormat(),
                DateInitTime = campaign.DateInitTime.ToLocalDateTimeFormat(),
                Place = campaign.Place,
                Topic = campaign.Topic,
                UserId = campaign.ApplicationUserId,
            };
            return View(model);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> EditCampaignPost(CampaignEditViewModel viewModel)
        {
            var campaign = await _context.Campaigns.FirstOrDefaultAsync(x => x.Id == viewModel.Id);

            if (campaign == null)
                return BadRequest("Sucedio un error");

            if (string.IsNullOrEmpty(viewModel.DateInitTime) ||
                string.IsNullOrEmpty(viewModel.DateFinishTime))
            {
                return BadRequest("Debe especificar las fechas");
            }

            var dateInitTime = ConvertHelpers.DatetimepickerToUtcDateTime(viewModel.DateInitTime);
            var dateFinishTime = ConvertHelpers.DatetimepickerToUtcDateTime(viewModel.DateFinishTime);

            if (dateInitTime > dateFinishTime)
            {
                return BadRequest("Hora de inicio no puede ser mayor a hora fin");
            }

            campaign.ApplicationUserId = viewModel.UserId;
            campaign.Topic = viewModel.Topic;
            campaign.Place = viewModel.Place;
            campaign.DateInitTime = dateInitTime;
            campaign.DateFinishTime = dateFinishTime;

            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Obtiene los participantes de una campaña
        /// </summary>
        /// <param name="id">Identificador de la camapaña</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("editar/{id}/get-participantes")]
        public async Task<IActionResult> GetParticipants(Guid id)
        {
            var people = _context.CampaignPersons.Where(x => x.CampaignId == id).AsQueryable();

            var externalpeople = await people
                .Where(x => x.ExternalPerson != null)
                .Select(x => new ParticipantStudentViewModel
                {
                    Dni = x.ExternalPerson.Dni,
                    Comment = x.Commentary,
                    Phone = x.ExternalPerson.Phone,
                    Fullname = x.ExternalPerson.FullName,
                    type = 2
                }).ToListAsync();
            var internalpeople = await people
                .Where(x => x.Student != null)
                .Select(x => new ParticipantStudentViewModel
                {
                     Dni = x.Student.User.Dni,
                    Comment = x.Commentary,
                    Phone = x.Student.User.PhoneNumber,
                    Fullname = x.Student.User.FullName,
                    type = 1
                }).ToListAsync();
            var allpeople = externalpeople.Union(internalpeople).ToList();
            return Ok(allpeople);
        }

        /// <summary>
        /// Elimina la campaña y sus participantes
        /// </summary>
        /// <param name="id">identificador de la campaña</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("eliminar/{id}")]
        public async Task<IActionResult> DeleteCampaign(Guid id)
        {
            var campaignPerson = await _context.CampaignPersons
                .Where(x => x.CampaignId == id).ToListAsync();

            var campaign = await _context.Campaigns.FindAsync(id);

            _context.CampaignPersons.RemoveRange(campaignPerson);
            _context.Campaigns.Remove(campaign);
            await SaveChangesAsync();
            return Ok();
        }

        [HttpGet("{id}/datatable/get")]
        public async Task<IActionResult> GetParticipantDatatable(Guid id)
        {
            var externalpeople = await _context.CampaignPersons.Where(x => x.CampaignId == id && x.ExternalPerson != null)
                .Select(x => new ParticipantViewModel
                {
                    Id = x.Id,
                    Dni = x.ExternalPerson.Dni,
                    Comment = x.Commentary,
                    Phone = x.ExternalPerson.Phone,
                    Fullname = x.ExternalPerson.FullName,
                    type = 2
                }).ToListAsync();

            var internalpeople = await _context.CampaignPersons.Where(x => x.CampaignId == id && x.Student != null)
                .Select(x => new ParticipantViewModel
                {
                    Id = x.Id,
                    Dni = x.Student.User.Dni,
                    Comment = x.Commentary,
                    Phone = x.Student.User.PhoneNumber,
                    Fullname = x.Student.User.FullName,
                    type = 1
                }).ToListAsync();

            var data = externalpeople.Union(internalpeople).ToList();

            int recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                RecordsFiltered = recordsTotal,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        [HttpPost("{id}/agregar-participante")]
        public async Task<IActionResult> AddParticipant(Guid id, ParticipantStudentViewModel model)
        {
            var campaign = await _context.Campaigns
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (campaign == null)
                return BadRequest("Sucedio un error");

            if (model.type == 2) //Persona externa
            {
                var currentExternalPerson = await _context.ExternalPersons
                        .Where(x => x.Dni == model.Dni)
                        .FirstOrDefaultAsync();

                if (currentExternalPerson == null)
                {
                    var externalPerson = new ExternalPerson
                    {
                        FullName = model.Fullname,
                        Dni = model.Dni,
                        Phone = model.Phone
                    };

                    await _context.ExternalPersons.AddAsync(externalPerson);
                    var campaignPerson = new CampaignPerson
                    {
                        CampaignId = campaign.Id,
                        ExternalPersonId = externalPerson.Id,
                        Commentary = model.Comment,
                    };

                    await _context.CampaignPersons.AddAsync(campaignPerson);
                }
                else
                {
                    var currentCampaignPerson = await _context.CampaignPersons
                        .Where(x => x.CampaignId == campaign.Id && x.ExternalPersonId == currentExternalPerson.Id)
                        .FirstOrDefaultAsync();

                    if (currentCampaignPerson != null)
                        return BadRequest("Esta persona ya se encuentra agregada a la campaña actualice la pagina");

                    var campaignPerson = new CampaignPerson
                    {
                        CampaignId = campaign.Id,
                        ExternalPersonId = currentExternalPerson.Id,
                        Commentary = model.Comment,
                    };

                    await _context.CampaignPersons.AddAsync(campaignPerson);
                }
            }
            else if (model.type == 1) //Estudiante
            {
                var student = await _context.Students
                    .Where(x => x.Id == model.GuIdStudent)
                    .FirstOrDefaultAsync();

                if (student == null)
                    return BadRequest("Sucedio un error");

                var currentCampaignPerson = await _context.CampaignPersons
                    .Where(x => x.CampaignId == campaign.Id && x.StudentId == student.Id)
                    .FirstOrDefaultAsync();

                if (currentCampaignPerson != null)
                    return BadRequest("Este estudiante ya se encuentra agregado a la campaña actualice la pagina");

                var campaignperson = new CampaignPerson
                {
                    CampaignId = campaign.Id,
                    StudentId = student.Id,
                    Commentary = model.Comment,
                };
                await _context.CampaignPersons.AddAsync(campaignperson);
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("eliminar-participante")]
        public async Task<IActionResult> DeleteParticipant(Guid id)
        {
            var currentCampaignPerson = await _context.CampaignPersons
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (currentCampaignPerson == null)
                return BadRequest("Sucedio un error");

            _context.CampaignPersons.Remove(currentCampaignPerson);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("{id}/reporte-pdf")]
        public async Task<IActionResult> DownloadPDFReport(Guid id)
        {
            var model = await _context.Campaigns
                .Where(x => x.Id == id)
                .Select(x => new CampaignPDFReportViewModel
                {
                    PersonInCharge = x.ApplicationUser.FullName,
                    Place = x.Place,
                    Topic = x.Topic,
                    DateInitTime = x.DateInitTime.ToLocalDateTimeFormat(),
                    DateFinishTime = x.DateFinishTime.ToLocalDateTimeFormat(),
                    ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png"),
                    Participants = x.CampaignPersons
                        .Select(y => new ParticipantPDFReportViewModel 
                        {
                            FullName = y.ExternalPersonId != null ? y.ExternalPerson.FullName : y.Student.User.FullName,
                            Dni = y.ExternalPersonId != null ? y.ExternalPerson.Dni : y.Student.User.Dni,
                            PhoneNumber = y.ExternalPersonId != null ? y.ExternalPerson.Phone : y.Student.User.PhoneNumber,
                            Commentary = y.Commentary
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Welfare/Views/Campaign/Partials/_ParticipantPDF.cshtml", model);

            var objectSettings = new ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "ReporteCamapaniaParticipantes.pdf");
        }


        [HttpGet("{id}/reporte-excel")]
        public async Task<IActionResult> GetUserExcelTemplate(Guid id)
        {
            var model = await _context.Campaigns
                .Where(x => x.Id == id)
                .Select(x => new CampaignPDFReportViewModel
                {
                    PersonInCharge = x.ApplicationUser.FullName,
                    Place = x.Place,
                    Topic = x.Topic,
                    DateInitTime = x.DateInitTime.ToLocalDateTimeFormat(),
                    DateFinishTime = x.DateFinishTime.ToLocalDateTimeFormat(),
                    ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png"),
                    Participants = x.CampaignPersons
                        .Select(y => new ParticipantPDFReportViewModel
                        {
                            FullName = y.ExternalPersonId != null ? y.ExternalPerson.FullName : y.Student.User.FullName,
                            Dni = y.ExternalPersonId != null ? y.ExternalPerson.Dni : y.Student.User.Dni,
                            PhoneNumber = y.ExternalPersonId != null ? y.ExternalPerson.Phone : y.Student.User.PhoneNumber,
                            Commentary = y.Commentary
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            var dt = new DataTable();

            dt.TableName = "Participantes";

            dt.Columns.Add("Apellidos y Nombres");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Celular");
            dt.Columns.Add("Comentario");

            foreach (var item in model.Participants)
            {
                dt.Rows.Add(item.FullName, item.Dni, item.PhoneNumber, item.Commentary);
            }
            dt.AcceptChanges();

            string fileName = "ReporteCamapaniaParticipantes.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

    }
}
