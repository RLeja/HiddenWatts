using Godot;

namespace HiddenWatts.Scripts.Gameplay;

public partial class ApplianceIndicator : Node2D
{
	public Vector2 DeviceSize { get; set; }

	public Vector2 DeviceOrigin { get; set; }

	public bool Nearby { get; set; }

	public bool Resolved { get; set; }

	public bool Checked { get; set; }

	public bool Inspected { get; set; }

	private float elapsedTime;

	public override void _Process(double delta)
	{
		elapsedTime += (float)delta;
		QueueRedraw();
	}

	private Color GetIndicatorColor()
	{
		if (Resolved)
		{
			return new Color("a4cc87");
		}

		return new Color(Checked ? "9dcef0" : Inspected ? "dfb45e" : "ffe29b");
	}

	public override void _Draw()
	{
		var rect = new Rect2(DeviceOrigin, DeviceSize);
		Color color = GetIndicatorColor();
		float pulse = 0.72f + 0.18f * Mathf.Sin(elapsedTime * 2.4f);

		if (!Resolved && !Checked)
		{
			for (int i = 7; i >= 2; i--)
			{
				DrawRect(rect.Grow(i), new Color(color, (Nearby ? 0.035f : 0.018f) * pulse), false, 2);
			}
		}

		float opacity = Resolved || Checked ? 0.25f : 0.45f * pulse;

		if (Nearby)
		{
			opacity = 0.9f;
		}

		DrawRect(rect.Grow(1), new Color(color, opacity), false, 0.7f);

		if (Resolved || Checked || Inspected)
		{
			Vector2 anchor = DeviceOrigin + new Vector2(DeviceSize.X - 2, 0);
			Vector2 center = ToLocal(ToGlobal(anchor) + Vector2.Up * 5);
			Transform2D badgeTransform = GlobalTransform.AffineInverse();
			badgeTransform.Origin = center;
			DrawSetTransformMatrix(badgeTransform);

			if (Resolved)
			{
				DrawLine(new Vector2(-3, 0), new Vector2(-1, 2), color, 1.5f);
				DrawLine(new Vector2(-1, 2), new Vector2(3, -2), color, 1.5f);
			}
			else if (Checked)
			{
				Vector2[] shield =
				{
					new(-3, -3), new(3, -3), new(3, 0),
					new(2, 2), new(0, 4), new(-2, 2), new(-3, 0)
				};
				DrawColoredPolygon(shield, new Color("c4e1ed"));
				DrawPolyline(new[]
				{
					shield[0], shield[1], shield[2], shield[3],
					shield[4], shield[5], shield[6], shield[0]
				}, new Color("315a68"), 1);
				DrawLine(new Vector2(-1, 0), new Vector2(1, 0), new Color("315a68"), 1);
			}
			else
			{
				DrawCircle(Vector2.Zero, 4, new Color("efd9a5"));
				DrawArc(Vector2.Zero, 3.5f, 0, Mathf.Tau, 24, new Color("805b24"), 1, true);
				DrawLine(Vector2.Zero, new Vector2(0, -2), new Color("805b24"), 1);
				DrawLine(Vector2.Zero, new Vector2(2, 1), new Color("805b24"), 1);
			}
			DrawSetTransformMatrix(Transform2D.Identity);
		}
	}
}
