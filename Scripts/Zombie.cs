using Godot;
using System.Collections.Generic;

public enum ZombieType
{
	Basic,
	Fast,
	Tank,
	Elite
}

public enum ZombieTargetType
{
	Player,
	Turret
}

public partial class Zombie : CharacterBody2D
{
	[Signal]
	public delegate void DiedEventHandler(Zombie zombie);

	[Export]
	public ZombieType Type { get; set; } = ZombieType.Basic;

	public int MaxHp { get; set; } = 50;
	public int CurrentHp { get; set; }
	public int AttackDamage { get; set; } = 10;
	public float MoveSpeed { get; set; } = 80f;
	public float AttackRange { get; set; } = 30f;
	public float AttackCooldown { get; set; } = 1.0f;
	public int ExpReward { get; set; } = 10;

	protected Node2D _currentTarget;
	protected ZombieTargetType _targetType = ZombieTargetType.Player;
	protected Player _playerTarget;
	protected float _attackTimer = 0f;
	protected bool _isAlive = true;
	protected bool _isAttacking = false;
	protected bool _wasInAttackRange = false;
	protected float _attackAnimTimer = 0f;
	protected float _attackAnimDuration = 0.2f;
	protected Vector2 _knockbackVelocity = Vector2.Zero;
	protected float _knockbackDecay = 5f;
	protected ColorRect _body;
	protected ColorRect _healthBarBg;
	protected ColorRect _healthBarFg;
	protected ColorRect _attackIndicator;
	protected Color _bodyColor = new Color(0.3f, 0.6f, 0.2f);
	protected float _bodyRadius = 14f;
	protected float _turretAggroRange = 150f;
	private float _targetSearchInterval = 0.5f;
	private float _targetSearchTimer = 0f;

	public override void _Ready()
	{
		InitZombieStats();
		CurrentHp = MaxHp;
		ApplyTypeVisuals();
		SetupVisuals();
	}

	protected virtual void InitZombieStats()
	{
		Type = ZombieType.Basic;
		MaxHp = 50;
		AttackDamage = 10;
		MoveSpeed = 80f;
		AttackRange = 45f;
		AttackCooldown = 1.0f;
		ExpReward = 10;
		_bodyColor = new Color(0.3f, 0.6f, 0.2f);
		_bodyRadius = 14f;
	}

	protected void ApplyTypeVisuals()
	{
		switch (Type)
		{
			case ZombieType.Fast:
				_bodyColor = new Color(0.8f, 0.5f, 0.1f);
				_bodyRadius = 11f;
				break;
			case ZombieType.Tank:
				_bodyColor = new Color(0.35f, 0.35f, 0.4f);
				_bodyRadius = 20f;
				break;
			case ZombieType.Elite:
				_bodyColor = new Color(0.5f, 0.1f, 0.6f);
				_bodyRadius = 18f;
				break;
		}
	}

