using System;
using Godot;

namespace HiddenWatts.Scripts.Ui;

public partial class EvidenceConnector : Control
{
    private TextureRect image;
    private Vector2 plug;
    private bool dragging;
    private float elapsed;

    public Texture2D DeviceTexture { get; set; }
    public bool Connected { get; private set; }
    public event Action ReaderConnected;

    private Vector2 RestingPlug => new(175, 100);
    private Vector2 Port => new(Size.X * 0.65f, 125);

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(0, 155);
        MouseDefaultCursorShape = CursorShape.PointingHand;
        plug = RestingPlug;
        image = new TextureRect
        {
            Texture = DeviceTexture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(image);
        Resized += PositionImage;
        PositionImage();
    }

    private void PositionImage()
    {
        image.Position = new Vector2(Port.X - 70, 5);
        image.Size = new Vector2(140, 105);
    }

    public override void _Process(double delta)
    {
        elapsed += (float)delta;

        if (!Connected && !dragging)
        {
            plug = plug.Lerp(RestingPlug, 1 - Mathf.Exp(-(float)delta * 15));
        }

        QueueRedraw();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (Connected || Size.X < 300 || Size.Y < 30)
        {
            return;
        }

        if (@event is InputEventMouseButton mouse && mouse.ButtonIndex == MouseButton.Left)
        {
            if (mouse.Pressed && mouse.Position.DistanceTo(plug) < 30)
            {
                dragging = true;
                AcceptEvent();
            }
            else if (!mouse.Pressed && dragging)
            {
                dragging = false;

                if (mouse.Position.DistanceTo(Port) < 32)
                {
                    ConnectReader();
                }

                AcceptEvent();
            }
        }
        else if (@event is InputEventMouseMotion motion && dragging)
        {
            plug = motion.Position.Clamp(Vector2.One * 15, Size - Vector2.One * 15);
            AcceptEvent();
        }
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMWindowFocusOut)
        {
            dragging = false;
        }
    }

    public void ConnectReader()
    {
        if (Connected)
        {
            return;
        }

        Connected = true;
        dragging = false;
        ReaderConnected?.Invoke();
    }

    public void DisconnectReader()
    {
        Connected = false;
        dragging = false;
        plug = RestingPlug;
        QueueRedraw();
    }

    public override void _Draw()
    {
        var font = UiKit.UiFont;
        DrawStyleBox(UiKit.Box("e7ede2", 0), new Rect2(Vector2.Zero, Size));
        DrawStyleBox(UiKit.Box("243b32", 0), new Rect2(25, 30, 95, 55));
        DrawString(font, new Vector2(38, 51), "READER", fontSize: 13, modulate: Colors.White);
        DrawRect(new Rect2(38, 63, 67, 6), Connected ? new Color("82c49a") : new Color("7e8d83"));
        Vector2 end = Connected ? Port : plug;
        var cable = new[] { new Vector2(70, 85), new Vector2(70, 135), new Vector2(end.X - 25, 135), end };
        DrawPolyline(cable, UiKit.Muted, 4, true);
        DrawCircle(Port, 16 + (Connected ? 0 : Mathf.Sin(elapsed * 4) * 2), new Color("c4d7c6"));
        DrawCircle(Port, 8, UiKit.Ink);
        DrawStyleBox(UiKit.Box(Connected ? "287653" : "d3a250", 0), new Rect2(end - new Vector2(13, 9), new Vector2(26, 18)));

        if (!Connected)
        {
            DrawLine(end + new Vector2(13, -4), end + new Vector2(20, -4), UiKit.Ink, 3);
            DrawLine(end + new Vector2(13, 4), end + new Vector2(20, 4), UiKit.Ink, 3);
            DrawString(font, Port + new Vector2(25, 5), "PORT", fontSize: 12, modulate: UiKit.Muted);
        }
        else
        {
            DrawCircle(cable[1].Lerp(cable[2], (elapsed * 0.6f) % 1), 3, new Color("82c49a"));
        }
    }
}
