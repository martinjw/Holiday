using System;
using System.Collections.Generic;
using PublicHoliday.HolidayDefinitions.Base;
using PublicHoliday.HolidayDefinitions.Islamic;

namespace PublicHoliday.HolidayDefinitions.CountrySpecific.Pakistan
{
    /// <summary>Kashmir Solidarity Day - 5 February, since 1990.</summary>
    public class KashmirSolidarityDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public KashmirSolidarityDay() : base(HolidayKeys.KashmirSolidarityDayPK, "Kashmir Solidarity Day", 2, 5) { }
    }

    /// <summary>Pakistan Day - 23 March, the Lahore Resolution of 1940 and the Constitution of 1956.</summary>
    public class PakistanDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public PakistanDay() : base(HolidayKeys.PakistanDayPK, "Pakistan Day", 3, 23) { }
    }

    /// <summary>
    /// Youm-e-Takbeer - 28 May, the nuclear tests of 1998. The Prime Minister first declared it a
    /// public holiday for 2024; it has been in the Cabinet Division's annual list since 2025.
    /// </summary>
    public class YoumETakbeer : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public YoumETakbeer() : base(HolidayKeys.YoumETakbeerPK, "Youm-e-Takbeer", 5, 28) { }
    }

    /// <summary>Independence Day - 14 August.</summary>
    public class IndependenceDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public IndependenceDay() : base(HolidayKeys.IndependenceDayPK, "Independence Day", 8, 14) { }
    }

    /// <summary>
    /// Iqbal Day - 9 November, the birthday of Muhammad Iqbal. Not a holiday from 2015 to 2021;
    /// restored in 2022.
    /// </summary>
    public class IqbalDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public IqbalDay() : base(HolidayKeys.IqbalDayPK, "Iqbal Day", 11, 9) { }
    }

    /// <summary>Quaid-e-Azam Day - 25 December, the birthday of Muhammad Ali Jinnah.</summary>
    public class QuaidEAzamDay : FixedDateHoliday
    {
        /// <summary>Creates the definition.</summary>
        public QuaidEAzamDay() : base(HolidayKeys.QuaidEAzamDayPK, "Quaid-e-Azam Day", 12, 25) { }
    }

    /// <summary>
    /// The days the Federal Government announced for Pakistan's Islamic holidays after the moon
    /// sighting, from the Cabinet Division and State Bank of Pakistan notifications. They are often
    /// a day after the Umm al-Qura date, and an Eid can last two or three days.
    /// </summary>
    internal static class Announced
    {
        internal static readonly Dictionary<int, DateTime[]> EidAlFitr = new Dictionary<int, DateTime[]>
        {
            { 2020, Days(2020, 5, 24, 3) },
            { 2021, Days(2021, 5, 13, 3) },
            { 2022, Days(2022, 5, 3, 3) },
            { 2023, Days(2023, 4, 22, 3) },
            { 2024, Days(2024, 4, 10, 3) },
            { 2025, Days(2025, 3, 31, 3) },
            { 2026, Days(2026, 3, 20, 2) },
        };

        internal static readonly Dictionary<int, DateTime[]> EidAlAdha = new Dictionary<int, DateTime[]>
        {
            { 2020, Days(2020, 7, 31, 3) },
            { 2021, Days(2021, 7, 20, 3) },
            { 2022, Days(2022, 7, 10, 3) },
            { 2023, Days(2023, 6, 29, 3) },
            { 2024, Days(2024, 6, 17, 3) },
            { 2025, Days(2025, 6, 7, 3) },
            { 2026, Days(2026, 5, 26, 3) },
        };

        internal static readonly Dictionary<int, DateTime[]> Ashura = new Dictionary<int, DateTime[]>
        {
            { 2020, Days(2020, 8, 29, 2) },
            { 2021, Days(2021, 8, 18, 2) },
            { 2022, Days(2022, 8, 8, 2) },
            { 2023, Days(2023, 7, 28, 2) },
            { 2024, Days(2024, 7, 16, 2) },
            { 2025, Days(2025, 7, 5, 2) },
            { 2026, Days(2026, 6, 25, 2) },
        };

        internal static readonly Dictionary<int, DateTime[]> EidMiladUnNabi = new Dictionary<int, DateTime[]>
        {
            { 2020, Days(2020, 10, 30, 1) },
            { 2021, Days(2021, 10, 19, 1) },
            { 2022, Days(2022, 10, 9, 1) },
            { 2023, Days(2023, 9, 29, 1) },
            { 2024, Days(2024, 9, 17, 1) },
            { 2025, Days(2025, 9, 6, 1) },
            { 2026, Days(2026, 8, 26, 1) },
        };

        private static DateTime[] Days(int year, int month, int day, int count)
        {
            var days = new DateTime[count];
            for (int i = 0; i < count; i++)
            {
                days[i] = new DateTime(year, month, day).AddDays(i);
            }
            return days;
        }

        internal static IEnumerable<DateTime> Or(Dictionary<int, DateTime[]> announced, int year, IEnumerable<DateTime> calculated)
        {
            DateTime[] days;
            return announced.TryGetValue(year, out days) ? days : calculated;
        }
    }

    /// <summary>
    /// Eid ul-Fitr, three days. The announced days are used for 2020-2026 (2026 had two); other
    /// years are Umm al-Qura estimates and can be a day early.
    /// </summary>
    public class EidAlFitr : Islamic.EidAlFitr
    {
        /// <summary>Creates the definition.</summary>
        public EidAlFitr() : base(3) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return Announced.Or(Announced.EidAlFitr, year, base.GetDates(year));
        }
    }

    /// <summary>
    /// Eid ul-Adha, three days. The announced days are used for 2020-2026; other years are
    /// Umm al-Qura estimates and can be a day early.
    /// </summary>
    public class EidAlAdha : Islamic.EidAlAdha
    {
        /// <summary>Creates the definition.</summary>
        public EidAlAdha() : base(3) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return Announced.Or(Announced.EidAlAdha, year, base.GetDates(year));
        }
    }

    /// <summary>
    /// Ashura - 9 and 10 Muharram. The announced days are used for 2020-2026; other years are
    /// Umm al-Qura estimates and can be a day early.
    /// </summary>
    public class Ashura : IslamicHolidayDefinition
    {
        /// <summary>Creates the definition.</summary>
        public Ashura() : base(HolidayKeys.AshuraPK, "Ashura", 1, 9, 2) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return Announced.Or(Announced.Ashura, year, base.GetDates(year));
        }
    }

    /// <summary>
    /// Eid Milad-un-Nabi - 12 Rabi ul-Awwal. The announced day is used for 2020-2026; other years
    /// are Umm al-Qura estimates and can be a day or two early.
    /// </summary>
    public class EidMiladUnNabi : IslamicHolidayDefinition
    {
        /// <summary>Creates the definition.</summary>
        public EidMiladUnNabi() : base(HolidayKeys.EidMiladUnNabiPK, "Eid Milad-un-Nabi", 3, 12, 1) { }

        /// <inheritdoc />
        protected override IEnumerable<DateTime> GetDates(int year)
        {
            return Announced.Or(Announced.EidMiladUnNabi, year, base.GetDates(year));
        }
    }
}