	protected virtual void SetupVisuals()
	{
		_body = new ColorRect();
		_body.Size = new Vector2(_bodyRadius * 2, _bodyRadius * 2);
		_body.Position = new Vector2(-_bodyRadius, -_bodyRadius);
		_body.Color = _bodyColor;
		AddChild(_body);

		var eyes = new ColorRect();
		eyes.Size = new Vector2(4, 4);
		eyes.Position = new Vector2(-5, -4);
		eyes.Color = Colors.Red;
		AddChild(eyes);

		var eye2 = new ColorRect();
		eye2.Size = new Vector2(4, 4);
		eye2.Position = new Vector2(2, -4);
		eye2.Color = Colors.Red;
		AddChild(eye2);

		if (Type == ZombieType.Fast)
		{
			var stripe1 = new ColorRect();
			stripe1.Size = new Vector2(_bodyRadius * 2, 3);
			stripe1.Position = new Vector2(-_bodyRadius, -2);
			stripe1.Color = new Color(1f, 0.6f, 0f);
			AddChild(stripe1);

			var stripe2 = new ColorRect();
			stripe2.Size = new Vector2(_bodyRadius * 2, 3);
			stripe2.Position = new Vector2(-_bodyRadius, 4);
			stripe2.Color = new Color(1f, 0.6f, 0f);
			AddChild(stripe2);

			var tail = new ColorRect();
			tail.Size = new Vector2(8, 4);
			tail.Position = new Vector2(-_bodyRadius - 6, -2);
			tail.Color = new Color(1f, 0.5f, 0f);
			AddChild(tail);
		}
		else if (Type == ZombieType.Tank)
		{
			var armorTop = new ColorRect();
			armorTop.Size = new Vector2(_bodyRadius * 2 + 6, 5);
			armorTop.Position = new Vector2(-_bodyRadius - 3, -_bodyRadius - 2);
			armorTop.Color = new Color(0.5f, 0.5f, 0.55f);
			AddChild(armorTop);

			var armorBot = new ColorRect();
			armorBot.Size = new Vector2(_bodyRadius * 2 + 6, 5);
			armorBot.Position = new Vector2(-_bodyRadius - 3, _bodyRadius - 3);
			armorBot.Color = new Color(0.5f, 0.5f, 0.55f);
			AddChild(armorBot);

			var armorL = new ColorRect();
			armorL.Size = new Vector2(5, _bodyRadius * 2 + 4);
			armorL.Position = new Vector2(-_bodyRadius - 3, -_bodyRadius);
			armorL.Color = new Color(0.45f, 0.45f, 0.5f);
			AddChild(armorL);

			var armorR = new ColorRect();
			armorR.Size = new Vector2(5, _bodyRadius * 2 + 4);
			armorR.Position = new Vector2(_bodyRadius - 2, -_bodyRadius);
			armorR.Color = new Color(0.45f, 0.45f, 0.5f);
			AddChild(armorR);

			var shieldIcon = new ColorRect();
			shieldIcon.Size = new Vector2(10, 12);
			shieldIcon.Position = new Vector2(-5, -6);
			shieldIcon.Color = new Color(0.6f, 0.6f, 0.65f);
			AddChild(shieldIcon);
		}

		_attackIndicator = new ColorRect();
		_attackIndicator.Size = new Vector2(8, 8);
		_attackIndicator.Position = new Vector2(-4, -4);
		_attackIndicator.Color = new Color(1f, 0.2f, 0.2f, 0f);
		AddChild(_attackIndicator);

		_healthBarBg = new ColorRect();
		_healthBarBg.Size = new Vector2(30, 4);
		_healthBarBg.Position = new Vector2(-15, -_bodyRadius - 8);
		_healthBarBg.Color = new Color(0.2f, 0.2f, 0.2f);
		AddChild(_healthBarBg);

		_healthBarFg = new ColorRect();
		_healthBarFg.Size = new Vector2(30, 4);
		_healthBarFg.Position = new Vector2(-15, -_bodyRadius - 8);
		_healthBarFg.Color = Colors.Red;
		AddChild(_healthBarFg);

		var collisionShape = new CollisionShape2D();
		var shape = new CircleShape2D();
		shape.Radius = _bodyRadius;
		collisionShape.Shape = shape;
		AddChild(collisionShape);
	}

	public void SetTarget(Player target)
	{
		_playerTarget = target;
		_currentTarget = target;
		_targetType = ZombieTargetType.Player;
	}

	public void SetVisuals(Color bodyColor, float bodyRadius)
	{
		_bodyColor = bodyColor;
		_bodyRadius = bodyRadius;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_isAlive) return;

		float dt = (float)delta;

		UpdateAttackAnimation(dt);

		_knockbackVelocity = _knockbackVelocity.MoveToward(Vector2.Zero, _knockbackDecay * 100f * dt);

		_targetSearchTimer += dt;
		if (_targetSearchTimer >= _targetSearchInterval)
		{
			_targetSearchTimer = 0f;
			FindBestTarget();
		}

		if (_currentTarget != null && !IsInstanceValid(_currentTarget))
		{
			_currentTarget = null;
			FindBestTarget();
		}

		if (_currentTarget == null || !IsInstanceValid(_currentTarget))
		{
			Velocity = _knockbackVelocity;
			MoveAndSlide();
			return;
		}

		Vector2 direction = (_currentTarget.GlobalPosition - GlobalPosition).Normalized();
		float distance = GlobalPosition.DistanceTo(_currentTarget.GlobalPosition);

		if (distance > AttackRange)
		{
			_wasInAttackRange = false;
			Velocity = direction * MoveSpeed + _knockbackVelocity;
			MoveAndSlide();
		}
		else
		{
			if (!_wasInAttackRange)
			{
				_wasInAttackRange = true;
				_attackTimer = AttackCooldown * 0.8f;
			}
			Velocity = _knockbackVelocity;
			MoveAndSlide();
			TryAttack(dt);
		}

