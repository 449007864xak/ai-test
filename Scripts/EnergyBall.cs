using Godot;

public partial class EnergyBall : Area2D
{
	private Vector2 _direction;
	private float _speed;
	private int _damage;
	private float _trackingStrength;
	private Node2D _target;
	private float _lifetime = 5.0f;
	private float _age = 0f;
	private ColorRect _body;
	private ColorRect _glow;
	private float _size = 8f;

	public void Setup(Vector2 startPos, Vector2 initialDirection, float speed, int damage, float trackingStrength, Node2D target)
	{
		GlobalPosition = startPos;
		_direction = initialDirection.Normalized();
		_speed = speed;
		_damage = damage;
		_trackingStrength = trackingStrength;
		_target = target;
	}

	public override void _Ready()
	{
		_glow = new ColorRect();
		_glow.Size = new Vector2(_size * 3, _size * 3);
		_glow.Position = new Vector2(-_size * 1.5f, -_size * 1.5f);
		_glow.Color = new Color(0.6f, 0.1f, 0.8f, 0.3f);
		AddChild(_glow);

		_body = new ColorRect();
		_body.Size = new Vector2(_size * 2, _size * 2);
		_body.Position = new Vector2(-_size, -_size);
		_body.Color = new Color(0.8f, 0.2f, 1f);
		AddChild(_body);

		var core = new ColorRect();
		core.Size = new Vector2(_size, _size);
		core.Position = new Vector2(-_size / 2, -_size / 2);
		core.Color = new Color(1f, 0.6f, 1f);
		AddChild(core);

		CallDeferred(MethodName.SetupCollision);

		BodyEntered += OnBodyEntered;

		var pulseTween = CreateTween();
		pulseTween.SetLoops();
		pulseTween.TweenProperty(_glow, "modulate:a", 0.3f, 0.4);
		pulseTween.TweenProperty(_glow, "modulate:a", 0.8f, 0.4);
	}

	private void SetupCollision()
	{
		var collisionShape = new CollisionShape2D();
		var shape = new CircleShape2D();
		shape.Radius = _size;
		collisionShape.Shape = shape;
		AddChild(collisionShape);
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;

		if (_target != null && IsInstanceValid(_target))
		{
			Vector2 toTarget = (_target.GlobalPosition - GlobalPosition).Normalized();
			_direction = _direction.Lerp(toTarget, _trackingStrength * dt).Normalized();
		}

		Position += _direction * _speed * dt;
		Rotation += 5f * dt;

		_age += dt;
		if (_age >= _lifetime)
		{
			QueueFree();
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			player.TakeDamage(_damage);
			QueueFree();
		}
		else if (body is Turret turret)
		{
			turret.TakeDamage(_damage);
			QueueFree();
		}
	}
}
