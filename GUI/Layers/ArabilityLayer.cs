using System;
using Godot;

public partial class ArabilityLayer : TileMapLayer
{
    public void UpdateVisuals(TileDataObject tile, bool arabilityLayerFlag)
    {
        var arableTile = new Vector2I(0, 1);
        var lessArableTile = new Vector2I(1, 1);
        var leastArableTile = new Vector2I(2, 1);
        if (arabilityLayerFlag == false)
        {
            // GD.Print($"printing all good arability");
            SetCell(new Vector2I(tile.coordinates.X, tile.coordinates.Y), 0, arableTile, 0);
        }
        else
        {
            // GD.Print($"differentiating arability");
            if (tile.arability < 33)
            {
                SetCell(
                    new Vector2I(tile.coordinates.X, tile.coordinates.Y),
                    0,
                    leastArableTile,
                    0
                );
            }
            else if (tile.arability >= 33 && tile.arability <= 66)
            {
                SetCell(new Vector2I(tile.coordinates.X, tile.coordinates.Y), 0, lessArableTile, 0);
            }
            else if (tile.arability > 66)
            {
                SetCell(new Vector2I(tile.coordinates.X, tile.coordinates.Y), 0, arableTile, 0);
            }
        }
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }
}
