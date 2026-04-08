using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Data.Seeds;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Template.Worker;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Template.WorkerAssistance;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Template.WorkerRemuneration;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Spreadsheet;
using Flurl.Util;
using Google.Apis.Drive.v3.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Payroll.Implementations
{
    public class WorkerRepository : Repository<Worker>, IWorkerRepository
    {
        protected readonly UserManager<ApplicationUser> _userManager;

        public WorkerRepository(AkdemicContext context, UserManager<ApplicationUser> userManager) 
            : base(context)
        {
            _userManager = userManager;
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllDatatable(DataTablesStructs.SentParameters sentParameters,byte type ,string searchValue = null)
        {
            Expression<Func<Worker, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.User.WorkerLaborInformation.WorkerCode);
                    break;
                case "1":
                    orderByPredicate = (x) => x.User.RawFullName;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.User.Dni);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.User.WorkerLaborInformation.EntryDate);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.User.WorkerLaborInformation.LaborType);
                    break;
            }

            var query = _context.Workers.AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.User.WorkerLaborInformation.WorkerCode.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.User.Name.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.User.MaternalSurname.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.User.PaternalSurname.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.User.Dni.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()));

            }

            if(type != 0)
            {
                query = query.Where(x => x.User.WorkerLaborInformation.LaborType == type);
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.User.WorkerLaborInformation.WorkerCode,
                    x.User.FullName,
                    x.User.Dni,
                    EntryDate = x.User.WorkerLaborInformation.EntryDate.HasValue ? x.User.WorkerLaborInformation.EntryDate.ToLocalDateFormat() : "",
                    LaborType = x.User.WorkerLaborInformation.LaborType.HasValue ? ConstantHelpers.USER_LABOR_INFORMATION.LABOR_TYPES.VALUES[x.User.WorkerLaborInformation.LaborType.Value] : "-",
                    LaborCondition = x.User.WorkerLaborInformation.WorkerLaborCondition != null ? x.User.WorkerLaborInformation.WorkerLaborCondition.Name : "-",
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllByTermDatatable(DataTablesStructs.SentParameters sentParameters, Guid? termId, string searchValue = null)
        {
            Expression<Func<WorkerRemuneration, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Worker.User.WorkerLaborInformation.WorkerCode);
                    break;
                case "1":
                    orderByPredicate = (x) => x.Worker.User.RawFullName;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.Worker.User.Dni);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Worker.User.WorkerLaborInformation.EntryDate);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.Worker.User.WorkerLaborInformation.LaborType);
                    break;
            }

            var query = _context.WorkerRemunerations.AsNoTracking();

            if (termId != null)
            {
                query = query.Where(x => x.StartWorkingTermId == termId);
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Worker.User.WorkerLaborInformation.WorkerCode.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.Worker.User.Name.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.Worker.User.MaternalSurname.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.Worker.User.PaternalSurname.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.Worker.User.Dni.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()));

            }



            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.Worker.User.WorkerLaborInformation.WorkerCode,
                    x.Worker.User.FullName,
                    x.Worker.User.Dni,
                    EntryDate = x.Worker.User.WorkerLaborInformation.EntryDate.HasValue ? x.Worker.User.WorkerLaborInformation.EntryDate.ToLocalDateFormat() : "",
                    LaborType = x.Worker.User.WorkerLaborInformation.LaborType.HasValue ? ConstantHelpers.USER_LABOR_INFORMATION.LABOR_TYPES.VALUES[x.Worker.User.WorkerLaborInformation.LaborType.Value] : "-",
                    LaborCondition = x.Worker.User.WorkerLaborInformation.WorkerLaborCondition != null ? x.Worker.User.WorkerLaborInformation.WorkerLaborCondition.Name : "-",
                    StartWorkingTerm = $"{x.StartWorkingTerm.Year}{x.StartWorkingTerm.MonthNumber}{x.StartWorkingTerm.Number}"
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }

        public async Task<List<WorkerTemplate>> GetReportData(Guid workingTermId)
        {
            var data = await _context.WorkerRemunerations
                .Where(x => x.StartWorkingTermId == workingTermId)
                .Select(x => new WorkerTemplate
                {
                        WorkerCode = x.Worker.User.WorkerLaborInformation.WorkerCode,
                        FullName = x.Worker.User.FullName,
                        Dni = x.Worker.User.Dni,
                        EntryDate = x.Worker.User.WorkerLaborInformation.EntryDate.HasValue ? x.Worker.User.WorkerLaborInformation.EntryDate.ToLocalDateFormat() : "",
                        LaborType = x.Worker.User.WorkerLaborInformation.LaborType.HasValue ? ConstantHelpers.USER_LABOR_INFORMATION.LABOR_TYPES.VALUES[x.Worker.User.WorkerLaborInformation.LaborType.Value] : "-",
                        LaborCondition = x.Worker.User.WorkerLaborInformation.WorkerLaborCondition != null ? x.Worker.User.WorkerLaborInformation.WorkerLaborCondition.Name : "-",
                        StartWorkingTerm = $"{x.StartWorkingTerm.Year}{x.StartWorkingTerm.MonthNumber}{x.StartWorkingTerm.Number}",
                        StartWorkingTermId = x.StartWorkingTermId
                })
                .ToListAsync();

            return data;

        }

        public override async Task Delete(Worker worker)
        {
            if(!string.IsNullOrEmpty(worker.UserId))
            {
                var user = await _userManager.FindByIdAsync(worker.UserId);
                var roles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, roles);
                await _userManager.DeleteAsync(user);
                await _context.SaveChangesAsync();
            }
            await base.Delete(worker);
        }

        public override async Task DeleteById(Guid workerId)
        {
            var worker = await Get(workerId);
            if (!string.IsNullOrEmpty(worker.UserId))
            {
                var user = await _userManager.FindByIdAsync(worker.UserId);
                var roles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, roles);
                await _userManager.DeleteAsync(user);
                await _context.SaveChangesAsync();
            }
            await base.Delete(worker);
        }

        public async Task<IEnumerable<Worker>> GetWorkers()
            => await _context.Workers.Include(x => x.User).ToListAsync();

        public async Task<Worker> GetWithWorkerLaborInformationById(Guid workerId)
            => await _context.Workers
            .Include(x => x.User)
                .ThenInclude(x => x.WorkerLaborInformation)
            .Include(x => x.User.WorkerLaborInformation.BirthDistrict)
            .Include(x => x.User.WorkerLaborInformation.BirthProvince)
            .Include(x => x.User.WorkerLaborInformation.BirthDepartment)
            .Include(x => x.User.WorkerLaborInformation.BirthCountry)
            .Include(x => x.User.WorkerLaborInformation.ResidenceDistrict)
            .Include(x => x.User.WorkerLaborInformation.ResidenceProvince)
            .Include(x => x.User.WorkerLaborInformation.ResidenceDepartment)
            .Include(x => x.User.WorkerLaborInformation.ResidenceCountry)
            .Include(x => x.User.WorkerLaborInformation.WorkerLaborRegime)
            .Include(x => x.User.WorkerLaborInformation.WorkerManagementPosition)
            .Include(x => x.User.WorkerLaborInformation.WorkerPositionClassification)
            .Include(x => x.User.WorkerLaborInformation.WorkerCapPosition)
            .Include(x => x.WorkArea)
            .Include(x => x.WorkerOcupation)
            .Include(x => x.WorkerHistories)
            .FirstOrDefaultAsync(x => x.Id == workerId);

        public async Task DeleteBankAccount(Guid workerId)
        {
            var worker = await _context.Workers
                .FirstOrDefaultAsync(x => x.Id == workerId);
            worker.BankId = null;
            worker.AccountNumber = null;
            worker.AccountType = null;
            worker.CTSBankId = null;
            worker.CTSAccountNumber = null;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Worker>> GetAllActive()
            => await _context.Workers.Where(x => x.WorkerHistories
                .OrderByDescending(w => w.StartDate).Select(w => !w.IsFinished).FirstOrDefault())
                .ToListAsync();

        public async Task<List<Worker>> GetByUser(string userId)
        {
            var query = _context.Workers
                .Where(x => x.UserId == userId);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Guid>> GetActiveIds()
            => await _context.Workers.Where(x => x.WorkerHistories
                .OrderByDescending(w => w.StartDate).Select(w => !w.IsFinished).FirstOrDefault())
                .Select(x => x.Id)
                .ToListAsync();

        public async Task<DataTablesStructs.ReturnedData<object>> GetWorkersDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null)
        {
            Expression<Func<Worker, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.User.UserName;
                    break;
                case "1":
                    orderByPredicate = (x) => x.User.PaternalSurname;
                    break;
                case "2":
                    orderByPredicate = (x) => x.User.MaternalSurname;
                    break;
                case "3":
                    orderByPredicate = (x) => x.User.Name;
                    break;
                case "4":
                    orderByPredicate = (x) => x.User.Dni;
                    break;
            }

            var query = _context.Workers
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchTrimmed = searchValue.Trim();
                query = query.Where(x => x.User.PaternalSurname.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.MaternalSurname.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.Name.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.UserName.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.Dni.ToUpper().Contains(searchTrimmed.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.User.UserName,
                    x.User.PaternalSurname,
                    x.User.MaternalSurname,
                    x.User.Name,
                    x.User.Dni
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetWorkersAssistanceDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null) 
        {
            Expression<Func<Worker, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.User.UserName;
                    break;
                case "1":
                    orderByPredicate = (x) => x.User.FullName;
                    break;
                case "2":
                    orderByPredicate = (x) => x.User.Dni;
                    break;
            }

            var assists = await _context.WorkingDays
                .Where(x => x.RegisterDate.Date == DateTime.UtcNow.Date)
                .OrderByDescending(y => y.RegisterDate)
                .ToArrayAsync();

            var query = _context.Workers
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchTrimmed = searchValue.Trim();
                query = query.Where(x => x.User.PaternalSurname.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.MaternalSurname.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.Name.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.FullName.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.UserName.ToUpper().Contains(searchTrimmed.ToUpper()) ||
                                        x.User.Dni.ToUpper().Contains(searchTrimmed.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var dataDB = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    x.User.UserName,
                    x.User.FullName,
                    x.User.Dni
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            var data = dataDB
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    x.UserName,
                    x.FullName,
                    x.Dni,
                    startDate = assists.Where(y => y.UserId == x.UserId && y.StartTime.HasValue).Select(y => y.StartTime.Value.ToLocalDateTimeFormatUtc()).FirstOrDefault(),
                    endDate = assists.Where(y => y.UserId == x.UserId && y.Endtime.HasValue).Select(y => y.Endtime.Value.ToLocalDateTimeFormatUtc()).FirstOrDefault(),
                    isAbsent = assists.Where(y => y.UserId == x.UserId).Select(y => y.Status == ConstantHelpers.WORKING_DAY.STATUS.ABSENT).FirstOrDefault(),
                    isLate = assists.Where(y => y.UserId == x.UserId).Select(y => y.Status == ConstantHelpers.WORKING_DAY.STATUS.LATE).FirstOrDefault(),
                })
                .ToList();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetWorkerAssistanceDetailDatatable(DataTablesStructs.SentParameters sentParameters, string userId, string searchStartDate = null, string searchEndDate = null)
        {
            Expression<Func<WorkingDay, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.RegisterDate;
                    break;
                case "1":
                    orderByPredicate = (x) => x.StartTime;
                    break;
                case "2":
                    orderByPredicate = (x) => x.Endtime;
                    break;
                case "4":
                    orderByPredicate = (x) => x.Status;
                    break;
            }

            var query = _context.WorkingDays.Where(x => x.UserId == userId).AsNoTracking();

            if (!string.IsNullOrEmpty(searchStartDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(searchStartDate);
                query = query.Where(x => x.RegisterDate.Date >= startDate.Date);
            }

            if (!string.IsNullOrEmpty(searchEndDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(searchEndDate);
                query = query.Where(x => x.RegisterDate.Date <= endDate.Date);
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    RegisterDate = x.RegisterDate.ToLocalDateFormat(),
                    StartTime = x.StartTime.HasValue ? x.StartTime.Value.ToLocalDateTimeFormatUtc() : "",
                    Endtime = x.Endtime.HasValue ? x.Endtime.Value.ToLocalDateTimeFormatUtc() : "",
                    StatusText = ConstantHelpers.WORKING_DAY.STATUS.VALUES.ContainsKey(x.Status) ? ConstantHelpers.WORKING_DAY.STATUS.VALUES[x.Status] : ""
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }

        public async Task<WorkerReportTemplate> GetWorkerAssistanceInformation(Guid id, string searchStartDate = null, string searchEndDate = null)
        {
            var worker = await _context.Workers.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (worker == null)
                return null;

            var query = _context.WorkingDays.Where(x => x.UserId == worker.UserId).AsNoTracking();
            var startDateText = "";
            var endDateText = "";

            if (!string.IsNullOrEmpty(searchStartDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(searchStartDate);
                query = query.Where(x => x.RegisterDate.Date >= startDate.Date);
                startDateText = startDate.Date.ToDateFormat();
            }

            if (!string.IsNullOrEmpty(searchEndDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(searchEndDate);
                query = query.Where(x => x.RegisterDate.Date <= endDate.Date);
                endDateText = endDate.Date.ToDateFormat();
            }


            var result = await _context.Workers
                .Where(x => x.Id == id)
                .Select(x => new WorkerReportTemplate
                {
                    FullName = x.User.FullName,
                    UserName = x.User.UserName,
                    StartDate = startDateText,
                    EndDate = endDateText,
                    Assistances = query
                        .Select(y => new WorkerAssistanceTemplate
                        {
                            RegisterDate = y.RegisterDate.ToLocalDateFormat(),
                            StartTime = y.StartTime.HasValue ? y.StartTime.Value.ToLocalDateTimeFormatUtc() : "",
                            Endtime = y.Endtime.HasValue ? y.Endtime.Value.ToLocalDateTimeFormatUtc() : "",
                            StatusText = ConstantHelpers.WORKING_DAY.STATUS.VALUES.ContainsKey(y.Status) ? ConstantHelpers.WORKING_DAY.STATUS.VALUES[y.Status] : ""
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            return result;
        }

        public async Task<object> GetReportQuantityOfWorkersChart()
        {

            var categoriesData = new List<string>();
            var seriesData = new List<int>();

            var workerQty = await _context.Workers.CountAsync();

            categoriesData.Add("");
            seriesData.Add(workerQty);


            return new
            {
                categoriesData,
                seriesData
            };

        }

        public async Task<object> GetReportByAgeAndSex()
        {
            var query = _context.Workers.AsNoTracking();

            var data = await query
                .Select(x => new
                {
                    UserId = x.UserId,
                    UserSex = x.User.Sex,
                    Years = (DateTime.Now.Subtract(x.User.BirthDate)).Days / 365
                })
                .ToListAsync();

            var years = data
                .Select(x => new { 
                    Years = x.Years 
                }).Distinct().OrderBy(x => x.Years).ToList();

            var userConstants = new List<GenericDictionaryTemplate>
            {
                new GenericDictionaryTemplate { Key = ConstantHelpers.SEX.UNDEFINED , Value = ConstantHelpers.SEX.VALUES[ConstantHelpers.SEX.UNDEFINED]},
                new GenericDictionaryTemplate { Key = ConstantHelpers.SEX.MALE , Value = ConstantHelpers.SEX.VALUES[ConstantHelpers.SEX.MALE]},
                new GenericDictionaryTemplate { Key = ConstantHelpers.SEX.FEMALE , Value = ConstantHelpers.SEX.VALUES[ConstantHelpers.SEX.FEMALE]}
            };

            var listData = new List<int>();

            var result = new
            {
                categoriesData = years.Select(x => x.Years).ToList(),
                seriesData = userConstants.Select(x => new
                {
                    name = x.Value,
                    data = Aux(years.Select(x => x.Years).ToList(), x.Key)
                }).ToList()
            };

            return result;

        }

        public List<int> Aux(List<int> years, int sex)
        {
            var lst = new List<int>();

            var query = _context.Workers.AsNoTracking();

            var data = query
                .Select(x => new
                {
                    UserId = x.UserId,
                    UserSex = x.User.Sex,
                    Years = (DateTime.Now.Subtract(x.User.BirthDate)).Days / 365
                })
                .ToList();

            foreach ( var y in years)
            {
                var temp = data.Where(x => x.Years == y && x.UserSex == sex).OrderBy(x=>x.Years);

                lst.Add(temp.Count());
            }

            return lst;
        }

        public async Task<List<WorkerInformationTemplate>> GetWorkersInformation()
        {
            var workers = await _context.Workers
                .Select(x => new WorkerInformationTemplate
                {
                    WorkerId = x.Id,
                    UserId = x.UserId,
                    UserName = x.User.UserName,
                    FullName = x.User.FullName,
                    HasSP = x.User.WorkerRetirementSystemHistories.Where(y => y.Active).Any(),
                    WorkerRetirementSystem = x.User.WorkerRetirementSystemHistories
                        .Where(y => y.Active)
                        .Select(y => new WorkerRetirementSystemTemplate
                        {
                            Id = y.Id,
                            Active = y.Active,
                            JoiningDate = y.JoiningDate,
                            LeavingDate = y.LeavingDate,
                            UserId = y.UserId,
                            RetirementSystem = y.RetirementSystem,
                            AfpUserCode = y.AfpUserCode,
                            PrivateManagementPensionFundId = y.PrivateManagementPensionFundId,
                            PrivateManagementPensionFundName = y.PrivateManagementPensionFund.Name ?? ""
                        })
                        .FirstOrDefault(),
                    WorkerRemunerations = x.WorkerRemunerations
                        .Select(y => new WorkerRemunerationTemplate
                        {
                            Id = y.Id,
                            Description = y.Description,
                            ConceptTypeId = y.ConceptTypeId,
                            WageItemId = y.WageItemId,
                            Amount = y.Amount,
                            IsActive = y.IsActive,
                            WorkerId = y.WorkerId,
                            IsInsurable = y.ConceptType.IsInsurable,
                            IsDiscount = y.ConceptType.IsDiscount,
                            StartWorkingTerm = new WorkingTermInfoTemplate
                            {
                                Id = y.StartWorkingTerm.Id,
                                Correlative = $"{y.StartWorkingTerm.Year}{y.StartWorkingTerm.MonthNumber:00}{y.StartWorkingTerm.Number}",
                                Year = y.StartWorkingTerm.Year,
                                MonthNumber = y.StartWorkingTerm.MonthNumber,
                                Number = y.StartWorkingTerm.Number,
                                StartDate = y.StartWorkingTerm.StartDate,
                                StartDateText = y.StartWorkingTerm.StartDate.ToLocalDateFormat(),
                                EndDate = y.StartWorkingTerm.EndDate,
                                EndDateText = y.StartWorkingTerm.EndDate.ToLocalDateFormat(),
                                IsExtraTerm = y.StartWorkingTerm.IsExtraTerm
                            },
                            EndWorkingTerm = new WorkingTermInfoTemplate
                            {
                                Id = y.EndWorkingTerm.Id,
                                Correlative = $"{y.EndWorkingTerm.Year} {y.EndWorkingTerm.MonthNumber:00} {y.EndWorkingTerm.Number}",
                                Year = y.EndWorkingTerm.Year,
                                MonthNumber = y.EndWorkingTerm.MonthNumber,
                                Number = y.EndWorkingTerm.Number,
                                StartDate = y.EndWorkingTerm.StartDate,
                                StartDateText = y.EndWorkingTerm.StartDate.ToLocalDateFormat(),
                                EndDate = y.EndWorkingTerm.EndDate,
                                EndDateText = y.EndWorkingTerm.EndDate.ToLocalDateFormat(),
                                IsExtraTerm = y.EndWorkingTerm.IsExtraTerm
                            }
                        })
                        .ToList()
                })
                .ToListAsync();

            return workers;
        }
    }
}
