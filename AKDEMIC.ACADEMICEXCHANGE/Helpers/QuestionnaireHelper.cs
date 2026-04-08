using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Helpers
{
    public static class QuestionnaireHelper
    {
        public static Questionnaire BuildQuestionnaireByTarget(byte target)
        {
            var questionnaire = new Questionnaire();

            switch (target)
            {
                case ConstantHelpers.SCHOLARSHIPTARGET.STUDENT:

                    var sectionsStudent = new List<QuestionnaireSection>();

                    for (int i = 0; i < ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.NAMES.Count; i++)
                    {
                        var section = new QuestionnaireSection
                        {
                            Title = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.NAMES[i],
                            IsStatic = true
                        };

                        var questions = new List<QuestionnaireQuestion>();

                        for (int v = 0; v < ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.GETLISTBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.NAMES[i]).Count; v++)
                        {
                            questions.Add(new QuestionnaireQuestion
                            {
                                Description = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.GETLISTBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.NAMES[i])[v],
                                DescriptionType = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.GETLISTTYPEBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.NAMES[i])[v],
                                Type = ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION,
                                IsStatic = true
                            });
                        }

                        section.QuestionnaireQuestions = questions;
                        sectionsStudent.Add(section);
                    }
                    questionnaire.QuestionnaireSections = sectionsStudent;
                    break;

                case ConstantHelpers.SCHOLARSHIPTARGET.TEACHER:

                    var sectionsTeacher = new List<QuestionnaireSection>();

                    for (int i = 0; i < ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES.Count; i++)
                    {
                        var section = new QuestionnaireSection
                        {
                            Title = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES[i],
                            IsStatic = true
                        };

                        var questions = new List<QuestionnaireQuestion>();

                        for (int v = 0; v < ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.GETLISTBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES[i]).Count; v++)
                        {
                            questions.Add(new QuestionnaireQuestion
                            {
                                Description = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.GETLISTBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES[i])[v],
                                DescriptionType = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.GETLISTTYPEBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES[i])[v],
                                Type = ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION,
                                IsStatic = true
                            });
                        }

                        section.QuestionnaireQuestions = questions;
                        sectionsTeacher.Add(section);
                    }
                    questionnaire.QuestionnaireSections = sectionsTeacher;
                    break;


                case ConstantHelpers.SCHOLARSHIPTARGET.ADMINISTRATIVE:

                    var sectionsAdministrative = new List<QuestionnaireSection>();

                    for (int i = 0; i < ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES.Count; i++)
                    {
                        var section = new QuestionnaireSection
                        {
                            Title = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES[i],
                            IsStatic = true
                        };

                        var questions = new List<QuestionnaireQuestion>();

                        for (int v = 0; v < ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.GETLISTBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES[i]).Count; v++)
                        {
                            questions.Add(new QuestionnaireQuestion
                            {
                                Description = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.GETLISTBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES[i])[v],
                                DescriptionType = ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.GETLISTTYPEBYSECTIONNAME(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.NAMES[i])[v],
                                Type = ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION,
                                IsStatic = true
                            });
                        }

                        section.QuestionnaireQuestions = questions;
                        sectionsAdministrative.Add(section);
                    }
                    questionnaire.QuestionnaireSections = sectionsAdministrative;
                    break;

                default:
                    return null;
            }

            return questionnaire;
        }

        public static string GetQuestionDefaultValue(IConfigurationService configurationService, IStudentService studentService, IAcademicSummariesService academicSummariesService, ApplicationUser user, string section, string question)
        {
            switch (section)
            {
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.PERSONAL_INFORMATION:
                    return GetValuePersonalInformationSection(user, question);
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.ACADEMIC_DATA:
                    return GetValueAcademicDataSection(configurationService, studentService, academicSummariesService, user, question).Result;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.COORDINATOR_DATA:
                    return GetValueCoordinatorDataSection(question);
                default:
                    return null;
            }
        }

        private static string GetValuePersonalInformationSection(ApplicationUser user, string question)
        {
            switch (question)
            {
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.NAMES:
                    return user.Name;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.SURNAMES:
                    return user.PaternalSurname + " " + user.MaternalSurname;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.DNI:
                    return user.Dni;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.BIRTHDATE:
                    return user.BirthDateString;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.NACIONALITY:
                    return user.Department?.Country?.Name;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.REGION_CITY:
                    var address = "";
                    if (user.Department != null)
                        address += user.Department.Name;
                    if (user.District != null)
                    {
                        if (string.IsNullOrEmpty(address))
                            address += " / ";
                        address += user.District.Name;
                    }
                    if (user.Province != null)
                    {
                        if (string.IsNullOrEmpty(address))
                            address += " / ";
                        address += user.Province.Name;
                    }
                    if (string.IsNullOrEmpty(address)) return null;
                    return address;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.ADDRESS:
                    return user.Address;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.MOBILENUMBER:
                    return user.PhoneNumber;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.PHONENUMBER:
                    return user.PhoneNumber;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.EMAIL:
                    return user.Email;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.FACEBOOK:
                    return null;
                default:
                    return null;
            }
        }

        private static async Task<string> GetValueAcademicDataSection(IConfigurationService configurationService, IStudentService studentService,IAcademicSummariesService academicSummariesService, ApplicationUser user, string question)
        {
            switch (question)
            {
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.ACADEMIC_DATA_SECTION.HOMEUNIVERSITY:
                    return GeneralHelpers.GetInstitutionName();
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.ACADEMIC_DATA_SECTION.UNIVERSITY_ADDRESS:
                    var config = await configurationService.GetByKey(ConstantHelpers.Configuration.General.INSTITUTION_ADDRESS);
                    return config?.Value?.ToString();
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.ACADEMIC_DATA_SECTION.WEBSITE:
                    var config2 = await configurationService.GetByKey(ConstantHelpers.Configuration.General.INSTITUTION_WEBSITE);
                    return config2?.Value?.ToString();
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.ACADEMIC_DATA_SECTION.FACULTY:
                    var student = await studentService.GetStudentByUser(user.Id);
                    return student.Career.Faculty.Name;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.ACADEMIC_DATA_SECTION.CAREER:
                    var student2 = await studentService.GetStudentByUser(user.Id);
                    return student2.Career.Name;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.ACADEMIC_DATA_SECTION.LASTACADEMICYEAR:
                    var student3 = await studentService.GetStudentByUser(user.Id);
                    return (student3.CurrentAcademicYear <= 10) ? ConstantHelpers.ACADEMIC_YEAR.TEXT[student3.CurrentAcademicYear] : student3.CurrentAcademicYear + "°";
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.ACADEMIC_DATA_SECTION.GRADE_AVERAGE:
                    var student4 = await studentService.GetStudentByUser(user.Id);
                    var summary = await academicSummariesService.GetAllWithIncludesByStudent(student4.Id);
                    return (summary.Count() > 0 ? summary.Average(x => x.WeightedAverageGrade).ToString("0.00") : "0.00");
                default:
                    return null;
            }
        }

        private static string GetValueCoordinatorDataSection(string question)
        {
            switch (question)
            {
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.COORDINATOR_DATA_SECTION.COORDINATORNAME:
                    return ConstantHelpers.COORDINATOR_DATA.NAME;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.COORDINATOR_DATA_SECTION.CHARGE:
                    return ConstantHelpers.COORDINATOR_DATA.CHARGE;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.COORDINATOR_DATA_SECTION.COORDINATOR_PHONENUMBER:
                    return ConstantHelpers.COORDINATOR_DATA.PHONENUMBER;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.COORDINATOR_DATA_SECTION.ANEXO:
                    return ConstantHelpers.COORDINATOR_DATA.ANEX;
                case ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.COORDINATOR_DATA_SECTION.EMAIL:
                    return ConstantHelpers.COORDINATOR_DATA.EMAIL;
                default:
                    return null;
            }
        }
    }
}
