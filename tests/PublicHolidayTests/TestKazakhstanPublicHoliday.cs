using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PublicHoliday;

namespace PublicHolidayTests
{
    [TestClass]
    public class TestKazakhstanPublicHoliday
    {
        [TestMethod]
        [DataRow(1, 1)]
        [DataRow(1, 2)]
        [DataRow(1, 7)]
        [DataRow(3, 8)]
        [DataRow(3, 21)]
        [DataRow(3, 22)]
        [DataRow(3, 23)]
        [DataRow(5, 1)]
        [DataRow(5, 7)]
        [DataRow(5, 9)]
        [DataRow(7, 6)]
        [DataRow(8, 30)]
        [DataRow(9, 1)]
        [DataRow(12, 1)]
        [DataRow(12, 16)]
        [DataRow(12, 17)]
        public void TestHolidays2017(int month, int day)
        {
            var holiday = new DateTime(2017, month, day);
            var holidayCalendar = new KazakhstanPublicHoliday();
            var actual = holidayCalendar.IsPublicHoliday(holiday);
            Assert.AreEqual(true, actual, $"{holiday.ToString("D")} is not a holiday");
        }

        [TestMethod]
        public void TestHas16HolidaysIn2017()
        {
            var holidayCalendar = new KazakhstanPublicHoliday();
            var actual = holidayCalendar.PublicHolidays(2017).Count;
            Assert.AreEqual(16, actual);
        }

        [TestMethod]
        [DataRow(2021, false)]
        [DataRow(2022, true)]
        [DataRow(2025, true)]
        public void TestLawOfSeptember2022(int year, bool inForce)
        {
            var holidayCalendar = new KazakhstanPublicHoliday();
            Assert.AreEqual(inForce, holidayCalendar.IsPublicHoliday(new DateTime(year, 10, 25)), "Republic Day");
            Assert.AreEqual(!inForce, holidayCalendar.IsPublicHoliday(new DateTime(year, 12, 1)), "First President Day");
            Assert.IsTrue(holidayCalendar.IsPublicHoliday(new DateTime(year, 12, 16)), "Independence Day");
            Assert.AreEqual(!inForce, holidayCalendar.IsPublicHoliday(new DateTime(year, 12, 17)), "Independence Day, second day");
        }

        [TestMethod]
        [DataRow(2015, 9, 24)]
        [DataRow(2016, 9, 12)]
        [DataRow(2017, 9, 1)]
        [DataRow(2023, 6, 28)]
        [DataRow(2024, 6, 16)]
        [DataRow(2025, 6, 6)]
        [DataRow(2026, 5, 27)]
        public void TestKurbanAit(int year, int month, int day)
        {
            var expected = new DateTime(year, month, day);
            var holidayCalendar = new KazakhstanPublicHoliday();
            Assert.IsTrue(holidayCalendar.IsPublicHoliday(expected), "Kurban Ait");
            Assert.AreEqual(expected, KazakhstanPublicHoliday.KurbanAitDay(year));
            Assert.AreEqual(year == 2017, holidayCalendar.IsPublicHoliday(new DateTime(year, 9, 1)), "1 September");
        }

        [TestMethod]
        [DataRow(2025, false, true)]
        [DataRow(2026, false, false)]
        [DataRow(2027, true, false)]
        public void TestConstitutionDayMovedToMarch(int year, bool march, bool august)
        {
            var holidayCalendar = new KazakhstanPublicHoliday();
            Assert.AreEqual(march, holidayCalendar.IsPublicHoliday(new DateTime(year, 3, 15)), "15 March");
            Assert.AreEqual(august, holidayCalendar.IsPublicHoliday(new DateTime(year, 8, 30)), "30 August");
        }
    }
}
