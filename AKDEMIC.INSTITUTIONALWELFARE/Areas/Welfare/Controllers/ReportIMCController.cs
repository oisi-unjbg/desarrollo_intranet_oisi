using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.ReportIMCViewModels;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.TotalizedReportViewModels;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE+","+ConstantHelpers.ROLES.NUTRITION)]
    [Area("Welfare")]
    [Route("welfare/reporte_IMC")]
    public class ReportIMCController : BaseController
    {

        public ReportIMCController(AkdemicContext context) : base(context) { }

        /// <summary>
        /// Obtiene la vista inicial del reporte de IMC
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la informacion para el grafico del reporte
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("Chart")]
        public  ActionResult GetChart()
        {

            var configurations = new List<GroupConfigurationIMC>{
                new GroupConfigurationIMC{MinimumIMC = 0.00M,  MaximumIMC= 18.50M,     DescriptionIMC="Bajo Peso"}, //"Menores de 18.5"
                new GroupConfigurationIMC{MinimumIMC = 18.5M,  MaximumIMC= 25.00M,      DescriptionIMC="Normal"}, //"De 18.5 a 24.9" 
                new GroupConfigurationIMC{MinimumIMC = 25.00M, MaximumIMC= 30.00M,      DescriptionIMC="Sobrepeso"}, //"De 25 a 29.9"   
                new GroupConfigurationIMC{MinimumIMC = 30.00M, MaximumIMC= 35.00M,      DescriptionIMC="Obesidad I"}, //"De 30 a 34.9"   
                new GroupConfigurationIMC{MinimumIMC = 35.00M, MaximumIMC= 40.00M,      DescriptionIMC="Obesidad II"}, //"De 35 a 39.9"   
                new GroupConfigurationIMC{MinimumIMC = 40.00M, MaximumIMC= 50.00M,      DescriptionIMC="Obesidad III"}, //"De 40 a 49.9"   
                new GroupConfigurationIMC{MinimumIMC = 50.00M, MaximumIMC= decimal.MaxValue ,  DescriptionIMC="Obesidad IV"}  //"De 50 a mas"    
            };

            var result =  configurations.ToDictionary(GroupConfiguration => GroupConfiguration, GroupConfiguration => _context.NutritionalRecords.Where(x=>x.CurrentStatus == true).Where(x => GroupConfiguration.MinimumIMC <= x.IMC &&  x.IMC < GroupConfiguration.MaximumIMC))
                .Select(x => new ReportIMCViewModel
                {
                    Clasification = x.Key.DescriptionIMC,
                    Total = x.Value.Count()
                }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la informacion de los usuarios por IMC
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("usuarios-IMC")]
        public async Task<IActionResult> GetUsersforIMC()
        {
            var lstStudentsIMC = new List<StudentIMCViewModel>();
            var configurations = new List<GroupConfigurationIMC>{
                new GroupConfigurationIMC{MinimumIMC = 0.00M,  MaximumIMC= 18.50M,     DescriptionIMC="Bajo Peso"}, //"Menores de 18.5"
                new GroupConfigurationIMC{MinimumIMC = 18.5M,  MaximumIMC= 25.00M,      DescriptionIMC="Normal"}, //"De 18.5 a 24.9" 
                new GroupConfigurationIMC{MinimumIMC = 25.00M, MaximumIMC= 30.00M,      DescriptionIMC="Sobrepeso"}, //"De 25 a 29.9"   
                new GroupConfigurationIMC{MinimumIMC = 30.00M, MaximumIMC= 35.00M,      DescriptionIMC="Obesidad I"}, //"De 30 a 34.9"   
                new GroupConfigurationIMC{MinimumIMC = 35.00M, MaximumIMC= 40.00M,      DescriptionIMC="Obesidad II"}, //"De 35 a 39.9"   
                new GroupConfigurationIMC{MinimumIMC = 40.00M, MaximumIMC= 50.00M,      DescriptionIMC="Obesidad III"}, //"De 40 a 49.9"   
                new GroupConfigurationIMC{MinimumIMC = 50.00M, MaximumIMC= decimal.MaxValue,  DescriptionIMC="Obesidad IV"}  //"De 50 a mas"    
            };
            var lstNutritionalRecords = await _context.NutritionalRecords
                .Where(x => x.CurrentStatus)
                .Select(x => new
                {
                    x.MedicalAppointment.User.Email,
                    x.MedicalAppointment.User.UserName,
                    x.MedicalAppointment.User.FullName,
                    x.IMC
                })
                .ToListAsync();

            foreach (var itemIMC in configurations)
            {
                foreach (var nutritionalRecord in lstNutritionalRecords)
                {
                    if (itemIMC.MinimumIMC <= nutritionalRecord.IMC && nutritionalRecord.IMC < itemIMC.MaximumIMC)
                    {
                        var temp = new StudentIMCViewModel()
                        {
                            CategoryIMC = itemIMC.DescriptionIMC,
                            Email = nutritionalRecord.Email,
                            Fullname = nutritionalRecord.FullName,
                            UserName = nutritionalRecord.UserName
                        };
                        lstStudentsIMC.Add(temp);
                    }
                }
            }

            return Ok(lstStudentsIMC);
        }

    }
}
