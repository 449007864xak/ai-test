using Godot;

public partial class EliteZombie : Zombie
{
	private float _rangedAttackRange = 250f;
	private float _rangedAttackCooldown = 2.5f;
	private float _rangedAttackTimer = 0f;
	private float _energyBallSpeed = 300f;
	private int _energyBallDamage = 15;
	private float _trackingStrength = 1.5f;
	private Node _projectileParent;
	private ColorRect _crown;

	public void SetProjectileParent(Node parent)
	{
		_projectileParent = parent;
	}

	protected override void InitZombieStats()
	{
		Type = ZombieType.Elite;
		MaxHp = 120;
		AttackDamage = 15;
		MoveSpeed = 60f;
		AttackRange = 50f;
		AttackCooldown = 1.2f;
		ExpReward = 30;
		_bodyColor = new Color(0.5f, 0.1f, 0.6f);
		_bodyRadius = 18f;
	}

	protected override void SetupVisuals()
	{
		base.SetupVisuals();

		_crown = new ColorRect();
		_crown.Size = new Vector2(16, 8);
		_crown.Position = new Vector2(-8, -_bodyRadius - 14);
		_crown.Color = new Color(1f, 0.8f, 0f);
		AddChild(_crown);

		var crownTip1 = new ColorRect();
		crownTip1.Size = new Vector2(4, 6);
		crownTip1.Position = new Vector2(-7, -_bodyRadius - 20);
		crownTip1.Color = new Color(1f, 0.8f, 0f);
		AddChild(crownTip1);

		var crownTip2 = new ColorRect();
		crownTip2.Size = new Vector2(4, 6);
		crownTip2.Position = new Vector2(-2, -_bodyRadius - 20);
		crownTip2.Color = new Color(1f, 0.8f, 0f);
		AddChild(crownTip2);

		var crownTip3 = new ColorRect();
		crownTip3.Size = new Vector2(4, 6);
		crownTip3.Position = new Vector2(3, -_bodyRadius - 20);
		crownTip3.Color = new Color(1f, 0.8f, 0f);
		AddChild(crownTip3);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_isAlive) return;

		float dt = (float)delta;

		UpdateAttackAnimation(dt);

		_knockbackVelocity = _knockbackVelocity.MoveToward(Vector2.Zero, _knockbackDecay * 100f * dt);

		FindBestTarget();

		if (_currentTarget == null || !IsInstanceValid(_currentTarget))
		{
			Velocity = _knockbackVelocity;
			MoveAndSlide();
			return;
		}

		Vector2 direction = (_currentTarget.GlobalPosition - GlobalPosition).Normalized();
		float distance = GlobalPosition.DistanceTo(_currentTarget.GlobalPosition);

		_rangedAttackTimer += dt;

		if (distance <= _rangedAttackRange && distance > AttackRange && _rangedAttackTimer >= _rangedAttackCooldown)
		{
			FireEnergyBall();
			_rangedAttackTimer = 0f;
		}

		if (distance > AttackRange)
		{
			Velocity = direction * MoveSpeed + _knockbackVelocity;
			MoveAndSlide();
		}
		else
		{
			Velocity = _knockbackVelocity;
			MoveAndSlide();
			TryAttack(dt);
		}

		UpdateRotation(direction);
	}

	private void FireEnergyBall()
	{
		if (_currentTarget == null || !IsInstanceValid(_currentTarget)) return;
		if (_projectileParent == null) _projectileParent = GetParent();

		Vector2 direction = (_currentTarget.GlobalPosition - GlobalPosition).Normalized();
		Vector2 spawnPos = GlobalPosition;

		Node2D energyTarget = _currentTarget;
		var energyBall = new EnergyBall();
		energyBall.Setup(spawnPos, direction, _energyBallSpeed, _energyBallDamage, _trackingStrength, energyTarget);
		_projectileParent.CallDeferred("add_child", energyBall);

		PlayRangedAttackEffect();
	}

	private void PlayRangedAttackEffect()
	{
		if (_body != null)
		{
			Color originalColor = _bodyColor;
			_body.Color = new Color(1f, 0.5f, 1f);
			var tween = CreateTween();
			tween.TweenProperty(_body, "color", originalColor, 0.2);
		}
	}
}
