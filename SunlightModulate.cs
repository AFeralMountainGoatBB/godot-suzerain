using System;
using Godot;

public partial class SunlightModulate : CanvasModulate
{
    [Export]
    public GradientTexture1D dayNightGradient { get; set; }
    private Color NIGHT_COLOR = new Color("#0913da");
    private Color DAY_COLOR = new Color("#ffffff");

    private TimeSpan Sunrise { get; set; } // in future will dynamically set this per date
    private TimeSpan Sunset { get; set; }

    public SunlightModulate()
    {
        // Sunrise = new TimeSpan(6,53,0);
        // Sunset = new TimeSpan(19,4,0);
        Sunrise = new TimeSpan(7, 0, 0);
        Sunset = new TimeSpan(19, 0, 0);
    }

    public void _HandleTimeChange(string newTimeFormatted)
    {
        var dateTime = DateTime.Parse(newTimeFormatted);
        float hour = dateTime.Hour;
        DaylightEquation(hour);
        // calculate a sin function, opposing peaks should be noon and midnight
    }

    public void DaylightEquation(float hour)
    {
        var timeModified = Math.Abs(hour / 12);
        if (timeModified >= 1)
        {
            timeModified = Mathf.Abs(12 - (hour - 12)) / 12;
        }
        // var time;
        float sunriseThing = Sunrise.Hours - 6;
        float sunriseModifier = sunriseThing / 12;
        GD.Print($"Sunrise at {Sunrise.Hours}, Modifier:{sunriseModifier}");
        var adjustedTime = timeModified - sunriseModifier;
        if (adjustedTime > 1)
        {
            adjustedTime = 1;
        }
        if (adjustedTime < 0)
        {
            adjustedTime = 0;
        }
        Color = dayNightGradient.Gradient.Sample((float)adjustedTime);
        GD.Print(
            $"Hour:{hour}, timeModified={timeModified}, timeAdjusted={adjustedTime}, color={Color}"
        );
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() { }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }
}
