using System;
using Godot;
using HexMap.GlobalHelpers;

public partial class TileInfoDisplay : Control
{
	protected SignalBus signalBus;

	private TileDataObject _selectedTile { get; set; }
	public TileDataObject selectedTile
	{
		get { return _selectedTile; }
		set
		{
			_selectedTile = value;
			// GD.Print("set tile", value.coordinates);
			signalBus.SelectedTileChangeSignal(value);
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		signalBus = GetNode<SignalBus>("/root/World/SignalBus");
	}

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
