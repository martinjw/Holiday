using Microsoft.VisualStudio.TestTools.UnitTesting;
using PublicHoliday;
using System;

namespace PublicHolidayTests
{
    [TestClass]
    public class TestJapanPublicHoliday
    {
        [TestMethod]
        [DataRow(1, 2, "New year - observed on Monday")]
        [DataRow(1, 9, "Coming of Age Day")]
        [DataRow(2, 11, "Foundation Day (Saturday)")]
        [DataRow(3, 20, "Vernal Equinox Day")]
        [DataRow(4, 29, "Showa Day")]
        [DataRow(5, 3, "Constitution Memorial Day")]
        [DataRow(5, 4, "Greenery Day")]
        [DataRow(5, 5, "Children's Day")]
        [DataRow(7, 17, "Marine Day")]
        [DataRow(8, 11, "Mountain Day")]
        [DataRow(9, 18, "Respect for the Aged Day")]
        [DataRow(9, 23, "Autumnal Equinox Day")]
        [DataRow(10, 9, "Health and Sports Day")]
        [DataRow(11, 3, "Culture Day")]
        [DataRow(11, 23, "Labour Thanksgiving Day")]
        [DataRow(12, 23, "The Emperor's Birthday")]
        public void TestHolidays2017(int month, int day, string name)
        {
            var holiday = new DateTime(2017, month, day);
            var holidayCalendar = new JapanPublicHoliday();
            var actual = holidayCalendar.IsPublicHoliday(holiday);
            Assert.IsTrue(actual, $"{holiday.ToString("D")} is not a holiday -{name}");
        }

        [TestMethod]
        [DataRow(2025, 1, 1, "New year - observed on Monday")]
        [DataRow(2025, 1, 13, "Coming of Age Day")]
        [DataRow(2025, 2, 11, "Foundation Day (Saturday)")]
        [DataRow(2025, 2, 24, "The Emperor's Birthday")]
        [DataRow(2025, 3, 20, "Vernal Equinox Day")]
        [DataRow(2025, 4, 29, "Showa Day")]
        [DataRow(2025, 5, 3, "Constitution Memorial Day")]
        [DataRow(2025, 5, 5, "Children's Day")]
        [DataRow(2025, 5, 6, "Greenery Day")]
        [DataRow(2025, 7, 21, "Marine Day")]
        [DataRow(2025, 8, 11, "Mountain Day")]
        [DataRow(2025, 9, 15, "Respect for the Aged Day")]
        [DataRow(2025, 9, 23, "Autumnal Equinox Day")]
        [DataRow(2025, 10, 13, "Health and Sports Day")]
        [DataRow(2025, 11, 3, "Culture Day")]
        [DataRow(2025, 11, 24, "Labour Thanksgiving Day")]
        [DataRow(2026, 5, 6, "Constitution Memorial Day")]
        public void TestHolidays(int year, int month, int day, string name)
        {
	        var holiday = new DateTime(year, month, day);
	        var holidayCalendar = new JapanPublicHoliday();
	        var actual = holidayCalendar.IsPublicHoliday(holiday);
	        Assert.IsTrue(actual, $"{holiday.ToString("D")} is not a holiday -{name}");
        }

        [TestMethod]
        [DataRow(2019, 4, 30, "National Holiday, between Shōwa Day and Enthronement Day")]
        [DataRow(2019, 5, 1, "Enthronement Day")]
        [DataRow(2019, 5, 2, "National Holiday, between Enthronement Day and Constitution Memorial Day")]
        [DataRow(2019, 10, 22, "Enthronement Ceremony Day")]
        [DataRow(2020, 7, 23, "Marine Day, moved for the Tokyo Olympics")]
        [DataRow(2020, 7, 24, "Sports Day, moved for the Tokyo Olympics")]
        [DataRow(2020, 8, 10, "Mountain Day, moved for the Tokyo Olympics")]
        [DataRow(2021, 7, 22, "Marine Day, moved for the Tokyo Olympics")]
        [DataRow(2021, 7, 23, "Sports Day, moved for the Tokyo Olympics")]
        [DataRow(2021, 8, 9, "Mountain Day, moved to Sunday 8 August for the Tokyo Olympics")]
        [DataRow(2009, 9, 22, "National Holiday, between Respect for the Aged Day and Autumnal Equinox Day")]
        [DataRow(2015, 9, 22, "National Holiday, between Respect for the Aged Day and Autumnal Equinox Day")]
        [DataRow(2026, 9, 22, "National Holiday, between Respect for the Aged Day and Autumnal Equinox Day")]
        [DataRow(1998, 9, 15, "Respect for the Aged Day, 15 September before 2003")]
        public void TestSpecialHolidays(int year, int month, int day, string name)
        {
            var holiday = new DateTime(year, month, day);
            Assert.IsTrue(new JapanPublicHoliday().IsPublicHoliday(holiday), $"{holiday:D} is not a holiday - {name}");
        }

