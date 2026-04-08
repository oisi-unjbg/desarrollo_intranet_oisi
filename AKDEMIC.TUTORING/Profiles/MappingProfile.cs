using AKDEMIC.REPOSITORY.Repositories.Generals.Templates.Student;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.Forum;
using AKDEMIC.TUTORING.Areas.Admin.Models.ForumsViewModels;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels;
using AutoMapper;

namespace AKDEMIC.TUTORING.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ForumViewModel, ForumTemplate>();
            CreateMap<StudentGeneralDataTemplate, GeneralDataViewModel>();
            CreateMap<StudentInformationTemplate, StudentViewModel>();
        }
    }
}
