using System;
using Godot;

namespace HiddenWatts.Scripts.Ui;

public partial class EvidenceCollection : VBoxContainer
{
    private EvidenceConnector connector;
    private EvidenceTimingBar timing;
    private Label instruction;
    private Label status;
    private Button capture;
    private double elapsed;
    private double completionTime;
    private bool finished;
    private bool paused;

    public Texture2D DeviceTexture { get; set; }
    public double TimingZoneWidth { get; set; } = 0.26;
    public event Action Collected;

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 10);
        instruction = UiKit.Text("Drag the gold connector into the device’s port.", 19);
        AddChild(instruction);
        connector = new EvidenceConnector { Name = "EvidenceConnector", DeviceTexture = DeviceTexture };
        connector.ReaderConnected += StartTiming;
        AddChild(connector);
        timing = new EvidenceTimingBar { Name = "EvidenceTimingBar", ZoneWidth = TimingZoneWidth };
        AddChild(timing);
        var row = new HBoxContainer();
        status = UiKit.Text("Connect the reader first.", 15);
        status.Name = "CollectionStatus";
        status.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        status.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(status);
        capture = UiKit.Primary("Connect reader", Activate);
        capture.Name = "CaptureReadings";
        row.AddChild(capture);
        AddChild(row);
    }

    private void StartTiming()
    {
        elapsed = 0;
        paused = false;
        timing.RandomizeZone();
        timing.Active = true;
        capture.Text = "Capture readings";
        instruction.Text = "Press Capture when the moving marker is inside the green zone.";
        status.Text = "Connected / A miss restarts the connection.";
        SoundEffects.Play(this, "Click");
    }

    public void Activate()
    {
        if (finished)
        {
            return;
        }

        if (!connector.Connected)
        {
            connector.ConnectReader();
            return;
        }

        if (paused)
        {
            paused = false;
            capture.Text = "Capture readings";
            status.Text = "Connected / A miss restarts the connection.";
            return;
        }

        if (!timing.InCaptureZone)
        {
            bool early = timing.MarkerPosition < timing.ZoneStart;
            connector.DisconnectReader();
            elapsed = 0;
            timing.Active = false;
            timing.MarkerPosition = 0;
            timing.MissFlash = 0;
            timing.QueueRedraw();
            capture.Text = "Reconnect reader";
            instruction.Text = "Connection lost. Reconnect the reader to try again.";
            status.Text = early ? "Too early. Start again from the connector." : "Too late. Start again from the connector.";
            SoundEffects.Play(this, "Error");
            return;
        }

        SoundEffects.Play(this, "CaptureConfirmed.wav");
        finished = true;
        timing.Active = false;
        timing.Captured = true;
        timing.QueueRedraw();
        capture.Disabled = true;
        instruction.Text = "Signal captured. Opening your evidence…";
        status.Text = "Readings saved";
        completionTime = 0.35;
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMWindowFocusOut && connector != null && connector.Connected && !finished)
        {
            paused = true;
            capture.Text = "Resume capture";
            status.Text = "Paused / Your inspection is still available.";
        }
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        if (finished)
        {
            if (completionTime > 0)
            {
                completionTime -= delta;

                if (completionTime <= 0)
                {
                    Collected?.Invoke();
                }
            }

            return;
        }

        if (!connector.Connected || paused)
        {
            return;
        }

        elapsed += delta;
        double cycle = elapsed * 0.45 % 2;
        timing.MarkerPosition = cycle <= 1 ? cycle : 2 - cycle;
        timing.MissFlash = Mathf.Max(0, timing.MissFlash - (float)delta);
        timing.QueueRedraw();
    }
}
