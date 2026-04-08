using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.PREUNIVERSITARY.ViewModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Report")]
    [Route("reporte/ingresantes")]
    public class AdmittedPostulantController : BaseController
    {
        private readonly IDataTablesService _datatableService;

        private readonly IPreuniversitaryPostulantService _preuniversitaryPostulantService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly AkdemicContext _context;

        public AdmittedPostulantController(
            IDataTablesService datatableService,
            IPreuniversitaryPostulantService preuniversitaryPostulantService,
            IPreuniversitaryTermService preuniversitaryTermService,
            AkdemicContext context)
        {
            _preuniversitaryPostulantService = preuniversitaryPostulantService;
            _datatableService = datatableService;
            _preuniversitaryTermService = preuniversitaryTermService;
            _context = context;
        }
        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, string search)
        {
            var parameters = _datatableService.GetSentParameters();
            var result = await _preuniversitaryPostulantService.GetAdmittedPostulantsReportDatatable(parameters, termId, search, true);
            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> ExcelReport(Guid termId, string search)
        {
            var data = await _preuniversitaryPostulantService.GetPostulantsReportData(termId, search, true);
            var term = await _preuniversitaryTermService.Get(termId);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Documento");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Teléfono");
            dt.Columns.Add("¿Pago?");

            foreach (var item in data.OrderBy(x => x.Career).ThenBy(x => x.FullName).ToList())
                dt.Rows.Add(item.Document, item.FullName, item.Career, item.Email, item.Phone, item.IsPaid);

            dt.AcceptChanges();

            var fileName = $"Reporte de Ingresantes CEPRE {term.Name}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de Ingresantes CEPRE {term.Name}", null, 6);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("graficos")]
        public IActionResult Graphics()
        {
            return View();
        }

        [HttpGet("ingresantes-por-colegio")]
        public async Task<IActionResult> GetPostulantsBySchoolType(Guid termId, Guid? facultyId)
        {
            var postulantsQry = _context.PreuniversitaryPostulants
                .Where(x => x.PreuniversitaryTermId == termId && x.IsPaid)
                .AsNoTracking();

            if (facultyId.HasValue && facultyId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.Career.FacultyId == facultyId);

            var postulants = await postulantsQry
                .Select(x => new
                {
                    x.CareerId,
                    Career = x.Career.Name,
                    x.SecondaryEducationType
                })
                .ToListAsync();

            var careers = postulants
                .GroupBy(x => x.Career)
                .Select(x => new
                {
                    x.Key,
                    Public = x.Count(y => y.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC),
                    Private = x.Count(y => y.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE),
                    Foreign = x.Count(y => y.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN),
                })
                .OrderBy(x => x)
                .ToList();

            var model = new HighChartModel
            {
                Labels = careers
                .Select(x => x.Key)
                .ToList(),
                Datasets = new List<DatasetModel>
                {
                    new DatasetModel
                    {
                        Name = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC],
                        Data = careers.Select(x => x.Public).ToList()
                    },
                    new DatasetModel
                    {
                        Name = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE],
                        Data = careers.Select(x => x.Private).ToList()
                    },
                    new DatasetModel
                    {
                        Name = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN],
                        Data = careers.Select(x => x.Foreign).ToList()
                    },
                }
            };

            return Ok(model);
        }

        [HttpGet("ingresantes-por-escuela-profesional")]
        public async Task<IActionResult> GetPostulantsByCareer(Guid termId, Guid? facultyId)
        {
            var postulantsQry = _context.PreuniversitaryPostulants
                .Where(x => x.PreuniversitaryTermId == termId && x.IsPaid)
                .AsNoTracking();

            if (facultyId.HasValue && facultyId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.Career.FacultyId == facultyId);

            var postulants = await postulantsQry
                .Select(x => new
                {
                    x.CareerId,
                    Career = x.Career.Name
                })
                .ToListAsync();

            var careers = postulants
                .GroupBy(x => x.Career)
                .Select(x => new
                {
                    x.Key,
                    Count = x.Count(),
                })
                .OrderBy(x => x)
                .ToList();

            var model = new HighChartModel
            {
                Labels = careers.Select(x => x.Key).ToList(),
                Datasets = new List<DatasetModel>
                {
                    new DatasetModel
                    {
                        Name = "Ingresantes",
                        Data = careers.Select(x => x.Count).ToList()
                    },
                }
            };

            return Ok(model);
        }

        [HttpGet("ingresantes-por-provincia")]
        public async Task<IActionResult> GetPostulantsByProvince(Guid termId, Guid? facultyId, Guid? careerId, Guid? departmentId)
        {
            var postulantsQry = _context.PreuniversitaryPostulants
                .Where(x => x.PreuniversitaryTermId == termId && x.IsPaid)
                .AsNoTracking();

            if (facultyId.HasValue && facultyId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.Career.FacultyId == facultyId);

            if (careerId.HasValue && careerId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.CareerId == careerId);

            if (departmentId.HasValue && departmentId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.DepartmentId == departmentId);

            var postulants = await postulantsQry
                .Select(x => new
                {
                    x.ProvinceId,
                    Province = x.Province.Name
                })
                .ToListAsync();

            var provinces = postulants
                .GroupBy(x => x.Province)
                .Select(x => new
                {
                    x.Key,
                    Count = x.Count(),
                })
                .OrderBy(x => x)
                .ToList();

            var model = new HighChartModel
            {
                Labels = provinces.Select(x => x.Key).ToList(),
                Datasets = new List<DatasetModel>
                {
                    new DatasetModel
                    {
                        Name = "Ingresantes",
                        Data = provinces.Select(x => x.Count).ToList()
                    },
                }
            };

            return Ok(model);
        }

        [HttpGet("ingresantes-por-distrito")]
        public async Task<IActionResult> GetPostulantsByDistrict(Guid termId, Guid? facultyId, Guid? careerId, Guid? departmentId, int? index)
        {
            var postulantsQry = _context.PreuniversitaryPostulants
                .Where(x => x.PreuniversitaryTermId == termId && x.IsPaid)
                .AsNoTracking();

            if (facultyId.HasValue && facultyId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.Career.FacultyId == facultyId);

            if (careerId.HasValue && careerId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.CareerId == careerId);

            if (departmentId.HasValue && departmentId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.DepartmentId == departmentId);

            var postulants = await postulantsQry
                .Select(x => new
                {
                    x.ProvinceId,
                    Province = x.Province.Name,
                    District = x.District.Name
                })
                .ToListAsync();

            var provinces = postulants
                   .GroupBy(x => x.Province)
                   .Select(x => new
                   {
                       x.Key,
                       Postulants = x.ToList(),
                   })
                   .OrderBy(x => x)
                   .ToList();

            if (index.HasValue && index >= 0 && index < provinces.Count)
            {
                var province = provinces[index.Value].Postulants;

                var district = province
                    .GroupBy(x => x.District)
                    .Select(x => new
                    {
                        x.Key,
                        Count = x.Count(),
                    })
                    .OrderBy(x => x)
                    .ToList();

                var model = new HighChartModel
                {
                    Labels = district.Select(x => x.Key).ToList(),
                    Datasets = new List<DatasetModel>
                    {
                        new DatasetModel
                        {
                            Name = "Ingresantes",
                            Data = district.Select(x => x.Count).ToList()
                        },
                    }
                };

                return Ok(model);
            }
            else
            {
                var districts = postulants
                    .GroupBy(x => x.District)
                    .Select(x => new
                    {
                        x.Key,
                        Count = x.Count(),
                    })
                    .OrderBy(x => x)
                    .ToList();

                var model = new HighChartModel
                {
                    Labels = districts.Select(x => x.Key).ToList(),
                    Datasets = new List<DatasetModel>
                {
                    new DatasetModel
                    {
                        Name = "Ingresantes",
                        Data = districts.Select(x => x.Count).ToList()
                    },
                }
                };

                return Ok(model);
            }
        }

        [HttpGet("ingresantes-por-canales")]
        public async Task<IActionResult> GetPostulantsByChannel(Guid termId, Guid? facultyId, Guid? careerId)
        {
            var postulantsQry = _context.PreuniversitaryPostulants
                .Where(x => x.PreuniversitaryTermId == termId && x.IsPaid)
                .AsNoTracking();

            if (facultyId.HasValue && facultyId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.Career.FacultyId == facultyId);

            if (careerId.HasValue && careerId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.CareerId == careerId);

            var postulants = await postulantsQry
                .Select(x => new
                {
                    x.PreuniversitaryChannelId,
                    Channel = x.PreuniversitaryChannel.Name
                })
                .ToListAsync();

            var channels = postulants
                .GroupBy(x => x.Channel)
                .Select(x => new
                {
                    x.Key,
                    Count = x.Count(),
                })
                .OrderBy(x => x)
                .ToList();

            var model = new HighChartModel
            {
                Labels = channels.Select(x => x.Key).ToList(),
                Datasets = new List<DatasetModel>
                {
                    new DatasetModel
                    {
                        Name = "Ingresantes",
                        Data = channels.Select(x => x.Count).ToList()
                    },
                }
            };

            return Ok(model);
        }

        [HttpGet("ingresantes-por-sexo")]
        public async Task<IActionResult> GetPostulantsBySex(Guid termId, Guid? facultyId, Guid? careerId)
        {
            var postulantsQry = _context.PreuniversitaryPostulants
                .Where(x => x.PreuniversitaryTermId == termId && x.IsPaid)
                .AsNoTracking();

            if (facultyId.HasValue && facultyId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.Career.FacultyId == facultyId);

            if (careerId.HasValue && careerId != Guid.Empty)
                postulantsQry = postulantsQry.Where(x => x.CareerId == careerId);

            var postulants = await postulantsQry
                .Select(x => new
                {
                    x.Sex
                })
                .ToListAsync();

            var sexs = postulants
                .GroupBy(x => x.Sex)
                .Select(x => new
                {
                    Sex = ConstantHelpers.SEX.VALUES[x.Key],
                    Count = x.Count(),
                })
                .OrderBy(x => x)
                .ToList();

            var model = new HighChartModel
            {
                Labels = sexs.Select(x => x.Sex).ToList(),
                Datasets = new List<DatasetModel>
                {
                    new DatasetModel
                    {
                        Name = "Ingresantes",
                        Data = sexs.Select(x => x.Count).ToList()
                    },
                }
            };

            return Ok(model);
        }
    }
}
