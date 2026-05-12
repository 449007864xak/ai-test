using Godot;
using System.Collections.Generic;

public partial class Arrow : Area2D
{
	private Vector2 _direction;
	private float _speed;
	private int _damage;
	private Color _color;
	private float _size;
	private float _knockback;
	private bool _piercing = false;
	private List<ulong> _hitInstances = new List<ulong>();
	private float _lifetime = 3.0f;
	private float _age = 0f;
	private ColorRect _body;
	private ColorRect _shaft;

	public void Setup(Vector2 direction, float speed, int damage, Color color, float size, float knockback, bool piercing = false)
	{
		_direction = direction.Normalized();
		_speed = speed;
		_damage = damage;
		_color = color;
		_size = size;
		_knockback = knockback;
		_piercing = piercing;
		Rotation = _direction.Angle();
	}

	public override void _Ready()
	{
		_shaft = new ColorRect();
		_shaft.Size = new Vector2(_size * 6, _size * 0.6f);
		_shaft.Position = new Vector2(-_size * 3, -_size * 0.3f);
		_shaft.Color = new Color(0.6f, 0.4f, 0.2f);
		AddChild(_shaft);

		_body = new ColorRect();
		_body.Size = new Vector2(_size * 2, _size);
		_body.Position = new Vector2(_size * 3, -_size / 2);
		_body.Color = _color;
		AddChild(_body);

		var fletching = new ColorRect();
		fletching.Size = new Vector2(_size * 1.5f, _size * 1.2f);
		fletching.Position = new Vector2(-_size * 4.5f, -_size * 0.6f);
		fletching.Color = new Color(0.9f, 0.9f, 0.9f, 0.7f);
		AddChild(fletching);

		CallDeferred(MethodName.SetupCollision);

		BodyEntered += OnBodyEntered;
	}

	private void SetupCollision()
	{
		var collisionShape = new CollisionShape2D();
		var shape = new RectangleShape2D();
		shape.Size = new Vector2(_size * 6, _size);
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

			float actualKnockback = _knockback;
			if (zombie is EliteZombie)
			{
				actualKnockback *= 0.4f;
			}

			zombie.TakeDamage(_damage, _direction * actualKnockback);

			if (!_piercing)
			{
				QueueFree();
			}
		}
	}
}
