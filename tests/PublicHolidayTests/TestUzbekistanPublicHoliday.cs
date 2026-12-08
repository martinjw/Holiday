using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PublicHoliday;

namespace PublicHolidayTests
{
    [TestClass]
    public class TestUzbekistanPublicHoliday
    {
        private static DateTime[] Dates(int year)
        {
            return new UzbekistanPublicHoliday().PublicHolidaysInformation(year)
                .Select(h => h.HolidayDate).OrderBy(d => d).ToArray();
        }

        [TestMethod]
        public void TestHolidays2026()
        {
            // Article 208 of the Labour Code; decree PF-257 of 24.12.2025 moved the days off from
            // 8 March (Sunday), 21 March and 9 May (Saturdays) to 9 March, 23 March and 11 May;
            // resolutions PQ-106 and PQ-194 set Eid al-Fitr on 20 March and Eid al-Adha on 27 May
            var expected = new[]
            {
                new DateTime(2026, 1, 1),
                new DateTime(2026, 3, 8),
                new DateTime(2026, 3, 9),
                new DateTime(2026, 3, 20),
                new DateTime(2026, 3, 21),
                new DateTime(2026, 3, 23),
                new DateTime(2026, 5, 9),
                new DateTime(2026, 5, 11),
                new DateTime(2026, 5, 27),
                new DateTime(2026, 9, 1),
                new DateTime(2026, 10, 1),
                new DateTime(2026, 12, 8),
            };

            CollectionAssert.AreEqual(expected, Dates(2026));
        }

        [TestMethod]
        [DataRow(2024, 6, 16, 6, 17)] // Eid al-Adha on a Sunday, PQ-216
        [DataRow(2024, 9, 1, 9, 2)] // Sunday, PF-213
        [DataRow(2024, 12, 8, 12, 9)] // Sunday, PF-213
        [DataRow(2025, 3, 8, 3, 10)] // Saturday
        [DataRow(2025, 3, 30, 3, 31)] // Eid al-Fitr on a Sunday, PQ-124
        [DataRow(2023, 10, 1, 10, 2)] // Sunday, the first after the Labour Code of 2022
        public void TestTransferredDayOff(int year, int month, int day, int offMonth, int offDay)
        {
            var calendar = new UzbekistanPublicHoliday();
            var holiday = new DateTime(year, month, day);
            var dayOff = new DateTime(year, offMonth, offDay);

            Assert.IsTrue(calendar.IsPublicHoliday(holiday), $"{holiday:D} should be a holiday");
            Assert.IsTrue(calendar.IsPublicHoliday(dayOff), $"{dayOff:D} should be a day off");
            Assert.IsFalse(calendar.IsWorkingDay(dayOff), $"{dayOff:D} should not be a working day");
        }

        [TestMethod]
        [DataRow(2022, 1, 1)] // Saturday
        [DataRow(2022, 7, 9)] // Eid al-Adha on a Saturday
        [DataRow(2022, 10, 1)] // Saturday
        [DataRow(2023, 1, 1)] // Sunday, before 30 April 2023
        public void TestNoTransferBeforeLabourCode2022(int year, int month, int day)
        {
            var holidays = new UzbekistanPublicHoliday().PublicHolidaysInformation(year);
            var holiday = new DateTime(year, month, day);

            Assert.IsTrue(holidays.Any(h => h.HolidayDate == holiday), $"{holiday:D} should be a holiday");
            Assert.IsFalse(holidays.Any(h => h.HolidayKey.EndsWith("TransferredUZ") && h.HolidayDate > holiday && h.HolidayDate <= holiday.AddDays(3)),
                $"no day off should be moved from {holiday:D}");
        }

