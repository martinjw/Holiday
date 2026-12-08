using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PublicHoliday.HolidayDefinitions.Base;
using PublicHoliday.Localization;
using Common = PublicHoliday.HolidayDefinitions.Common;
using Local = PublicHoliday.HolidayDefinitions.CountrySpecific.Uzbekistan;

namespace PublicHoliday
{
    /// <summary>
    /// Public holidays in Uzbekistan: the non-working holidays of Article 208 of the Labour Code of
    /// 28.10.2022 (in force since 30 April 2023), before that of Article 131 of the Labour Code of
    /// 21.12.1995 and of Law No. 669-XII of 03.07.1992, which made Navruz, Independence Day and the
    /// two Eids holidays. Navruz and Eid al-Adha were days off already in 1991 (decrees UP-143 of
    /// 12.02.1991 and UP-221 of 20.06.1991). For 1990 only the holidays carried over from the Soviet
    /// calendar (1 January, 8 March, 9 May) are listed; the Soviet holidays Uzbekistan dropped are not.
    /// Since 30 April 2023 a holiday on a weekend gives a day off on the next working day, see
    /// <see cref="Local.TransferredDaysOff"/>.
    /// The first days of Eid al-Fitr (Roʻza hayit) and Eid al-Adha (Qurbon hayit) are set each year
    /// by a resolution of the President; they are computed here with the Umm al-Qura calendar,
    /// corrected for the years 2006-2019 where the resolutions set another day (see
    /// <see cref="Local.EidAlFitr"/> and <see cref="Local.EidAlAdha"/>). Dates before 2006 and after
    /// the latest published resolution are Umm al-Qura estimates and can be a day off. Extra days
    /// off that a decree of the President adds or moves (Article 208, part 3) are not included:
    /// like the Eids, they can't always be calculated in advance.
    /// Sources used:
    ///  * https://lex.uz/docs/6257288 (Labour Code of 2022, Article 208)
    ///  * https://lex.uz/docs/-142859 (Labour Code of 1995, Article 131)
    ///  * https://lex.uz/docs/102240 (Law No. 669-XII of 03.07.1992)
    ///  * https://lex.uz/docs/225316 (decree UP-143 of 12.02.1991: Navruz a day off)
    ///  * https://lex.uz/docs/2349152 (resolution PP-537, citing decree UP-221 of 20.06.1991: Eid al-Adha a day off)
    ///  * https://lex.uz/ru/docs/-6704048 (decree PF-213: days off moved in 2024)
    ///  * https://lex.uz/ru/docs/-7938920 (decree PF-257: days off moved in 2026)
    /// </summary>
    public class UzbekistanPublicHoliday : PublicHolidayBase
    {
        /// <summary>
        /// Culture whose language this calendar's holiday names are in: Uzbek (Latin script).
        /// Used by <see cref="Holiday.GetName(CultureInfo)"/> when the requested
        /// culture has no translation.
        /// </summary>
        protected override CultureInfo CountryCulture => _defaultCulture;

        private static readonly CultureInfo _defaultCulture = SafeCulture.Get("uz-Latn-UZ", "uz");

        private static readonly HolidayDefinition[] Definitions =
        {
            new Common.NewYear(),
            new Common.WomensDay(),
            new Local.Navruz { AppliesInYear = From1991 },
            new Local.VictoryDay { AppliesInYear = Until1998 },
            new Local.RemembranceDay { AppliesInYear = From1999 },
            new Local.IndependenceDay { AppliesInYear = From1992 },
            new Local.TeachersDay { AppliesInYear = From1997 },
            new Local.ConstitutionDay { AppliesInYear = From1993 },
            new Local.EidAlFitr { AppliesInYear = From1992 },
            new Local.EidAlAdha { AppliesInYear = From1991 },
        };

        private static bool From1991(int year)
        {
            return year >= 1991;
        }

        private static bool From1992(int year)
        {
            return year >= 1992;
        }

        private static bool Until1998(int year)
        {
            return year <= 1998;
        }

        private static bool From1993(int year)
        {
            return year >= 1993;
        }

        private static bool From1997(int year)
        {
            return year >= 1997;
        }

        private static bool From1999(int year)
        {
            return year >= 1999;
        }

        private static List<Holiday> Build(int year)
        {
            var list = new List<Holiday>();
            foreach (var definition in Definitions)
            {
                list.AddRange(definition.Build(year));
            }
            return list;
        }

        /// <summary>
        /// All Uzbek public holidays for the year (names in Uzbek), with the days off moved from
        /// holidays on a weekend.
        /// </summary>
        protected override IList<Holiday> PublicHolidaysComplete(int year)
        {
            var list = Build(year);
            // a holiday at the end of the previous year can move its day off into this year
            var candidates = Build(year - 1).Concat(list);
            list.AddRange(Local.TransferredDaysOff.For(candidates).Where(h => h.HolidayDate.Year == year));
            return list;
        }
    }
}
