using Godot;
using HexMap.GUI;

public partial class InteractiveLayer : TileMapLayer
{
    World WorldRef { get; set; }

    MainGuiController GuiController { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        WorldRef = GetNode<World>("/root/World");
        GuiController = GetNode<MainGuiController>("../../GUI");
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Input.IsActionJustPressed("LeftClick"))
        {
            var mousePos = GetGlobalMousePosition();
            var tilePos = LocalToMap(mousePos);
            GuiController.SelectTile(tilePos);

        }
        base._Input(@event);
    }
}
