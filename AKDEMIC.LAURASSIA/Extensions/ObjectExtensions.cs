using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AKDEMIC.LAURASSIA.Extensions
{
    public static class ObjectExtensions
    {

        public static DateTime ToDateTime(this object val)
        {
            return ToDateTime(val, DateTime.MinValue);
        }

        public static DateTime ToDateTime(this object val, DateTime def)
        {
            try
            {
                DateTime reval = DateTime.MinValue;

                if (DateTime.TryParse(val.ToString(), out reval))
                    return reval;
            }
            catch (Exception)
            {
            }

            return def;
        }

        public static string ToFileSize(this long? val)
        {
            if (!val.HasValue)
            {
                return "0B";
            }

            if (val.Value < 1000)
            {
                return $"{val.Value} B";
            }
            else if (val.Value < 1000 * 1000)
            {
                var number = (val.Value / 1000.0).ToString("0.000");
                return $"{number} KB";
            }
            else if (val.Value < 1000 * 1000 * 1000)
            {
                var number = (val.Value / 1000000.0).ToString("0.000");
                return $"{number} MB";
            }

            return "-";
        }

        public static string ToJson(this object val)
        {
            return JsonConvert.SerializeObject(val, Formatting.Indented, new JsonSerializerSettings() { PreserveReferencesHandling = PreserveReferencesHandling.None, ReferenceLoopHandling = ReferenceLoopHandling.Ignore, ObjectCreationHandling = ObjectCreationHandling.Reuse });
        }

        public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source)
        {
            var random = new Random();
            T[] elements = source.ToArray();
            for (int i = elements.Length - 1; i >= 0; i--)
            {
                int swapIndex = random.Next(i + 1);
                yield return elements[swapIndex];
                elements[swapIndex] = elements[i];
            }
        }
    }
}
