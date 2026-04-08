using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Nutrition.Models;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Nutrition.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.NUTRITION)]
    [Area("Nutrition")]
    [Route("nutricion/alumnos")]
    public class StudentListController : BaseController
    {
        public StudentListController(
            AkdemicContext context,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager
        ) : base(context, userManager, dataTablesService)
        {
        }
        /// <summary>
        /// Obtiene la vista inicial de los alumnos para el nutriologo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una Lista de los estudiantes
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetStudentsDatatable(string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            Expression<Func<ENTITIES.Models.Generals.Student, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.User.UserName);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.User.FullName);
                    break;
                case "2":
                    orderByPredicate = ((x) => x.User.Email);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Career.Name);
                    break;
            }


            var query = _context.Students.AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                string trimSearch = searchValue.ToUpper().Trim();
                query = query.Where(x => x.User.UserName.ToUpper().Contains(trimSearch) ||
                        x.User.FullName.ToUpper().Contains(trimSearch) ||
                        x.User.PaternalSurname.ToUpper().Contains(trimSearch) ||
                        x.User.MaternalSurname.ToUpper().Contains(trimSearch) ||
                        x.User.Name.ToUpper().Contains(trimSearch));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    id = x.Id,
                    userId = x.UserId,
                    username = x.User.UserName,
                    fullname = x.User.FullName,
                    email = x.User.Email,
                    career = x.Career.Name,
                    hasAttendedUserMedicalAppointment = x.User.UserMedicalAppointments.Any(y => y.NutritionalRecord != null && y.UserId == x.UserId)
                }).ToListAsync();

            int recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
            return Ok(result);
        }

        /// <summary>
        /// Elimina los registros de la ficha nutricional del Usuario
        /// </summary>
        /// <param name="userId">Identificador del Usuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("ficha-nutricional/eliminar/{userId}")]
        public async Task<IActionResult> DeleteNutritionalRecord(string userId)
        {
            var nutritionalRecords = await _context.NutritionalRecords
                .Where(x => x.MedicalAppointment.UserId == userId)
                .ToListAsync();

            _context.NutritionalRecords.RemoveRange(nutritionalRecords);
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de la ficha nutricional del registro de la ficha
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha/{userId}")]
        public async Task<IActionResult> NutritionalRecordDetail(string userId)
        {
            var result = await _context.NutritionalRecords
                .Where(x => x.MedicalAppointment.UserId == userId && x.MedicalAppointment.Attended)
                .OrderByDescending(x => x.MedicalAppointment.StartTimeMedicalCare)
                .Select(x => new NutritionalRecordViewModel
                {
                    Id = x.Id.Value,
                    MedicalAppointmentId = x.MedicalAppointment.Id,
                    UserId = x.MedicalAppointment.UserId,
                    FullName = x.MedicalAppointment.User.FullName,
                    CareerName = x.MedicalAppointment.User.Students.Where(y => y.UserId == x.MedicalAppointment.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    CurrentYearAcademy = x.MedicalAppointment.User.Students.Where(y => y.UserId == x.MedicalAppointment.UserId).Select(y => y.CurrentAcademicYear).FirstOrDefault(),
                    Age = x.MedicalAppointment.User.Age,
                    CurrentWeight = x.CurrentWeight,
                    UsualWeight = x.UsualWeight,
                    Size = x.Size,
                    BodyFatPercentage = x.BodyFatPercentage,
                    MediumArmCircumference = x.MediumArmCircumference,
                    WaistCircumference = x.WaistCircumference,
                    HipCircumference = x.HipCircumference,
                    IMC = x.IMC,
                    DiabetesAntecedent = x.DiabetesAntecedent,
                    TriglyceriesAntecedent = x.TriglyceriesAntecedent,
                    ThyroidAntecedent = x.ThyroidAntecedent,
                    HypertensionAntecedent = x.HypertensionAntecedent,
                    OtherAntecedent = x.OtherAntecedent,
                    PhysicalActivity = x.PhysicalActivity,
                    TypePhysicalActivity = x.TypePhysicalActivity,
                    FrequencyPhysicalActivity = x.FrequencyPhysicalActivity,
                    DurationPhysicalActivity = x.DurationPhysicalActivity,
                    TimeStartedPhysicalActivity = x.TimeStartedPhysicalActivity,

                    //FEEDING
                    /////////GENERAL
                    WholeMilk = x.WholeMilk,
                    SkimMilk = x.SkimMilk,
                    WholeYogurt = x.WholeYogurt,
                    SkimYogurt = x.SkimYogurt,
                    FreshCheese = x.FreshCheese,
                    PasteurizedCheese = x.PasteurizedCheese,
                    Egg = x.Egg,
                    Beef = x.Beef,
                    ChickenMeat = x.ChickenMeat,
                    SheepMeat = x.SheepMeat,
                    Fish = x.Fish,
                    SeaFood = x.SeaFood,
                    Sausage = x.Sausage,
                    Ham = x.Ham,
                    PorkCheese = x.PorkCheese,
                    Liver = x.Liver,
                    Tongue = x.Tongue,
                    Tripe = x.Tripe,

                    /////////VEGETABLES
                    Pea = x.Pea,
                    Vainite = x.Vainite,
                    Chard = x.Chard,
                    ChiliPepper = x.ChiliPepper,
                    Celery = x.Celery,
                    Aubergine = x.Aubergine,
                    Broccoli = x.Broccoli,
                    Onion = x.Onion,
                    Cauliflower = x.Cauliflower,
                    Corn = x.Corn,
                    Spinach = x.Spinach,
                    Lettuce = x.Lettuce,
                    Cabbage = x.Cabbage,
                    Beetraga = x.Beetraga,
                    Pumpkin = x.Pumpkin,
                    Tomato = x.Tomato,
                    Carrot = x.Carrot,

                    /////////FRUITS
                    Banana = x.Banana,
                    Plum = x.Plum,
                    Damascus = x.Damascus,
                    Peach = x.Peach,
                    Strawberry = x.Strawberry,
                    Grape = x.Grape,
                    Fig = x.Fig,
                    Kiwi = x.Kiwi,
                    Tangerine = x.Tangerine,
                    Orange = x.Orange,
                    Pear = x.Pear,
                    Watermelon = x.Watermelon,
                    Avocado = x.Avocado,
                    Coconut = x.Coconut,
                    Nuts = x.Nuts,


                    /////////CEREALS
                    TorataBread = x.TorataBread,
                    CrownBread = x.CrownBread,
                    FrenchBread = x.FrenchBread,
                    WholemealBread = x.WholemealBread,
                    Rice = x.Rice,
                    WhiteRice = x.WhiteRice,
                    IntegralRice = x.IntegralRice,
                    Paste = x.Paste,
                    Pizza = x.Pizza,
                    Quinoa = x.Quinoa,
                    Wheat = x.Wheat,
                    Cañihua = x.Cañihua,

                    /////////COOKIES
                    WaterCookie = x.WaterCookie,
                    SweetCookie = x.SweetCookie,
                    SaltyCookie = x.SaltyCookie,
                    SweetFillingCookie = x.SweetFillingCookie,

                    /////////PASTRIES_AND_DESSERTS
                    OrangeCake = x.OrangeCake,
                    ChocolateCake = x.ChocolateCake,
                    DecoratedCake = x.DecoratedCake,
                    ThreeMilkCake = x.ThreeMilkCake,
                    Pionono = x.Pionono,
                    Huarwero = x.Huarwero,
                    Strudel = x.Strudel,
                    RicePudding = x.RicePudding,
                    MazamorraEnvelope = x.MazamorraEnvelope,
                    Pudding = x.Pudding,
                    IceCream = x.IceCream,

                    /////////LEGUMBRES
                    Bean = x.Bean,
                    Pallar = x.Pallar,
                    Lentil = x.Lentil,
                    DriedPeas = x.DriedPeas,
                    DriedBeans = x.DriedBeans,
                    Chickpea = x.Chickpea,

                    /////////SUGAR
                    RefinedSugar = x.RefinedSugar,
                    Sweetener = x.Sweetener,
                    Jam = x.Jam,
                    Honey = x.Honey,
                    Chancaca = x.Chancaca,
                    Caramel = x.Caramel,
                    Jelly = x.Jelly,

                    /////////GRASAS
                    VegatableOil = x.VegatableOil,
                    OliveOil = x.OliveOil,
                    Butter = x.Butter,
                    Margarine = x.Margarine,
                    MilkCream = x.MilkCream,

                    /////////ADEREZO
                    Mayonnaise = x.Mayonnaise,
                    Mustard = x.Mustard,
                    Ketchup = x.Ketchup,
                    OtherSeasoning = x.OtherSeasoning,

                    /////////BEBIDAS
                    Soda = x.Soda,
                    LightSoda = x.LightSoda,
                    Juice = x.Juice,
                    LightJuice = x.LightJuice,
                    PureWater = x.PureWater,
                    Infusion = x.Infusion,
                    Te = x.Te,
                    Coffee = x.Coffee,

                    ///OTHERS
                    QuantityFood = x.QuantityFood,
                    IfCollation = x.IfCollation,
                    NumberCollation = x.NumberCollation,
                    DescriptionCollation = x.DescriptionCollation

                }).FirstOrDefaultAsync();
            return View(result);

        }
    }
}
