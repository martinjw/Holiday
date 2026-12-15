using System;
using System.Collections.Generic;
using PublicHoliday.HolidayDefinitions;
using PublicHoliday.HolidayDefinitions.Christian;
using PublicHoliday.HolidayDefinitions.Base;

namespace PublicHoliday.HolidayDefinitions.CountrySpecific.Denmark
{
    /// <summary>Constitution Day - 5 June.</summary>
    public class ConstitutionDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public ConstitutionDay() : base(HolidayKeys.ConstitutionDayDK, "Constitution Day", 6, 5) { }
    }

    /// <summary>
    /// Store Bededag (General Prayer Day) - the 4th Friday after Easter (easter + 26 days).
    /// Abolished as a public holiday from 2024.
    /// </summary>
    public class GeneralPrayerDay : EasterRelativeHoliday
    {
        /// <summary>Creates the definition.</summary>
        public GeneralPrayerDay() : base(HolidayKeys.GeneralPrayerDayDK, "General Prayer Day", 26)
        {
            AppliesInYear = Until2023;
        }

        private static bool Until2023(int year)
        {
            return year < 2024;
        }
    }

    /// <summary>The day after Ascension (a bank holiday when opted in) - easter + 40 days.</summary>
    public class DayAfterAscension : EasterRelativeHoliday
    {
        /// <summary>Creates the definition.</summary>
        public DayAfterAscension() : base(HolidayKeys.DayAfterAscensionDK, "Day after Ascension", 40) { }
    }

    /// <summary>Flag Day (Flaggdagur) in the Faroe Islands - 25 April.</summary>
    public class FaroeIslandsFlagDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public FaroeIslandsFlagDay() : base(HolidayKeys.FlagDayFaroeIslandsDK, "Flag Day", 4, 25) { }
    }

    /// <summary>National Day (Ullortuneq) in Greenland - 21 June, the summer solstice. Introduced in 1983.</summary>
    public class GreenlandNationalDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public GreenlandNationalDay() : base(HolidayKeys.NationalDayGreenlandDK, "National Day", 6, 21)
        {
            AppliesInYear = From1983;
        }

        private static bool From1983(int year)
        {
            return year >= 1983;
        }
    }

    /// <summary>St Olaf's Eve (Ólavsøkuaftan) in the Faroe Islands - 28 July.</summary>
    public class SaintOlafsEve : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public SaintOlafsEve() : base(HolidayKeys.SaintOlafsEveFaroeIslandsDK, "St Olaf's Eve", 7, 28) { }
    }

    /// <summary>St Olaf's Day (Ólavsøkudagur), the Faroese national day - 29 July.</summary>
    public class SaintOlafsDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public SaintOlafsDay() : base(HolidayKeys.SaintOlafsDayFaroeIslandsDK, "St Olaf's Day", 7, 29) { }
    }
}