        [TestMethod]
        [DataRow(2020, 5, 24, 7, 31)] // PQ-4721, PQ-4788
        [DataRow(2021, 5, 13, 7, 20)] // PQ-5110, PQ-5182
        [DataRow(2022, 5, 2, 7, 9)] // PQ-231, PQ-304
        [DataRow(2023, 4, 21, 6, 28)] // PQ-125, PQ-195
        [DataRow(2024, 4, 10, 6, 16)] // PQ-154, PQ-216
        [DataRow(2025, 3, 30, 6, 6)] // PQ-124, PQ-195
        [DataRow(2026, 3, 20, 5, 27)] // PQ-106, PQ-194
        public void TestEidMatchesPresidentialResolutions(int year, int fitrMonth, int fitrDay, int adhaMonth, int adhaDay)
        {
            var holidays = new UzbekistanPublicHoliday().PublicHolidaysInformation(year);

            Assert.AreEqual(new DateTime(year, fitrMonth, fitrDay), holidays.Single(h => h.HolidayKey == HolidayKeys.EidAlFitr).HolidayDate);
            Assert.AreEqual(new DateTime(year, adhaMonth, adhaDay), holidays.Single(h => h.HolidayKey == HolidayKeys.EidAlAdha).HolidayDate);
        }

        [TestMethod]
        [DataRow(2006, 10, 23)] // PP-495
        [DataRow(2007, 10, 13)] // PP-707
        [DataRow(2008, 10, 1)] // PP-967, the same day as Teachers' Day
        [DataRow(2009, 9, 21)] // PP-1191, Umm al-Qura gives 20 September
        [DataRow(2010, 9, 10)] // PP-1400
        [DataRow(2011, 8, 31)] // Umm al-Qura gives 30 August
        [DataRow(2013, 8, 9)] // PP-2021, Umm al-Qura gives 8 August
        [DataRow(2015, 7, 18)] // Umm al-Qura gives 17 July
        [DataRow(2016, 7, 6)] // PP-2556
        [DataRow(2017, 6, 26)] // PP-3073, Umm al-Qura gives 25 June
        [DataRow(2018, 6, 15)] // PQ-3781
        [DataRow(2019, 6, 5)] // PP-4349, Umm al-Qura gives 4 June
        public void TestEidAlFitrBefore2020(int year, int month, int day)
        {
            var dates = new UzbekistanPublicHoliday().PublicHolidaysInformation(year)
                .Where(h => h.HolidayKey == HolidayKeys.EidAlFitr).Select(h => h.HolidayDate).ToList();

            CollectionAssert.AreEqual(new[] { new DateTime(year, month, day) }, dates);
        }

        [TestMethod]
        [DataRow(2006, 12, 30)] // PP-537, Umm al-Qura gives 31 December
        [DataRow(2007, 12, 19)] // PP-745, Umm al-Qura gives 20 December
        [DataRow(2008, 12, 8)] // PQ-1011, the same day as Constitution Day
        [DataRow(2009, 11, 27)] // PQ-1230
        [DataRow(2010, 11, 16)] // PP-1431
        [DataRow(2012, 10, 26)] // PP-1834
        [DataRow(2013, 10, 15)] // PP-2046
        [DataRow(2014, 10, 4)] // PP-2238
        [DataRow(2015, 9, 24)] // Umm al-Qura gives 23 September
        [DataRow(2016, 9, 12)] // PP-2582, Umm al-Qura gives 11 September
        [DataRow(2017, 9, 1)] // PP-3241, the same day as Independence Day
        [DataRow(2018, 8, 21)] // PF-5512
        [DataRow(2019, 8, 11)] // PP-4413
        public void TestEidAlAdhaBefore2020(int year, int month, int day)
        {
            var dates = new UzbekistanPublicHoliday().PublicHolidaysInformation(year)
                .Where(h => h.HolidayKey == HolidayKeys.EidAlAdha).Select(h => h.HolidayDate).ToList();

            // 2006 had two: 10 January and 30 December
            CollectionAssert.Contains(dates, new DateTime(year, month, day));
            Assert.AreEqual(year == 2006 ? 2 : 1, dates.Count);
        }

