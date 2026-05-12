using Godot;
using System.Collections.Generic;

public partial class Turret : Node2D
{
	[Signal]
	public delegate void TurretDestroyedEventHandler(Turret turret);

	public int MaxHp { get; set; } = 80;
	public int CurrentHp { get; set; }
	public int Damage { get; set; } = 10;
	public float FireRate { get; set; } = 0.5f;
	public float Range { get; set; } = 250f;
	public float BulletSpeed { get; set; } = 600f;
	public float Knockback { get; set; } = 30f;
	public int Shield { get; set; } = 0;
	public float HpRegen { get; set; } = 0f;

	private Player _owner;
	private Node _projectileParent;
	private Zombie _target;
	private float _fireTimer = 0f;
	private float _hpRegenTimer = 0f;
	private float _hpRegenInterval = 1.0f;
	private bool _isAlive = true;
	private float _targetSearchInterval = 0.4f;
	private float _targetSearchTimer = 0f;

	private ColorRect _base;
	private ColorRect _barrel;
	private ColorRect _healthBarBg;
	private ColorRect _healthBarFg;
	private ColorRect _shieldIndicator;

	public void Setup(Player owner, Node projectileParent)
	{
		_owner = owner;
		_projectileParent = projectileParent;
	}

	public override void _Ready()
	{
		CurrentHp = MaxHp;
		SetupVisuals();
	}

	private void SetupVisuals()
	{
		_base = new ColorRect();
		_base.Size = new Vector2(24, 24);
		_base.Position = new Vector2(-12, -12);
		_base.Color = new Color(0.5f, 0.5f, 0.5f);
		AddChild(_base);

		var innerBase = new ColorRect();
		innerBase.Size = new Vector2(16, 16);
		innerBase.Position = new Vector2(-8, -8);
		innerBase.Color = new Color(0.7f, 0.4f, 0.1f);
		AddChild(innerBase);

		_barrel = new ColorRect();
		_barrel.Size = new Vector2(18, 6);
		_barrel.Position = new Vector2(0, -3);
		_barrel.Color = new Color(0.3f, 0.3f, 0.3f);
		AddChild(_barrel);

		_shieldIndicator = new ColorRect();
		_shieldIndicator.Size = new Vector2(30, 30);
		_shieldIndicator.Position = new Vector2(-15, -15);
		_shieldIndicator.Color = new Color(0.3f, 0.6f, 1f, 0f);
		AddChild(_shieldIndicator);

		_healthBarBg = new ColorRect();
		_healthBarBg.Size = new Vector2(28, 3);
		_healthBarBg.Position = new Vector2(-14, -20);
		_healthBarBg.Color = new Color(0.2f, 0.2f, 0.2f);
		AddChild(_healthBarBg);

		_healthBarFg = new ColorRect();
		_healthBarFg.Size = new Vector2(28, 3);
		_healthBarFg.Position = new Vector2(-14, -20);
		_healthBarFg.Color = Colors.Green;
		AddChild(_healthBarFg);

		var collisionShape = new CollisionShape2D();
		var shape = new CircleShape2D();
		shape.Radius = 14f;
		collisionShape.Shape = shape;
		AddChild(collisionShape);
	}

	private float _rotationSpeed = 3.0f;

	public override void _PhysicsProcess(double delta)
	{
		if (!_isAlive) return;

		float dt = (float)delta;

		_targetSearchTimer += dt;
		if (_targetSearchTimer >= _targetSearchInterval)
		{
			_targetSearchTimer = 0f;
			FindTarget();
		}

		if (_target != null && !IsInstanceValid(_target))
		{
			_target = null;
			FindTarget();
		}

		if (_target != null && IsInstanceValid(_target) && _target.IsAlive())
		{
			float distance = GlobalPosition.DistanceTo(_target.GlobalPosition);
			if (distance <= Range)
			{
				Vector2 dir = (_target.GlobalPosition - GlobalPosition).Normalized();
				float targetAngle = dir.Angle();
				float angleDiff = Mathf.AngleDifference(Rotation, targetAngle);
				Rotation += angleDiff * Mathf.Min(1f, _rotationSpeed * dt);

				_fireTimer += dt;
				if (_fireTimer >= FireRate && Mathf.Abs(angleDiff) < 0.15f)
				{
					Fire(dir);
					_fireTimer = 0f;
				}
			}
			else
			{
				_target = null;
			}
		}
		else
		{
			_target = null;
		}

		UpdateHpRegen(dt);
		UpdateShieldVisual();
	}

