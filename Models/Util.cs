using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TimeBookingSystem.Models
{
    public class Util
    {
        public static DateTime GetFirstDateOfWeek(DateTime dayInWeek, DayOfWeek firstDay)
        {
            DateTime firstDayInWeek = dayInWeek.Date;
            int DayNo = Convert.ToInt16(firstDayInWeek.DayOfWeek);

            if (DayNo == 0)
                firstDayInWeek = firstDayInWeek.AddDays(-6);
            else
                firstDayInWeek = firstDayInWeek.AddDays(1 - DayNo);

            return firstDayInWeek;
        }
    }
}