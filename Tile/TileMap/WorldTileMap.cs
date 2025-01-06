using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class WorldData : Node2D
{
    public Dictionary<Vector2I, TileDataObject> worldMap { get; set; }
    private Tuple<int, int> _worldSize { get; set; }

    public uint seed { get; set; } = GD.Randi();

    public bool arabilityLayerFlag = true;
    public bool treeLayerFlag = true;

    public FastNoiseLite TreeNoise = new FastNoiseLite();
    public FastNoiseLite ArableNoise = new FastNoiseLite();

    public WorldData()
    {
        GD.Print("creating worldMap parameterless");
        worldMap = new Dictionary<Vector2I, TileDataObject>();
        _worldSize = new Tuple<int, int>(200, 200);
        SetupNoiseGen(seed);

        GenerateWorld();
        GenerateNeighbors();
        GenerateArability(ArableNoise);
        GenerateTrees(TreeNoise);
    }

    public WorldData(int xSize, int ySize) // I think this is probably implemented in instances
    {
        GD.Print("creating worldMap");
        _worldSize = new Tuple<int, int>(xSize, ySize);
        GenerateWorld();
    }

    public void _HandleArableLayerToggle(bool toggled)
    {
        arabilityLayerFlag = toggled;
        // UpdateTilesVisually(); make a signal to world
    }

    //generate seeds for generating noise and setup classes
    public void SetupNoiseGen(ulong seed)
    {
        GD.Seed(123456789); // set world seed here
        //then setup seeds for noise objects, derived from world seed
        TreeNoise.Seed = (int)GD.Randi();
        ArableNoise.Seed = (int)GD.Randi();

        //setup noise objects settings here
        TreeNoise.NoiseType = FastNoiseLite.NoiseTypeEnum.Perlin;
        TreeNoise.Frequency = 0.1F;
    }

    private void GenerateWorld()
    {
        int tileIncrementId = 0; // use this to number all the tiles as their ID
        GD.Print("generating world");
        for (var x = -1 * _worldSize.Item1 / 2; x < _worldSize.Item1 / 2; x++)
        {
            for (var y = -1 * _worldSize.Item2 / 2; y < _worldSize.Item2 / 2; y++)
            {
                //create a tile in every quadrant
                worldMap[new Vector2I(x, y)] = new TileDataObject(tileIncrementId.ToString(), x, y);
                tileIncrementId++;
                worldMap[new Vector2I(-x, y)] = new TileDataObject(
                    tileIncrementId.ToString(),
                    -x,
                    y
                );
                tileIncrementId++;
                worldMap[new Vector2I(-x, -y)] = new TileDataObject(
                    tileIncrementId.ToString(),
                    -x,
                    -y
                );
                tileIncrementId++;
                worldMap[new Vector2I(x, -y)] = new TileDataObject(
                    tileIncrementId.ToString(),
                    x,
                    -y
                );
                tileIncrementId++;
                // GD.Print("generated tile");
            }
        }
    }

    private void GenerateNeighbors()
    {
        //neighbor coordinates
        foreach (var tilePair in worldMap)
        { // loop over map, calculating and finding neighbors for each tile and setting it in each tile
            // GD.Print("Generating Neighbors for", tilePair.Value.coordinates, tilePair.Value.tileId);
            var tile = tilePair.Value;
            var vectorAdd = new Vector2I();
            tile.neighbors = new List<TileDataObject>();
            if (CheckExistance(tile.coordinates.X + 1, tile.coordinates.Y)) //CLICK!!(1, 0)
            {
                vectorAdd = new Vector2I(tile.coordinates.X + 1, tile.coordinates.Y);
                tile.neighbors = tile.neighbors.Append(worldMap[vectorAdd]).ToList();
            }
            if (CheckExistance(tile.coordinates.X + 1, tile.coordinates.Y - 1)) //CLICK!!(1, -1)
            {
                vectorAdd = new Vector2I(tile.coordinates.X + 1, tile.coordinates.Y - 1);
                tile.neighbors = tile.neighbors.Append(worldMap[vectorAdd]).ToList();
            }
            if (CheckExistance(tile.coordinates.X, tile.coordinates.Y + 1)) //CLICK!!(0, 1)
            {
                vectorAdd = new Vector2I(tile.coordinates.X, tile.coordinates.Y + 1);
                tile.neighbors = tile.neighbors.Append(worldMap[vectorAdd]).ToList();
            }
            if (CheckExistance(tile.coordinates.X, tile.coordinates.Y - 1)) //CLICK!!(0, -1)
            {
                vectorAdd = new Vector2I(tile.coordinates.X, tile.coordinates.Y - 1);
                tile.neighbors = tile.neighbors.Append(worldMap[vectorAdd]).ToList();
            }
            if (CheckExistance(tile.coordinates.X - 1, tile.coordinates.Y - 1)) //CLICK!!(-1, -1)
            {
                vectorAdd = new Vector2I(tile.coordinates.X - 1, tile.coordinates.Y - 1);
                tile.neighbors = tile.neighbors.Append(worldMap[vectorAdd]).ToList();
            }
            if (CheckExistance(tile.coordinates.X - 1, tile.coordinates.Y)) //CLICK!!(-1, 0)
            {
                vectorAdd = new Vector2I(tile.coordinates.X - 1, tile.coordinates.Y);
                tile.neighbors = tile.neighbors.Append(worldMap[vectorAdd]).ToList();
            }
        }
    }

    private bool CheckExistance(int x, int y)
    {
        var vectorCheck = new Vector2I(x, y);
        // GD.Print($"Checking for vector, {vectorCheck}");
        if (worldMap.ContainsKey(vectorCheck))
        {
            return true;
        }
        return false;
    }

    private void GenerateTrees(FastNoiseLite noise)
    {
        foreach (var tile in worldMap)
        {
            var noiseVal = noise.GetNoise2Dv(tile.Value.coordinates);
            if (noiseVal > 0.0)
            {
                worldMap[tile.Value.coordinates].landUsageData.SetForestArea(noiseVal);
                worldMap[tile.Value.coordinates].tileType = TileType.Forest;
            }
        }
        // extra: group and name forests after generation and have that information updated at tile level
    }

    private void GenerateArability(FastNoiseLite noise)
    {
        foreach (var tile in worldMap)
        {
            var noiseVal = Math.Abs(noise.GetNoise2Dv(tile.Value.coordinates));
            worldMap[tile.Value.coordinates].SetArability(noiseVal);
        }
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    public override void _UnhandledInput(InputEvent @event) { }

    private void PrintListOfCoords(string leadingString, List<TileDataObject> list)
    {
        var printString = leadingString;
        list.ForEach(item => printString = printString + ", " + item.coordinates.ToString());
        GD.Print(printString);
    }
}
