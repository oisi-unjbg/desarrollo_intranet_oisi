using AKDEMIC.LAURASSIA.Helpers;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace AKDEMIC.LAURASSIA.Extensions
{
    public static class IRequestCookieCollectionExtensions
    {
        public static bool IsOnUserProfile(this IRequestCookieCollection _cookies)
        {
            if (_cookies.FirstOrDefault(x => x.Key == ConstantHelpers.TEMPORAL_STUDENT_ROLE).Value != ConstantHelpers.ROLE_STUDENT)
            {
                return false;
            }

            return true;
        }
    }
}
