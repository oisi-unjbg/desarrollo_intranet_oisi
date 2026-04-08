using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.TeacherEvaluationToken;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Algorithm;
using Org.BouncyCastle.Utilities;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations
{
    public class TeacherEvaluationTokenRepository : Repository<TeacherEvaluationToken>, ITeacherEvaluationTokenRepository
    {
        public TeacherEvaluationTokenRepository(
            AkdemicContext context
            ) : base(context)
        {

        }
        public async Task<TeacherEvaluationToken> GetByFilters(string teacherId, Guid sectionId, Guid? evaluationId, Guid? courseUnitId)
        {
            var query = _context.TeacherEvaluationTokens.Where(x => x.TeacherId == teacherId && x.SectionId == sectionId);

            if (evaluationId.HasValue)
                query = query.Where(x => x.EvaluationId == evaluationId);

            if (courseUnitId.HasValue)
                query = query.Where(x => x.CourseUnitId == courseUnitId);

            return await query.FirstOrDefaultAsync();

        }

        public string GenerateCode()
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            const int size = 6;

            using (var crypto = RandomNumberGenerator.Create())
            {
                byte[] data = new byte[size];

                byte[] buffer = null;

                int maxRandom = byte.MaxValue - ((byte.MaxValue + 1) % chars.Length);

                crypto.GetBytes(data);

                char[] result = new char[size];

                for (int i = 0; i < size; i++)
                {
                    byte value = data[i];

                    while (value > maxRandom)
                    {
                        if (buffer == null)
                        {
                            buffer = new byte[1];
                        }

                        crypto.GetBytes(buffer);
                        value = buffer[0];
                    }

                    result[i] = chars[value % chars.Length];
                }

                return new string(result);
            }
        }

        public string HashCode(string code)
        {
            using (var sha = SHA512.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(code);
                var hash = sha.ComputeHash(bytes);
                var hashString = Convert.ToBase64String(hash);
                return hashString;
            }
        }

        private bool VerifyCodeHash(string codeHash, string code)
        {
            using (var sha = SHA512.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(code);
                var toValidateHash = sha.ComputeHash(bytes);

                var bytesHash = Convert.FromBase64String(codeHash);
                return bytesHash.SequenceEqual(toValidateHash);
            }
        }

        public async Task<ValidateCodeResponseTemplate> ValidateCode(string teacherId, Guid sectionId, Guid? evaluationId, Guid? courseUnitId, string code)
        {
            var result = new ValidateCodeResponseTemplate();

            var teacherEvaluationToken = await GetByFilters(teacherId, sectionId, evaluationId, courseUnitId);

            if (teacherEvaluationToken == null)
            {
                result.Message = "No se asignó un código.";
                return result;
            }

            if (!VerifyCodeHash(teacherEvaluationToken.CodeHash, code))
            {
                result.Message = "Código inválido.";
                return result;
            }

            if (DateTime.UtcNow > teacherEvaluationToken.ExpirationDate)
            {
                result.Message = "El código ingresado ha expirado.";
                return result;
            }

            result.Succeeded = true;
            return result;
        }
    }
}
