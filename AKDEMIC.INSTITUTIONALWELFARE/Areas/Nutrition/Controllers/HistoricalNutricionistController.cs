using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Nutrition.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.NUTRITION + "," + ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Nutrition")]
    [Route("nutricion/historial-de-citas")]
    public class HistoricalNutricionistController : BaseController
    {
        public HistoricalNutricionistController(AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager) { }

        /// <summary>
        /// Obtiene la vista inicial del historial de citas de Nutrición
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// obtiene la lista de citas medicas de la especialidad del doctor logeado
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("historial")]
        public async Task<IActionResult> GetHistoricalMedicalAppointmentNutricionist(string search)
        {
            var userId = _userManager.GetUserId(User);

            var query = _context.MedicalAppointments
                .AsQueryable();

            if (!String.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.User.UserName.Contains(search) || x.User.FullName.ToLower().Contains(search.ToLower()));
            }

            var result = await query
                .Where(x => x.DoctorId == userId && x.Attended)
                .Select(x => new
                {
                    code = x.User.UserName,
                    name = x.User.FullName,
                    email = x.User.Email,
                    date = x.StartTimeMedicalCare.ToShortDateString(),
                    reffered = x.Reffered,
                    id = x.Id
                }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la ficha Medica del registro Nutricional especificado
        /// </summary>
        /// <param name="id">Identificador del registro de la ficha Nutricional</param>
        /// <param name="toAdmin">Indicador del administrador</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha/{id}")]
        public async Task<IActionResult> HistoricalMedicalAppointmentNutricionist(Guid id, bool? toAdmin = null)
        {
            var result = await _context.NutritionalRecords
                .Where(x => x.Id == id)
                .Select(x => new NutritionalRecordViewModel
                {
                    Id = x.Id.Value,
                    MedicalAppointmentId = x.MedicalAppointment.Id,
                    FullName = x.MedicalAppointment.User.FullName,
                    UserType = x.MedicalAppointment.User.Type,
                    AcademicDepartment = x.MedicalAppointment.User.Teachers.Where(y => y.UserId == x.MedicalAppointment.UserId).Select(y => y.AcademicDepartment.Name).FirstOrDefault(),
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
                    ToAdmin = toAdmin.HasValue ? toAdmin.Value : false,
                    SpeacialtyName = string.Join(", ", x.MedicalAppointment.Doctor.UserRoles
                            .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                            .Select(y => y.Role.Name)),
                    //SpeacialtyName = x.MedicalAppointment.Doctor.DoctorSpecialty.Description,
                    DoctorId = x.MedicalAppointment.DoctorId,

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
