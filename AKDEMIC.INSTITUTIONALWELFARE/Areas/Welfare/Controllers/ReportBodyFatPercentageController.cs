using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.TotalizedReportViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.ReportIMCViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.NUTRITION)]
    [Area("Welfare")]
    [Route("welfare/reporte_porcentaje_grasa_corporal")]
    public class ReportBodyFatPercentageController : BaseController
    {
        public ReportBodyFatPercentageController(AkdemicContext context) : base(context) { }

        /// <summary>
        /// Obtiene la vista del reporte de la grasa corporal
        /// </summary>
        /// <returns>Retorna una vista inicial</returns>
        public IActionResult Index()
        {
            var configurations = new List<GroupConfigurationBodyFatPercentage>{
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 12.00M,  MaximumPercentage= 20.00M,      Description="De 12% hasta 20%"}, //"Menores de 18.5"
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 20.00M,  MaximumPercentage= 24.00M,      Description="De 20% hasta 24%"}, //"De 18.5 a 24.9" 
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 24.00M,  MaximumPercentage= 31.00M,      Description="De 24% hasta 31%"}, //"De 25 a 29.9"   
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 31.00M,  MaximumPercentage= 33.00M,      Description="De 31% hasta 33%"}, //"De 30 a 34.9"   
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 33.00M,  MaximumPercentage= 9999.00M,    Description="De 33% a más" },
            };//"De 35 a 39.9"   


            var result = configurations.ToDictionary(GroupConfiguration => GroupConfiguration, GroupConfiguration => _context.NutritionalRecords.Where(x=>x.CurrentStatus == true).Where(x => GroupConfiguration.MinimumPercentage <= x.BodyFatPercentage && x.BodyFatPercentage < GroupConfiguration.MaximumPercentage))
                .Select(x => new ReportBodyFatPercentageViewModel
                {
                    Description = x.Key.Description,
                    Total = x.Value.Count()
                }).ToList();            
            return View(result);
        }

        /// <summary>
        /// Obtiene el reporte de grasa corporal en estudiante en porcentaje
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("usuarios-porcentaje-grasa")]
        public async Task<IActionResult> GetStudentsforPercent()
        {
            var lstStudentsPercentaje = new List<StudentPercentajeViewModel>();
            var configurations = new List<GroupConfigurationBodyFatPercentage>{
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 12.00M,  MaximumPercentage= 20.00M,      Description="De 12% hasta 20%"}, //"Menores de 18.5"
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 20.00M,  MaximumPercentage= 24.00M,      Description="De 20% hasta 24%"}, //"De 18.5 a 24.9" 
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 24.00M,  MaximumPercentage= 31.00M,      Description="De 24% hasta 31%"}, //"De 25 a 29.9"   
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 31.00M,  MaximumPercentage= 33.00M,      Description="De 31% hasta 33%"}, //"De 30 a 34.9"   
                new GroupConfigurationBodyFatPercentage{MinimumPercentage = 33.00M,  MaximumPercentage= 9999.00M,    Description="De 33% a más" },
            };//"De 35 a 39.9"  
            var lstNutritionalRecords = await _context.NutritionalRecords
                .Where(x => x.CurrentStatus)
                .Select(x => new
                {
                    x.MedicalAppointment.User.Email,
                    x.MedicalAppointment.User.UserName,
                    x.MedicalAppointment.User.FullName,
                    x.BodyFatPercentage
                })
                .ToListAsync();

            foreach (var itemPercentaje in configurations)
            {
                foreach (var nutritionalRecord in lstNutritionalRecords)
                {
                    if (itemPercentaje.MinimumPercentage <= nutritionalRecord.BodyFatPercentage && nutritionalRecord.BodyFatPercentage < itemPercentaje.MaximumPercentage)
                    {
                        var temp = new StudentPercentajeViewModel()
                        {
                            CategoryIMC = itemPercentaje.Description,
                            Email = nutritionalRecord.Email,
                            Fullname = nutritionalRecord.FullName,
                            UserName = nutritionalRecord.UserName
                        };
                        lstStudentsPercentaje.Add(temp);
                    }
                }
            }

            return Ok(lstStudentsPercentaje);
        }
    }

}