	private void FindTarget()
	{
		if (_target != null && IsInstanceValid(_target) && _target.IsAlive())
		{
			float dist = GlobalPosition.DistanceTo(_target.GlobalPosition);
			if (dist <= Range) return;
		}

		Zombie closest = null;
		float closestDist = Range;

		foreach (var zombie in FindAllZombies())
		{
			float dist = GlobalPosition.DistanceTo(zombie.GlobalPosition);
			if (dist < closestDist)
			{
				closestDist = dist;
				closest = zombie;
			}
		}

		_target = closest;
	}

	private List<Zombie> FindAllZombies()
	{
		var result = new List<Zombie>();
		var gameWorld = GetParent();
		if (gameWorld == null) return result;

		foreach (var child in gameWorld.GetChildren())
		{
			if (child is Zombie z && z.IsAlive())
			{
				result.Add(z);
				continue;
			}

			if (child is Node container)
			{
				foreach (var containerChild in container.GetChildren())
				{
					if (containerChild is Zombie zz && zz.IsAlive())
					{
						result.Add(zz);
					}
				}
			}
		}

		return result;
	}

	private void UpdateHpRegen(float dt)
	{
		if (HpRegen <= 0 || CurrentHp >= MaxHp) return;

		_hpRegenTimer += dt;
		if (_hpRegenTimer >= _hpRegenInterval)
		{
			_hpRegenTimer = 0f;
			CurrentHp = Mathf.Min(MaxHp, CurrentHp + (int)HpRegen);
			UpdateHealthBar();
		}
	}

	private void UpdateShieldVisual()
	{
		if (_shieldIndicator != null)
		{
			if (Shield > 0)
			{
				_shieldIndicator.Color = new Color(0.3f, 0.6f, 1f, 0.25f + Mathf.Sin((float)Time.GetTicksMsec() / 300f) * 0.1f);
			}
			else
			{
				_shieldIndicator.Color = new Color(0.3f, 0.6f, 1f, 0f);
			}
		}
	}

	private void Fire(Vector2 direction)
	{
		if (_projectileParent == null) _projectileParent = GetParent();

		var bullet = new Bullet();
		bullet.Setup(direction, BulletSpeed, Damage, false,
			new Color(1f, 0.5f, 0.2f), 3f, Knockback);
		bullet.GlobalPosition = GlobalPosition + direction * 16f;
		_projectileParent.AddChild(bullet);

		if (_base != null)
		{
			Color original = new Color(0.5f, 0.5f, 0.5f);
			_base.Color = Colors.Yellow;
			var tween = CreateTween();
			tween.TweenProperty(_base, "color", original, 0.1);
		}
	}

	public void TakeDamage(int damage)
	{
		if (!_isAlive) return;

		if (Shield > 0)
		{
			Shield--;
			PlayShieldBreakEffect();
			return;
		}

		CurrentHp -= damage;
		UpdateHealthBar();

		if (_base != null)
		{
			Color original = new Color(0.5f, 0.5f, 0.5f);
			_base.Color = Colors.Red;
			var tween = CreateTween();
			tween.TweenProperty(_base, "color", original, 0.15);
		}

		if (CurrentHp <= 0)
		{
			Die();
		}
	}

	private void PlayShieldBreakEffect()
	{
		if (_shieldIndicator != null)
		{
			_shieldIndicator.Color = new Color(1f, 1f, 1f, 0.8f);
			var tween = CreateTween();
			tween.TweenProperty(_shieldIndicator, "color", new Color(0.3f, 0.6f, 1f, 0f), 0.3);
		}
	}

	private void UpdateHealthBar()
	{
		float ratio = Mathf.Max(0, (float)CurrentHp / MaxHp);
		_healthBarFg.Size = new Vector2(28 * ratio, 3);

		if (ratio > 0.6f)
			_healthBarFg.Color = Colors.Green;
		else if (ratio > 0.3f)
			_healthBarFg.Color = Colors.Yellow;
		else
			_healthBarFg.Color = Colors.Red;
	}

	private void Die()
	{
		_isAlive = false;
		EmitSignal(SignalName.TurretDestroyed, this);

		var tween = CreateTween();
		tween.TweenProperty(this, "modulate:a", 0.0f, 0.3);
		tween.TweenCallback(Callable.From(() => QueueFree()));
	}

	public bool IsAlive()
	{
		return _isAlive;
	}
}
