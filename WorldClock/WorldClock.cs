using System;
using Godot;
using HexMap.GlobalHelpers;

namespace HexMap.WorldClock
{
	public partial class WorldClock : Node
	{
		public World world { get; set; }

		private SignalBus signalBus { get; set; }
		const int HOURS_IN_DAY = 24;
		const int HOURS_IN_WEEK = HOURS_IN_DAY * 7;
		const int HOURS_IN_FOUR_WEEKS = HOURS_IN_WEEK * 4;

		public string WorldTimeString { get; set; }
		public DateTime WorldTime { get; set; }

		public WorldClock()
		{
			WorldTime = new DateTime(900, 3, 1, 12, 0, 0); //March 1st Noon, year 900
		}

		[Signal]
		public delegate void TimeChangeEventHandler(string newTimeFormatted);

		public override void _Ready()
		{
			signalBus = GetNode<SignalBus>("/root/World/SignalBus");
			TimeChangedSignal();
		}

		// progress should not be called from the outside, should be the actual timetelling structure
		private void ProgressOneHour()
		{
			WorldTime = WorldTime.AddHours(1);
			// GD.Print("progressing hour");
		}

		public void AdvanceOneHour()
		{
			ProgressOneHour();
			TimeChangedSignal();
		}

		public void AdvanceOneDay()
		{
			for (int x = 0; x < HOURS_IN_DAY; x++)
			{
				ProgressOneHour();
			}
			TimeChangedSignal();
		}

		public void AdvanceOneWeek()
		{
			for (int x = 0; x < HOURS_IN_WEEK; x++)
			{
				ProgressOneHour();
			}
			TimeChangedSignal();
		}

		public void AdvanceFourWeeks()
		{
			for (int x = 0; x < HOURS_IN_FOUR_WEEKS; x++)
			{
				ProgressOneHour();
			}
			TimeChangedSignal();
		}

		public void TimeChangedSignal()
		{
			// GD.Print("new time", GetDateTimeStringFormatted());
			WorldTimeString = WorldTime.ToString();
			signalBus.TimeChangedSignal(WorldTimeString);
		}

		public string GetDateTimeStringFormatted()
		{
			return WorldTime.ToString();
		}
	}
}
