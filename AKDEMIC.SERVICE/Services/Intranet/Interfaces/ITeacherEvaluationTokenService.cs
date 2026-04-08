using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.TeacherEvaluationToken;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Intranet.Interfaces
{
    public interface ITeacherEvaluationTokenService
    {
        Task Insert(TeacherEvaluationToken entity);
        Task Update(TeacherEvaluationToken entity);
        Task Add(TeacherEvaluationToken entity);
        Task<ValidateCodeResponseTemplate> ValidateCode(string teacherId, Guid sectionId, Guid? evaluationId, Guid? courseUnitId, string code);
        Task<TeacherEvaluationToken> GetByFilters(string teacherId, Guid sectionId, Guid? evaluationId, Guid? courseUnitId);
        string GenerateCode();
        string HashCode(string code);
    }
}
