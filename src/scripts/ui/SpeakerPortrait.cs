using Godot;

namespace HiddenWatts.Scripts.Ui;

public partial class SpeakerPortrait : Control
{
    public bool Homeowner { get; set; }
    public bool Speaking { get; set; }
    private float elapsed;

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        elapsed += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float bob = Speaking && Mathf.Sin(elapsed * 8) > 0.4f ? -1 : 0;
        DrawSetTransform(new Vector2(6, 2 + bob), 0, Vector2.One * 2);
        var skin = new Color("d6b49b");
        var hair = new Color(Homeowner ? "725340" : "343c40");
        var shirt = new Color(Homeowner ? "a38a60" : "526775");
        var ink = new Color("293931");
        DrawRect(new Rect2(4, 13, 10, 2), shirt);
        DrawRect(new Rect2(3, 15, 12, 6), shirt);
        DrawRect(new Rect2(7, 12, 4, 2), skin);
        DrawRect(new Rect2(5, 5, 8, 8), skin);
        DrawRect(new Rect2(4, 4, 10, 3), hair);
        DrawRect(new Rect2(4, 7, 2, 3), hair);
        DrawRect(new Rect2(12, 7, 2, Homeowner ? 2 : 4), hair);
        bool blinking = elapsed % 4 > 3.85f;
        DrawRect(new Rect2(7, 8, blinking ? 2 : 1, 1), ink);
        DrawRect(new Rect2(10, 8, blinking ? 2 : 1, 1), ink);
        bool openMouth = Speaking && (int)(elapsed * 10) % 2 == 0;
        DrawRect(new Rect2(8, 11, 3, openMouth ? 2 : 1), ink);
    }
}
