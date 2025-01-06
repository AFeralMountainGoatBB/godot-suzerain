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

    //currently imagining the size of a single tile to be about one hectare (100m x 100m) (10,000sqm),
    // maybe should fudge so an acre is about 2.5 acres (area one person can conceivably plow with a team of oxen in 1 day)
    public LandUseageData landUsageData { get; set; }
    public List<Building> buildings { get; set; }

    public int arability { get; set; } // will be a percent value between 0->100

    public TileType tileType { get; set; } // designed to be deleted at further date, instead will go with complex land usage

    public TileDataObject()
    {
        tileId = new Guid().ToString();
        neighbors = new List<TileDataObject>();
        // landUsageData = new LandUseageData();
        // buildings = new List<Building>();
        // GD.Print("Inside blank tile constructor");
    }

    public void SetArability(float noiseFloat)
    {
        //convert a positive float from noise array to an int between 1 and 100
        var convertedArability = (int)(noiseFloat * 100) + 30;
        // GD.Print("new arability", convertedArability);
        arability = convertedArability > 100 ? 100 : convertedArability;
    }

    public bool IsPlantable()
    {
        return tileType != TileType.Houses && tileType != TileType.Forest;
    }

    public bool EnoughRoomToBuild(int neededSpace)
    {
        if (landUsageData.GetFreeSpace() <= neededSpace)
        {
            return false;
        }
        return true;
    }

    public TileDataObject(string id, int xCoord, int yCoord)
    {
        tileId = id;
        neighbors = new List<TileDataObject>();
        coordinates = new Vector2I(xCoord, yCoord);
        landUsageData = new LandUseageData();
        buildings = new List<Building>();
    }
}

public enum TileType
{
    Plains,
    Forest,
    Houses,
    Hills
}
