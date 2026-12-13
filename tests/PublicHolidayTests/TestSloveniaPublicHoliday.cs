using Microsoft.VisualStudio.TestTools.UnitTesting;
using PublicHoliday;
using System;

namespace PublicHolidayTests
{
    [TestClass]
    public class TestSloveniaPublicHoliday
    {
        [TestMethod]
        [DataRow(1, 1)]
        [DataRow(1, 2)]
        [DataRow(2, 8)]
        [DataRow(4, 27)]
        [DataRow(5, 1)]
        [DataRow(5, 2)]
        [DataRow(6, 25)]
        [DataRow(8, 15)]
        [DataRow(10, 31)]
        [DataRow(11, 1)]
        [DataRow(12, 25)]
        [DataRow(12, 26)]
        public void TestHolidays2017(int month, int day)
        {
            var holiday = new DateTime(2017, month, day);
            var holidayCalendar = new SloveniaPublicHoliday();
            var actual = holidayCalendar.IsPublicHoliday(holiday);
            Assert.IsTrue(actual, $"{holiday.ToString("D")} is not a holiday");
        }

        [TestMethod]
        [DataRow(2012, true)]
        [DataRow(2013, false)]
        [DataRow(2016, false)]
        [DataRow(2017, true)]
        public void TestSecondJanuaryNotAHolidayFrom2013To2016(int year, bool expected)
        {
            var holidayCalendar = new SloveniaPublicHoliday();
            var actual = holidayCalendar.IsPublicHoliday(new DateTime(year, 1, 2));
            Assert.AreEqual(expected, actual, $"2 January {year}");
        }

        [TestMethod]
        public void TestEasterMondayOnYear2022()
        {
            var holiday = new DateTime(2022, 4, 18);
            var holidayCalendar = new SloveniaPublicHoliday();
            var actual = holidayCalendar.IsPublicHoliday(holiday);
            Assert.IsTrue(actual, "Easter monday in year 2022 should be on 18.4.");
        }
    }
}