using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Helpers
{
    public class DateCantBeLaterAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (!string.IsNullOrEmpty(value?.ToString()))
            {
                if (ConvertHelpers.DatepickerToDatetime(value?.ToString()) > DateTime.Today)
                {
                    return false;
                }
                return true;
            }
            return false;
        }
    }
    public class DateCantBeEarlierAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (!string.IsNullOrEmpty(value?.ToString()))
            {
                if (ConvertHelpers.DatepickerToDatetime(value?.ToString()) < DateTime.Today)
                {
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}
