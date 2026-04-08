// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.PREUNIVERSITARY.Areas.Postulant.ViewModels.InscriptionViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Postulant.Controllers
{
    [Area("Postulant")]
    [Route("inscripcion")]
    public class InscriptionController : BaseController
    {
        private readonly IPreuniversitaryPostulantService _preuniversitaryPostulantService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly ISchoolService _schoolService;

        public InscriptionController(IPreuniversitaryPostulantService preuniversitaryPostulantService,
            IPreuniversitaryTermService preuniversitaryTermService,
            ISchoolService schoolService)
        {
            _preuniversitaryPostulantService = preuniversitaryPostulantService;
            _preuniversitaryTermService = preuniversitaryTermService;
            _schoolService = schoolService;
        }

        public async Task<IActionResult> Index()
        {
            var currentTerm = await _preuniversitaryTermService.GetActivePreUniversitaryApplicationTerm();

            if (currentTerm == null || DateTime.UtcNow < currentTerm.PostulantStartDate || currentTerm.PostulantEndDate < DateTime.UtcNow)
            {
                return View("InscriptionError", "No se encuentra dentro del rango de fechas para las postulaciones");
            }

            var model = new InscriptionViewModel()
            {
                ApplicationTerm = currentTerm.Name
            };

            return View(model);
        }

        [HttpPost("post")]
        public async Task<IActionResult> Inscription(InscriptionViewModel model)
        {
            var applicationTerm = await _preuniversitaryTermService.GetActivePreUniversitaryApplicationTerm();

            var postulant = new ENTITIES.Models.Preuniversitary.PreuniversitaryPostulant();
            //var applicationTerm = await _preuniversitaryTermService.Get(applicationTermId.Id);
            //var userCodePrefix = $"P{applicationTerm.Name}";
            //var usersWithCodeExist = await _preuniversitaryPostulantService.UsersWithCodeExist(userCodePrefix);
            //var userCodeSufix = usersWithCodeExist == null ? 1 : int.Parse(usersWithCodeExist.Substring(usersWithCodeExist.Length - 5)) + 1;
            //postulant.Code = userCodePrefix + userCodeSufix.ToString().PadLeft(5, '0');

            postulant.Name = model.Name;
            postulant.PaternalSurname = model.PaternalLastName;
            postulant.MaternalSurname = model.MaternalLastName;
            postulant.FullName = $"{(string.IsNullOrEmpty(model.PaternalLastName) ? "" : $"{model.PaternalLastName} ")}{(string.IsNullOrEmpty(model.MaternalLastName) ? "" : $"{model.MaternalLastName}")}, {(String.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";

            postulant.Document = model.Document;
            postulant.Code = model.InscriptionCode;
            postulant.WebCode = model.WebCode;

            postulant.Sex = model.Sex;
            postulant.MaritalStatus = model.MaritalStatus;
            postulant.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);

            postulant.NationalityCountryId = model.NationalityCountryCode;
            postulant.NativeLanguage = model.NativeLanguage;
            postulant.SecondLanguage = model.SecondLanguage;

            postulant.BirthCountryId = model.BirthCountryCode;
            postulant.BirthDepartmentId = model.BirthDepartmentId;
            postulant.BirthProvinceId = model.BirthProvinceId;
            postulant.BirthDistrictId = model.BirthDistrictId;

            postulant.DepartmentId = model.DepartmentId;
            postulant.ProvinceId = model.ProvinceId;
            postulant.DistrictId = model.DistrictId;
            postulant.Address = model.Address;
            postulant.AddressReference = model.AddressReference;
            postulant.Zone = model.Zone;
            postulant.ZoneType = model.ZoneType;
            postulant.Road = model.Zone;
            postulant.RoadType = model.ZoneType;

            postulant.Email = model.Email;
            postulant.Phone = model.Phone;
            postulant.Cellphone1 = model.Cellphone1;
            postulant.Cellphone2 = model.Cellphone2;

            postulant.Representative = model.Representative;
            if (postulant.Representative != ConstantHelpers.REPRESENTATIVE_TYPE.NONE)
            {
                postulant.RepresentativeName = model.RepresentativeName;
                postulant.RepresentativePhone = model.RepresentativePhone;
                postulant.RepresentativeCellphone = model.RepresentativeCellphone;
                postulant.RepresentativeEmail = model.RepresentativeEmail;
                postulant.RepresentativeAddress = model.RepresentativeAddress;
                postulant.RepresentativeDocument = model.RepresentativeDocument;

                postulant.RepresentativeRelation = postulant.Representative == ConstantHelpers.REPRESENTATIVE_TYPE.OTHER ? model.RepresentativeRelation
                    : ConstantHelpers.REPRESENTATIVE_TYPE.VALUES[postulant.Representative];
            }

            if (model.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN)
            {
                //postulant.SecondaryEducationSchoolId = null;
                postulant.SecondaryEducationType = model.SecondaryEducationType;
                postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
                postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished != ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;

                postulant.SecondaryEducationName = model.SecondaryEducationName;
                postulant.SecondaryEducationAddress = model.SecondaryEducationAddress;

                //postulant.SecondaryEducationDepartmentId = null;
                //postulant.SecondaryEducationProvinceId = null;
                //postulant.SecondaryEducationDistrictId = null;

                postulant.SecondaryEducationStarts = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}");
                if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                    postulant.SecondaryEducationEnds = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}");
            }
            else
            {
                var school = await _schoolService.Get(model.SecondaryEducationSchoolId.Value);
                var schoolType = school.Type == ConstantHelpers.Admission.School.Type.PRIVATE_SCHOOL
                ? ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE : ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC;

                postulant.SecondaryEducationSchoolId = school.Id;
                postulant.SecondaryEducationType = schoolType;
                postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
                postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished != ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;

                postulant.SecondaryEducationName = school.Name;
                postulant.SecondaryEducationAddress = school.Address;

                //postulant.SecondaryEducationDepartmentId = school.DepartmentId;
                //postulant.SecondaryEducationProvinceId = school.ProvinceId;
                //postulant.SecondaryEducationDistrictId = school.DistrictId;

                postulant.SecondaryEducationStarts = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}");
                if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                    postulant.SecondaryEducationEnds = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}");


            }

            //postulant.IsPaid = true; SE VALIDARA
            postulant.PaymentAmount = model.PaymentAmount;
            postulant.PaymentConcept = model.PaymentConcept;
            postulant.PaymentDate = ConvertHelpers.DatepickerToUtcDateTime(model.PaymentDate);
            postulant.PaymentInvoice = model.PaymentInvoice;
            postulant.PaymentType = model.PaymentType;

            postulant.BroadcastMedium = model.BroadcastMedium;
            postulant.BroadcastMediumOther = (model.BroadcastMedium == ConstantHelpers.BROADCAST_MEDIUM.OTHER) ? "" : model.BroadcastMediumOther;

            postulant.Preparation = model.Preparation;
            postulant.Postulation = model.Postulation;
            postulant.PostulantSituation = model.PostulantSituation;

            postulant.PreuniversitaryChannelId = model.ChannelId;
            postulant.CareerId = model.CareerId;
            postulant.AdmissionType = model.AdmissionType;

            postulant.PreuniversitaryTermId = applicationTerm.Id;
            postulant.RegisterDate = DateTime.UtcNow;


            var date = postulant.BirthDate;
            if (date.AddYears(18) > DateTime.UtcNow)
            {
                //under 18

            }

            await _preuniversitaryPostulantService.Insert(postulant);
            return RedirectToAction("Success", new { id = postulant.Id });
        }

        [HttpGet("finalizado")]
        public async Task<IActionResult> Success()
        {
            return View();
        }
    }
}