        [TestMethod]
        public void TestDayOffSkipsAnotherHoliday()
        {
            // 21 March 2032 is a Sunday and Eid al-Adha falls on Monday 22 March,
            // so the day off moves to Tuesday 23 March
            var holidays = new UzbekistanPublicHoliday().PublicHolidaysInformation(2032);

            Assert.AreEqual(new DateTime(2032, 3, 23), holidays.Single(h => h.HolidayKey == HolidayKeys.NavruzTransferredUZ).HolidayDate);
        }

        [TestMethod]
        public void TestTwoDaysOffInARow()
        {
            // New Year's Day 2033 is a Saturday and Eid al-Fitr falls on Sunday 2 January:
            // the two days off are Monday 3 and Tuesday 4 January
            var holidays = new UzbekistanPublicHoliday().PublicHolidaysInformation(2033);

            Assert.AreEqual(new DateTime(2033, 1, 3), holidays.Single(h => h.HolidayKey == HolidayKeys.NewYearTransferredUZ).HolidayDate);
            Assert.AreEqual(new DateTime(2033, 1, 4), holidays.Single(h => h.HolidayKey == HolidayKeys.EidAlFitrTransferredUZ && h.HolidayDate.Month == 1).HolidayDate);
        }

        [TestMethod]
        public void TestNextWorkingDayAfterEid2026()
        {
            // Friday 20 March 2026 is Eid al-Fitr, Monday 23 March the day off moved from Navruz
            Assert.AreEqual(new DateTime(2026, 3, 24), new UzbekistanPublicHoliday().NextWorkingDay(new DateTime(2026, 3, 20)));
        }

        [TestMethod]
        [DataRow(1990, HolidayKeys.NavruzUZ, false)]
        [DataRow(1990, HolidayKeys.EidAlAdha, false)]
        [DataRow(1991, HolidayKeys.NavruzUZ, true)] // UP-143
        [DataRow(1991, HolidayKeys.EidAlAdha, true)] // UP-221
        [DataRow(1991, HolidayKeys.EidAlFitr, false)]
        [DataRow(1991, HolidayKeys.VictoryDayUZ, true)]
        [DataRow(1991, HolidayKeys.IndependenceDayUZ, false)]
        [DataRow(1992, HolidayKeys.NavruzUZ, true)]
        [DataRow(1992, HolidayKeys.EidAlFitr, true)]
        [DataRow(1992, HolidayKeys.IndependenceDayUZ, true)]
        [DataRow(1992, HolidayKeys.ConstitutionDayUZ, false)]
        [DataRow(1993, HolidayKeys.ConstitutionDayUZ, true)]
        [DataRow(1996, HolidayKeys.TeachersDayUZ, false)]
        [DataRow(1997, HolidayKeys.TeachersDayUZ, true)]
        [DataRow(1998, HolidayKeys.VictoryDayUZ, true)]
        [DataRow(1998, HolidayKeys.RemembranceDayUZ, false)]
        [DataRow(1999, HolidayKeys.VictoryDayUZ, false)]
        [DataRow(1999, HolidayKeys.RemembranceDayUZ, true)]
        public void TestYearGates(int year, string key, bool expected)
        {
            var holidays = new UzbekistanPublicHoliday().PublicHolidaysInformation(year);

            Assert.AreEqual(expected, holidays.Any(h => h.HolidayKey == key), $"{key} in {year}");
        }

        [TestMethod]
        public void TestNamesInUzbek()
        {
            var holiday = new UzbekistanPublicHoliday().PublicHolidaysInformation(2026)
                .Single(h => h.HolidayDate == new DateTime(2026, 3, 9));

            Assert.AreEqual("Xotin-qizlar kuni (koʻchirilgan dam olish kuni)", holiday.Name);
            Assert.AreEqual("International Women's Day (transferred day off)", holiday.EnglishName);
            Assert.AreEqual("Международный женский день (перенесённый выходной)", holiday.GetName("ru"));
        }
    }
}
