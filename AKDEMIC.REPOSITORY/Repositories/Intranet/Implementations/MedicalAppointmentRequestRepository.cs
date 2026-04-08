using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.MedicalAppointmentRequest;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations
{
    public class MedicalAppointmentRequestRepository : Repository<MedicalAppointmentRequest>, IMedicalAppointmentRequestRepository
    {
        public MedicalAppointmentRequestRepository(AkdemicContext context) : base(context)
        {
        }
        public async Task<bool> IsValidDoctor(string userId)
        {
            var isValid = await _context.UserRoles
                .AnyAsync(x => x.UserId == userId && 
                                (x.Role.Name == ConstantHelpers.ROLES.INFIRMARY 
                                || x.Role.Name == ConstantHelpers.ROLES.NUTRITION 
                                || x.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY));
            return isValid;
        }

        public async Task<bool> StudentCrossClass(string userId, DateTime startDate, DateTime endDate)
        {
            var classes = await _context.Classes
                .Where(x => x.Section.StudentSections.Any(y => y.Student.UserId == userId && (!x.ClassSchedule.SectionGroupId.HasValue || x.ClassSchedule.SectionGroupId == y.SectionGroupId)) && x.EndTime >= DateTime.UtcNow)
                .Select(x => new
                {
                    x.Id,
                    x.StartTime,
                    x.EndTime,
                    x.Section.CourseTerm.CourseId,
                    x.Section.CourseTerm.Course.Code,
                    x.Section.CourseTerm.TermId,
                    x.Section.CourseTerm.Term.Name,
                })
                .ToListAsync();

            return classes.Any(x => startDate < x.EndTime && endDate > x.StartTime);
        }
        public async Task<bool> DoctorCrossMedicalAppointment(string doctorId, DateTime startDate, DateTime endDate)
        {
            var medicalApoointments = await _context.MedicalAppointments
                .Where(x => x.DoctorId == doctorId && x.EndTimeMedicalCare >= DateTime.UtcNow)
                .Select(x => new
                {
                    x.Id,
                    x.DoctorId,
                    x.Doctor.FullName,
                    x.Attended,
                    x.StartTimeMedicalCare,
                    x.EndTimeMedicalCare
                })
                .ToListAsync();

            return medicalApoointments.Any(x => startDate < x.EndTimeMedicalCare && endDate > x.StartTimeMedicalCare);
        }

        public async Task<bool> DoctorCrossMedicalAppointmentRequest(string doctorId, DateTime startDate, DateTime endDate, Guid? id = null)
        {
            var medicalApoointmentRequests = await _context.MedicalAppointmentRequests
                .Where(x => x.DoctorId == doctorId && x.State == ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.PENDING && x.EndTimeMedicalCare >= DateTime.UtcNow && x.Id != id)
                .Select(x => new
                {
                    x.Id,
                    x.DoctorId,
                    x.Doctor.FullName,
                    x.State,
                    x.StartTimeMedicalCare,
                    x.EndTimeMedicalCare
                })
                .ToListAsync();

            return medicalApoointmentRequests.Any(x => startDate < x.EndTimeMedicalCare && endDate > x.StartTimeMedicalCare);
        }

        public async Task<bool> UserCrossMedicalAppointment(string userId, DateTime startDate, DateTime endDate)
        {
            var medicalApoointments = await _context.MedicalAppointments
                .Where(x => x.UserId == userId && x.EndTimeMedicalCare >= DateTime.UtcNow)
                .Select(x => new
                {
                    x.Id,
                    x.DoctorId,
                    x.Doctor.FullName,
                    x.Attended,
                    x.StartTimeMedicalCare,
                    x.EndTimeMedicalCare
                })
                .ToListAsync();

            return medicalApoointments.Any(x => startDate < x.EndTimeMedicalCare && endDate > x.StartTimeMedicalCare);
        }
        public async Task<bool> UserCrossMedicalAppointmentRequest(string userId, DateTime startDate, DateTime endDate, Guid? id = null)
        {
            var medicalApoointmentRequests = await _context.MedicalAppointmentRequests
                .Where(x => x.UserId == userId && x.State == ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.PENDING && x.EndTimeMedicalCare >= DateTime.UtcNow && x.Id != id)
                .Select(x => new
                {
                    x.Id,
                    x.DoctorId,
                    x.Doctor.FullName,
                    x.State,
                    x.StartTimeMedicalCare,
                    x.EndTimeMedicalCare
                })
                .ToListAsync();

            return medicalApoointmentRequests.Any(x => startDate < x.EndTimeMedicalCare && endDate > x.StartTimeMedicalCare);
        }

        public async Task<MedicalAppointmentRequestTemplate> GetInformation(Guid id)
        {
            var data = await _context.MedicalAppointmentRequests
                .Where(x => x.Id == id)
                .Select(x => new MedicalAppointmentRequestTemplate
                {
                    Id = x.Id,
                    DoctorId = x.DoctorId,
                    DoctorFullName = x.Doctor.FullName,
                    UserId = x.UserId,
                    UserUserName = x.User.UserName,
                    UserFullName = x.User.FullName,
                    StartTimeMedicalCare = x.StartTimeMedicalCare,
                    EndTimeMedicalCare = x.EndTimeMedicalCare,
                    State = x.State,
                    MedicalAppointmentId = x.MedicalAppointmentId
                })
                .FirstOrDefaultAsync();

            return data;
        }
        public async Task<DataTablesStructs.ReturnedData<object>> GetAllByUserDatatable(DataTablesStructs.SentParameters sentParameters, string userId, int? state, string searchValue = null)
        {
            Expression<Func<MedicalAppointmentRequest, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Doctor.FullName);
                    break;
                case "1":
                    orderByPredicate = (x) => x.StartTimeMedicalCare;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.EndTimeMedicalCare);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.State);
                    break;
            }

            var query = _context.MedicalAppointmentRequests
                .Where(x => x.UserId == userId)
                .AsNoTracking();

            if (state != null)
                query = query.Where(x => x.State == state);

            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchTrim = searchValue.Trim();
                query = query.Where(x => x.Doctor.FullName.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.Doctor.PaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.Doctor.MaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.Doctor.Name.ToUpper().Contains(searchTrim.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    doctorFullName = x.Doctor.FullName,
                    startTimeMedicalCare = x.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    endTimeMedicalCare = x.EndTimeMedicalCare.ToLocalDateTimeFormat(),
                    x.State,
                    stateText = ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.VALUES.ContainsKey(x.State) ?
                        ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.VALUES[x.State]: "",
                    x.MedicalAppointmentId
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

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllByDoctorDatatable(DataTablesStructs.SentParameters sentParameters, string doctorId, int? state, string searchValue = null)
        {
            Expression<Func<MedicalAppointmentRequest, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.User.UserName;
                    break;
                case "1":
                    orderByPredicate = (x) => x.User.FullName;
                    break;
                case "2":
                    orderByPredicate = (x) => x.StartTimeMedicalCare;
                    break;
                case "3":
                    orderByPredicate = ((x) => x.EndTimeMedicalCare);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.State);
                    break;
            }

            var query = _context.MedicalAppointmentRequests
                .Where(x => x.DoctorId == doctorId)
                .AsNoTracking();

            if (state != null)
                query = query.Where(x => x.State == state);

            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchTrim = searchValue.Trim();
                query = query.Where(x => x.User.FullName.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.User.PaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.User.MaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                                        x.User.Name.ToUpper().Contains(searchTrim.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    userUserName = x.User.UserName,
                    userFullName = x.User.FullName,
                    startTimeMedicalCare = x.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    endTimeMedicalCare = x.EndTimeMedicalCare.ToLocalDateTimeFormat(),
                    x.State,
                    stateText = ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.VALUES.ContainsKey(x.State) ?
                        ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.VALUES[x.State] : "",
                    x.MedicalAppointmentId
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
    }
}
