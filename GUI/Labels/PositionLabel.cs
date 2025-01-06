using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Godot;

public partial class PositionLabel : Label
{
    public void SetCoords(Vector2I coords)
    {
        GD.Print("Setting coords");
        this.Text = coords.ToString();
        GD.Print("set coords success");
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() { }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    private void _HandleUpdateEvent(TileDataObject newTile)
    {
        GD.Print("Signal new tile activated");
        SetCoords(newTile.coordinates);
    }
}
