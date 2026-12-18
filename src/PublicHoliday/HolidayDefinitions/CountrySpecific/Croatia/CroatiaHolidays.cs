using System;
using System.Collections.Generic;
using PublicHoliday.HolidayDefinitions;
using PublicHoliday.HolidayDefinitions.Base;

namespace PublicHoliday.HolidayDefinitions.CountrySpecific.Croatia
{
    /// <summary>
    /// National Day (Statehood Day, Dan državnosti) - 30 May; 25 June from 2002 to 2019
    /// (NN 96/2001, until NN 110/2019 moved it back from 2020).
    /// </summary>
    public class NationalDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public NationalDay() : base(HolidayKeys.NationalDayHR, "National Day", 5, 30) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return year >= 2002 && year <= 2019 ? new[] { new DateTime(year, 6, 25) } : base.GetDates(year);
        }
    }

    /// <summary>
    /// Independence Day (Dan neovisnosti) - 8 October, a public holiday from 2002 (NN 96/2001)
    /// to 2019; a memorial day only from 2020 (NN 110/2019).
    /// </summary>
    public class IndependenceDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public IndependenceDay() : base(HolidayKeys.IndependenceDayHR, "Independence Day", 10, 8)
        {
            AppliesInYear = year => year >= 2002 && year <= 2019;
        }
    }

    /// <summary>Anti-Fascist Struggle Day - 22 June.</summary>
    public class AntiFascistStruggleDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public AntiFascistStruggleDay() : base(HolidayKeys.AntiFascistStruggleDayHR, "Anti-Fascist Struggle Day", 6, 22) { }
    }

    /// <summary>Victory and Homeland Thanksgiving Day - 5 August.</summary>
    public class VictoryDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public VictoryDay() : base(HolidayKeys.VictoryDayHR, "Victory and Homeland Thanksgiving Day", 8, 5) { }
    }

    /// <summary>Remembrance Day - 18 November, from 2020 (NN 110/2019).</summary>
    public class RemembranceDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public RemembranceDay() : base(HolidayKeys.RemembranceDayHR, "Remembrance Day", 11, 18)
        {
            AppliesInYear = year => year >= 2020;
        }
    }
}
