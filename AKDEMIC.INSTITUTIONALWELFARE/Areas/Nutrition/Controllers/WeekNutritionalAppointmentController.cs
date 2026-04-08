using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.WeekMedicalAppointmentViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using iTextSharp.text.pdf.qrcode;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Nutrition.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.NUTRITION)]
    [Area("Nutrition")]
    [Route("nutricion/horario-citas")]
    public class WeekNutritionalAppointmentController : BaseController
    {
        public WeekNutritionalAppointmentController(AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager) { }

        /// <summary>
        /// Obtiene la vista inicial del horario de las citas
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de las cita medica del doctor logeado
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetMedicalAppointment(DateTime start, DateTime end)
        {
            var userId = _userManager.GetUserId(User);
            //ToUtcTime
            start = start.ToUtcDateTime();
            end = end.ToUtcDateTime();
            var result = await _context.MedicalAppointments
                .Where(x => x.DoctorId == userId && x.StartTimeMedicalCare >= start && x.EndTimeMedicalCare <= end)
                .Select(x => new
                {
                    id = x.Id,
                    docId = x.DoctorId,
                    userId = x.UserId,
                    fullName = x.User.FullName,
                    attended = x.Attended,
                    dateFinish = (x.StartTimeMedicalCare < DateTime.UtcNow && x.EndTimeMedicalCare < DateTime.UtcNow),
                    title = $"{x.User.FullName}-{x.User.UserName}",
                    allDay = false,
                    start = x.StartTimeMedicalCare.ToDefaultTimeZone().ToString("yyyy-MM-dd HH:mm:ss"),
                    end = x.EndTimeMedicalCare.ToDefaultTimeZone().ToString("yyyy-MM-dd HH:mm:ss"),
                    cite = "Cita Programada"
                }).ToListAsync();
            return Ok(result);


        }

        /// <summary>
        /// Agrega una cita medica al doctor
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la nueva cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-cita/post")]
        public async Task<IActionResult> AddMedicalAppointment(WeekMedicalAppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar la cita");
            }
            var canpossible = true;
            var doctorId = _userManager.GetUserId(User);

            var sdt = DateTime.ParseExact(model.StartTimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);
            var edt = DateTime.ParseExact(model.EndTimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);

            var std = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(sdt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));
            var etd = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(edt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));

            var medicalAppointment = new MedicalAppointment
            {
                UserId = model.UserId,
                DoctorId = doctorId,
                StartTimeMedicalCare = std,
                EndTimeMedicalCare = etd
            };

            var lstmedicalAppointments = await _context.MedicalAppointments.Where(x => x.DoctorId == doctorId).ToListAsync();

            foreach (var item in lstmedicalAppointments)
            {
                if (item.StartTimeMedicalCare == medicalAppointment.StartTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                if (item.StartTimeMedicalCare < medicalAppointment.StartTimeMedicalCare && medicalAppointment.StartTimeMedicalCare < item.EndTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                else if (item.StartTimeMedicalCare < medicalAppointment.EndTimeMedicalCare && medicalAppointment.EndTimeMedicalCare < item.EndTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                else
                {
                    canpossible = true;
                }
            }

            if (canpossible)
            {
                var dateModel = DateTime.ParseExact(model.DateMedicalCare, ConstantHelpers.FORMATS.DATE, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();
                if (lstmedicalAppointments.Any(x => x.StartTimeMedicalCare.ToDefaultTimeZone().Date == dateModel.Date && x.UserId == medicalAppointment.UserId))
                {
                    return BadRequest("No se puede asignar 2 citas al paciente el mismo día");
                }

                await _context.MedicalAppointments.AddAsync(medicalAppointment);
                await _context.SaveChangesAsync();
            }
            else
            {
                return BadRequest("Existe un horario asignado o existen cruces con otros horarios establecidos , verifique las fechas");
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle historico nutricional segun la cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle-historico/{id}")]
        public async Task<IActionResult> GetHistoricalNutritionDetail(Guid id)
        {
            var doctorId = _userManager.GetUserId(User);

            var medicalAppointment = await _context.MedicalAppointments
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    NutritionalRecordId = x.NutritionalRecord.Id,
                    x.UserId,
                    UserType = x.User.Type,
                    x.User.UserName,
                    x.User.FullName,
                    x.User.Age,
                    AcademicDepartment = x.User.Teachers.Where(y => y.UserId == x.UserId).Select(y => y.AcademicDepartment.Name ?? "").FirstOrDefault(),
                    CareerName = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    CurrentAcademicYear = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.CurrentAcademicYear).FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            if (medicalAppointment == null)
            {
                return RedirectToAction(nameof(Areas.Nutrition.Controllers.WeekNutritionalAppointmentController.Index), "WeekNutritionalAppointment");
            }

            if (medicalAppointment.NutritionalRecordId == null)
            {
                var nutritionEntity = new NutritionalRecord
                {
                    Id = medicalAppointment.Id
                };
                await _context.NutritionalRecords.AddAsync(nutritionEntity);
                await _context.SaveChangesAsync();
            }

            var nutritionalRecord = await _context.NutritionalRecords
                .Where(x => x.MedicalAppointment.Id == id)
                .FirstOrDefaultAsync();

            if (nutritionalRecord == null)
                return BadRequest("Sucedio un error");


            var model = new NutritionalRecordViewModel
            {
                Id = medicalAppointment.Id,
                MedicalAppointmentId = medicalAppointment.Id,
                UserId = medicalAppointment.UserId,
                UserType = medicalAppointment.UserType,
                AcademicDepartment = medicalAppointment.AcademicDepartment,
                FullName = medicalAppointment.FullName,
                CareerName = medicalAppointment.CareerName,
                CurrentYearAcademy = medicalAppointment.CurrentAcademicYear,
                Age = medicalAppointment.Age,
                CurrentWeight = nutritionalRecord.CurrentWeight,
                UsualWeight = nutritionalRecord.UsualWeight,
                Size = nutritionalRecord.Size,
                BodyFatPercentage = nutritionalRecord.BodyFatPercentage,
                MediumArmCircumference = nutritionalRecord.MediumArmCircumference,
                WaistCircumference = nutritionalRecord.WaistCircumference,
                HipCircumference = nutritionalRecord.HipCircumference,
                IMC = nutritionalRecord.IMC,
                DiabetesAntecedent = nutritionalRecord.DiabetesAntecedent,
                TriglyceriesAntecedent = nutritionalRecord.TriglyceriesAntecedent,
                ThyroidAntecedent = nutritionalRecord.ThyroidAntecedent,
                HypertensionAntecedent = nutritionalRecord.HypertensionAntecedent,
                OtherAntecedent = nutritionalRecord.OtherAntecedent,
                PhysicalActivity = nutritionalRecord.PhysicalActivity,
                TypePhysicalActivity = nutritionalRecord.TypePhysicalActivity,
                FrequencyPhysicalActivity = nutritionalRecord.FrequencyPhysicalActivity,
                DurationPhysicalActivity = nutritionalRecord.DurationPhysicalActivity,
                TimeStartedPhysicalActivity = nutritionalRecord.TimeStartedPhysicalActivity,

                //FEEDING
                /////////GENERAL
                WholeMilk = nutritionalRecord.WholeMilk,
                SkimMilk = nutritionalRecord.SkimMilk,
                WholeYogurt = nutritionalRecord.WholeYogurt,
                SkimYogurt = nutritionalRecord.SkimYogurt,
                FreshCheese = nutritionalRecord.FreshCheese,
                PasteurizedCheese = nutritionalRecord.PasteurizedCheese,
                Egg = nutritionalRecord.Egg,
                Beef = nutritionalRecord.Beef,
                ChickenMeat = nutritionalRecord.ChickenMeat,
                SheepMeat = nutritionalRecord.SheepMeat,
                Fish = nutritionalRecord.Fish,
                SeaFood = nutritionalRecord.SeaFood,
                Sausage = nutritionalRecord.Sausage,
                Ham = nutritionalRecord.Ham,
                PorkCheese = nutritionalRecord.PorkCheese,
                Liver = nutritionalRecord.Liver,
                Tongue = nutritionalRecord.Tongue,
                Tripe = nutritionalRecord.Tripe,

                /////////VEGETABLES
                Pea = nutritionalRecord.Pea,
                Vainite = nutritionalRecord.Vainite,
                Chard = nutritionalRecord.Chard,
                ChiliPepper = nutritionalRecord.ChiliPepper,
                Celery = nutritionalRecord.Celery,
                Aubergine = nutritionalRecord.Aubergine,
                Broccoli = nutritionalRecord.Broccoli,
                Onion = nutritionalRecord.Onion,
                Cauliflower = nutritionalRecord.Cauliflower,
                Corn = nutritionalRecord.Corn,
                Spinach = nutritionalRecord.Spinach,
                Lettuce = nutritionalRecord.Lettuce,
                Cabbage = nutritionalRecord.Cabbage,
                Beetraga = nutritionalRecord.Beetraga,
                Pumpkin = nutritionalRecord.Pumpkin,
                Tomato = nutritionalRecord.Tomato,
                Carrot = nutritionalRecord.Carrot,

                /////////FRUITS
                Banana = nutritionalRecord.Banana,
                Plum = nutritionalRecord.Plum,
                Damascus = nutritionalRecord.Damascus,
                Peach = nutritionalRecord.Peach,
                Strawberry = nutritionalRecord.Strawberry,
                Grape = nutritionalRecord.Grape,
                Fig = nutritionalRecord.Fig,
                Kiwi = nutritionalRecord.Kiwi,
                Tangerine = nutritionalRecord.Tangerine,
                Orange = nutritionalRecord.Orange,
                Pear = nutritionalRecord.Pear,
                Watermelon = nutritionalRecord.Watermelon,
                Avocado = nutritionalRecord.Avocado,
                Coconut = nutritionalRecord.Coconut,
                Nuts = nutritionalRecord.Nuts,


                /////////CEREALS
                TorataBread = nutritionalRecord.TorataBread,
                CrownBread = nutritionalRecord.CrownBread,
                FrenchBread = nutritionalRecord.FrenchBread,
                WholemealBread = nutritionalRecord.WholemealBread,
                Rice = nutritionalRecord.Rice,
                WhiteRice = nutritionalRecord.WhiteRice,
                IntegralRice = nutritionalRecord.IntegralRice,
                Paste = nutritionalRecord.Paste,
                Pizza = nutritionalRecord.Pizza,
                Quinoa = nutritionalRecord.Quinoa,
                Wheat = nutritionalRecord.Wheat,
                Cañihua = nutritionalRecord.Cañihua,

                /////////COOKIES
                WaterCookie = nutritionalRecord.WaterCookie,
                SweetCookie = nutritionalRecord.SweetCookie,
                SaltyCookie = nutritionalRecord.SaltyCookie,
                SweetFillingCookie = nutritionalRecord.SweetFillingCookie,

                /////////PASTRIES_AND_DESSERTS
                OrangeCake = nutritionalRecord.OrangeCake,
                ChocolateCake = nutritionalRecord.ChocolateCake,
                DecoratedCake = nutritionalRecord.DecoratedCake,
                ThreeMilkCake = nutritionalRecord.ThreeMilkCake,
                Pionono = nutritionalRecord.Pionono,
                Huarwero = nutritionalRecord.Huarwero,
                Strudel = nutritionalRecord.Strudel,
                RicePudding = nutritionalRecord.RicePudding,
                MazamorraEnvelope = nutritionalRecord.MazamorraEnvelope,
                Pudding = nutritionalRecord.Pudding,
                IceCream = nutritionalRecord.IceCream,

                /////////LEGUMBRES
                Bean = nutritionalRecord.Bean,
                Pallar = nutritionalRecord.Pallar,
                Lentil = nutritionalRecord.Lentil,
                DriedPeas = nutritionalRecord.DriedPeas,
                DriedBeans = nutritionalRecord.DriedBeans,
                Chickpea = nutritionalRecord.Chickpea,

                /////////SUGAR
                RefinedSugar = nutritionalRecord.RefinedSugar,
                Sweetener = nutritionalRecord.Sweetener,
                Jam = nutritionalRecord.Jam,
                Honey = nutritionalRecord.Honey,
                Chancaca = nutritionalRecord.Chancaca,
                Caramel = nutritionalRecord.Caramel,
                Jelly = nutritionalRecord.Jelly,

                /////////GRASAS
                VegatableOil = nutritionalRecord.VegatableOil,
                OliveOil = nutritionalRecord.OliveOil,
                Butter = nutritionalRecord.Butter,
                Margarine = nutritionalRecord.Margarine,
                MilkCream = nutritionalRecord.MilkCream,

                /////////ADEREZO
                Mayonnaise = nutritionalRecord.Mayonnaise,
                Mustard = nutritionalRecord.Mustard,
                Ketchup = nutritionalRecord.Ketchup,
                OtherSeasoning = nutritionalRecord.OtherSeasoning,

                /////////BEBIDAS
                Soda = nutritionalRecord.Soda,
                LightSoda = nutritionalRecord.LightSoda,
                Juice = nutritionalRecord.Juice,
                LightJuice = nutritionalRecord.LightJuice,
                PureWater = nutritionalRecord.PureWater,
                Infusion = nutritionalRecord.Infusion,
                Te = nutritionalRecord.Te,
                Coffee = nutritionalRecord.Coffee,

                ///OTHERS
                QuantityFood = nutritionalRecord.QuantityFood,
                IfCollation = nutritionalRecord.IfCollation,
                NumberCollation = nutritionalRecord.NumberCollation,
                DescriptionCollation = nutritionalRecord.DescriptionCollation
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene el detalle historio de la cita medica
        /// </summary>
        /// <param name="nid">Identificador de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("detalle-historico-todos/{nid}")]
        public async Task<IActionResult> GetHistoricalMedicalHistoric(Guid nid)
        {
            var medicalAppointment = await _context.MedicalAppointments.Where(x => x.Id == nid).FirstOrDefaultAsync();

            var result = await _context.NutritionalRecords
                .Where(x => x.MedicalAppointment.UserId == medicalAppointment.UserId && x.MedicalAppointment.Attended)
                .OrderByDescending(x => x.MedicalAppointment.StartTimeMedicalCare)
                .Select(x => new
                {
                    id = x.Id,
                    back_id = nid,
                    Datemedicalcare = x.MedicalAppointment.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    Username = x.MedicalAppointment.User.UserName,
                    Fullname = x.MedicalAppointment.User.FullName,
                    Doctor = x.MedicalAppointment.Doctor.FullName
                }).ToListAsync();

            return Ok(result);

        }

        /// <summary>
        /// Elimina la cita medica especificada
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> DeleteNutritionalAppointment(Guid id)
        {

            var result = await _context.MedicalAppointments.FindAsync(id);
            _context.MedicalAppointments.Remove(result);
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// obtiene la cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener/{id}")]
        public async Task<IActionResult> GetMedicalAppointment(Guid id)
        {
            var today = DateTime.UtcNow;
            var result = await _context.MedicalAppointments
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    id = x.Id,
                    userType = x.User.Type,
                    userId = x.UserId,
                    fullName = x.User.FullName,
                    datemedicalcare = x.StartTimeMedicalCare.ToLocalDateFormat(),
                    starttimemedicalcare = x.StartTimeMedicalCare.ToLocalTimeFormat(),
                    endtimemedicalcare = x.EndTimeMedicalCare.ToLocalTimeFormat(),
                    isPossibleMedicalAtention = (x.StartTimeMedicalCare < today && today < x.EndTimeMedicalCare)
                }).FirstOrDefaultAsync();

            return Ok(result);
        }

        /// <summary>
        /// Edita la cita medica
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-cita/post")]
        public async Task<IActionResult> EditMedicalAppointment(WeekMedicalAppointmentViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo editar la cita");
            }
            var canpossible = true;
            var doctorId = _userManager.GetUserId(User);
            var medicalAppointment = await _context.MedicalAppointments.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            var medicalAppointmentRequest = await _context.MedicalAppointmentRequests.Where(x => x.MedicalAppointmentId == medicalAppointment.Id).FirstOrDefaultAsync();

            //Si esta cita fue generada por una solicitud el doctor no puede editarlo
            if (medicalAppointmentRequest != null)
            {
                return BadRequest("Esta cita fue generada por una solicitud, por lo que no se podrá editar.");
            }



            var sdt = DateTime.ParseExact(model.StartTimeMedicalCare, ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);
            var edt = DateTime.ParseExact(model.EndTimeMedicalCare, ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);

            var std = TimeZoneInfo.ConvertTimeToUtc(ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(sdt.TimeOfDay), ConvertHelpers.FindOperatingSystemTimeZoneById(ConstantHelpers.LINUX_TIMEZONE_ID, ConstantHelpers.OSX_TIMEZONE_ID, ConstantHelpers.WINDOWS_TIMEZONE_ID));
            var etd = TimeZoneInfo.ConvertTimeToUtc(ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(edt.TimeOfDay), ConvertHelpers.FindOperatingSystemTimeZoneById(ConstantHelpers.LINUX_TIMEZONE_ID, ConstantHelpers.OSX_TIMEZONE_ID, ConstantHelpers.WINDOWS_TIMEZONE_ID));

            medicalAppointment.UserId = model.UserId;
            medicalAppointment.DoctorId = doctorId;
            medicalAppointment.StartTimeMedicalCare = std;
            medicalAppointment.EndTimeMedicalCare = etd;


            var lstmedicalAppointments = await _context.MedicalAppointments.Where(x => x.DoctorId == doctorId && x.Id != medicalAppointment.Id).ToListAsync();

            foreach (var item in lstmedicalAppointments)
            {

                if (item.StartTimeMedicalCare == medicalAppointment.StartTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                if (item.StartTimeMedicalCare < medicalAppointment.StartTimeMedicalCare && medicalAppointment.StartTimeMedicalCare < item.EndTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                else if (item.StartTimeMedicalCare < medicalAppointment.EndTimeMedicalCare && medicalAppointment.EndTimeMedicalCare < item.EndTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                else
                {
                    canpossible = true;
                }
            }

            if (canpossible)
            {
                await _context.SaveChangesAsync();
            }
            else
            {
                return BadRequest("Existe un horario asignado o existen cruces con otros horarios establecidos , verifique las fechas");
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle la ficha nutricional
        /// </summary>
        /// <param name="pid">Identificador de la ficha nutricional</param>
        /// <param name="bid">Identificador de retroceso</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha/{pid}/{bid}")]
        public async Task<IActionResult> HistoricalMedicalAppointmentNutricionist(Guid pid, Guid bid)
        {
            var result = await _context.NutritionalRecords
                .Where(x => x.Id == pid)
                .Select(x => new NutritionalRecordViewModel
                {
                    Id = x.Id.Value,
                    BackId = bid,
                    MedicalAppointmentId = x.MedicalAppointment.Id,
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
