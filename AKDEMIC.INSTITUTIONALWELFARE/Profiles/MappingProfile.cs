using AKDEMIC.INSTITUTIONALWELFARE.Areas.Academic.ViewModels.StudentInformation;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.AcademicYearCourse;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.Section;
using AKDEMIC.REPOSITORY.Repositories.Generals.Templates.Student;
using AKDEMIC.REPOSITORY.Repositories.Geo.Templates;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.AcademicHistory;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.AcademicSummaries;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.EventRole;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.Forum;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.InstitutionalAlert;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.RolAnnouncement;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.UserEvent;
using AutoMapper;

namespace AKDEMIC.INSTITUTIONALWELFARE.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<StudentInformationTemplate, StudentViewModel>();
            CreateMap<StudentGeneralDataTemplate, GeneralDataViewModel>();
            CreateMap<AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.StudentSection.CourseTemplate, CourseViewModel>();
            CreateMap<AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.StudentSection.CourseEvaluationTemplate, CourseEvaluationViewModel>();
            CreateMap<StudyRecordTemplate, StudyRecordViewModel>();
            CreateMap<MeritChartDetailTemplate, MeritChartDetailViewModel>();
            CreateMap<MeritChartTemplate, MeritChartViewModel>();
            CreateMap<UpperFifthTemplate, UpperFifthViewModel>();
            CreateMap<UpperFifthDetailsTemplate, UpperFifthDetailsViewModel>();            
        }
    }
}
