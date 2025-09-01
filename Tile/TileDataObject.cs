using System;
using System.Collections.Generic;
using Godot;
using HexMap.Building;
using HexMap.Tile;

public partial class TileDataObject : Node2D
{
	public string tileId { get; set; } //unique Id, currently unused
	public Vector2I coordinates { get; set; } // location in tilegrid
	public List<TileDataObject> neighbors { get; set; } //pathfinding info

	//currently imagining the size of a single tile to be about one hectare (100m x 100m) (10,000sqm), Maybe 1 acre would be better
	// maybe should fudge so an acre is about 2.5 acres (area one person can conceivably plow with a team of oxen in 1 day)
	public LandUseageData landUsageData { get; set; }
	public List<IBuilding> buildings { get; set; }

	public int arability { get; set; } // will be a percent value between 0->100

	public TileType tileType { get; set; } // designed to be deleted at further date, instead will go with complex land usage

	public TileDataObject()
	{
		tileId = new Guid().ToString();
		neighbors = new List<TileDataObject>();
		landUsageData = new LandUseageData();
		buildings = new List<IBuilding>();
		// GD.Print("Inside blank tile constructor");
	}

	public void SetArability(float noiseFloat)
	{
		//convert a positive float from noise array to an int between 1 and 100
		var convertedArability = (int)(noiseFloat * 100) + 30;
		// GD.Print("new arability", convertedArability);
		arability = convertedArability > 100 ? 100 : convertedArability;
	}

	public bool EnoughRoomToBuild(int neededSpace)
	{
		if (landUsageData.GetFreeSpace() <= neededSpace) //in future check for trees as choppable
		{
			return false;
		}
		return true;
	}

	public void Build(IBuilding newBuilding)
	{
		buildings.Add(newBuilding);
		landUsageData.AddToConstructedArea(newBuilding.Footprint);
	}

	public List<Placeable> GetPlaceables()
	{
		var retList = new List<Placeable>();
		//get percent of tree cover, and percent of building cover
		//put into list
		var constructedPercent = landUsageData.GetConstructedPercentage();
		var treePercent = landUsageData.GetForestPercentage();
		var treePlaceables = treePercent / 25;
		var buildingPlaceables = constructedPercent / 25;
		for (int i = 0; i < buildingPlaceables; i++)
		{
			retList.Add(Placeable.Building);
		}

		for (int i = 0; i < treePlaceables; i++)
		{
			// GD.Print("Trees");
			retList.Add(Placeable.Trees);
		}
		if (retList.Count > 0)
		{
			// GD.Print("a list!", retList);
		}
		return retList;
	}

	public TileDataObject(string id, int xCoord, int yCoord)
	{
		tileId = id;
		neighbors = new List<TileDataObject>();
		coordinates = new Vector2I(xCoord, yCoord);
		landUsageData = new LandUseageData();
		buildings = new List<IBuilding>();
	}
}

public enum Placeable
{
	Trees,
	Building,
	Person
}

public enum TileType
{
	Plains,
	Forest,
	Houses,
	Hills
}
