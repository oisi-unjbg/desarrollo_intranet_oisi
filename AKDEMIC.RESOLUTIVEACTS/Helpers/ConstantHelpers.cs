namespace AKDEMIC.RESOLUTIVEACTS.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public class Project
        {
            public const string NAME = "Gestión de Actos Resolutivos Institucionales";
        }

        public const string RESOLUTIONNUMBERPATTERN = @"^[\S]{5}(-20)[\S]{2}(-SEGE-UN\/JBG)$";
    }
}
