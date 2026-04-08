using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.TeacherEvaluationToken;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces
{
    public interface ITeacherEvaluationTokenRepository : IRepository<TeacherEvaluationToken>
    {
        string GenerateCode();
        string HashCode(string code);
        Task<ValidateCodeResponseTemplate> ValidateCode(string teacherId, Guid sectionId, Guid? evaluationId, Guid? courseUnitId, string code);
        Task<TeacherEvaluationToken> GetByFilters(string teacherId, Guid sectionId, Guid? evaluationId, Guid? courseUnitId);
    }
}
