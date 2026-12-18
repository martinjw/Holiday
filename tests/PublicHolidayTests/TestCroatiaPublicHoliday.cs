using Microsoft.VisualStudio.TestTools.UnitTesting;
using PublicHoliday;
using System;
using System.Linq;

namespace PublicHolidayTests
{
    [TestClass]
    public class TestCroatiaPublicHoliday
    {
        [TestMethod]
        [DataRow(1, 1)]
        [DataRow(1, 6)]
        [DataRow(4, 21)]
        [DataRow(5, 1)]
        [DataRow(5, 30)]
        [DataRow(6, 19)]
        [DataRow(6, 22)]
        [DataRow(8, 5)]
        [DataRow(8, 15)]
        [DataRow(11, 1)]
        [DataRow(11, 18)]
        [DataRow(12, 25)]
        [DataRow(12, 26)]
        public void TestHolidays2025(int month, int day)
        {
            var holiday = new DateTime(2025, month, day);
            var holidayCalendar = new CroatiaPublicHoliday();
            var actual = holidayCalendar.IsPublicHoliday(holiday);
            Assert.IsTrue(actual, $"{holiday.ToString("D")} is not a holiday");
        }

        [TestMethod]
        public void TestHolidays2025Lists()
        {
            var holidayCalendar = new CroatiaPublicHoliday();
            var hols = holidayCalendar.PublicHolidays(2025);
            var holNames = holidayCalendar.PublicHolidayNames(2025);
            Assert.IsTrue(13 == hols.Count, "Should be 13 holidays in 2025");
            Assert.IsTrue(holNames.Count == hols.Count, "Names and holiday list are same");
        }

        [TestMethod]
        [DataRow(2001, 5, 30, "Statehood Day, 30 May before 2002 (NN 33/1996)")]
        [DataRow(2002, 5, 30, "Corpus Christi, a holiday from 2002 (NN 96/2001)")]
        [DataRow(2002, 6, 25, "Statehood Day, 25 June from 2002 to 2019 (NN 96/2001)")]
        [DataRow(2002, 10, 8, "Independence Day, 2002 to 2019 (NN 96/2001)")]
        [DataRow(2019, 6, 25, "Statehood Day, 25 June from 2002 to 2019 (NN 96/2001)")]
        [DataRow(2019, 10, 8, "Independence Day, 2002 to 2019 (NN 96/2001)")]
        [DataRow(2020, 5, 30, "Statehood Day, 30 May from 2020 (NN 110/2019)")]
        [DataRow(2020, 11, 18, "Remembrance Day, from 2020 (NN 110/2019)")]
        public void TestHolidaysByLaw(int year, int month, int day, string name)
        {
            var date = new DateTime(year, month, day);
            Assert.IsTrue(new CroatiaPublicHoliday().IsPublicHoliday(date), $"{date:D} is not a holiday - {name}");
        }

        [TestMethod]
        [DataRow(2001, 6, 14, "Corpus Christi is a holiday only from 2002 (NN 96/2001)")]
        [DataRow(2002, 1, 6, "Epiphany was left out by NN 96/2001 and added back in February 2002 (NN 13/2002)")]
        [DataRow(2019, 5, 30, "Statehood Day was 25 June from 2002 to 2019 (NN 96/2001)")]
        [DataRow(2019, 11, 18, "Remembrance Day is a holiday only from 2020 (NN 110/2019)")]
        [DataRow(2020, 6, 25, "25 June is a memorial day from 2020 (NN 110/2019)")]
        [DataRow(2020, 10, 8, "8 October is a memorial day from 2020 (NN 110/2019)")]
        public void TestNotHolidaysByLaw(int year, int month, int day, string reason)
        {
            var date = new DateTime(year, month, day);
            Assert.IsFalse(new CroatiaPublicHoliday().IsPublicHoliday(date), $"{date:D} is a holiday - {reason}");
        }

        [TestMethod]
        public void TestHolidayListIsPublicHoliday()
        {
            var h = new CroatiaPublicHoliday();

            for (int year = 2015; year < 2025; year++)
            {
                var days = h.PublicHolidayNames(year);
                var fd = days.Where(d => !h.IsPublicHoliday(d.Key)).ToArray();

                if (fd.Any())
                {
                    var s = string.Join(Environment.NewLine, fd);
                    Console.WriteLine(s);
                    Assert.Fail($"Dates in list are not public holidays: {s}");
                }
            }
        }
    }
}