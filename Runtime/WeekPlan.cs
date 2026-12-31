namespace ITKamianets.Engine.Business
{
	/// <summary>The shifts of a week that somebody works, one bit for each: first all shifts of Monday, then of Tuesday. Three shifts a day fit well.</summary>
	public static class WeekPlan
	{
		public static int Slot(int weekday, int shift, int shiftsOfDay) => weekday * shiftsOfDay + shift;

		public static bool Works(int week, int slot) => (week >> slot & 1) != 0;

		public static int With(int week, int slot, bool works) => works ? week | 1 << slot : week & ~(1 << slot);

		/// <summary>How many shifts are planned.</summary>
		public static int Shifts(int week)
		{
			var count = 0;
			for (var left = (uint)week; left != 0; left &= left - 1) count++;
			return count;
		}
	}
}
