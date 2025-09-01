using System.Collections.Generic;
using Godot;
using HexMap.Building;

public partial class BuildMenuList : ItemList
{
	//TODO: Get buildlist from elsewhere, for now we hardcode
	public List<IBuilding> Buildables { get; set; } =
		new List<IBuilding> { new Field(), new MarketSquare(), new House() }; //Should have a blueprint for each building? One that maybe

	public void UpdateBuildList()
	{
		Clear();
		foreach (var buildable in Buildables)
		{
			AddItem(buildable.BuildingName);
		}
	}

	public void HandleItemSelected(int index)
	{
		//find the item and select it using the index
	}

	public void HandleItemActivated(int index)
	{
		//find item and try to build it using the index
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		UpdateBuildList();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta) { }
}
