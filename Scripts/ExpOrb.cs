using Godot;

public partial class ExpOrb : Area2D
{
	public int ExpAmount { get; set; } = 10;

	private ColorRect _body;
	private ColorRect _glow;
	private float _lifetime = 20f;
	private float _age = 0f;
	private float _bobOffset = 0f;
	private bool _attracted = false;
	private Vector2 _attractTarget;
	private float _attractSpeed = 400f;
	private Player _player;

	public void Setup(int expAmount)
	{
		ExpAmount = expAmount;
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
		shape.Radius = 20f;
		collisionShape.Shape = shape;
		AddChild(collisionShape);

		BodyEntered += OnBodyEntered;
	}

	private void SetupVisuals()
	{
		_glow = new ColorRect();
		_glow.Size = new Vector2(16, 16);
		_glow.Position = new Vector2(-8, -8);
		_glow.Color = new Color(0.6f, 0.2f, 0.9f, 0.3f);
		AddChild(_glow);

		_body = new ColorRect();
		_body.Size = new Vector2(8, 8);
		_body.Position = new Vector2(-4, -4);
		_body.Color = new Color(0.8f, 0.3f, 1f);
		AddChild(_body);

		var pulseTween = CreateTween();
		pulseTween.SetLoops();
		pulseTween.TweenProperty(_glow, "modulate:a", 0.3f, 0.4);
		pulseTween.TweenProperty(_glow, "modulate:a", 0.8f, 0.4);
	}

	public void SetPlayer(Player player)
	{
		_player = player;
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;
		_age += dt;

		if (_attracted && _player != null && IsInstanceValid(_player))
		{
			Vector2 direction = (_player.GlobalPosition - GlobalPosition).Normalized();
			_attractSpeed += 800f * dt;
			GlobalPosition += direction * _attractSpeed * dt;

			if (GlobalPosition.DistanceTo(_player.GlobalPosition) < 15f)
			{
				_player.AddExp(ExpAmount);
				QueueFree();
				return;
			}
		}
		else if (!_attracted && _player != null && IsInstanceValid(_player))
		{
			float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);
			if (dist < 80f)
			{
				_attracted = true;
			}
		}

		if (!_attracted)
		{
			_bobOffset = Mathf.Sin(_age * 3f) * 3f;
			if (_body != null)
				_body.Position = new Vector2(-4, -4 + _bobOffset);
			if (_glow != null)
				_glow.Position = new Vector2(-8, -8 + _bobOffset);
		}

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
			player.AddExp(ExpAmount);
			QueueFree();
		}
	}
}