		UpdateRotation(direction);
	}

	protected void FindBestTarget()
	{
		if (_playerTarget != null && IsInstanceValid(_playerTarget) && _playerTarget.IsAlive())
		{
			float playerDist = GlobalPosition.DistanceTo(_playerTarget.GlobalPosition);

			Turret closestTurret = null;
			float closestTurretDist = _turretAggroRange;

			foreach (var turret in FindAllTurrets())
			{
				float dist = GlobalPosition.DistanceTo(turret.GlobalPosition);
				if (dist < closestTurretDist)
				{
					closestTurretDist = dist;
					closestTurret = turret;
				}
			}

			if (closestTurret != null && closestTurretDist < playerDist * 0.6f)
			{
				_currentTarget = closestTurret;
				_targetType = ZombieTargetType.Turret;
			}
			else
			{
				_currentTarget = _playerTarget;
				_targetType = ZombieTargetType.Player;
			}
		}
		else if (_playerTarget != null && IsInstanceValid(_playerTarget) && !_playerTarget.IsAlive())
		{
			Turret closestTurret = null;
			float closestTurretDist = 9999f;

			foreach (var turret in FindAllTurrets())
			{
				float dist = GlobalPosition.DistanceTo(turret.GlobalPosition);
				if (dist < closestTurretDist)
				{
					closestTurretDist = dist;
					closestTurret = turret;
				}
			}

			if (closestTurret != null)
			{
				_currentTarget = closestTurret;
				_targetType = ZombieTargetType.Turret;
			}
		}
	}

	private List<Turret> FindAllTurrets()
	{
		var result = new List<Turret>();
		var parent = GetParent();
		if (parent == null) return result;

		var gameWorld = parent.GetParent();
		if (gameWorld == null)
		{
			foreach (var child in parent.GetChildren())
			{
				if (child is Turret t && t.IsAlive())
					result.Add(t);
			}
			return result;
		}

		foreach (var child in gameWorld.GetChildren())
		{
			if (child is Turret t2 && t2.IsAlive())
			{
				result.Add(t2);
				continue;
			}

			if (child is Node container)
			{
				foreach (var containerChild in container.GetChildren())
				{
					if (containerChild is Turret t3 && t3.IsAlive())
						result.Add(t3);
				}
			}
		}

		return result;
	}

	protected virtual void TryAttack(float dt)
	{
		_attackTimer += dt;
		if (_attackTimer >= AttackCooldown)
		{
			_attackTimer = 0f;
			PerformAttack();
		}
	}

	protected virtual void PerformAttack()
	{
		if (_currentTarget == null || !IsInstanceValid(_currentTarget)) return;

		_isAttacking = true;
		_attackAnimTimer = 0f;

		if (_targetType == ZombieTargetType.Player && _currentTarget is Player player)
		{
			player.TakeDamage(AttackDamage);
		}
		else if (_targetType == ZombieTargetType.Turret && _currentTarget is Turret turret)
		{
			turret.TakeDamage(AttackDamage);
		}
	}

	protected void UpdateAttackAnimation(float dt)
	{
		if (!_isAttacking) return;

		_attackAnimTimer += dt;

		if (_attackIndicator != null)
		{
			float progress = _attackAnimTimer / _attackAnimDuration;
			if (progress < 1f)
			{
				_attackIndicator.Color = new Color(1f, 0.2f, 0.2f, 1f - progress);
				_attackIndicator.Size = new Vector2(8 + progress * 12, 8 + progress * 12);
				_attackIndicator.Position = new Vector2(-4 - progress * 6, -4 - progress * 6);
			}
		}

		if (_body != null && _attackAnimTimer < _attackAnimDuration * 0.5f)
		{
			_body.Color = new Color(1f, 0.4f, 0.2f);
		}
		else if (_body != null)
		{
			_body.Color = _bodyColor;
		}

		if (_attackAnimTimer >= _attackAnimDuration)
		{
			_isAttacking = false;
			if (_attackIndicator != null)
			{
				_attackIndicator.Color = new Color(1f, 0.2f, 0.2f, 0f);
				_attackIndicator.Size = new Vector2(8, 8);
				_attackIndicator.Position = new Vector2(-4, -4);
			}
			if (_body != null)
			{
				_body.Color = _bodyColor;
			}
		}
	}

	protected void UpdateRotation(Vector2 direction)
	{
		Rotation = direction.Angle();
	}

	public virtual void TakeDamage(int damage, Vector2 knockback = default)
	{
		if (!_isAlive) return;

		CurrentHp -= damage;
		_knockbackVelocity = knockback;
		UpdateHealthBar();

		DamageNumber.Show(GetParent(), GlobalPosition, damage, Colors.White);

		PlayHitEffect();

		if (CurrentHp <= 0)
		{
			Die();
		}
	}

	protected void UpdateHealthBar()
	{
		float ratio = Mathf.Max(0, (float)CurrentHp / MaxHp);
		_healthBarFg.Size = new Vector2(30 * ratio, 4);
	}

	protected void PlayHitEffect()
	{
		if (_body != null)
		{
			Color originalColor = _bodyColor;
			_body.Color = Colors.White;
			var tween = CreateTween();
			tween.TweenProperty(_body, "color", originalColor, 0.15);
		}
	}

	protected virtual void Die()
	{
		_isAlive = false;
		EmitSignal(SignalName.Died, this);

		var tween = CreateTween();
		tween.TweenProperty(this, "modulate:a", 0.0f, 0.3);
		tween.TweenCallback(Callable.From(() => QueueFree()));
	}

	public bool IsAlive()
	{
		return _isAlive;
	}
}
