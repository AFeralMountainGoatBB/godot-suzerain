using System;
using Godot;

public partial class TileInfoDisplay : Control
{
    [Signal]
    public delegate void SelectedTileChangeEventHandler(TileDataObject newTile);

    private TileDataObject _selectedTile { get; set; }
    public TileDataObject selectedTile
    {
        get { return _selectedTile; }
        set
        {
            _selectedTile = value;
            // GD.Print("set tile", value.coordinates);
            EmitSignal(SignalName.SelectedTileChange, value);
        }
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() { }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Input.IsActionJustPressed("escape"))
        {
            this.Hide();
        }
    }

    private void OnExitPressed()
    {
        this.Hide();
    }
}
