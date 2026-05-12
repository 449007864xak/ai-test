using Godot;
using System.Collections.Generic;

public partial class Bullet : Area2D
{
	private Vector2 _direction;
	private float _speed;
	private int _damage;
	private bool _piercing;
	private Color _color;
	private float _size;
	private float _knockback;
	private List<ulong> _hitInstances = new List<ulong>();
	private float _lifetime = 3.0f;
	private float _age = 0f;
	private ColorRect _body;

	public void Setup(Vector2 direction, float speed, int damage, bool piercing, Color color, float size, float knockback)
	{
		_direction = direction.Normalized();
		_speed = speed;
		_damage = damage;
		_piercing = piercing;
		_color = color;
		_size = size;
		_knockback = knockback;
		Rotation = _direction.Angle();
	}

	public override void _Ready()
	{
		_body = new ColorRect();
		_body.Size = new Vector2(_size * 3, _size);
		_body.Position = new Vector2(-_size * 1.5f, -_size / 2);
		_body.Color = _color;
		AddChild(_body);

		var trail = new ColorRect();
		trail.Size = new Vector2(_size * 2, _size * 0.6f);
		trail.Position = new Vector2(-_size * 3.5f, -_size * 0.3f);
		trail.Color = new Color(_color.R, _color.G, _color.B, 0.4f);
		AddChild(trail);

		CallDeferred(MethodName.SetupCollision);

		BodyEntered += OnBodyEntered;
		AreaEntered += OnAreaEntered;
	}

	private void SetupCollision()
	{
		var collisionShape = new CollisionShape2D();
		var shape = new RectangleShape2D();
		shape.Size = new Vector2(_size * 3, _size);
		collisionShape.Shape = shape;
		AddChild(collisionShape);
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;
		Position += _direction * _speed * dt;
		_age += dt;

		if (_age >= _lifetime)
		{
			QueueFree();
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Zombie zombie && !_hitInstances.Contains(zombie.GetInstanceId()))
		{
			_hitInstances.Add(zombie.GetInstanceId());
			zombie.TakeDamage(_damage, _direction * _knockback);

			if (!_piercing)
			{
				QueueFree();
			}
		}
	}

	private void OnAreaEntered(Area2D area)
	{
	}
}
