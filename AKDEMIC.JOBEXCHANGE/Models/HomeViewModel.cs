using AKDEMIC.JOBEXCHANGE.ViewModels.HomeViewModels;
using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Models
{
    public class HomeViewModel
    {
        public List<AnnouncementViewModel> Announcements { get; set; }
        public HomeStudentViewModel HomeStudentViewModel { get; set; }
        public HomeEnterpriseViewModel HomeEnterpriseViewModel { get; set; }
        public HomeAdminViewModel HomeAdminViewModel { get; set; }
    }

    public class HomeAdminViewModel
    {
        public List<JobOfferAdminViewModel> JobOffers { get; set; }
        public List<UserLoginViewModel> UserLogins { get; set; }
        public List<CompanyRequestViewModel> CompanyRequests { get; set; }
    }

    public class JobOfferAdminViewModel
    {
        public string Position { get; set; }
        public string CompanyName { get; set; }
        public string Type { get; set; }
    }

    public class UserLoginViewModel
    {

    }

    public class CompanyRequestViewModel
    {

    }

    public class HomeStudentViewModel
    {
        public List<HomeSurvey> Surveys { get; set; }
        public List<HomeJobOffer> JobOffers { get; set; }
    }

    public class HomeEnterpriseViewModel
    {
        public List<JobOfferEnterpriseViewModel> JobOffersEnterprise { get; set; }
    }

    public class HomeSurvey
    {
        public Guid SurveyUserId { get; set; }
        public string FinishDate { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
    }

    public class HomeJobOffer
    {
        public Guid JobOfferId { get; set; }
        public string CompanyName { get; set; }
        public string Position { get; set; }
        public string WorkType { get; set; }
        public string Salary { get; set; }
        public string CreatedAt { get; set; }
        public bool Applied { get; set; }
        public int TimeLeft { get; set; }
    }

    public class JobOfferEnterpriseViewModel
    {
        public Guid Id { get; set; }

        public string Position { get; set; }

        public string Area { get; set; }
        public string Location { get; set; }

        public int Applications { get; set; }

        public string Type { get; set; }
    }

}
