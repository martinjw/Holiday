using System;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PublicHoliday;

namespace PublicHolidayTests
{
    [TestClass]
    public class TestPakistanPublicHoliday
    {
        private static DateTime[] Dates(int year)
        {
            return new PakistanPublicHoliday().PublicHolidaysInformation(year)
                .Select(h => h.HolidayDate).OrderBy(d => d).ToArray();
        }

        [TestMethod]
        public void TestHolidays2026()
        {
            // Cabinet Division list for 2026; Eid ul-Fitr had two days (SBP BPRD CL6 of 2026),
            // Eid ul-Adha started on 26 May, the day before Eid, and runs into Youm-e-Takbeer
            var expected = new[]
            {
                new DateTime(2026, 2, 5),
                new DateTime(2026, 3, 20),
                new DateTime(2026, 3, 21),
                new DateTime(2026, 3, 23),
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 26),
                new DateTime(2026, 5, 27),
                new DateTime(2026, 5, 28),
                new DateTime(2026, 5, 28),
                new DateTime(2026, 6, 25),
                new DateTime(2026, 6, 26),
                new DateTime(2026, 8, 14),
                new DateTime(2026, 8, 26),
                new DateTime(2026, 11, 9),
                new DateTime(2026, 12, 25),
            };

            CollectionAssert.AreEqual(expected, Dates(2026));
        }

        [TestMethod]
        [DataRow(2020, 5, 24)]
        [DataRow(2021, 5, 13)]
        [DataRow(2022, 5, 3)]
        [DataRow(2023, 4, 22)]
        [DataRow(2024, 4, 10)]
        [DataRow(2025, 3, 31)]
        public void TestEidAlFitrThreeDays(int year, int month, int day)
        {
            AssertDays(year, HolidayKeys.EidAlFitr, new DateTime(year, month, day), 3);
        }

        [TestMethod]
        [DataRow(2020, 7, 31)]
        [DataRow(2021, 7, 20)]
        [DataRow(2022, 7, 10)]
        [DataRow(2023, 6, 29)]
        [DataRow(2024, 6, 17)]
        [DataRow(2025, 6, 7)]
        [DataRow(2026, 5, 26)]
        public void TestEidAlAdhaThreeDays(int year, int month, int day)
        {
            AssertDays(year, HolidayKeys.EidAlAdha, new DateTime(year, month, day), 3);
        }

        [TestMethod]
        [DataRow(2020, 8, 29)]
        [DataRow(2021, 8, 18)]
        [DataRow(2022, 8, 8)]
        [DataRow(2023, 7, 28)]
        [DataRow(2024, 7, 16)]
        [DataRow(2025, 7, 5)]
        [DataRow(2026, 6, 25)]
        public void TestAshuraTwoDays(int year, int month, int day)
        {
            AssertDays(year, HolidayKeys.AshuraPK, new DateTime(year, month, day), 2);
        }

        [TestMethod]
        [DataRow(2020, 10, 30)]
        [DataRow(2021, 10, 19)]
        [DataRow(2022, 10, 9)]
        [DataRow(2023, 9, 29)]
        [DataRow(2024, 9, 17)]
        [DataRow(2025, 9, 6)]
        [DataRow(2026, 8, 26)]
        public void TestEidMiladUnNabi(int year, int month, int day)
        {
            AssertDays(year, HolidayKeys.EidMiladUnNabiPK, new DateTime(year, month, day), 1);
        }

        [TestMethod]
        public void TestEidAlFitr2026HadTwoDays()
        {
            AssertDays(2026, HolidayKeys.EidAlFitr, new DateTime(2026, 3, 20), 2);
        }

        [TestMethod]
        public void TestIslamicHolidaysAreCalculatedOutsideTheAnnouncedYears()
        {
            var holidays = new PakistanPublicHoliday().PublicHolidaysInformation(2027);

            Assert.AreEqual(3, holidays.Count(h => h.HolidayKey == HolidayKeys.EidAlFitr));
            Assert.AreEqual(3, holidays.Count(h => h.HolidayKey == HolidayKeys.EidAlAdha));
            Assert.AreEqual(2, holidays.Count(h => h.HolidayKey == HolidayKeys.AshuraPK));
            Assert.AreEqual(1, holidays.Count(h => h.HolidayKey == HolidayKeys.EidMiladUnNabiPK));
        }

        [TestMethod]
        [DataRow(2023, false)]
        [DataRow(2024, true)]
        [DataRow(2025, true)]
        public void TestYoumETakbeerSince2024(int year, bool isHoliday)
        {
            Assert.AreEqual(isHoliday, new PakistanPublicHoliday().IsPublicHoliday(new DateTime(year, 5, 28)));
        }

        [TestMethod]
        [DataRow(2014, true)]
        [DataRow(2015, false)]
        [DataRow(2021, false)]
        [DataRow(2022, true)]
        public void TestIqbalDayNotFrom2015To2021(int year, bool isHoliday)
        {
            Assert.AreEqual(isHoliday, new PakistanPublicHoliday().IsPublicHoliday(new DateTime(year, 11, 9)));
        }

        [TestMethod]
        public void TestWeekendHolidayIsNotMoved()
        {
            // Pakistan Day 2024 was a Saturday
            var holiday = new PakistanPublicHoliday().PublicHolidaysInformation(2024)
                .Single(h => h.HolidayKey == HolidayKeys.PakistanDayPK);

            Assert.AreEqual(new DateTime(2024, 3, 23), holiday.ObservedDate);
        }

        [TestMethod]
        public void TestNames()
        {
            var holiday = new PakistanPublicHoliday().PublicHolidaysInformation(2026)
                .Single(h => h.HolidayKey == HolidayKeys.IndependenceDayPK);

            Assert.AreEqual("Independence Day", holiday.Name);
            Assert.AreEqual("یوم آزادی", holiday.GetName(new CultureInfo("ur")));
        }

        [TestMethod]
        public void TestFactory()
        {
            Assert.IsInstanceOfType(PublicHolidayFactory.GetPublicHolidayForCountry("PK"), typeof(PakistanPublicHoliday));
        }

        private static void AssertDays(int year, string key, DateTime first, int count)
        {
            var days = new PakistanPublicHoliday().PublicHolidaysInformation(year)
                .Where(h => h.HolidayKey == key).Select(h => h.HolidayDate).OrderBy(d => d).ToArray();

            CollectionAssert.AreEqual(Enumerable.Range(0, count).Select(i => first.AddDays(i)).ToArray(), days);
        }
    }
}
