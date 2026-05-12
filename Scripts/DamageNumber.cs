using Godot;

public partial class DamageNumber : Node2D
{
	public static void Show(Node parent, Vector2 position, int amount, Color color)
	{
		var number = new DamageNumber();
		number.Setup(amount, color);
		number.GlobalPosition = position + new Vector2((float)GD.RandRange(-10, 10), (float)GD.RandRange(-5, 5));
		parent.AddChild(number);
	}

	private void Setup(int amount, Color color)
	{
		var label = new Label();
		label.Text = amount.ToString();
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.AddThemeFontSizeOverride("font_size", 16);
		label.AddThemeColorOverride("font_color", color);
		label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
		label.AddThemeConstantOverride("shadow_offset_x", 1);
		label.AddThemeConstantOverride("shadow_offset_y", 1);
		label.Position = new Vector2(-15, -20);
		AddChild(label);
	}

	public override void _Ready()
	{
		var tween = CreateTween();
		tween.SetParallel(true);
		tween.TweenProperty(this, "position:y", Position.Y - 30, 0.8);
		tween.TweenProperty(this, "modulate:a", 0.0f, 0.6).SetDelay(0.3);
		tween.Chain().TweenCallback(Callable.From(() => QueueFree()));
	}
}
