using System;
using System.Collections.Generic;

namespace AKDEMIC.INDICATORS.Helpers
{
    public static class ScoreCardHelper
    {


        #region OPERATION

        public static decimal Result(decimal value, decimal score)
        {
            if (value == 0 && score == 0)
            {
                return 100;
            }

            if (value <= 0 || score <= 0)
            {
                return 0;
            }

            try
            {
                return value * 100 / score;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public static decimal SubTotal(decimal value, int count)
        {
            if (count == 0)
            {
                return -1;
            }

            if (value <= 0)
            {
                return 0;
            }

            try
            {
                return value / count;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        #endregion

        #region MODELS
        public class RootObject_1
        {
            public int result { get; set; }
        }

        public class Result_3
        {
            public string biblioteca { get; set; }
            public string cantidad { get; set; }
        }

        public class RootObject_3
        {
            public List<Result_3> result { get; set; }
        }

        public class Result_4
        {
            public string carrera { get; set; }
            public string cantidad { get; set; }
        }

        public class RootObject_4
        {
            public List<Result_4> result { get; set; }
        }

        #endregion   
    }
}
