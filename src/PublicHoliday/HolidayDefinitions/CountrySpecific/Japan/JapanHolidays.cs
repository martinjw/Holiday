using System;
using System.Collections.Generic;
using System.Linq;
using PublicHoliday.HolidayDefinitions.Base;

namespace PublicHoliday.HolidayDefinitions.CountrySpecific.Japan
{
    /// <summary>
    /// The Japanese substitute-holiday rule (振替休日 furikae kyūjitsu): a holiday falling on a
    /// Sunday is observed the next Monday.
    /// </summary>
    internal static class JapanWeekendRule
    {
        internal static DateTime SundayToMonday(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Sunday ? date.AddDays(1) : date;
        }
    }

    /// <summary>Coming of Age Day (成人の日 Seijin no Hi) - second Monday of January.</summary>
    public class ComingOfAgeDay : NthWeekdayHoliday
    {
        /// <summary>Creates the definition.</summary>
        public ComingOfAgeDay() : base(HolidayKeys.ComingOfAgeDayJP, "Coming Of Age Day", 1, DayOfWeek.Monday, 2) { }
    }

    /// <summary>Foundation Day (建国記念の日 Kenkoku Kinen no Hi) - 11 February.</summary>
    public class FoundationDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public FoundationDay() : base(HolidayKeys.FoundationDayJP, "Foundation Day", 2, 11)
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
        }
    }

    /// <summary>
    /// Vernal Equinox Day (春分の日 Shunbun no Hi) - 20 or 21 March, from the year-banded
    /// approximation at https://ja.wikipedia.org/wiki/春分の日 (1900-2299).
    /// </summary>
    public class VernalEquinoxDay : HolidayDefinition
    {
        /// <summary>Creates the definition.</summary>
        public VernalEquinoxDay() : base(HolidayKeys.VernalEquinoxDayJP, "Vernal Equinox Day")
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
        }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            var yearModuloFour = year % 4;
            if (year >= 1960 && year <= 1991)
            {
                yield return yearModuloFour == 0 ? new DateTime(year, 3, 20) : new DateTime(year, 3, 21);
            }
            else if (year >= 1992 && year <= 2023)
            {
                yield return yearModuloFour == 0 || yearModuloFour == 1 ? new DateTime(year, 3, 20) : new DateTime(year, 3, 21);
            }
            else if (year >= 2024 && year <= 2055)
            {
                yield return yearModuloFour == 3 ? new DateTime(year, 3, 21) : new DateTime(year, 3, 20);
            }
            else
            {
                // May be not precise
                yield return new DateTime(year, 3, 20);
            }
        }
    }

    /// <summary>Shōwa Day (昭和の日 Shōwa no Hi) - 29 April, start of Golden Week.</summary>
    public class ShowaDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public ShowaDay() : base(HolidayKeys.ShowaDayJP, "Shōwa Day", 4, 29)
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
        }
    }

    /// <summary>
    /// Constitution Memorial Day (憲法記念日 Kenpō Kinenbi) - 3 May. In Golden Week a Sunday can
    /// push one holiday into the next, so the substitute day cascades past Greenery Day and
    /// Children's Day.
    /// </summary>
    public class ConstitutionMemorialDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public ConstitutionMemorialDay() : base(HolidayKeys.ConstitutionMemorialDayJP, "Constitution Memorial Day", 5, 3)
        {
            ObservedDateRule = Observed;
        }

        internal static DateTime Observed(DateTime date)
        {
            var observed = JapanWeekendRule.SundayToMonday(date);
            if (GreeneryDay.Observed(new DateTime(observed.Year, 5, 4)) == observed)
                observed = observed.AddDays(1);
            if (ChildrensDay.Observed(new DateTime(observed.Year, 5, 5)) == observed)
                observed = observed.AddDays(1);
            return observed;
        }
    }

    /// <summary>Greenery Day (みどりの日 Midori no Hi) - 4 May; its substitute day cascades past Children's Day.</summary>
    public class GreeneryDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public GreeneryDay() : base(HolidayKeys.GreeneryDayJP, "Greenery Day", 5, 4)
        {
            ObservedDateRule = Observed;
        }

        internal static DateTime Observed(DateTime date)
        {
            var observed = JapanWeekendRule.SundayToMonday(date);
            if (ChildrensDay.Observed(new DateTime(observed.Year, 5, 5)) == observed)
                observed = observed.AddDays(1);
            return observed;
        }
    }

    /// <summary>Children's Day (こどもの日 Kodomo no Hi) - 5 May.</summary>
    public class ChildrensDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public ChildrensDay() : base(HolidayKeys.ChildrensDayJP, "Children's Day", 5, 5)
        {
            ObservedDateRule = Observed;
        }

        internal static DateTime Observed(DateTime date)
        {
            return JapanWeekendRule.SundayToMonday(date);
        }
    }

    /// <summary>
    /// Marine Day (海の日 Umi no Hi) - third Monday of July. Moved for the Tokyo Olympics to
    /// 23 July 2020 and 22 July 2021 (Act on Special Measures for the Tokyo Olympic and
    /// Paralympic Games, article 32).
    /// </summary>
    public class MarineDay : NthWeekdayHoliday
    {
        /// <summary>Creates the definition.</summary>
        public MarineDay() : base(HolidayKeys.MarineDayJP, "Marine Day", 7, DayOfWeek.Monday, 3) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            if (year == 2020) return new[] { new DateTime(2020, 7, 23) };
            if (year == 2021) return new[] { new DateTime(2021, 7, 22) };
            return base.GetDates(year);
        }
    }

    /// <summary>
    /// Mountain Day (山の日 Yama no Hi) - 11 August, from 2016 onwards. Moved for the Tokyo
    /// Olympics to 10 August 2020 and 8 August 2021 (a Sunday, so observed on 9 August).
    /// </summary>
    public class MountainDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public MountainDay() : base(HolidayKeys.MountainDayJP, "Mountain Day", 8, 11)
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
            AppliesInYear = Since2016;
        }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            if (year == 2020) return new[] { new DateTime(2020, 8, 10) };
            if (year == 2021) return new[] { new DateTime(2021, 8, 8) };
            return base.GetDates(year);
        }

        private static bool Since2016(int year)
        {
            return year >= 2016;
        }
    }

    /// <summary>
    /// Respect for the Aged Day (敬老の日 Keirō no Hi) - third Monday of September from 2003;
    /// 15 September before that.
    /// </summary>
    public class RespectForTheAgedDay : NthWeekdayHoliday
    {
        /// <summary>Creates the definition.</summary>
        public RespectForTheAgedDay() : base(HolidayKeys.RespectForTheAgedDayJP, "Respect For The Aged Day", 9, DayOfWeek.Monday, 3)
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
        }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return year < 2003 ? new[] { new DateTime(year, 9, 15) } : base.GetDates(year);
        }
    }

    /// <summary>
    /// Autumnal Equinox Day (秋分の日 Shūbun no Hi) - 22 or 23 September, from the year-banded
    /// approximation at https://ja.wikipedia.org/wiki/秋分の日 (1900-2299).
    /// </summary>
    public class AutumnalEquinoxDay : HolidayDefinition
    {
        /// <summary>Creates the definition.</summary>
        public AutumnalEquinoxDay() : base(HolidayKeys.AutumnalEquinoxDayJP, "Autumnal Equinox Day")
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
        }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            var yearModuloFour = year % 4;
            if (year >= 1980 && year <= 2011)
            {
                yield return new DateTime(year, 9, 23);
            }
            else if (year >= 2012 && year <= 2043)
            {
                yield return yearModuloFour == 0 ? new DateTime(year, 9, 22) : new DateTime(year, 9, 23);
            }
            else if (year >= 2044 && year <= 2075)
            {
                yield return yearModuloFour == 0 || yearModuloFour == 1 ? new DateTime(year, 9, 22) : new DateTime(year, 9, 23);
            }
            else
            {
                // May be not precise
                yield return new DateTime(year, 9, 23);
            }
        }
    }

    /// <summary>
    /// Health and Sports Day (体育の日 Taiiku no Hi; Sports Day, スポーツの日, from 2020) - second
    /// Monday of October. Moved for the Tokyo Olympics to 24 July 2020 and 23 July 2021.
    /// </summary>
    public class HealthAndSportsDay : NthWeekdayHoliday
    {
        /// <summary>Creates the definition.</summary>
        public HealthAndSportsDay() : base(HolidayKeys.HealthAndSportsDayJP, "Health And Sports Day", 10, DayOfWeek.Monday, 2) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            if (year == 2020) return new[] { new DateTime(2020, 7, 24) };
            if (year == 2021) return new[] { new DateTime(2021, 7, 23) };
            return base.GetDates(year);
        }
    }

    /// <summary>Culture Day (文化の日 Bunka no Hi) - 3 November.</summary>
    public class CultureDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public CultureDay() : base(HolidayKeys.CultureDayJP, "Culture Day", 11, 3)
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
        }
    }

    /// <summary>Labour Thanksgiving Day (勤労感謝の日 Kinrō Kansha no Hi) - 23 November.</summary>
    public class LabourThanksgivingDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public LabourThanksgivingDay() : base(HolidayKeys.LabourThanksgivingDayJP, "Labour Thanksgiving Day", 11, 23)
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
        }
    }

    /// <summary>
    /// The Emperor's Birthday (天皇誕生日 Tennō Tanjōbi) - 23 February for Emperor Naruhito from
    /// 2020; 23 December for Emperor Akihito before that. There was none in 2019: Emperor Akihito
    /// abdicated on 30 April 2019, before his birthday.
    /// </summary>
    public class EmperorsBirthday : HolidayDefinition
    {
        /// <summary>Creates the definition.</summary>
        public EmperorsBirthday() : base(HolidayKeys.EmperorsBirthdayJP, "Emperor's Birthday")
        {
            ObservedDateRule = JapanWeekendRule.SundayToMonday;
        }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            if (year == 2019) yield break;
            yield return year >= 2020 ? new DateTime(year, 2, 23) : new DateTime(year, 12, 23);
        }
    }

    /// <summary>Enthronement Day (即位の日) of Emperor Naruhito - one-off, 1 May 2019 (Act No. 99 of 2018).</summary>
    public class EnthronementDay2019 : OneOffHoliday
    {
        /// <summary>Creates the definition.</summary>
        public EnthronementDay2019() : base(HolidayKeys.EnthronementDayJP2019, "Enthronement Day", new DateTime(2019, 5, 1)) { }
    }

    /// <summary>
    /// Enthronement Ceremony Day (即位礼正殿の儀の行われる日) of Emperor Naruhito - one-off,
    /// 22 October 2019 (Act No. 99 of 2018).
    /// </summary>
    public class EnthronementCeremonyDay2019 : OneOffHoliday
    {
        /// <summary>Creates the definition.</summary>
        public EnthronementCeremonyDay2019() : base(HolidayKeys.EnthronementCeremonyDayJP2019, "Enthronement Ceremony Day", new DateTime(2019, 10, 22)) { }
    }

    /// <summary>
    /// National Holiday (国民の休日 Kokumin no Kyūjitsu): a day between two national holidays
    /// that is not a holiday itself is a holiday too (National Holidays Act, article 3(3)), such as
    /// 22 September 2026 between Respect for the Aged Day and Autumnal Equinox Day, or 30 April
    /// and 2 May 2019 around Enthronement Day.
    /// </summary>
    public class NationalHoliday : HolidayDefinition
    {
        private readonly HolidayDefinition[] _nationalHolidays;

        /// <summary>Creates the definition.</summary>
        /// <param name="nationalHolidays">The national holidays whose dates the day falls between.</param>
        public NationalHoliday(params HolidayDefinition[] nationalHolidays) : base(HolidayKeys.NationalHolidayJP, "National Holiday")
        {
            _nationalHolidays = nationalHolidays;
        }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            var holidays = _nationalHolidays.SelectMany(definition => definition.Build(year)).ToList();
            var dates = new HashSet<DateTime>(holidays.Select(holiday => holiday.HolidayDate));
            var daysOff = new HashSet<DateTime>(holidays.Select(holiday => holiday.ObservedDate));
            daysOff.UnionWith(dates);
            foreach (var date in dates.OrderBy(date => date))
            {
                var between = date.AddDays(1);
                if (dates.Contains(between.AddDays(1)) && !daysOff.Contains(between))
                {
                    yield return between;
                }
            }
        }
    }
}
