using Godot;
using HexMap.Building;
using HexMap.GlobalHelpers;
using HexMap.GUI.Layers;

namespace HexMap.GUI
{
	public partial class MainGuiController : Node
	{
		//responsibility, get all signals from gui elements and interpret them, and hold state for certain things like selected tile

		private FeatureLayer FeatureLayer { get; set; }
		private ArabilityLayer ArabilityLayer { get; set; }
		private ObjectsLayer ObjectsLayer { get; set; }

		public bool arabilityLayerFlag = true;
		public bool treeLayerFlag = true;

		private SignalBus SignalBus { get; set; }
		private TileDataObject SelectedTile { get; set; }
		private World World { get; set; }
		private TileInfoDisplay TileDisplay { get; set; }

		private IBuilding SelectedBuilding { get; set; }

		public void BuildingRequestedSignal()
		{
			SignalBus.BuildingRequestedSignal();
		}

		public override void _Ready()
		{
			World = GetNode<World>("../../World");
			FeatureLayer = GetNode<FeatureLayer>("../WorldLayer/FeatureLayer");
			ArabilityLayer = GetNode<ArabilityLayer>("../WorldLayer/ArabilityLayer");
			SignalBus = GetNode<SignalBus>("/root/World/SignalBus");
			ObjectsLayer = GetNode<ObjectsLayer>("../WorldLayer/ObjectsLayer");
			TileDisplay = GetNode<TileInfoDisplay>("./TileInfoDisplay");
			UpdateTilesVisually();
		}

		private void UpdateTilesVisually()
		{
			foreach (var tilePair in World.WorldData.worldMap)
			{
				//call the update function for each layer, feature and arability

				var tile = tilePair.Value;
				FeatureLayer.UpdateVisuals(tile);
				ArabilityLayer.UpdateVisuals(tile, arabilityLayerFlag);
				ObjectsLayer.UpdateVisuals(tile);
			}
		}

		public void SelectTile(Vector2I coords)
		{
			if (World.WorldData.worldMap.ContainsKey(coords))
			{
				var tile = World.WorldData.worldMap[coords];
				if (TileDisplay.Visible == false)
				{
					SelectedTile = tile;
					TileDisplay.selectedTile = tile;
					TileDisplay.Visible = true;
				}
				// GD.Print($"CLICK!!{coords}, Id: {tile.tileId} Type:{tile.tileType}");
			}
		}

		public void HandleArableLayerToggle(bool toggled)
		{
			arabilityLayerFlag = toggled;
			UpdateTilesVisually();
		}
	}
}
