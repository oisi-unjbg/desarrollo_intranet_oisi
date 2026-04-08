using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Extensions
{
    public class EpPlusExtension
    {
        public static string GetWord(int i)
        {
            int dividend = i;
            string columnName = String.Empty;
            int modulo;

            while (dividend > 0)
            {
                modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
                dividend = (int)((dividend - modulo) / 26);
            }

            return columnName;
        }
    }
}
