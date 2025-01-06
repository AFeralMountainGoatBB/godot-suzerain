using System;
using Godot;

public partial class Camera2D : Godot.Camera2D
{
    public Vector2 ZoomTarget { get; set; }

    [Export]
    public double ZoomSpeed { get; set; } = 10;
    public int ScrollSpeed { get; set; } = 1000;
    private Vector2 DragStartMousePos { get; set; }
    private Vector2 DragStartCameraPos { get; set; }
    private bool isDragging { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        ZoomTarget = Zoom;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        ZoomHandler(delta);
        SimplePan(delta);
        ClickAndDrag(delta);
    }

    public void ZoomHandler(double delta)
    {
        if (Input.IsActionJustPressed("mouseWheelUp"))
        {
            ZoomTarget = new Vector2((float)(ZoomTarget.X * 1.1), (float)(ZoomTarget.Y * 1.1));
        }
        else if (Input.IsActionJustPressed("mouseWheelDown"))
        {
            ZoomTarget = new Vector2((float)(ZoomTarget.X * 0.9), (float)(ZoomTarget.Y * 0.9));
        }
        Zoom = Zoom.Slerp(ZoomTarget, (float)(ZoomSpeed * delta));
        // if (Zooming)
        // {
        //     Zoom = new Vector2(
        //         (float)Mathf.Lerp(Zoom.X, Zoom.X * ZoomFactor, ZoomSpeed * delta),
        //         (float)Mathf.Lerp(Zoom.Y, Zoom.Y * ZoomFactor, ZoomSpeed * delta)
        //     );
        // }
    }

    public void SimplePan(double delta)
    {
        var moveAmount = Vector2.Zero;
        if (Input.IsActionPressed("arrowRight"))
        {
            moveAmount.X += 1;
        }
        if (Input.IsActionPressed("arrowLeft"))
        {
            moveAmount.X -= 1;
        }
        if (Input.IsActionPressed("arrowUp"))
        {
            moveAmount.Y -= 1;
        }
        if (Input.IsActionPressed("arrowDown"))
        {
            moveAmount.Y += 1;
        }
        moveAmount = moveAmount.Normalized();
        Position += new Vector2(
            (float)(moveAmount.X * delta * ScrollSpeed * (1.00 / Zoom.X)),
            (float)(moveAmount.Y * delta * ScrollSpeed * (1.00 / Zoom.Y))
        );
    }

    public void ClickAndDrag(double delta)
    {
        if (!isDragging && Input.IsActionJustPressed("MMB"))
        {
            DragStartMousePos = GetViewport().GetMousePosition();
            DragStartCameraPos = Position;
            isDragging = true;
        }
        if (isDragging && Input.IsActionJustReleased("MMB"))
        {
            isDragging = false;
        }
        if (isDragging)
        {
            var moveVector = GetViewport().GetMousePosition() - DragStartMousePos;
            Position = new Vector2(
                DragStartCameraPos.X - moveVector.X * 1 / Zoom.X,
                DragStartCameraPos.Y - moveVector.Y * 1 / Zoom.Y
            );
        }
    }

    public override void _Input(InputEvent @event) { }

    public override void _UnhandledInput(InputEvent @event)
    {
        base._Input(@event);
    }
}
