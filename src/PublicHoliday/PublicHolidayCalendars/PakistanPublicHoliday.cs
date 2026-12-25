using System.Collections.Generic;
using System.Globalization;
using PublicHoliday.HolidayDefinitions.Base;
using PublicHoliday.Localization;
using Common = PublicHoliday.HolidayDefinitions.Common;
using Local = PublicHoliday.HolidayDefinitions.CountrySpecific.Pakistan;

namespace PublicHoliday
{
    /// <summary>
    /// Public holidays in Pakistan, as listed each year by the Cabinet Division. A holiday on a
    /// weekend is not moved.
    /// The Islamic holidays (Eid ul-Fitr, Eid ul-Adha, Ashura and Eid Milad-un-Nabi) are set by the
    /// Federal Government after the moon sighting. For 2020-2026 the announced days are used;
    /// other years are Umm al-Qura estimates, which are often a day early in Pakistan.
    /// Optional holidays for religious minorities, bank holidays (1 January and 1 July) and one-off
    /// days off (election days, extra days added to an Eid) are not included.
    /// Sources used:
    ///  * https://cabinet.gov.pk (Cabinet Division, public and optional holidays)
    ///  * https://www.npo.gov.pk/uploaded/2025/Public-Holidays-2025.pdf (public holidays 2025)
    ///  * https://www.sbp.org.pk/circulars (State Bank of Pakistan circulars for each Islamic holiday)
    /// </summary>
    public class PakistanPublicHoliday : PublicHolidayBase
    {
        /// <summary>
        /// Culture whose language this calendar's holiday names are in: English (Pakistan), the
        /// language of the official notifications. Urdu names are available with
        /// <see cref="Holiday.GetName(CultureInfo)"/>.
        /// </summary>
        protected override CultureInfo CountryCulture => _defaultCulture;

        private static readonly CultureInfo _defaultCulture = SafeCulture.Get("en-PK", "en");

        private static readonly HolidayDefinition[] Definitions =
        {
            new Local.KashmirSolidarityDay { AppliesInYear = y => y >= 1990 },
            new Local.PakistanDay { AppliesInYear = y => y >= 1956 },
            new Common.LabourDay { AppliesInYear = y => y >= 1972 },
            new Local.YoumETakbeer { AppliesInYear = y => y >= 2024 },
            new Local.IndependenceDay(),
            new Local.IqbalDay { AppliesInYear = y => y < 2015 || y > 2021 },
            new Local.QuaidEAzamDay(),
            new Local.EidAlFitr(),
            new Local.EidAlAdha(),
            new Local.Ashura(),
            new Local.EidMiladUnNabi(),
        };

        /// <summary>
        /// All Pakistani public holidays for the year (names in English).
        /// </summary>
        protected override IList<Holiday> PublicHolidaysComplete(int year)
        {
            var list = new List<Holiday>();
            foreach (var definition in Definitions)
            {
                list.AddRange(definition.Build(year));
            }
            return list;
        }
    }
}
