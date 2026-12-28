using System;
using System.Collections.Generic;
using System.Linq;
using PublicHoliday.HolidayDefinitions;
using PublicHoliday.HolidayDefinitions.Base;

namespace PublicHoliday.HolidayDefinitions.CountrySpecific.Kazakhstan
{
    /// <summary>Nauryz, first day - 21 March.</summary>
    public class NauryzFirstDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public NauryzFirstDay() : base(HolidayKeys.NauryzKZ1, "Nauryz", 3, 21) { }
    }

    /// <summary>Nauryz, second day - 22 March.</summary>
    public class NauryzSecondDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public NauryzSecondDay() : base(HolidayKeys.NauryzKZ2, "Nauryz Holiday", 3, 22) { }
    }

    /// <summary>Nauryz, third day - 23 March.</summary>
    public class NauryzThirdDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public NauryzThirdDay() : base(HolidayKeys.NauryzKZ3, "Nauryz Holiday", 3, 23) { }
    }

    /// <summary>Kazakhstan People's Unity Day - 1 May.</summary>
    public class NationUnityDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public NationUnityDay() : base(HolidayKeys.NationUnityDayKZ, "Kazakhstan People's Unity Day", 5, 1) { }
    }

    /// <summary>Defender of the Fatherland Day - 7 May.</summary>
    public class DefenderDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public DefenderDay() : base(HolidayKeys.DefenderDayKZ, "Defender of the Fatherland Day", 5, 7) { }
    }

    /// <summary>Victory Day - 9 May.</summary>
    public class VictoryDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public VictoryDay() : base(HolidayKeys.VictoryDayKZ, "Victory Day", 5, 9) { }
    }

    /// <summary>Capital Day - 6 July.</summary>
    public class CapitalDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public CapitalDay() : base(HolidayKeys.CapitalDayKZ, "Capital Day", 7, 6) { }
    }

    /// <summary>
    /// Constitution Day - 30 August until 2025, 15 March from 2027. Law 306-VIII moved it with effect
    /// from 1 July 2026: after that year's 15 March and before its 30 August, so 2026 has none.
    /// </summary>
    public class ConstitutionDay : HolidayDefinition
    {
        /// <summary>Creates the definition.</summary>
        public ConstitutionDay() : base(HolidayKeys.ConstitutionDayKZ, "Constitution Day") { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            if (year <= 2025)
            {
                yield return new DateTime(year, 8, 30);
            }
            else if (year >= 2027)
            {
                yield return new DateTime(year, 3, 15);
            }
        }
    }

    /// <summary>Republic Day - 25 October.</summary>
    public class RepublicDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public RepublicDay() : base(HolidayKeys.RepublicDayKZ, "Republic Day", 10, 25) { }
    }

    /// <summary>
    /// Kurban Ait (Eid al-Adha), the first day only. It is the Umm al-Qura date except in 2015 and
    /// 2016, when it was celebrated a day later. Future dates are estimates and can be a day off.
    /// </summary>
    public class KurbanAitDay : Islamic.IslamicHolidayDefinition
    {
        private static readonly Dictionary<DateTime, DateTime> Announced = new Dictionary<DateTime, DateTime>
        {
            { new DateTime(2015, 9, 23), new DateTime(2015, 9, 24) },
            { new DateTime(2016, 9, 11), new DateTime(2016, 9, 12) },
        };

        /// <summary>Creates the definition.</summary>
        public KurbanAitDay() : base(HolidayKeys.KurbanAitKZ, "Kurban Ait", 12, 10, 1) { }

        /// <summary>The first Kurban Ait in the given year (2006 has a second one, on 31 December).</summary>
        public static DateTime FirstInYear(int year)
        {
            return new KurbanAitDay().GetDates(year).First();
        }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return base.GetDates(year).Select(d => Announced.TryGetValue(d, out var announced) ? announced : d);
        }
    }

    /// <summary>First President Day - 1 December.</summary>
    public class FirstPresidentDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public FirstPresidentDay() : base(HolidayKeys.FirstPresidentDayKZ, "First President Day", 12, 1) { }
    }

    /// <summary>Independence Day - 16 December.</summary>
    public class IndependenceDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public IndependenceDay() : base(HolidayKeys.IndependenceDayKZ, "Independence Day", 12, 16) { }
    }

    /// <summary>Independence Day holiday (second day) - 17 December.</summary>
    public class IndependenceDaySecond : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public IndependenceDaySecond() : base(HolidayKeys.IndependenceDaySecondKZ, "Independence Day Holiday", 12, 17) { }
    }
}
