using System;
using System.Collections;
using System.Reflection.Metadata.Ecma335;
using Godot;
using HexMap.Building;

public partial class BuildMenuList : ItemList
{
    public void UpdateBuildList()
    {
        Clear();
    }

    public void _HandleUpdateBuildList() { }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() { }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }
}
