namespace AKDEMIC.TUTORING.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const int CONSTANT_CODE = ConstantHelpers.Solution.Tutoring;
            public const byte CONSTANT_CODE_FORUM_COORDINATOR = ConstantHelpers.Solution.Forum_Tutoring_Coordinator;
            public const byte CONSTANT_CODE_FORUM_TUTOR = ConstantHelpers.Solution.Forum_Tutoring_Tutor;
            public const string NAME = "Gestión de Tutorías";
            public const string PUBLISHED_URL = "https://sigau-tutoria.akdemic.com";
            public const string URLBASE = "https://sigau-tutoria.akdemic.com";
        }

        public static class TUTORING_PLAN
        {
            public const string TEMPLATE_FILE_NAME = "PLANTILLA_TUTORIAS";
            public const string TEMPLATE_FILE_NAME_CAREER = "PLANTILLA_TUTORIAS_ESCUELA";
        }
    }
}
