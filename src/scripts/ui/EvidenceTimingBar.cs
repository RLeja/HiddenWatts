using Godot;

namespace HiddenWatts.Scripts.Ui;

public partial class EvidenceTimingBar : Control
{
    public double ZoneWidth { get; set; } = 0.26;
    public double ZoneStart { get; private set; }
    public double ZoneEnd => ZoneStart + ZoneWidth;

    public double MarkerPosition { get; set; }
    public bool Active { get; set; }
    public bool Captured { get; set; }
    public float MissFlash { get; set; }

    public bool InCaptureZone => MarkerPosition >= ZoneStart && MarkerPosition <= ZoneEnd;

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(0, 32);
        MouseFilter = MouseFilterEnum.Ignore;
        RandomizeZone();
    }

    public void RandomizeZone()
    {
        double margin = System.Math.Min(0.08, (1 - ZoneWidth) / 2);
        double range = System.Math.Max(0, 1 - ZoneWidth - margin * 2);
        ZoneStart = margin + System.Random.Shared.NextDouble() * range;
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawStyleBox(UiKit.Box("dce3d9", 0), new Rect2(0, 5, Size.X, 22));
        DrawRect(new Rect2((float)ZoneStart * Size.X, 5, (float)(ZoneEnd - ZoneStart) * Size.X, 22),
            new Color(Active || Captured ? "8bc09b" : "b4c5b6"));

        if (Active || Captured)
        {
            float x = Mathf.Clamp((float)MarkerPosition * Size.X, 2, Size.X - 2);
            DrawLine(new Vector2(x, 0), new Vector2(x, 32), MissFlash > 0 ? new Color("b24e45") : UiKit.Ink, 3, true);
        }
    }
}
