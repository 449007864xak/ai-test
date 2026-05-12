using Godot;

public enum PickupType
{
	Ammo,
	Weapon
}

public partial class PickupItem : Area2D
{
	[Signal]
	public delegate void PickedUpEventHandler(PickupType type, string data);

	public PickupType Type { get; set; } = PickupType.Ammo;
	public int Amount { get; set; } = 25;
	public WeaponType WeaponType { get; set; } = WeaponType.Pistol;

	private ColorRect _body;
	private ColorRect _icon;
	private Label _nameLabel;
	private float _lifetime = 15f;
	private float _age = 0f;
	private float _bobOffset = 0f;

	public void Setup(PickupType type, int amount = 0, WeaponType weaponType = WeaponType.Pistol)
	{
		Type = type;
		Amount = amount;
		WeaponType = weaponType;
	}

	public override void _Ready()
	{
		SetupVisuals();

		CallDeferred(MethodName.SetupCollision);
	}

	private void SetupCollision()
	{
		var collisionShape = new CollisionShape2D();
		var shape = new CircleShape2D();
		shape.Radius = 16f;
		collisionShape.Shape = shape;
		AddChild(collisionShape);

		BodyEntered += OnBodyEntered;
	}

	private string GetDisplayName()
	{
		switch (Type)
		{
			case PickupType.Ammo:
				return $"+{Amount} 弹药";
			case PickupType.Weapon:
				var weapon = WeaponDatabase.GetWeapon(WeaponType);
				return weapon != null ? weapon.Name : "武器";
			default:
				return "道具";
		}
	}

	private void SetupVisuals()
	{
		Color bodyColor;
		Color iconColor;
		Vector2 iconSize;
		Color labelColor;

		switch (Type)
		{
			case PickupType.Ammo:
				bodyColor = new Color(0.2f, 0.5f, 0.8f, 0.6f);
				iconColor = Colors.Cyan;
				iconSize = new Vector2(6, 10);
				labelColor = new Color(0.6f, 0.8f, 1f);
				break;
			case PickupType.Weapon:
				bodyColor = new Color(0.7f, 0.6f, 0.1f, 0.6f);
				iconColor = Colors.Gold;
				iconSize = new Vector2(12, 6);
				labelColor = new Color(1f, 0.9f, 0.4f);
				break;
			default:
				bodyColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
				iconColor = Colors.White;
				iconSize = new Vector2(8, 8);
				labelColor = Colors.White;
				break;
		}

		_body = new ColorRect();
		_body.Size = new Vector2(24, 24);
		_body.Position = new Vector2(-12, -12);
		_body.Color = bodyColor;
		AddChild(_body);

		_icon = new ColorRect();
		_icon.Size = iconSize;
		_icon.Position = new Vector2(-iconSize.X / 2, -iconSize.Y / 2);
		_icon.Color = iconColor;
		AddChild(_icon);

		_nameLabel = new Label();
		_nameLabel.Text = GetDisplayName();
		_nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_nameLabel.AddThemeFontSizeOverride("font_size", 12);
		_nameLabel.AddThemeColorOverride("font_color", labelColor);
		_nameLabel.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
		_nameLabel.AddThemeConstantOverride("shadow_offset_x", 1);
		_nameLabel.AddThemeConstantOverride("shadow_offset_y", 1);
		_nameLabel.Position = new Vector2(-30, -28);
		_nameLabel.CustomMinimumSize = new Vector2(60, 0);
		AddChild(_nameLabel);

		var pulseTween = CreateTween();
		pulseTween.SetLoops();
		pulseTween.TweenProperty(_body, "modulate:a", 0.5f, 0.5);
		pulseTween.TweenProperty(_body, "modulate:a", 1.0f, 0.5);
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;
		_age += dt;

		_bobOffset = Mathf.Sin(_age * 3f) * 3f;
		if (_body != null)
			_body.Position = new Vector2(-12, -12 + _bobOffset);
		if (_icon != null)
			_icon.Position = new Vector2(-_icon.Size.X / 2, -_icon.Size.Y / 2 + _bobOffset);
		if (_nameLabel != null)
			_nameLabel.Position = new Vector2(-30, -28 + _bobOffset);

		if (_age >= _lifetime)
		{
			var fadeTween = CreateTween();
			fadeTween.TweenProperty(this, "modulate:a", 0.0f, 0.5);
			fadeTween.TweenCallback(Callable.From(() => QueueFree()));
			SetProcess(false);
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			switch (Type)
			{
				case PickupType.Ammo:
					player.AddAmmoForWeapon(Amount, WeaponType);
					break;
				case PickupType.Weapon:
					player.AddWeapon(WeaponType);
					break;
			}

			PlayPickupEffect();
			QueueFree();
		}
	}

	private void PlayPickupEffect()
	{
		var particles = new Node2D();
		particles.GlobalPosition = GlobalPosition;

		for (int i = 0; i < 6; i++)
		{
			var p = new ColorRect();
			p.Size = new Vector2(3, 3);
			p.Color = Colors.Yellow;
			p.Position = Vector2.Zero;
			particles.AddChild(p);

			float angle = i * Mathf.Pi * 2f / 6;
			var tween = particles.CreateTween();
			tween.Parallel().TweenProperty(p, "position", new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 30, 0.3);
			tween.Parallel().TweenProperty(p, "modulate:a", 0.0f, 0.3);
		}

		GetParent().AddChild(particles);

		var cleanupTween = particles.CreateTween();
		cleanupTween.TweenInterval(0.4);
		cleanupTween.TweenCallback(Callable.From(() => particles.QueueFree()));
	}
}
