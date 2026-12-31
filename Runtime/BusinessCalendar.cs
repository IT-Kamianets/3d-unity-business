using System;
using System.Globalization;

namespace ITKamianets.Engine.Business
{
	/// <summary>Real dates for the days of a business. A date is a number of days since 1 January 1970.</summary>
	public static class BusinessCalendar
	{
		static readonly DateTime Zero = new DateTime(1970, 1, 1);

		public static long NumberOf(DateTime date) => (long)(date.Date - Zero).TotalDays;

		/// <param name="firstDate">The date of day 1.</param>
		/// <param name="day">The day of the business, from 1.</param>
		public static DateTime DateOf(long firstDate, long day) => Zero.AddDays(firstDate + day - 1);

		/// <summary>The date as the player reads it, for example 30/12/2026.</summary>
		public static string Written(DateTime date) => date.ToString("dd'/'MM'/'yyyy", CultureInfo.InvariantCulture);

		/// <summary>0 for Monday. 1 January 1970 was a Thursday.</summary>
		public static int WeekdayOf(long firstDate, long day) => (int)((firstDate + day + 2) % 7);

		/// <summary>Every month has its own number, so two dates can be compared.</summary>
		public static long MonthNumber(DateTime date) => date.Year * 12L + date.Month - 1;

		/// <summary>Easter of the Ukrainian churches, by the old calendar.</summary>
		public static DateTime EasterOf(int year)
		{
			var d = (19 * (year % 19) + 15) % 30;
			var e = (2 * (year % 4) + 4 * (year % 7) - d + 34) % 7;
			return new DateTime(year, (d + e + 114) / 31, (d + e + 114) % 31 + 1).AddDays(13);
		}
	}
}
