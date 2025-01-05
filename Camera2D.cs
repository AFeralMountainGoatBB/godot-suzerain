using Godot;
using System;

public partial class Camera2D : Godot.Camera2D
{
	public double ZoomSpeed {get;set;} = 20.0;
	public double ZoomFactor {get; set;} = 1.0;
	public int ScrollSpeed{get;set;} = 20;
	public bool Zooming {get;set;} = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Zooming)
		{
			Zoom = new Vector2((float)Mathf.Lerp(Zoom.X, Zoom.X * ZoomFactor, ZoomSpeed * delta), (float)Mathf.Lerp(Zoom.Y, Zoom.Y * ZoomFactor, ZoomSpeed * delta));
		}
		ZoomFactor = 1.0;
		Zooming = false;
	}
	public override void _UnhandledInput(InputEvent @event)
	{
		var InputX = 0;
		var InputY = 0;
		if (Input.IsActionPressed("arrowRight"))
		{
			InputX += ScrollSpeed;
		}
		if (Input.IsActionPressed("arrowLeft"))
		{
			InputX -= ScrollSpeed;
		}
		if (Input.IsActionPressed("arrowUp"))
		{
			InputY -= ScrollSpeed;
		}
		if (Input.IsActionPressed("arrowDown"))
		{
			InputY += ScrollSpeed;
		}
		if (Input.IsActionJustPressed("mouseWheelUp"))
		{
			Zooming = true;
			ZoomFactor += 0.01 * ZoomSpeed;
		}
		else if (Input.IsActionJustPressed("mouseWheelDown"))
		{
			Zooming = true;
			ZoomFactor -= 0.01 * ZoomSpeed;
		}
		else {
			Zooming = false;
		}
		if (InputX!=0 || InputY!=0)
		{
			Position = new Vector2(Mathf.Lerp(Position.X, Position.X + InputX * Zoom.X, ScrollSpeed * 1), Mathf.Lerp(Position.Y, Position.Y + InputY * Zoom.Y, ScrollSpeed * 1));
		}
		base._Input(@event);
	}
}
