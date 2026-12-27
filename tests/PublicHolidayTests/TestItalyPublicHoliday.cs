using Microsoft.VisualStudio.TestTools.UnitTesting;
using PublicHoliday;
using System;

namespace PublicHolidayTests
{
    [TestClass]
    public class TestItalyPublicHoliday
    {
        [TestMethod]
        [DataRow(1, 1,"New year")]
        [DataRow(1, 6, "Epiphany")]
        [DataRow(4, 17, "Easter Monday")]
        [DataRow(4, 25, "Liberation Day")]
        [DataRow(5, 1, "Labour Day")]
        [DataRow(6, 2, "Republic Day")]
        [DataRow(8, 15, "Assumption")]
        [DataRow(11, 1, "All Saints")]
        [DataRow(12, 8, "Immaculate Conception")]
        [DataRow(12, 25, "Christmas")]
        [DataRow(12, 26, "St Stephens")]
        public void TestHolidays2017(int month, int day, string name)
        {
            var holiday = new DateTime(2017, month, day);
            var holidayCalendar = new ItalyPublicHoliday();
            var actual = holidayCalendar.IsPublicHoliday(holiday);
            Assert.IsTrue(actual, $"{holiday.ToString("D")} is not a holiday -{name}");
        }

        [TestMethod]
        public void TestHolidays2017Lists()
        {
            var holidayCalendar = new ItalyPublicHoliday();
            var hols = holidayCalendar.PublicHolidays(2017);
            var holNames = holidayCalendar.PublicHolidayNames(2017);
            Assert.AreEqual(12 , hols.Count, "Should be 12 holidays in 2017 including Easter");
            Assert.AreEqual(holNames.Count, hols.Count, "Names and holiday list are same");
        }

        [TestMethod]
        [DataRow(2025, false)]
        [DataRow(2026, true)]
        [DataRow(2027, true)]
        public void TestSaintFrancisOfAssisi(int year, bool expected)
        {
            //public holiday from 1 January 2026, law 151 of 8 October 2025
            var saintFrancis = new DateTime(year, 10, 4);
            var holidayCalendar = new ItalyPublicHoliday();
            Assert.AreEqual(expected, holidayCalendar.IsPublicHoliday(saintFrancis));
            Assert.AreEqual(expected, holidayCalendar.PublicHolidays(year).Contains(saintFrancis));
            Assert.AreEqual(expected ? saintFrancis : (DateTime?)null, ItalyPublicHoliday.SaintFrancisOfAssisi(year));
        }

        [TestMethod]
        public void TestNextWorkingDaySkipsSaintFrancis()
        {
            //4 October 2027 is a Monday
            var actual = new ItalyPublicHoliday().NextWorkingDay(new DateTime(2027, 10, 2));
            Assert.AreEqual(new DateTime(2027, 10, 5), actual);
        }
    }
}