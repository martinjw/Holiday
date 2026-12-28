using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PublicHoliday;

namespace PublicHolidayTests
{
    [TestClass]
    public class TestDutchPublicHoliday
    {
        [TestMethod]
        public void TestPublicHolidays()
        {
            var easterMonday = new DateTime(2015, 4, 6);
            var result = new DutchPublicHoliday().PublicHolidayNames(2015);
            Assert.AreEqual(8, result.Count);
            Assert.IsTrue(result.ContainsKey(easterMonday));
        }

        [TestMethod]
        public void TestIsPublicHoliday()
        {
            var isPublicHoliday = new DutchPublicHoliday().IsPublicHoliday(new DateTime(2006, 4, 17));

            Assert.IsTrue(isPublicHoliday, "Easter Monday");
        }

        [TestMethod]
        public void TestIsNotPublicHoliday()
        {
            var isPublicHoliday = new DutchPublicHoliday().IsPublicHoliday(new DateTime(2006, 4, 18));

            Assert.IsFalse(isPublicHoliday, "Not a holiday");
        }

        [TestMethod]
        public void TestNextWorkingDay()
        {
            var result = new DutchPublicHoliday().NextWorkingDay(new DateTime(2006, 05, 25));
            Assert.AreEqual(new DateTime(2006, 05, 26), result);
        }

        [TestMethod]
        public void TestLiberationDay()
        {
            const int year = 2021;
            var may5th = new DateTime(year, 5, 5);

            var libertion = DutchPublicHoliday.LiberationDay(year);
            Assert.AreEqual(may5th, libertion);
            var dutch = new DutchPublicHoliday();
            Assert.IsTrue(dutch.IsPublicHoliday(may5th));
            var hols = dutch.PublicHolidaysInformation(year);
            var lib = hols.FirstOrDefault(x => x.ObservedDate == may5th);
            Assert.IsNotNull(lib);
        }

        [TestMethod]
        public void TestLiberationDayLustrum2021()
        {
            const int year = 2021;
            var may5th = new DateTime(year, 5, 5);

            var libertion = DutchPublicHoliday.LiberationDay(year, true);
            Assert.IsNull(libertion);
            var dutch = new DutchPublicHoliday(liberationDayOnlyAtLustrum: true);
            Assert.IsFalse(dutch.IsPublicHoliday(may5th));
            var hols = dutch.PublicHolidaysInformation(year);
            var lib = hols.FirstOrDefault(x => x.ObservedDate == may5th);
            Assert.IsNull(lib);
        }

        [TestMethod]
        public void TestLiberationDayLustrum2025()
        {
            const int year = 2025;
            var may5th = new DateTime(year, 5, 5);

            var libertion = DutchPublicHoliday.LiberationDay(year, true);
            Assert.AreEqual(may5th, libertion);
            var dutch = new DutchPublicHoliday(liberationDayOnlyAtLustrum: true);
            Assert.IsTrue(dutch.IsPublicHoliday(may5th));
            var hols = dutch.PublicHolidaysInformation(year);
            var lib = hols.FirstOrDefault(x => x.ObservedDate == may5th);
            Assert.IsNotNull(lib);
        }

        [TestMethod]
        public void TestIncludeEasterSunday2926()
        {
            const int year = 2926;
            var easter = DutchPublicHoliday.EasterSunday(year);

            // default does not include Easter Sunday in PublicHolidayNames
            var dutchDefault = new DutchPublicHoliday();
            var namesWithout = dutchDefault.PublicHolidayNames(year);
            Assert.IsFalse(namesWithout.ContainsKey(easter));

            // when IncludeEasterSunday is true, Easter Sunday should be present
            var dutchWith = new DutchPublicHoliday { IncludeEasterSunday = true };
            var namesWith = dutchWith.PublicHolidayNames(year);
            Assert.IsTrue(namesWith.ContainsKey(easter));
            Assert.HasCount(namesWithout.Count + 1, namesWith);
        }

        [TestMethod]
        [DataRow(2024, 5, 19)]
        [DataRow(2025, 6, 8)]
        [DataRow(2026, 5, 24)]
        public void TestIncludePentecostSunday(int year, int month, int day)
        {
            var whitSunday = new DateTime(year, month, day);
            Assert.AreEqual(whitSunday, DutchPublicHoliday.PentecostSunday(year));

            // default does not include Whit Sunday
            var dutch = new DutchPublicHoliday();
            var namesWithout = dutch.PublicHolidayNames(year);
            Assert.IsFalse(namesWithout.ContainsKey(whitSunday));
            Assert.IsFalse(dutch.IsPublicHoliday(whitSunday));

            // changing the option on the same instance must not return cached results
            dutch.IncludePentecostSunday = true;
            var namesWith = dutch.PublicHolidayNames(year);
            Assert.HasCount(namesWithout.Count + 1, namesWith);
            Assert.AreEqual("Eerste Pinksterdag", namesWith[whitSunday].Single());
            Assert.IsTrue(dutch.IsPublicHoliday(whitSunday));
        }
    }
}
