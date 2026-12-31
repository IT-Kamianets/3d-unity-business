using System;
using NUnit.Framework;

namespace ITKamianets.Engine.Business.Tests
{
	public sealed class BusinessTests
	{
		static readonly BusinessClock Shop = new BusinessClock(8, 12, 30, 2);
		static readonly BusinessClock Hotel = new BusinessClock(0, 24, 0, 3, 30);

		[Test]
		public void Shop_HasAShortNight()
		{
			Assert.AreEqual(750, Shop.DayTicks);
			Assert.AreEqual(8, Shop.HoursAt(0));
			Assert.AreEqual(20, Shop.HoursAt(720));
			Assert.AreEqual(2, Shop.HoursAt(735));
			Assert.IsFalse(Shop.IsNight(719));
			Assert.IsTrue(Shop.IsNight(720));
			Assert.AreEqual(1, Shop.DayAt(749));
			Assert.AreEqual(2, Shop.DayAt(750));
			Assert.AreEqual(0, Shop.ShiftAt(359));
			Assert.AreEqual(1, Shop.ShiftAt(360));
			Assert.AreEqual(1, Shop.ShiftAt(749));
			Assert.AreEqual(11, Shop.HourIndex(749));
		}

		[Test]
		public void Hotel_NeverCloses()
		{
			Assert.IsTrue(Hotel.NeverCloses);
			Assert.AreEqual(720, Hotel.DayTicks);
			for (var tick = 0L; tick < Hotel.DayTicks * 2; tick++) Assert.IsFalse(Hotel.IsNight(tick));
			Assert.AreEqual(23.5, Hotel.HoursAt(705));
			Assert.AreEqual(0, Hotel.ShiftAt(0));
			Assert.AreEqual(1, Hotel.ShiftAt(240));
			Assert.AreEqual(2, Hotel.ShiftAt(719));
		}

		[Test]
		public void EveryDay_ClosesOnceAndInItself()
		{
			foreach (var clock in new[] { Shop, Hotel })
			{
				var closed = 0;
				for (var tick = 0L; tick < clock.DayTicks * 5; tick++)
					if (clock.Closes(tick)) Assert.AreEqual(++closed, clock.DayAt(tick));
				Assert.AreEqual(5, closed);
			}
		}

		[Test]
		public void TickOn_FindsTheTimeOnTheWall()
		{
			foreach (var clock in new[] { Shop, Hotel, new BusinessClock(6, 24, 0, 3) })
				for (var hour = 0; hour < 24; hour++)
				{
					var tick = clock.TickOn(3, hour);
					Assert.AreEqual(3, clock.DayAt(tick));
					Assert.AreEqual(hour, clock.HoursAt(tick), 0.5);
				}
		}

		[Test]
		public void Clock_RefusesWrongHours()
		{
			Assert.Throws<ArgumentOutOfRangeException>(() => new BusinessClock(0, 24, 30, 3));
			Assert.Throws<ArgumentOutOfRangeException>(() => new BusinessClock(8, 12, 0, 2));
			Assert.Throws<ArgumentOutOfRangeException>(() => new BusinessClock(8, 12, 30, 7));
		}

		[Test]
		public void Passed_KeepsTheRest()
		{
			var at = 10_000L;
			Assert.AreEqual(2, BusinessClock.Passed(ref at, 12_700));
			Assert.AreEqual(12_000, at);
			Assert.AreEqual(1, BusinessClock.Passed(ref at, 13_000));
			Assert.AreEqual(0, BusinessClock.Passed(ref at, 5_000));
			Assert.AreEqual(5_000, at);
		}

		[Test]
		public void Calendar_KnowsDates()
		{
			var first = BusinessCalendar.NumberOf(new DateTime(2026, 12, 31));
			Assert.AreEqual("01/01/2027", BusinessCalendar.Written(BusinessCalendar.DateOf(first, 2)));
			Assert.AreEqual(3, BusinessCalendar.WeekdayOf(first, 1));
			Assert.AreEqual(new DateTime(2027, 5, 2), BusinessCalendar.EasterOf(2027));
			Assert.AreEqual(1, BusinessCalendar.MonthNumber(new DateTime(2027, 1, 1)) - BusinessCalendar.MonthNumber(new DateTime(2026, 12, 31)));
		}

		[Test]
		public void WeekPlan_KeepsShifts()
		{
			var week = WeekPlan.With(0, WeekPlan.Slot(6, 2, 3), true);
			week = WeekPlan.With(week, WeekPlan.Slot(0, 0, 3), true);
			Assert.IsTrue(WeekPlan.Works(week, 20));
			Assert.AreEqual(2, WeekPlan.Shifts(week));
			Assert.AreEqual(1, WeekPlan.Shifts(WeekPlan.With(week, 20, false)));
		}
	}
}
