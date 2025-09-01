using Godot;

namespace HexMap.GUI.Layers
{
	public partial class ObjectsLayer : TileMapLayer
	{
		World WorldRef { get; set; }

		public override void _Ready()
		{
			WorldRef = GetNode<World>("/root/World");
		}

		public void UpdateVisuals(TileDataObject tileData)
		{
			//clear children?
			//get objects to place on tile
			// var placeables = tileData.GetPlaceables();
			// var tilePos = tileData.GlobalPosition;
			// foreach (var item in placeables)
			// {
			// GD.Print("making object at ", tilePos);
			// var newItem = new LayerObject(tilePos, item);
			// this.AddChild(newItem);
			// }
		}
	}
}
