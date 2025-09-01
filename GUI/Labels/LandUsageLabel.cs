using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Godot;
using HexMap.Tile;

public partial class LandUsageLabel : Label
{
    public void SetLandUseage(TileDataObject tileData)
    {
        var workingString =
            $"ForestCover: {tileData.landUsageData.ForestArea}sqm, ConstructedArea:{tileData.landUsageData.ConstructedArea}sqm, Arability:{tileData.arability}%";
        this.Text = workingString;
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() { }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    private void _HandleUpdateEvent(TileDataObject newTile)
    {
        // GD.Print("Signal new tile activated");
        SetLandUseage(newTile);
    }
}
