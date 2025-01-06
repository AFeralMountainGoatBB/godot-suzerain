using System;
using System.Reflection.Metadata.Ecma335;
using Godot;

public partial class FeatureLayer : TileMapLayer
{
    public void UpdateVisuals(TileDataObject tileData)
    {
        var plainTile = new Vector2I(0, 0);
        var forestTile = new Vector2I(1, 0);

        SetCell(
            new Vector2I(tileData.coordinates.X, tileData.coordinates.Y),
            0,
            tileData.tileType != TileType.Forest ? plainTile : forestTile,
            0
        );
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() { }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }
}
