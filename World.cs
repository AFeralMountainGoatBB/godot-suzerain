using System;
using Godot;

public partial class World : Node2D
{
    public WorldData WorldData { get; set; }
    const int HOURS_IN_DAY = 24;
    const int HOURS_IN_WEEK = HOURS_IN_DAY * 7;
    const int HOURS_IN_FOUR_WEEKS = HOURS_IN_WEEK * 4;

    private FeatureLayer FeatureLayer { get; set; }
    private ArabilityLayer ArabilityLayer { get; set; }

    //world class will govern time itself, or at least contain the lower bits
    [Export]
    [ExportGroup("worldState")]
    public string WorldTimeString { get; set; }
    public DateTime WorldTime { get; set; }

    [Signal]
    public delegate void TimeChangeEventHandler(string newTimeFormatted);

    [Signal]
    public delegate void BuildingChangedSyncEventHandler(Godot.Collections.Dictionary buildings);

    public World()
    {
        WorldData = new WorldData();
        WorldTime = new DateTime(900, 1, 1, 12, 0, 0);
    }

    public override void _Ready()
    {
        FeatureLayer = GetNode<FeatureLayer>("WorldLayer/FeatureLayer");
        ArabilityLayer = GetNode<ArabilityLayer>("WorldLayer/ArabilityLayer");

        UpdateTilesVisually();
        TimeChangedSignal();
    }

    private void UpdateTilesVisually()
    {
        foreach (var tilePair in WorldData.worldMap)
        {
            //call the update function for each layer, feature and arability

            var tile = tilePair.Value;
            FeatureLayer.UpdateVisuals(tile);
            ArabilityLayer.UpdateVisuals(tile, WorldData.arabilityLayerFlag);
        }
    }

    // progress should not be called from the outside, should be the actual timetelling structure
    private void ProgressOneHour()
    {
        WorldTime = WorldTime.AddHours(1);
        // GD.Print("progressing hour");
    }

    public void AdvanceOneHour()
    {
        ProgressOneHour();
        TimeChangedSignal();
    }

    public void AdvanceOneDay()
    {
        for (int x = 0; x < HOURS_IN_DAY; x++)
        {
            ProgressOneHour();
        }
        TimeChangedSignal();
    }

    public void AdvanceOneWeek()
    {
        for (int x = 0; x < HOURS_IN_WEEK; x++)
        {
            ProgressOneHour();
        }
        TimeChangedSignal();
    }

    public void AdvanceFourWeeks()
    {
        for (int x = 0; x < HOURS_IN_FOUR_WEEKS; x++)
        {
            ProgressOneHour();
        }
        TimeChangedSignal();
    }

    public void TimeChangedSignal()
    {
        // GD.Print("new time", GetDateTimeStringFormatted());
        WorldTimeString = WorldTime.ToString();
        EmitSignal(SignalName.TimeChange, GetDateTimeStringFormatted());
    }

    public string GetDateTimeStringFormatted()
    {
        return WorldTime.ToString();
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }
}
