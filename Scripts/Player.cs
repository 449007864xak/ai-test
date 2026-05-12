using Godot;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
	[Signal]
	public delegate void HealthChangedEventHandler(int currentHp, int maxHp);

	[Signal]
	public delegate void AmmoChangedEventHandler(int currentAmmo, int maxAmmo);

	[Signal]
	public delegate void MagazineChangedEventHandler(int currentMag, int magSize);

	[Signal]
	public delegate void ReloadStateChangedEventHandler(bool isReloading, float reloadTime);

	[Signal]
	public delegate void WeaponChangedEventHandler(int weaponType);

	[Signal]
	public delegate void PlayerDiedEventHandler();

	[Signal]
	public delegate void ExpChangedEventHandler(int currentExp, int maxExp, int level);

	[Signal]
	public delegate void LevelUpEventHandler(int level);

	public int MaxHp { get; set; } = 100;
	public int CurrentHp { get; set; }
	public float MoveSpeed { get; set; } = 200f;
	public float DashSpeed { get; set; } = 500f;
	public float DashDuration { get; set; } = 0.15f;
	public float DashCooldown { get; set; } = 1.0f;

	private Dictionary<WeaponType, WeaponData> _weapons = new Dictionary<WeaponType, WeaponData>();
	private Dictionary<WeaponType, int> _ammo = new Dictionary<WeaponType, int>();
	private Dictionary<WeaponType, int> _magazine = new Dictionary<WeaponType, int>();
	private WeaponType _currentWeaponType = WeaponType.Pistol;
	private float _fireTimer = 0f;
	private bool _canFire = true;
	private bool _isReloading = false;
	private float _reloadTimer = 0f;
	private float _dashTimer = 0f;
	private float _dashCooldownTimer = 0f;
	private bool _isDashing = false;
	private Vector2 _dashDirection;
	private bool _isAlive = true;
	private Node _projectileParent;
	private Vector2 _aimDirection = Vector2.Right;
	private int _invulnFrames = 0;
	private float _lastDamageTime = 0f;
	private float _healDelay = 3.0f;
	private float _healAmount = 2f;
	private float _healInterval = 0.5f;
	private float _healTimer = 0f;
	private Color _characterColor = new Color(0.2f, 0.5f, 0.9f);

	private CharacterType _characterType = CharacterType.Soldier;
	private List<Turret> _activeTurrets = new List<Turret>();
	private int _turretCharges = 2;
	private int _maxTurretCharges = 2;
	private List<float> _turretRechargeTimers = new List<float>();
	private float _turretRechargeTime = 10.0f;

	private int _level = 1;
	private int _exp = 0;
	private int _maxLevel = 5;
	private int _pistolMagBonus = 0;
	private float _pistolDamageBonus = 0f;
	private float _pistolFireRateBonus = 0f;
	private bool _bowPiercing = false;
	private float _bowKnockbackBonus = 0f;
	private float _bowFireRateBonus = 0f;
	private int _turretShieldBonus = 0;
	private int _turretDamageBonus = 0;
	private float _turretHpRegenBonus = 0f;

	private ColorRect _body;
	private ColorRect _gunBarrel;
	private ColorRect _healthBarBg;
	private ColorRect _healthBarFg;

	private Node2D _overheadDisplay;
	private Label _weaponLabel;
	private Label _magazineLabel;
	private Label _reloadLabel;
	private ColorRect _reloadBarBg;
	private ColorRect _reloadBarFg;

	public override void _Ready()
	{
		CurrentHp = MaxHp;
		SetupVisuals();
		SetupOverheadDisplay();
		SetupWeapons();
	}

	private void SetupVisuals()
	{
		_body = new ColorRect();
		_body.Size = new Vector2(24, 24);
		_body.Position = new Vector2(-12, -12);
		_body.Color = new Color(0.2f, 0.5f, 0.9f);
		AddChild(_body);

		var visor = new ColorRect();
		visor.Size = new Vector2(8, 4);
		visor.Position = new Vector2(2, -4);
		visor.Color = new Color(0.6f, 0.9f, 1f);
		AddChild(visor);

		_gunBarrel = new ColorRect();
		_gunBarrel.Size = new Vector2(14, 4);
		_gunBarrel.Position = new Vector2(10, -2);
		_gunBarrel.Color = new Color(0.5f, 0.5f, 0.5f);
		AddChild(_gunBarrel);

		_healthBarBg = new ColorRect();
		_healthBarBg.Size = new Vector2(30, 4);
		_healthBarBg.Position = new Vector2(-15, -20);
		_healthBarBg.Color = new Color(0.2f, 0.2f, 0.2f);
		AddChild(_healthBarBg);

		_healthBarFg = new ColorRect();
		_healthBarFg.Size = new Vector2(30, 4);
		_healthBarFg.Position = new Vector2(-15, -20);
		_healthBarFg.Color = Colors.Green;
		AddChild(_healthBarFg);

		var collisionShape = new CollisionShape2D();
		var shape = new CircleShape2D();
		shape.Radius = 12f;
		collisionShape.Shape = shape;
		AddChild(collisionShape);
	}

	private void SetupOverheadDisplay()
	{
		_overheadDisplay = new Node2D();
		_overheadDisplay.TopLevel = true;
		AddChild(_overheadDisplay);

		_weaponLabel = new Label();
		_weaponLabel.Text = "手枪";
		_weaponLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_weaponLabel.AddThemeFontSizeOverride("font_size", 11);
		_weaponLabel.AddThemeColorOverride("font_color", Colors.Cyan);
		_weaponLabel.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
		_weaponLabel.AddThemeConstantOverride("shadow_offset_x", 1);
		_weaponLabel.AddThemeConstantOverride("shadow_offset_y", 1);
		_weaponLabel.Position = new Vector2(-40, -48);
		_weaponLabel.CustomMinimumSize = new Vector2(80, 0);
		_overheadDisplay.AddChild(_weaponLabel);

		_magazineLabel = new Label();
		_magazineLabel.Text = "12/12 | ∞";
		_magazineLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_magazineLabel.AddThemeFontSizeOverride("font_size", 10);
		_magazineLabel.AddThemeColorOverride("font_color", Colors.Yellow);
		_magazineLabel.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
		_magazineLabel.AddThemeConstantOverride("shadow_offset_x", 1);
		_magazineLabel.AddThemeConstantOverride("shadow_offset_y", 1);
		_magazineLabel.Position = new Vector2(-40, -36);
		_magazineLabel.CustomMinimumSize = new Vector2(80, 0);
		_overheadDisplay.AddChild(_magazineLabel);

		_reloadLabel = new Label();
		_reloadLabel.Text = "换弹中";
		_reloadLabel.HorizontalAlignment = HorizontalAlignment.Center;
		_reloadLabel.AddThemeFontSizeOverride("font_size", 9);
		_reloadLabel.AddThemeColorOverride("font_color", new Color(1f, 0.7f, 0.3f));
		_reloadLabel.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
		_reloadLabel.Position = new Vector2(-35, -22);
		_reloadLabel.CustomMinimumSize = new Vector2(70, 0);
		_reloadLabel.Visible = false;
		_overheadDisplay.AddChild(_reloadLabel);

		_reloadBarBg = new ColorRect();
		_reloadBarBg.Size = new Vector2(50, 2);
		_reloadBarBg.Position = new Vector2(-25, -12);
		_reloadBarBg.Color = new Color(0.2f, 0.15f, 0.1f);
		_reloadBarBg.Visible = false;
		_overheadDisplay.AddChild(_reloadBarBg);

		_reloadBarFg = new ColorRect();
		_reloadBarFg.Size = new Vector2(0, 2);
		_reloadBarFg.Position = new Vector2(-25, -12);
		_reloadBarFg.Color = new Color(1f, 0.6f, 0.2f);
		_reloadBarFg.Visible = false;
		_overheadDisplay.AddChild(_reloadBarFg);
	}

	public override void _Process(double delta)
	{
	}

	private void SetupWeapons()
	{
		_weapons.Clear();
		_ammo.Clear();
		_magazine.Clear();
		_isReloading = false;
		_reloadTimer = 0f;
		_reloadLabel.Visible = false;
		_reloadBarBg.Visible = false;
		_reloadBarFg.Visible = false;
		_canFire = true;
		_fireTimer = 0f;

		foreach (var turret in _activeTurrets)
		{
			if (IsInstanceValid(turret))
				turret.QueueFree();
		}
		_activeTurrets.Clear();
		_turretCharges = _maxTurretCharges;
		_turretRechargeTimers.Clear();

		WeaponType initialWeapon = CharacterDatabase.GetInitialWeapon(_characterType);

		var weapon = WeaponDatabase.GetWeapon(initialWeapon);
		_weapons[initialWeapon] = weapon;
		_ammo[initialWeapon] = weapon.MaxAmmo;
		_magazine[initialWeapon] = weapon.MagazineSize;
		_currentWeaponType = initialWeapon;

		if (_characterType == CharacterType.Engineer)
		{
			_turretCharges = _maxTurretCharges;
			_turretRechargeTimers.Clear();
		}
		else if (_characterType == CharacterType.Ranger)
		{
			var knife = WeaponDatabase.GetWeapon(WeaponType.Knife);
			_weapons[WeaponType.Knife] = knife;
			_ammo[WeaponType.Knife] = -1;
			_magazine[WeaponType.Knife] = -1;
		}

		EmitSignal(SignalName.WeaponChanged, (int)_currentWeaponType);
		EmitSignal(SignalName.MagazineChanged, _magazine[_currentWeaponType], weapon.MagazineSize);
		UpdateOverheadWeaponInfo();
	}

	public void SetProjectileParent(Node parent)
	{
		_projectileParent = parent;
	}

	public WeaponData GetCurrentWeapon()
	{
		return _weapons.ContainsKey(_currentWeaponType) ? _weapons[_currentWeaponType] : null;
	}

	public WeaponType GetCurrentWeaponType()
	{
		return _currentWeaponType;
	}

	public int GetCurrentAmmo()
	{
		return _ammo.ContainsKey(_currentWeaponType) ? _ammo[_currentWeaponType] : -1;
	}

	public int GetCurrentMagazine()
	{
		return _magazine.ContainsKey(_currentWeaponType) ? _magazine[_currentWeaponType] : 0;
	}

	public bool IsReloading()
	{
		return _isReloading;
	}

	public bool HasWeapon(WeaponType type)
	{
		return _weapons.ContainsKey(type);
	}

	public void AddWeapon(WeaponType type)
	{
		if (!_weapons.ContainsKey(type))
		{
			var weapon = WeaponDatabase.GetWeapon(type);
			_weapons[type] = weapon;
			_ammo[type] = weapon.MaxAmmo;
			_magazine[type] = weapon.MagazineSize;
		}
		else
		{
			_ammo[type] = Mathf.Min(_ammo[type] + _weapons[type].MaxAmmo / 2, _weapons[type].MaxAmmo);
			EmitSignal(SignalName.AmmoChanged, _ammo[_currentWeaponType], _weapons[_currentWeaponType].MaxAmmo);
		}
		UpdateOverheadWeaponInfo();
	}

	public void AddAmmo(int amount)
	{
		if (_currentWeaponType == WeaponType.Pistol || _currentWeaponType == WeaponType.Knife) return;

		if (_ammo.ContainsKey(_currentWeaponType))
		{
			_ammo[_currentWeaponType] = Mathf.Min(_ammo[_currentWeaponType] + amount, _weapons[_currentWeaponType].MaxAmmo);
			EmitSignal(SignalName.AmmoChanged, _ammo[_currentWeaponType], _weapons[_currentWeaponType].MaxAmmo);
		}
		UpdateOverheadWeaponInfo();
	}

	public void AddAmmoForWeapon(int amount, WeaponType weaponType)
	{
		if (weaponType == WeaponType.Pistol || weaponType == WeaponType.Knife) return;

		if (_ammo.ContainsKey(weaponType))
		{
			_ammo[weaponType] = Mathf.Min(_ammo[weaponType] + amount, _weapons[weaponType].MaxAmmo);
			if (_currentWeaponType == weaponType)
			{
				EmitSignal(SignalName.AmmoChanged, _ammo[weaponType], _weapons[weaponType].MaxAmmo);
			}
		}
		UpdateOverheadWeaponInfo();
	}

	private void UpdateOverheadWeaponInfo()
	{
		var weapon = _weapons.ContainsKey(_currentWeaponType) ? _weapons[_currentWeaponType] : null;
		if (weapon == null) return;

		_weaponLabel.Text = weapon.Name;

		if (weapon.IsPlaceable)
		{
			_magazineLabel.Text = $"炮台: {_turretCharges}/{_maxTurretCharges}";
			if (_turretCharges <= 0)
				_magazineLabel.AddThemeColorOverride("font_color", Colors.Red);
			else if (_turretCharges < _maxTurretCharges)
				_magazineLabel.AddThemeColorOverride("font_color", new Color(1f, 0.4f, 0.2f));
			else
				_magazineLabel.AddThemeColorOverride("font_color", Colors.Yellow);
			return;
		}

		if (weapon.IsMelee)
		{
			_magazineLabel.Text = "近战 | ∞";
			_magazineLabel.AddThemeColorOverride("font_color", Colors.Yellow);
			return;
		}

		int mag = _magazine.ContainsKey(_currentWeaponType) ? _magazine[_currentWeaponType] : 0;
		int ammo = _ammo.ContainsKey(_currentWeaponType) ? _ammo[_currentWeaponType] : -1;
		string ammoStr = ammo < 0 ? "∞" : ammo.ToString();
		_magazineLabel.Text = $"{mag}/{weapon.MagazineSize} | {ammoStr}";

		if (mag <= 0)
			_magazineLabel.AddThemeColorOverride("font_color", Colors.Red);
		else if (mag <= weapon.MagazineSize / 4)
			_magazineLabel.AddThemeColorOverride("font_color", new Color(1f, 0.4f, 0.2f));
		else
			_magazineLabel.AddThemeColorOverride("font_color", Colors.Yellow);
	}

	public void SwitchWeapon(int slot)
	{
		WeaponType[] slots = { WeaponType.Pistol, WeaponType.CompositeBow, WeaponType.Knife, WeaponType.Turret, WeaponType.Shotgun, WeaponType.SMG, WeaponType.Rifle, WeaponType.Sniper };
		if (slot >= 0 && slot < slots.Length && _weapons.ContainsKey(slots[slot]))
		{
			if (_currentWeaponType == slots[slot]) return;

			_isReloading = false;
			_reloadTimer = 0f;
			_reloadLabel.Visible = false;
			_reloadBarBg.Visible = false;
			_reloadBarFg.Visible = false;
			_currentWeaponType = slots[slot];
			_fireTimer = 0f;
			_canFire = true;
			EmitSignal(SignalName.WeaponChanged, (int)_currentWeaponType);
			EmitSignal(SignalName.ReloadStateChanged, false, 0f);

			int ammo = _ammo.ContainsKey(_currentWeaponType) ? _ammo[_currentWeaponType] : -1;
			int maxAmmo = _weapons[_currentWeaponType].MaxAmmo;
			EmitSignal(SignalName.AmmoChanged, ammo, maxAmmo);

			int mag = _magazine.ContainsKey(_currentWeaponType) ? _magazine[_currentWeaponType] : 0;
			EmitSignal(SignalName.MagazineChanged, mag, _weapons[_currentWeaponType].MagazineSize);

			UpdateOverheadWeaponInfo();
		}
	}

	public void SwitchWeaponNext()
	{
		WeaponType[] order = { WeaponType.Pistol, WeaponType.CompositeBow, WeaponType.Knife, WeaponType.Turret, WeaponType.Shotgun, WeaponType.SMG, WeaponType.Rifle, WeaponType.Sniper };
		int currentIdx = System.Array.IndexOf(order, _currentWeaponType);

		for (int i = 1; i <= order.Length; i++)
		{
			int nextIdx = (currentIdx + i) % order.Length;
			if (_weapons.ContainsKey(order[nextIdx]))
			{
				_isReloading = false;
				_reloadTimer = 0f;
				_reloadLabel.Visible = false;
				_reloadBarBg.Visible = false;
				_reloadBarFg.Visible = false;
				_currentWeaponType = order[nextIdx];
				_fireTimer = 0f;
				_canFire = true;
				EmitSignal(SignalName.WeaponChanged, (int)_currentWeaponType);
				EmitSignal(SignalName.ReloadStateChanged, false, 0f);

				int ammo = _ammo.ContainsKey(_currentWeaponType) ? _ammo[_currentWeaponType] : -1;
				int maxAmmo = _weapons[_currentWeaponType].MaxAmmo;
				EmitSignal(SignalName.AmmoChanged, ammo, maxAmmo);

				int mag = _magazine.ContainsKey(_currentWeaponType) ? _magazine[_currentWeaponType] : 0;
				EmitSignal(SignalName.MagazineChanged, mag, _weapons[_currentWeaponType].MagazineSize);

				UpdateOverheadWeaponInfo();
				break;
			}
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_isAlive) return;

		float dt = (float)delta;

		if (_invulnFrames > 0)
			_invulnFrames--;

		_lastDamageTime += dt;

		if (_lastDamageTime >= _healDelay && CurrentHp < MaxHp)
		{
			_healTimer += dt;
			if (_healTimer >= _healInterval)
			{
				Heal((int)_healAmount);
				_healTimer = 0;
			}
		}

		HandleMovement(dt);
		HandleAim();
		HandleReload(dt);
		HandleShooting(dt);
		HandleDash(dt);
		UpdateTurretRecharge(dt);

		if (_overheadDisplay != null)
		{
			_overheadDisplay.GlobalPosition = GlobalPosition;
		}
	}

	private void HandleMovement(float dt)
	{
		if (_isDashing) return;

		Vector2 input = Vector2.Zero;
		if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up)) input.Y -= 1;
		if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down)) input.Y += 1;
		if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left)) input.X -= 1;
		if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right)) input.X += 1;

		if (input != Vector2.Zero)
		{
			input = input.Normalized();
			Velocity = input * MoveSpeed;
		}
		else
		{
			Velocity = Velocity.MoveToward(Vector2.Zero, MoveSpeed * 5f * dt);
		}

		MoveAndSlide();
	}

	private void HandleAim()
	{
		Vector2 mousePos = GetGlobalMousePosition();
		_aimDirection = (mousePos - GlobalPosition).Normalized();
		Rotation = _aimDirection.Angle();
	}

	private void HandleReload(float dt)
	{
		if (!_isReloading) return;

		var weapon = _weapons[_currentWeaponType];
		if (weapon.IsPlaceable || weapon.IsMelee)
		{
			_isReloading = false;
			_reloadLabel.Visible = false;
			_reloadBarBg.Visible = false;
			_reloadBarFg.Visible = false;
			return;
		}

		_reloadTimer += dt;

		float progress = _reloadTimer / weapon.ReloadTime;
		_reloadBarFg.Size = new Vector2(50 * progress, 2);
		EmitSignal(SignalName.ReloadStateChanged, true, progress);

		if (_reloadTimer >= weapon.ReloadTime)
		{
			CompleteReload();
		}
	}

	private void StartReload()
	{
		if (_isReloading) return;

		var weapon = _weapons[_currentWeaponType];

		if (weapon.IsPlaceable || weapon.IsMelee) return;

		if (weapon.MaxAmmo > 0 && _ammo[_currentWeaponType] <= 0)
			return;

		if (_magazine[_currentWeaponType] >= weapon.MagazineSize)
			return;

		_isReloading = true;
		_reloadTimer = 0f;
		_reloadLabel.Visible = true;
		_reloadBarBg.Visible = true;
		_reloadBarFg.Visible = true;
		_reloadBarFg.Size = new Vector2(0, 2);
		EmitSignal(SignalName.ReloadStateChanged, true, 0f);
	}

	private void CompleteReload()
	{
		var weapon = _weapons[_currentWeaponType];
		int needed = weapon.MagazineSize - _magazine[_currentWeaponType];

		if (weapon.MaxAmmo < 0)
		{
			_magazine[_currentWeaponType] = weapon.MagazineSize;
		}
		else
		{
			int available = _ammo[_currentWeaponType];
			int toLoad = Mathf.Min(needed, available);
			_magazine[_currentWeaponType] += toLoad;
			_ammo[_currentWeaponType] -= toLoad;
			EmitSignal(SignalName.AmmoChanged, _ammo[_currentWeaponType], weapon.MaxAmmo);
		}

		_isReloading = false;
		_reloadTimer = 0f;
		_reloadLabel.Visible = false;
		_reloadBarBg.Visible = false;
		_reloadBarFg.Visible = false;
		_canFire = true;
		EmitSignal(SignalName.ReloadStateChanged, false, 0f);
		EmitSignal(SignalName.MagazineChanged, _magazine[_currentWeaponType], weapon.MagazineSize);

		UpdateOverheadWeaponInfo();
	}

	private void HandleShooting(float dt)
	{
		if (_isReloading) return;

		if (!_canFire)
		{
			_fireTimer += dt;
			var weapon = _weapons[_currentWeaponType];
			if (_fireTimer >= weapon.FireRate)
			{
				_canFire = true;
				_fireTimer = 0f;
			}
		}

		if (Input.IsMouseButtonPressed(MouseButton.Left) && _canFire)
		{
			var weapon = _weapons[_currentWeaponType];
			if (weapon.IsPlaceable)
			{
				if (_turretCharges > 0)
				{
					PlaceTurret();
					_canFire = false;
				}
			}
			else
			{
				Fire();
			}
		}
	}

	private void Fire()
	{
		var weapon = _weapons[_currentWeaponType];

		if (weapon.IsPlaceable) return;

		if (weapon.IsMelee)
		{
			MeleeAttack(weapon);
			return;
		}

		if (_magazine[_currentWeaponType] <= 0)
		{
			StartReload();
			return;
		}

		_magazine[_currentWeaponType]--;
		EmitSignal(SignalName.MagazineChanged, _magazine[_currentWeaponType], weapon.MagazineSize);

		if (weapon.MaxAmmo > 0)
		{
			EmitSignal(SignalName.AmmoChanged, _ammo[_currentWeaponType], weapon.MaxAmmo);
		}

		_canFire = false;

		UpdateOverheadWeaponInfo();

		if (_projectileParent == null)
			_projectileParent = GetParent();

		for (int i = 0; i < weapon.BulletCount; i++)
		{
			float spreadOffset = 0f;
			if (weapon.SpreadAngle > 0)
			{
				spreadOffset = (float)GD.RandRange(-weapon.SpreadAngle, weapon.SpreadAngle);
			}

			float angle = _aimDirection.Angle() + Mathf.DegToRad(spreadOffset);
			Vector2 direction = Vector2.FromAngle(angle);

			if (weapon.IsArrow)
			{
				var arrow = new Arrow();
				arrow.Setup(direction, weapon.BulletSpeed, weapon.Damage, weapon.BulletColor, weapon.BulletSize, weapon.Knockback, weapon.Piercing);
				arrow.GlobalPosition = GlobalPosition + _aimDirection * 20f;
				_projectileParent.AddChild(arrow);
			}
			else
			{
				var bullet = new Bullet();
				bullet.Setup(direction, weapon.BulletSpeed, weapon.Damage, weapon.Piercing,
					weapon.BulletColor, weapon.BulletSize, weapon.Knockback);
				bullet.GlobalPosition = GlobalPosition + _aimDirection * 20f;
				_projectileParent.AddChild(bullet);
			}
		}

		if (_magazine[_currentWeaponType] <= 0)
		{
			if (weapon.MaxAmmo > 0 && _ammo[_currentWeaponType] <= 0 && _weapons.ContainsKey(WeaponType.Knife))
			{
				_currentWeaponType = WeaponType.Knife;
				_canFire = true;
				EmitSignal(SignalName.WeaponChanged, (int)_currentWeaponType);
				UpdateOverheadWeaponInfo();
			}
			else
			{
				StartReload();
			}
		}
	}

	private void MeleeAttack(WeaponData weapon)
	{
		_canFire = false;

		PlayMeleeEffect(weapon);

		Vector2 attackPos = GlobalPosition + _aimDirection * weapon.MeleeRange * 0.5f;
		float attackRadius = weapon.MeleeRange * 0.5f;

		var spaceState = GetWorld2D().DirectSpaceState;
		var shape = new CircleShape2D();
		shape.Radius = attackRadius;
		var query = new PhysicsShapeQueryParameters2D();
		query.Shape = shape;
		query.Transform = new Transform2D(0, attackPos);
		query.CollisionMask = 1;
		query.CollideWithBodies = true;
		query.CollideWithAreas = false;
		var results = spaceState.IntersectShape(query);

		foreach (var result in results)
		{
			if (result.TryGetValue("collider", out var colliderVar) && colliderVar.AsGodotObject() is Zombie zombie && zombie.IsAlive())
			{
				Vector2 knockbackDir = (zombie.GlobalPosition - GlobalPosition).Normalized();
				float actualKnockback = weapon.Knockback;
				if (zombie is EliteZombie)
					actualKnockback *= 0.4f;
				zombie.TakeDamage(weapon.Damage, knockbackDir * actualKnockback);
			}
		}
	}

	private void PlayMeleeEffect(WeaponData weapon)
	{
		var slash = new ColorRect();
		slash.Size = new Vector2(weapon.MeleeRange, 8);
		slash.Position = new Vector2(10, -4);
		slash.Color = new Color(0.9f, 0.95f, 1f, 0.9f);
		AddChild(slash);

		var tween = CreateTween();
		tween.Parallel().TweenProperty(slash, "modulate:a", 0.0f, 0.18);
		tween.Parallel().TweenProperty(slash, "position:x", slash.Position.X + 15, 0.18);
		tween.TweenCallback(Callable.From(() => { if (IsInstanceValid(slash)) slash.QueueFree(); }));
	}

	private void HandleDash(float dt)
	{
		if (_isDashing)
		{
			_dashTimer += dt;
			Velocity = _dashDirection * DashSpeed;
			MoveAndSlide();

			if (_dashTimer >= DashDuration)
			{
				_isDashing = false;
				_dashCooldownTimer = 0f;
			}
			return;
		}

		_dashCooldownTimer += dt;

		if (Input.IsKeyPressed(Key.Space) && _dashCooldownTimer >= DashCooldown)
		{
			Vector2 dashDir = Vector2.Zero;
			if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up)) dashDir.Y -= 1;
			if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down)) dashDir.Y += 1;
			if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left)) dashDir.X -= 1;
			if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right)) dashDir.X += 1;

			if (dashDir == Vector2.Zero)
				dashDir = _aimDirection;

			_dashDirection = dashDir.Normalized();
			_isDashing = true;
			_dashTimer = 0f;
			_invulnFrames = 10;
		}
	}

	public void TakeDamage(int damage)
	{
		if (!_isAlive || _invulnFrames > 0) return;

		CurrentHp -= damage;
		_lastDamageTime = 0;
		_healTimer = 0;
		UpdateHealthBar();
		EmitSignal(SignalName.HealthChanged, CurrentHp, MaxHp);

		DamageNumber.Show(GetParent(), GlobalPosition, damage, Colors.Red);

		PlayHitEffect();

		if (CurrentHp <= 0)
		{
			CurrentHp = 0;
			Die();
		}
	}

	public void Heal(int amount)
	{
		CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
		UpdateHealthBar();
		EmitSignal(SignalName.HealthChanged, CurrentHp, MaxHp);

		DamageNumber.Show(GetParent(), GlobalPosition, amount, Colors.Green);
	}

	private void UpdateHealthBar()
	{
		float ratio = (float)CurrentHp / MaxHp;
		_healthBarFg.Size = new Vector2(30 * ratio, 4);

		if (ratio > 0.6f)
			_healthBarFg.Color = Colors.Green;
		else if (ratio > 0.3f)
			_healthBarFg.Color = Colors.Yellow;
		else
			_healthBarFg.Color = Colors.Red;
	}

	private void PlayHitEffect()
	{
		if (_body != null)
		{
			Color originalColor = _characterColor;
			_body.Color = Colors.Red;
			var tween = CreateTween();
			tween.TweenProperty(_body, "color", originalColor, 0.15);
		}
	}

	private void Die()
	{
		_isAlive = false;
		_reloadLabel.Visible = false;
		_reloadBarBg.Visible = false;
		_reloadBarFg.Visible = false;
		_overheadDisplay.Visible = false;

		foreach (var turret in _activeTurrets)
		{
			if (IsInstanceValid(turret))
				turret.QueueFree();
		}
		_activeTurrets.Clear();

		EmitSignal(SignalName.PlayerDied);

		var tween = CreateTween();
		tween.TweenProperty(this, "modulate:a", 0.0f, 0.5);
	}

	public bool IsAlive()
	{
		return _isAlive;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey keyEvent && keyEvent.Pressed)
		{
			if (keyEvent.Keycode == Key.Key1) SwitchWeapon(0);
			else if (keyEvent.Keycode == Key.Key2) SwitchWeapon(1);
			else if (keyEvent.Keycode == Key.Key3) SwitchWeapon(2);
			else if (keyEvent.Keycode == Key.Key4) SwitchWeapon(3);
			else if (keyEvent.Keycode == Key.Key5) SwitchWeapon(4);
			else if (keyEvent.Keycode == Key.Key6) SwitchWeapon(5);
			else if (keyEvent.Keycode == Key.Key7) SwitchWeapon(6);
			else if (keyEvent.Keycode == Key.Q) SwitchWeaponNext();
			else if (keyEvent.Keycode == Key.R) StartReload();
		}
	}

	public void SetCharacterColor(Color color)
	{
		_characterColor = color;
		if (_body != null)
			_body.Color = color;
	}

	public void SetCharacterType(CharacterType type)
	{
		_characterType = type;
		SetupWeapons();
	}

	private void PlaceTurret()
	{
		if (_turretCharges <= 0) return;

		var turret = new Turret();
		turret.Setup(this, _projectileParent);
		turret.GlobalPosition = GlobalPosition;
		turret.Shield = _turretShieldBonus;
		turret.Damage = WeaponDatabase.GetWeapon(WeaponType.Turret).Damage + _turretDamageBonus;
		turret.HpRegen = _turretHpRegenBonus;
		GetParent().AddChild(turret);
		_activeTurrets.Add(turret);
		_turretCharges--;
		turret.TurretDestroyed += OnTurretDestroyed;

		UpdateOverheadWeaponInfo();
	}

	private void OnTurretDestroyed(Turret turret)
	{
		_activeTurrets.Remove(turret);
		_turretRechargeTimers.Add(0f);
	}

	private void UpdateTurretRecharge(float dt)
	{
		for (int i = _turretRechargeTimers.Count - 1; i >= 0; i--)
		{
			_turretRechargeTimers[i] += dt;
			if (_turretRechargeTimers[i] >= _turretRechargeTime)
			{
				_turretRechargeTimers.RemoveAt(i);
				_turretCharges = Mathf.Min(_turretCharges + 1, _maxTurretCharges);
				UpdateOverheadWeaponInfo();
			}
		}
	}

	public List<WeaponType> GetOwnedWeaponTypes()
	{
		return new List<WeaponType>(_weapons.Keys);
	}

	public Dictionary<WeaponType, int> GetAmmoState()
	{
		return new Dictionary<WeaponType, int>(_ammo);
	}

	public Dictionary<WeaponType, int> GetMagazineState()
	{
		return new Dictionary<WeaponType, int>(_magazine);
	}

	public void LoadWeaponState(List<WeaponType> weaponTypes, Dictionary<WeaponType, int> ammo, Dictionary<WeaponType, int> magazine, WeaponType currentWeapon)
	{
		_weapons.Clear();
		_ammo.Clear();
		_magazine.Clear();

		foreach (var type in weaponTypes)
		{
			_weapons[type] = WeaponDatabase.GetWeapon(type);
			_ammo[type] = ammo.ContainsKey(type) ? ammo[type] : -1;
			_magazine[type] = magazine.ContainsKey(type) ? magazine[type] : _weapons[type].MagazineSize;
		}

		_currentWeaponType = currentWeapon;
		_isReloading = false;
		_reloadTimer = 0f;
		_reloadLabel.Visible = false;
		_reloadBarBg.Visible = false;
		_reloadBarFg.Visible = false;
		_canFire = true;
		_fireTimer = 0f;

		_activeTurrets.Clear();
		_turretCharges = _maxTurretCharges;
		_turretRechargeTimers.Clear();

		EmitSignal(SignalName.WeaponChanged, (int)_currentWeaponType);

		int ammoVal = _ammo.ContainsKey(_currentWeaponType) ? _ammo[_currentWeaponType] : -1;
		int maxAmmo = _weapons[_currentWeaponType].MaxAmmo;
		EmitSignal(SignalName.AmmoChanged, ammoVal, maxAmmo);

		int mag = _magazine.ContainsKey(_currentWeaponType) ? _magazine[_currentWeaponType] : 0;
		EmitSignal(SignalName.MagazineChanged, mag, _weapons[_currentWeaponType].MagazineSize);

		UpdateOverheadWeaponInfo();
	}

	public void ResetHealTimer()
	{
		_lastDamageTime = 0;
		_healTimer = 0;
	}

	public int GetCurrentWeaponMagazineSize()
	{
		if (_weapons.ContainsKey(_currentWeaponType))
			return _weapons[_currentWeaponType].MagazineSize;
		return 12;
	}

	public int GetLevel() => _level;
	public int GetExp() => _exp;
	public int GetMaxLevel() => _maxLevel;

	public int GetExpToNextLevel()
	{
		if (_level >= _maxLevel) return 0;
		return _level * 50;
	}

	public void AddExp(int amount)
	{
		if (_level >= _maxLevel) return;

		_exp += amount;

		while (_exp >= GetExpToNextLevel() && _level < _maxLevel)
		{
			_exp -= GetExpToNextLevel();
			_level++;
			EmitSignal(SignalName.LevelUp, _level);
		}

		if (_level >= _maxLevel)
			_exp = 0;

		EmitSignal(SignalName.ExpChanged, _exp, GetExpToNextLevel(), _level);
	}

	public void ApplyUpgrade(int upgradeIndex)
	{
		switch (_characterType)
		{
			case CharacterType.Soldier:
				ApplySoldierUpgrade(upgradeIndex);
				break;
			case CharacterType.Ranger:
				ApplyRangerUpgrade(upgradeIndex);
				break;
			case CharacterType.Engineer:
				ApplyEngineerUpgrade(upgradeIndex);
				break;
		}

		EmitSignal(SignalName.ExpChanged, _exp, GetExpToNextLevel(), _level);
	}

	private void ApplySoldierUpgrade(int index)
	{
		switch (index)
		{
			case 0:
				_pistolMagBonus += 10;
				ApplyPistolUpgrades();
				break;
			case 1:
				_pistolDamageBonus += 0.1f;
				ApplyPistolUpgrades();
				break;
			case 2:
				_pistolFireRateBonus += 0.1f;
				ApplyPistolUpgrades();
				break;
		}
	}

	private void ApplyRangerUpgrade(int index)
	{
		switch (index)
		{
			case 0:
				_bowPiercing = true;
				ApplyBowUpgrades();
				break;
			case 1:
				_bowKnockbackBonus += 80f;
				ApplyBowUpgrades();
				break;
			case 2:
				_bowFireRateBonus += 0.1f;
				ApplyBowUpgrades();
				break;
		}
	}

	private void ApplyEngineerUpgrade(int index)
	{
		switch (index)
		{
			case 0:
				_turretShieldBonus++;
				ApplyTurretUpgrades();
				break;
			case 1:
				_turretDamageBonus += 5;
				ApplyTurretUpgrades();
				break;
			case 2:
				_turretHpRegenBonus += 1f;
				ApplyTurretUpgrades();
				break;
		}
	}

	private void ApplyPistolUpgrades()
	{
		if (!_weapons.ContainsKey(WeaponType.Pistol)) return;

		var baseWeapon = WeaponDatabase.GetWeapon(WeaponType.Pistol);

		_weapons[WeaponType.Pistol].MagazineSize = baseWeapon.MagazineSize + _pistolMagBonus;
		_weapons[WeaponType.Pistol].Damage = (int)(baseWeapon.Damage * (1f + _pistolDamageBonus));
		_weapons[WeaponType.Pistol].FireRate = baseWeapon.FireRate / (1f + _pistolFireRateBonus);

		if (_currentWeaponType == WeaponType.Pistol)
		{
			int mag = _magazine.ContainsKey(WeaponType.Pistol) ? _magazine[WeaponType.Pistol] : 0;
			EmitSignal(SignalName.MagazineChanged, mag, _weapons[WeaponType.Pistol].MagazineSize);
			UpdateOverheadWeaponInfo();
		}
	}

	private void ApplyBowUpgrades()
	{
		if (!_weapons.ContainsKey(WeaponType.CompositeBow)) return;

		var baseWeapon = WeaponDatabase.GetWeapon(WeaponType.CompositeBow);

		_weapons[WeaponType.CompositeBow].Piercing = _bowPiercing;
		_weapons[WeaponType.CompositeBow].Knockback = baseWeapon.Knockback + _bowKnockbackBonus;
		_weapons[WeaponType.CompositeBow].FireRate = baseWeapon.FireRate / (1f + _bowFireRateBonus);

		if (_currentWeaponType == WeaponType.CompositeBow)
		{
			UpdateOverheadWeaponInfo();
		}
	}

	private void ApplyTurretUpgrades()
	{
		foreach (var turret in _activeTurrets)
		{
			if (IsInstanceValid(turret))
			{
				turret.Shield = _turretShieldBonus;
				turret.Damage = WeaponDatabase.GetWeapon(WeaponType.Turret).Damage + _turretDamageBonus;
				turret.HpRegen = _turretHpRegenBonus;
			}
		}

		if (_currentWeaponType == WeaponType.Turret)
		{
			UpdateOverheadWeaponInfo();
		}
	}

	public void ResetLevel()
	{
		_level = 1;
		_exp = 0;
		_pistolMagBonus = 0;
		_pistolDamageBonus = 0f;
		_pistolFireRateBonus = 0f;
		_bowPiercing = false;
		_bowKnockbackBonus = 0f;
		_bowFireRateBonus = 0f;
		_turretShieldBonus = 0;
		_turretDamageBonus = 0;
		_turretHpRegenBonus = 0f;
	}

	public int GetPistolMagBonus() => _pistolMagBonus;
	public float GetPistolDamageBonus() => _pistolDamageBonus;
	public float GetPistolFireRateBonus() => _pistolFireRateBonus;
	public bool GetBowPiercing() => _bowPiercing;
	public float GetBowKnockbackBonus() => _bowKnockbackBonus;
	public float GetBowFireRateBonus() => _bowFireRateBonus;
	public int GetTurretShieldBonus() => _turretShieldBonus;
	public int GetTurretDamageBonus() => _turretDamageBonus;
	public float GetTurretHpRegenBonus() => _turretHpRegenBonus;

	public int GetTurretCharges() => _turretCharges;
	public int GetMaxTurretCharges() => _maxTurretCharges;
	public CharacterType GetCharacterType() => _characterType;
	public List<Turret> GetActiveTurrets() => _activeTurrets;
}
