using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration.BachelorTypeConfiguration;
using static AKDEMIC.CORE.Helpers.ConstantHelpers.Treasury;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using Google.Apis.Drive.v3.Data;

namespace AKDEMIC.ECONOMICMANAGEMENT.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IConfigurationService _configurationService;
        private readonly AkdemicContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IStudentService _studentService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly IDependencyService _dependencyService;
        public HomeController(IOptions<CloudStorageCredentials> storageCredentials,
            UserManager<ApplicationUser> userManager,
            IUserService userService,
            RoleManager<ApplicationRole> roleManager,
            IConfigurationService configurationService,
            AkdemicContext context,
            IWebHostEnvironment hostingEnvironment,
            IStudentService studentService,
            IUserDependencyService userDependencyService,
            IDependencyService dependencyService) : base(userManager, roleManager, userService)
        {
            _storageCredentials = storageCredentials;
            _configurationService = configurationService;
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _studentService = studentService;
            _userDependencyService = userDependencyService;
            _dependencyService = dependencyService;
        }

        /// <summary>
        /// Retorna la vista inicial del sistema. En caso de tener el rol de estudiante será redirigido a la vista de deudas
        /// </summary>
        /// <returns>Vista inicial o redirigido a la opción de deudas</returns>
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var isStudent = await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.STUDENTS);

            if (isStudent)
            {
                return RedirectToAction("Index", "Payment", new { area = "Student" });
            }
            else
            {
                return View();
            }

            return View();
        }
        /// <summary>
        /// Vista general de error en el sistema que se mostrará en caso ocurra un error. En caso el error se de en consultas Ajax se retornará un mensaje json
        /// </summary>
        /// <param name="code">Código de estado HTTP</param>
        /// <returns>Vista de error</returns>
        [AllowAnonymous]
        [Route("error/{code}")]
        public IActionResult Error(int code)
        {
            // Get the details of the exception that occurred
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                // Get which route the exception occurred at
                var routeWhereExceptionOccurred = exceptionFeature.Path;

                // Get the exception that occurred
                var exceptionThatOccurred = exceptionFeature.Error;

                // TODO: Do something with the exception
                // Log it with Serilog?
                // Send an e-mail, text, fax, or carrier pidgeon?  Maybe all of the above?
                // Whatever you do, be careful to catch any exceptions, otherwise you'll end up with a blank page and throwing a 500
            }

            // Valida si el request fue Ajax
            if (HttpContext.Request.Headers["x-requested-with"] == "XMLHttpRequest") return new ObjectResult(ConvertHelpers.ErrorCodeToText(code));

            return View();
        }
        /// <summary>
        /// Método general para la descarga de archivos en el sistema
        /// </summary>
        /// <param name="path">Ruta del documento</param>
        /// <returns>Archivo descargado</returns>
        [AllowAnonymous]
        [HttpGet("descargar/{*path}")]
        public async Task DownloadFile(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
        /// <summary>
        /// Método general para mostrar las imágenes cargadas en el sistema
        /// </summary>
        /// <param name="path">Ruta de la imagen</param>
        /// <returns>Imagen</returns>
        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";

                if (Path.GetExtension(fileName) == ".svg")
                    HttpContext.Response.ContentType = "image/svg+xml";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [AllowAnonymous]
        [HttpGet("img-login-sistema")]
        public async Task LoginBackgroundImage()
        {
            var path = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ECO_LOGIN_BACKGROUND_IMAGE);

            using (var mem = new MemoryStream())
            {
                if (string.IsNullOrEmpty(path))
                {
                    path = Path.Combine(_hostingEnvironment.WebRootPath, @"images/login/login.jpg");

                    using (var file = new FileStream(path, FileMode.Open))
                    {
                        await file.CopyToAsync(mem);
                    }
                }
                else
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, "", path);
                }

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [HttpGet("c97/ejectuar-tramites-actividades-pagados")]
        public async Task<IActionResult> ExecuteActivityTaskPaid()
        {
            var userProcedures = await _context.UserProcedures.Where(x => x.Payment.Status == ConstantHelpers.PAYMENT.STATUS.PAID && x.StudentUserProcedureId.HasValue)
                .Include(x => x.StudentUserProcedure)
                .ToListAsync();

            foreach (var up in userProcedures)
            {
                await _studentService.ExecuteProcedureActivity(User, up, up.StudentUserProcedure);
                up.Status = ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }


        [HttpGet("maru/pagos-tramites")]
        public async Task<IActionResult> UncpPaymentsFix()
        {
            var conceptId = new Guid("08db145a-66a9-4d72-8540-19a2b7cd7ccd");
            var pendingProcedures = await _context.UserProcedures
                .Where(x => x.PaymentId.HasValue && x.Payment.ConceptId == conceptId && x.Payment.Status == ConstantHelpers.PAYMENT.STATUS.PENDING)
                .ToListAsync();

            var date = (new DateTime(2023, 7, 26)).ToUtcDateTime();

            var payments = await _context.Payments.ToListAsync();

            var bankPayments = await _context.Payments
                .Where(x => x.IsBankPayment && x.PaymentDate >= date && !x.WasBankPaymentUsed)
                .ToListAsync();

            var studentProcedures = await _context.StudentUserProcedures.ToListAsync();

            var paymentsToDelete = new HashSet<Guid>();

            foreach (var item in bankPayments)
            {
                var procedure = pendingProcedures.FirstOrDefault(x => x.UserId == item.UserId);
                if (procedure != null)
                {
                    paymentsToDelete.Add(procedure.PaymentId.Value);
                    var prevPayment = payments.FirstOrDefault(x => x.Id == procedure.PaymentId.Value);
                    _context.Payments.Remove(prevPayment);

                    item.WasBankPaymentUsed = true;
                    item.Type = ConstantHelpers.PAYMENT.TYPES.PROCEDURE;
                    item.EntityId = procedure.Id;
                    item.Description = prevPayment.Description;

                    procedure.PaymentId = item.Id;
                    procedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED;

                    var studentUserProcedure = studentProcedures.FirstOrDefault(x => x.Id == procedure.StudentUserProcedureId);
                    var result = await _studentService.ExecuteProcedureActivity(User, procedure, studentUserProcedure);
                }
            }

            await _context.SaveChangesAsync();

            return Ok($"Finalizado");
        }

        [HttpGet("maru/pagos-tramites/eliminar-duplicados")]
        public async Task<IActionResult> UncpPaymentsFixDeleteDuplicated()
        {
            var payments = await _context.Payments.Where(x => x.EntityId.HasValue && x.Type == ConstantHelpers.PAYMENT.TYPES.PROCEDURE).ToListAsync();

            var duplicated = payments
                .GroupBy(x => x.EntityId)
                .Select(x => new
                {
                    Count = x.Count(),
                    Payments = x
                })
                .ToList();

            duplicated = duplicated.Where(x => x.Count > 1).ToList();

            var paymentsToDelete = new List<Payment>();

            foreach (var item in duplicated)
            {
                var toDelete = item.Payments.OrderBy(x => x.Total).FirstOrDefault();
                var toUpdate = item.Payments.OrderByDescending(x => x.Total).FirstOrDefault();

                if (toDelete.Status == ConstantHelpers.PAYMENT.STATUS.PAID)
                {
                    var entro = true;
                    continue;
                }

                toUpdate.Description = toDelete.Description;

                paymentsToDelete.Add(toDelete);
            }

            _context.Payments.RemoveRange(paymentsToDelete);
            await _context.SaveChangesAsync();

            return Ok($"pagos eliminados {paymentsToDelete.Count}");
        }

        [HttpGet("maru/pagos-por-validar-tramites")]
        public async Task<IActionResult> UncpPaymentToValidateFix()
        {
            var conceptId = new Guid("08db145a-66a9-4d72-8540-19a2b7cd7ccd");
            var pendingProcedures = await _context.UserProcedures
                .Where(x => x.PaymentId.HasValue && x.Payment.ConceptId == conceptId && x.Payment.Status == ConstantHelpers.PAYMENT.STATUS.PENDING)
                .Include(x => x.Payment)
                .ToListAsync();

            var paymentToValidates = await _context.PaymentToValidates
                .ToListAsync();

            var studentProcedures = await _context.StudentUserProcedures.ToListAsync();
            var concepts = await _context.Concepts.Include(x => x.ConceptDistribution).ThenInclude(x => x.ConceptDistributionDetails).ToListAsync();

            var incomes = new List<ENTITIES.Models.EconomicManagement.Income>();

            foreach (var item in paymentToValidates)
            {
                var userProcedure = pendingProcedures.FirstOrDefault(x => x.UserId == item.UserId);
                if (userProcedure != null)
                {
                    userProcedure.Payment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                    userProcedure.Payment.OperationType = ConstantHelpers.PAYMENT.OperationType.BANK;
                    userProcedure.Payment.PaymentDate = item.Date;
                    userProcedure.Payment.IsBankPayment = true;
                    userProcedure.Payment.WasBankPaymentUsed = true;
                    userProcedure.Payment.OperationCodeB = item.SecuenceCode;
                    userProcedure.Payment.CurrentAccountId = item.CurrentAccountId;
                    userProcedure.Payment.BankAgentCode = item.BankAgentCode;
                    userProcedure.Payment.BankCashierCode = item.BankCashierCode;
                    userProcedure.Payment.BankCondition = item.BankCondition;
                    userProcedure.Payment.EntityLoadFormatId = item.EntityLoadFormatId;

                    var concept = concepts.FirstOrDefault(x => x.Id == userProcedure.Payment.ConceptId);
                    if (concept != null)
                    {
                        if (!concept.IsDividedAmount)
                        {
                            //Si no se divide entonces el monto es completo 100%
                            incomes.Add(new ENTITIES.Models.EconomicManagement.Income
                            {
                                PaymentId = userProcedure.PaymentId,
                                DependencyId = concept.DependencyId,
                                Date = item.Date,
                                Amount = userProcedure.Payment.Total,
                                Invoice = item.SecuenceCode,
                                Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                Description = userProcedure.Payment.Description,
                                IsBankPayment = true,
                                CurrentAccountId = userProcedure.Payment.CurrentAccountId
                            });
                        }
                        else
                        {
                            //Por cada division de concepto creamos un income
                            foreach (var conceptDistributionDetail in concept.ConceptDistribution.ConceptDistributionDetails)
                            {
                                if (conceptDistributionDetail.IsUnit)
                                {
                                    incomes.Add(new ENTITIES.Models.EconomicManagement.Income
                                    {
                                        PaymentId = userProcedure.Payment.Id,
                                        DependencyId = concept.DependencyId,
                                        Date = item.Date,
                                        Amount = userProcedure.Payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = item.SecuenceCode,
                                        Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{userProcedure.Payment.Description}",
                                        IsBankPayment = true,
                                        CurrentAccountId = userProcedure.Payment.CurrentAccountId
                                    });
                                }
                                else
                                {
                                    incomes.Add(new ENTITIES.Models.EconomicManagement.Income
                                    {
                                        PaymentId = userProcedure.Payment.Id,
                                        DependencyId = conceptDistributionDetail.DependencyId.Value,
                                        Date = item.Date,
                                        Amount = userProcedure.Payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = item.SecuenceCode,
                                        Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{userProcedure.Payment.Description} ( {concept.ConceptDistribution.Name} )",
                                        IsBankPayment = true,
                                        CurrentAccountId = userProcedure.Payment.CurrentAccountId
                                    });
                                }
                            }
                        }
                    }

                    if (userProcedure.Payment.Type == ConstantHelpers.PAYMENT.TYPES.PROCEDURE)
                    {
                        var studentUserProcedure = studentProcedures.FirstOrDefault(x => x.Id == userProcedure.StudentUserProcedureId);
                        var result = await _studentService.ExecuteProcedureActivity(User, userProcedure, studentUserProcedure);

                        if (userProcedure.Status == ConstantHelpers.USER_PROCEDURES.STATUS.PENDING_PAYMENT)
                            userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED;

                        userProcedure.Payment.WasBankPaymentUsed = true;
                    }
                }
            }

            await _context.SaveChangesAsync();

            return Ok($"Finalizado");
        }
    }
}
