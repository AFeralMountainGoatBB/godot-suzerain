using Godot;

public partial class InteractiveLayer : TileMapLayer
{
    World WorldRef { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        WorldRef = GetNode<World>("/root/World");
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Input.IsActionJustPressed("LeftClick"))
        {
            var mousePos = GetGlobalMousePosition();
            var tilePos = LocalToMap(mousePos);

            if (WorldRef.WorldData.worldMap.ContainsKey(tilePos))
            {
                var tile = WorldRef.WorldData.worldMap[tilePos];
                GD.Print($"CLICK!!{tilePos}, Id: {tile.tileId} Type:{tile.tileType}");
                TileInfoDisplay hexDisplay = (TileInfoDisplay)GetNode(
                    $"/root/World/GUI/{nameof(TileInfoDisplay)}"
                );
                GD.Print("got hex display, visiblity ", hexDisplay.Visible);
                if (hexDisplay.Visible == false)
                {
                    hexDisplay.selectedTile = tile;
                    GD.Print("hex display set tile success");
                    hexDisplay.Visible = true;
                    GD.Print(hexDisplay.selectedTile.coordinates);
                }
            }
        }
        base._Input(@event);
    }
}
