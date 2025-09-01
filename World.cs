using System;
using Godot;

public partial class World : Node
{
	public WorldData WorldData { get; set; }

	public World()
	{
		WorldData = new WorldData();
	}

	public override void _Ready() { }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta) { }
}
