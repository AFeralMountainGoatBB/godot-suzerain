using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace HexMap.GlobalHelpers
{
	//responsibility: to accept all signals and forward them to the interested parties, making all communication of events pass through this
	public partial class SignalBus : Node
	{
		[Signal]
		public delegate void SelectedTileChangeEventHandler(TileDataObject newTile);

		[Signal]
		public delegate void TimeChangeEventHandler(string newTimeFormatted);

		[Signal]
		public delegate void RefreshVisualsEventHandler(string newTimeFormatted);

		[Signal]
		public delegate void BuildingRequestedEventHandler(
			string buildingTypeId,
			TileDataObject location
		);

		public void BuildingRequestedSignal()
		{
			EmitSignal(SignalName.BuildingRequested);
		}

		public void SelectedTileChangeSignal(TileDataObject newTile)
		{
			EmitSignal(SignalName.SelectedTileChange, newTile);
		}

		public void RefreshVisualsSignal()
		{
			EmitSignal(SignalName.RefreshVisuals);
		}

		public void TimeChangedSignal(string newTimeFormatted)
		{
			EmitSignal(SignalName.TimeChange, newTimeFormatted);
		}
	}
}
