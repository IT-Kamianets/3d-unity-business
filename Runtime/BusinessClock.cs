using System;

namespace ITKamianets.Engine.Business
{
	/// <summary>
	/// The time of a business, as data. A day begins when the doors open: first the open hours, then a night that may pass faster
	/// than the day. A business that never closes has 24 open hours and no night.
	/// </summary>
	public sealed class BusinessClock
	{
		/// <summary>One tick is one real second.</summary>
		public const double TickMs = 1000;

		public readonly int OpeningHour, OpenHours, NightTicks, Shifts, HourTicks;
		public readonly int OpenTicks, DayTicks, ShiftTicks;

		/// <param name="openingHour">The hour in which a day begins, 0 to 23.</param>
		/// <param name="nightTicks">All closed hours together pass in so many ticks; 0 with 24 open hours.</param>
		/// <param name="shifts">Equal parts of the open hours.</param>
		public BusinessClock(int openingHour, int openHours, int nightTicks, int shifts, int hourTicks = 60)
		{
			if (openingHour < 0 || openingHour > 23) throw new ArgumentOutOfRangeException(nameof(openingHour));
			if (openHours < 1 || openHours > 24) throw new ArgumentOutOfRangeException(nameof(openHours));
			if (nightTicks < 0 || (openHours == 24) != (nightTicks == 0)) throw new ArgumentOutOfRangeException(nameof(nightTicks), "Only a business that never closes has no night.");
			if (hourTicks < 1) throw new ArgumentOutOfRangeException(nameof(hourTicks));
			if (shifts < 1 || openHours * hourTicks % shifts != 0) throw new ArgumentOutOfRangeException(nameof(shifts), "Shifts have the same length.");
			(OpeningHour, OpenHours, NightTicks, Shifts, HourTicks) = (openingHour, openHours, nightTicks, shifts, hourTicks);
			OpenTicks = openHours * hourTicks;
			DayTicks = OpenTicks + nightTicks;
			ShiftTicks = OpenTicks / shifts;
		}

		public bool NeverCloses => NightTicks == 0;

		/// <summary>The number of the day, from 1.</summary>
		public long DayAt(long tick) => tick / DayTicks + 1;
		public int TickOfDay(long tick) => (int)(tick % DayTicks);
		public bool IsNight(long tick) => TickOfDay(tick) >= OpenTicks;

		/// <summary>The time on the wall, in hours from 0 to 24.</summary>
		public double HoursAt(long tick)
		{
			var at = TickOfDay(tick);
			var hours = at < OpenTicks ? OpeningHour + at / (double)HourTicks : OpeningHour + OpenHours + (at - OpenTicks) * (24.0 - OpenHours) / NightTicks;
			return hours >= 24 ? hours - 24 : hours;
		}

		/// <summary>The open hour, from 0; the last one at night.</summary>
		public int HourIndex(long tick) => Math.Min(OpenHours - 1, TickOfDay(tick) / HourTicks);

		/// <summary>The shift, from 0; the night belongs to the last one.</summary>
		public int ShiftAt(long tick) => Math.Min(Shifts - 1, TickOfDay(tick) / ShiftTicks);

		/// <summary>The tick of a time on the wall in a day. Hours before the opening belong to the end of that day.</summary>
		public long TickOn(long day, double hours)
		{
			var after = hours - OpeningHour;
			if (after < 0) after += 24;
			var at = after < OpenHours ? after * HourTicks : OpenTicks + (after - OpenHours) * NightTicks / (24.0 - OpenHours);
			return (day - 1) * DayTicks + (long)Math.Round(at);
		}

		/// <summary>The accounts of the day are closed in this tick.</summary>
		public bool Closes(long tick) => TickOfDay(tick) == OpenTicks - 1;

		/// <summary>Real time as ticks. What is left of a second waits for the next time. A clock turned back earns and loses nothing.</summary>
		/// <param name="calculatedToMs">Up to where the business was calculated; it moves on.</param>
		public static long Passed(ref long calculatedToMs, long nowMs)
		{
			if (calculatedToMs <= 0 || nowMs < calculatedToMs)
			{
				calculatedToMs = nowMs;
				return 0;
			}
			var ticks = (long)((nowMs - calculatedToMs) / TickMs);
			calculatedToMs += (long)(ticks * TickMs);
			return ticks;
		}
	}
}
