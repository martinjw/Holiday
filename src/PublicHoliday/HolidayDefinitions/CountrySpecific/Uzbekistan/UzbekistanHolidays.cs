using System;
using System.Collections.Generic;
using System.Linq;
using PublicHoliday.HolidayDefinitions.Base;

namespace PublicHoliday.HolidayDefinitions.CountrySpecific.Uzbekistan
{
    /// <summary>Navruz - 21 March.</summary>
    public class Navruz : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public Navruz() : base(HolidayKeys.NavruzUZ, "Navruz", 3, 21) { }
    }

    /// <summary>
    /// Victory Day - 9 May, the name in Law No. 669-XII of 03.07.1992. Law No. 772-I of
    /// 15.04.1999 renamed it, see <see cref="RemembranceDay"/>.
    /// </summary>
    public class VictoryDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public VictoryDay() : base(HolidayKeys.VictoryDayUZ, "Victory Day", 5, 9) { }
    }

    /// <summary>Day of Remembrance and Honour - 9 May, since 1999.</summary>
    public class RemembranceDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public RemembranceDay() : base(HolidayKeys.RemembranceDayUZ, "Day of Remembrance and Honour", 5, 9) { }
    }

    /// <summary>
    /// Independence Day - 1 September. Independence was proclaimed on 31 August 1991; the holiday is
    /// in Law No. 669-XII of 03.07.1992.
    /// </summary>
    public class IndependenceDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public IndependenceDay() : base(HolidayKeys.IndependenceDayUZ, "Independence Day", 9, 1) { }
    }

    /// <summary>
    /// Teachers' and Mentors' Day - 1 October, added to the Labour Code by Law No. 367-I of
    /// 27.12.1996.
    /// </summary>
    public class TeachersDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public TeachersDay() : base(HolidayKeys.TeachersDayUZ, "Teachers' and Mentors' Day", 10, 1) { }
    }

    /// <summary>
    /// Constitution Day - 8 December, the day the Constitution was adopted in 1992 (resolution
    /// No. 724-XII of 08.12.1992), a day off from 1993.
    /// </summary>
    public class ConstitutionDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public ConstitutionDay() : base(HolidayKeys.ConstitutionDayUZ, "Constitution Day", 12, 8) { }
    }

    /// <summary>
    /// Eid al-Fitr (Roʻza hayit), one day. Its date is set each year by a resolution of the
    /// President on the advice of the Muslim Board of Uzbekistan. It is the Umm al-Qura date except
    /// in the years listed here, checked against the resolutions from 2006 on:
    /// https://lex.uz/docs/1535940 (2009), https://lex.uz/docs/2219961 (2013),
    /// https://lex.uz/docs/3238670 (2017), https://lex.uz/docs/4358664 (2019); the resolutions for
    /// 2011 and 2015 are not on lex.uz, those dates are from their publication in the press.
    /// </summary>
    public class EidAlFitr : Islamic.EidAlFitr
    {
        private static readonly Dictionary<DateTime, DateTime> Announced = new Dictionary<DateTime, DateTime>
        {
            { new DateTime(2009, 9, 20), new DateTime(2009, 9, 21) },
            { new DateTime(2011, 8, 30), new DateTime(2011, 8, 31) },
            { new DateTime(2013, 8, 8), new DateTime(2013, 8, 9) },
            { new DateTime(2015, 7, 17), new DateTime(2015, 7, 18) },
            { new DateTime(2017, 6, 25), new DateTime(2017, 6, 26) },
            { new DateTime(2019, 6, 4), new DateTime(2019, 6, 5) },
        };

        /// <summary>Creates the definition.</summary>
        public EidAlFitr() : base(1) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return base.GetDates(year).Select(d => Announced.TryGetValue(d, out var announced) ? announced : d);
        }
    }

    /// <summary>
    /// Eid al-Adha (Qurbon hayit), one day. Its date is set each year by a resolution of the
    /// President on the advice of the Muslim Board of Uzbekistan. It is the Umm al-Qura date except
    /// in the years listed here, checked against the resolutions from 2006 on:
    /// https://lex.uz/docs/2349152 (2006), https://lex.uz/docs/2354729 (2007),
    /// https://lex.uz/docs/3132006 (2016); the resolution for 2015 is not on lex.uz, that date is
    /// from its publication in the press.
    /// </summary>
    public class EidAlAdha : Islamic.EidAlAdha
    {
        private static readonly Dictionary<DateTime, DateTime> Announced = new Dictionary<DateTime, DateTime>
        {
            { new DateTime(2006, 12, 31), new DateTime(2006, 12, 30) },
            { new DateTime(2007, 12, 20), new DateTime(2007, 12, 19) },
            { new DateTime(2015, 9, 23), new DateTime(2015, 9, 24) },
            { new DateTime(2016, 9, 11), new DateTime(2016, 9, 12) },
        };

        /// <summary>Creates the definition.</summary>
        public EidAlAdha() : base(1) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return base.GetDates(year).Select(d => Announced.TryGetValue(d, out var announced) ? announced : d);
        }
    }

    /// <summary>
    /// Uzbekistan's rule for a holiday falling on a weekend. Article 208 of the Labour Code of
    /// 28.10.2022, in force since 30 April 2023: when a day off coincides with a non-working holiday,
    /// the day off moves to the working day after the holiday. On the five-day working week Saturday
    /// and Sunday are days off, so the holiday stays on its date and the next weekday that is neither
    /// a holiday nor an earlier moved day off is a day off as well (koʻchirilgan dam olish kuni). The
    /// Labour Code of 1995 had no such rule.
    /// </summary>
    public static class TransferredDaysOff
    {
        /// <summary>The day the Labour Code of 2022 took effect.</summary>
        public static readonly DateTime Since = new DateTime(2023, 4, 30);

        private static readonly Dictionary<string, string[]> TransferKeys = new Dictionary<string, string[]>
        {
            { HolidayKeys.NewYear, new[] { HolidayKeys.NewYearTransferredUZ, "New Year (transferred day off)" } },
            { HolidayKeys.WomensDay, new[] { HolidayKeys.WomensDayTransferredUZ, "International Women's Day (transferred day off)" } },
            { HolidayKeys.NavruzUZ, new[] { HolidayKeys.NavruzTransferredUZ, "Navruz (transferred day off)" } },
            { HolidayKeys.RemembranceDayUZ, new[] { HolidayKeys.RemembranceDayTransferredUZ, "Day of Remembrance and Honour (transferred day off)" } },
            { HolidayKeys.IndependenceDayUZ, new[] { HolidayKeys.IndependenceDayTransferredUZ, "Independence Day (transferred day off)" } },
            { HolidayKeys.TeachersDayUZ, new[] { HolidayKeys.TeachersDayTransferredUZ, "Teachers' and Mentors' Day (transferred day off)" } },
            { HolidayKeys.ConstitutionDayUZ, new[] { HolidayKeys.ConstitutionDayTransferredUZ, "Constitution Day (transferred day off)" } },
            { HolidayKeys.EidAlFitr, new[] { HolidayKeys.EidAlFitrTransferredUZ, "Eid al-Fitr (transferred day off)" } },
            { HolidayKeys.EidAlAdha, new[] { HolidayKeys.EidAlAdhaTransferredUZ, "Eid al-Adha (transferred day off)" } },
        };

        /// <summary>
        /// The days off moved from the weekend holidays in <paramref name="holidays"/>, in date order.
        /// Pass every holiday that can push a day off into the year: those of the year and of the end
        /// of the year before.
        /// </summary>
        public static IEnumerable<Holiday> For(IEnumerable<Holiday> holidays)
        {
            var list = holidays.OrderBy(h => h.HolidayDate).ToList();
            var holidayDates = new HashSet<DateTime>(list.Select(h => h.HolidayDate.Date));
            var taken = new HashSet<DateTime>();
            foreach (var holiday in list)
            {
                var date = holiday.HolidayDate.Date;
                string[] transfer;
                if (date < Since || !IsWeekend(date) || !TransferKeys.TryGetValue(holiday.HolidayKey, out transfer))
                    continue;
                var dayOff = date.AddDays(1);
                while (IsWeekend(dayOff) || holidayDates.Contains(dayOff) || taken.Contains(dayOff))
                    dayOff = dayOff.AddDays(1);
                taken.Add(dayOff);
                yield return new Holiday(dayOff, dayOff, transfer[0]) { EnglishName = transfer[1] };
            }
        }

        private static bool IsWeekend(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
        }
    }
}
