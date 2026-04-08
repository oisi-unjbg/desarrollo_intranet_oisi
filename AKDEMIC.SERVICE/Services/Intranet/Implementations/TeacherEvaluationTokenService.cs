using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.TeacherEvaluationToken;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Intranet.Implementations
{
    public class TeacherEvaluationTokenService : ITeacherEvaluationTokenService
    {
        private readonly ITeacherEvaluationTokenRepository _repository;

        public TeacherEvaluationTokenService(ITeacherEvaluationTokenRepository repository)
        {
            _repository = repository;
        }

        public async Task Add(TeacherEvaluationToken entity)
            => await _repository.Add(entity);

        public string GenerateCode()
            => _repository.GenerateCode();

        public async Task<TeacherEvaluationToken> GetByFilters(string teacherId, Guid sectionId, Guid? evaluationId, Guid? courseUnitId)
            => await _repository.GetByFilters(teacherId, sectionId, evaluationId, courseUnitId);

        public string HashCode(string code)
            => _repository.HashCode(code);

        public async Task Insert(TeacherEvaluationToken entity)
            => await _repository.Insert(entity);

        public async Task Update(TeacherEvaluationToken entity)
            => await _repository.Update(entity);

        public async Task<ValidateCodeResponseTemplate> ValidateCode(string teacherId, Guid sectionId, Guid? evaluationId, Guid? courseUnitId, string code)
            => await _repository.ValidateCode(teacherId, sectionId, evaluationId, courseUnitId, code);
    }
}