        [TestMethod]
        [DataRow(2019, 12, 23, "No Emperor's Birthday in 2019: Emperor Akihito abdicated on 30 April")]
        [DataRow(1998, 9, 21, "Respect for the Aged Day was 15 September before 2003")]
        [DataRow(1998, 9, 22, "No National Holiday: Respect for the Aged Day was 15 September")]
        [DataRow(2020, 7, 20, "Marine Day moved to 23 July")]
        [DataRow(2020, 8, 11, "Mountain Day moved to 10 August")]
        [DataRow(2020, 10, 12, "Sports Day moved to 24 July")]
        [DataRow(2021, 7, 19, "Marine Day moved to 22 July")]
        [DataRow(2021, 8, 11, "Mountain Day moved to 8 August")]
        [DataRow(2021, 10, 11, "Sports Day moved to 23 July")]
        public void TestNotHolidays(int year, int month, int day, string reason)
        {
            var date = new DateTime(year, month, day);
            Assert.IsFalse(new JapanPublicHoliday().IsPublicHoliday(date), $"{date:D} is a holiday - {reason}");
        }

        [TestMethod]
        public void TestVernalEquinoxDay()
        {
            Assert.AreEqual(new DateTime(1980, 3, 20), JapanPublicHoliday.VernalEquinoxDay(1980));
            Assert.AreEqual(new DateTime(1981, 3, 21), JapanPublicHoliday.VernalEquinoxDay(1981));
            Assert.AreEqual(new DateTime(1982, 3, 22), JapanPublicHoliday.VernalEquinoxDay(1982));
            Assert.AreEqual(new DateTime(1983, 3, 21), JapanPublicHoliday.VernalEquinoxDay(1983));

            Assert.AreEqual(new DateTime(2000, 3, 20), JapanPublicHoliday.VernalEquinoxDay(2000));
            Assert.AreEqual(new DateTime(2001, 3, 20), JapanPublicHoliday.VernalEquinoxDay(2001));
            Assert.AreEqual(new DateTime(2002, 3, 21), JapanPublicHoliday.VernalEquinoxDay(2002));
            Assert.AreEqual(new DateTime(2003, 3, 21), JapanPublicHoliday.VernalEquinoxDay(2003));

            Assert.AreEqual(new DateTime(2020, 3, 20), JapanPublicHoliday.VernalEquinoxDay(2020));
            Assert.AreEqual(new DateTime(2021, 3, 20), JapanPublicHoliday.VernalEquinoxDay(2021));
            Assert.AreEqual(new DateTime(2022, 3, 21), JapanPublicHoliday.VernalEquinoxDay(2022));
            Assert.AreEqual(new DateTime(2023, 3, 21), JapanPublicHoliday.VernalEquinoxDay(2023));

            Assert.AreEqual(new DateTime(2024, 3, 20), JapanPublicHoliday.VernalEquinoxDay(2024));
            Assert.AreEqual(new DateTime(2025, 3, 20), JapanPublicHoliday.VernalEquinoxDay(2025));
            Assert.AreEqual(new DateTime(2026, 3, 20), JapanPublicHoliday.VernalEquinoxDay(2026));
            Assert.AreEqual(new DateTime(2027, 3, 22), JapanPublicHoliday.VernalEquinoxDay(2027));
        }

        [TestMethod]
        public void TestAutumnalEquinoxDay()
        {
            Assert.AreEqual(new DateTime(1980, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(1980));
            Assert.AreEqual(new DateTime(1981, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(1981));
            Assert.AreEqual(new DateTime(1982, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(1982));
            Assert.AreEqual(new DateTime(1983, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(1983));

            Assert.AreEqual(new DateTime(2000, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2000));
            Assert.AreEqual(new DateTime(2001, 9, 24), JapanPublicHoliday.AutumnalEquinoxDay(2001));
            Assert.AreEqual(new DateTime(2002, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2002));
            Assert.AreEqual(new DateTime(2003, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2003));

            Assert.AreEqual(new DateTime(2020, 9, 22), JapanPublicHoliday.AutumnalEquinoxDay(2020));
            Assert.AreEqual(new DateTime(2021, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2021));
            Assert.AreEqual(new DateTime(2022, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2022));
            Assert.AreEqual(new DateTime(2023, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2023));

            Assert.AreEqual(new DateTime(2024, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2024));
            Assert.AreEqual(new DateTime(2025, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2025));
            Assert.AreEqual(new DateTime(2026, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2026));
            Assert.AreEqual(new DateTime(2027, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2027));

            Assert.AreEqual(new DateTime(2044, 9, 22), JapanPublicHoliday.AutumnalEquinoxDay(2044));
            Assert.AreEqual(new DateTime(2045, 9, 22), JapanPublicHoliday.AutumnalEquinoxDay(2045));
            Assert.AreEqual(new DateTime(2046, 9, 24), JapanPublicHoliday.AutumnalEquinoxDay(2046));
            Assert.AreEqual(new DateTime(2047, 9, 23), JapanPublicHoliday.AutumnalEquinoxDay(2047));
        }

        [TestMethod]
        public void TestHolidaysLists()
        {
            for (int year = 2017; year < 2035; year++)
            {
                var holidayCalendar = new JapanPublicHoliday();
                var hols = holidayCalendar.PublicHolidays(year);
                var holNames = holidayCalendar.PublicHolidayNames(year);
                // 2019: no Emperor's Birthday, but Enthronement Day, Enthronement Ceremony Day and
                // the National Holidays on either side of Enthronement Day; 2026 and 2032: a
                // National Holiday between Respect for the Aged Day and Autumnal Equinox Day
                var expected = year == 2019 ? 19 : year == 2026 || year == 2032 ? 17 : 16;
                Assert.IsTrue(expected == hols.Count, $"Should be {expected} holidays in {year}");
                Assert.IsTrue(holNames.Count == hols.Count, "Names and holiday list are same");
            }
        }
    }
}