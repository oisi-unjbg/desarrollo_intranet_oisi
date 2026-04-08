namespace AKDEMIC.RESOLUTIVEACTS.Extensions
{
    public static class StringExtensions
    {
        //public static bool CleanContains(this string value, string partOfString)
        //{
        //    if (string.IsNullOrEmpty(value))
        //        return false;

        //    if (string.IsNullOrEmpty(partOfString))
        //        return true;

        //    return value.ToLower().RemoveAccents().Trim().Contains(partOfString.ToLower().RemoveAccents().Trim());
        //}

        //public static bool CleanContains(this string[] array, string partOfString)
        //{
        //    for (int i = 0; i < array.Length; i++)
        //    {
        //        if (array[i].RemoveAccents().CleanContains(partOfString))
        //        {
        //            return true;
        //        };
        //    }

        //    return false;
        //}

        //public static bool SplitContains(this string array, string[] otherArray)
        //{
        //    var results = new bool[otherArray.Length];

        //    for (int j = 0; j < otherArray.Length; j++)
        //    {
        //        results[j] = array.CleanContains(otherArray[j]);
        //    }

        //    if (results.Any(x => !x))
        //        return false;

        //    return true;
        //}

        //public static string RemoveAccents(this string value)
        //{
        //    var a = new Regex("[á|à|ä|â]", RegexOptions.Compiled);
        //    var e = new Regex("[é|è|ë|ê]", RegexOptions.Compiled);
        //    var i = new Regex("[í|ì|ï|î]", RegexOptions.Compiled);
        //    var o = new Regex("[ó|ò|ö|ô]", RegexOptions.Compiled);
        //    var u = new Regex("[ú|ù|ü|û]", RegexOptions.Compiled);
        //    value = a.Replace(value, "a");
        //    value = e.Replace(value, "e");
        //    value = i.Replace(value, "i");
        //    value = o.Replace(value, "o");
        //    value = u.Replace(value, "u");
        //    return value;
        //}
    }
}
