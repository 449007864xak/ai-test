using Godot;
using System.Collections.Generic;

public class WaveData
{
	public int WaveNumber { get; set; }
	public int TotalZombies { get; set; }
	public float FastZombieChance { get; set; }
	public float TankZombieChance { get; set; }
	public float EliteZombieChance { get; set; }
	public float SpawnInterval { get; set; }
	public float HpMultiplier { get; set; } = 1f;
	public float DamageMultiplier { get; set; } = 1f;
}

public partial class WaveManager : Node
{
	[Signal]
	public delegate void WaveStartedEventHandler(int waveNumber);

	[Signal]
	public delegate void WaveCompletedEventHandler(int waveNumber);

	[Signal]
	public delegate void AllWavesCompletedEventHandler();

	[Signal]
	public delegate void ZombieSpawnedEventHandler(Zombie zombie);

	[Signal]
	public delegate void ZombiesRemainingChangedEventHandler(int remaining);

	public int CurrentWave { get; private set; } = 0;
	public int ZombiesRemaining { get; private set; } = 0;
	public bool IsWaveActive { get; private set; } = false;

	private Player _player;
	private Node _zombieParent;
	private Vector2 _spawnAreaSize;
	private Vector2 _spawnAreaCenter;
	private List<Zombie> _activeZombies = new List<Zombie>();
	private int _zombiesToSpawn = 0;
	private float _spawnTimer = 0f;
	private WaveData _currentWaveData;
	private float _waveDelay = 3.0f;
	private float _waveDelayTimer = 0f;
	private bool _waitingForNextWave = false;
	private float _spawnRateMultiplier = 1.0f;

	public void Setup(Player player, Node zombieParent, Vector2 spawnAreaCenter, Vector2 spawnAreaSize)
	{
		_player = player;
		_zombieParent = zombieParent;
		_spawnAreaCenter = spawnAreaCenter;
		_spawnAreaSize = spawnAreaSize;
	}

	public void SetSpawnRateMultiplier(float multiplier)
	{
		_spawnRateMultiplier = multiplier;
	}

	public void StartNextWave()
	{
		CurrentWave++;
		_currentWaveData = GenerateWaveData(CurrentWave);
		_zombiesToSpawn = _currentWaveData.TotalZombies;
		ZombiesRemaining = _currentWaveData.TotalZombies;
		_spawnTimer = 0f;
		IsWaveActive = true;
		_waitingForNextWave = false;

		EmitSignal(SignalName.WaveStarted, CurrentWave);
		EmitSignal(SignalName.ZombiesRemainingChanged, ZombiesRemaining);
	}

	private WaveData GenerateWaveData(int wave)
	{
		var data = new WaveData();
		data.WaveNumber = wave;

		data.TotalZombies = Mathf.Min(3 + wave * 2, 40);
		data.TotalZombies = Mathf.CeilToInt(data.TotalZombies * _spawnRateMultiplier);

		if (wave >= 3)
			data.FastZombieChance = Mathf.Min(0.1f + (wave - 3) * 0.05f, 0.35f);
		else
			data.FastZombieChance = 0f;

		if (wave >= 5)
			data.TankZombieChance = Mathf.Min(0.05f + (wave - 5) * 0.03f, 0.2f);
		else
			data.TankZombieChance = 0f;

		if (wave >= 7)
			data.EliteZombieChance = Mathf.Min(0.05f + (wave - 7) * 0.03f, 0.15f);
		else
			data.EliteZombieChance = 0f;

		data.SpawnInterval = Mathf.Max(0.3f, 1.5f - wave * 0.05f);

		data.HpMultiplier = 1f + (wave - 1) * 0.12f;
		data.DamageMultiplier = 1f + (wave - 1) * 0.08f;

		return data;
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;

		if (_waitingForNextWave)
		{
			_waveDelayTimer += dt;
			if (_waveDelayTimer >= _waveDelay)
			{
				_waitingForNextWave = false;
				StartNextWave();
			}
			return;
		}

		if (!IsWaveActive) return;

		if (_zombiesToSpawn > 0)
		{
			_spawnTimer += dt;
			if (_spawnTimer >= _currentWaveData.SpawnInterval)
			{
				_spawnTimer = 0f;
				SpawnZombie();
				_zombiesToSpawn--;
			}
		}

		CleanupDeadZombies();

		if (ZombiesRemaining <= 0 && _zombiesToSpawn <= 0 && _activeZombies.Count == 0)
		{
			IsWaveActive = false;
			EmitSignal(SignalName.WaveCompleted, CurrentWave);
			_waitingForNextWave = true;
			_waveDelayTimer = 0f;
		}
	}

	private void SpawnZombie()
	{
		ZombieType type = ChooseZombieType();
		Zombie zombie;

		switch (type)
		{
			case ZombieType.Fast:
				zombie = CreateFastZombie();
				break;
			case ZombieType.Tank:
				zombie = CreateTankZombie();
				break;
			case ZombieType.Elite:
				zombie = new EliteZombie();
				((EliteZombie)zombie).SetProjectileParent(_zombieParent);
				break;
			default:
				zombie = new Zombie();
				break;
		}

		Vector2 spawnPos = GetSpawnPosition();
		zombie.GlobalPosition = spawnPos;
		zombie.SetTarget(_player);

		if (_currentWaveData.HpMultiplier > 1f)
		{
			zombie.MaxHp = (int)(zombie.MaxHp * _currentWaveData.HpMultiplier);
			zombie.CurrentHp = zombie.MaxHp;
		}
		if (_currentWaveData.DamageMultiplier > 1f)
		{
			zombie.AttackDamage = (int)(zombie.AttackDamage * _currentWaveData.DamageMultiplier);
		}

		zombie.Died += OnZombieDied;
		_zombieParent.AddChild(zombie);
		_activeZombies.Add(zombie);

		EmitSignal(SignalName.ZombieSpawned, zombie);
	}

	private ZombieType ChooseZombieType()
	{
		float roll = (float)GD.RandRange(0.0, 1.0);

		if (roll < _currentWaveData.EliteZombieChance)
			return ZombieType.Elite;
		if (roll < _currentWaveData.EliteZombieChance + _currentWaveData.TankZombieChance)
			return ZombieType.Tank;
		if (roll < _currentWaveData.EliteZombieChance + _currentWaveData.TankZombieChance + _currentWaveData.FastZombieChance)
			return ZombieType.Fast;

		return ZombieType.Basic;
	}

	private Zombie CreateFastZombie()
	{
		var zombie = new Zombie();
		zombie.Type = ZombieType.Fast;
		zombie.MaxHp = 30;
		zombie.AttackDamage = 8;
		zombie.MoveSpeed = 150f;
		zombie.AttackRange = 40f;
		zombie.AttackCooldown = 0.6f;
		zombie.ExpReward = 15;
		return zombie;
	}

	private Zombie CreateTankZombie()
	{
		var zombie = new Zombie();
		zombie.Type = ZombieType.Tank;
		zombie.MaxHp = 150;
		zombie.AttackDamage = 20;
		zombie.MoveSpeed = 45f;
		zombie.AttackRange = 50f;
		zombie.AttackCooldown = 1.5f;
		zombie.ExpReward = 25;
		return zombie;
	}

	private Vector2 GetSpawnPosition()
	{
		float margin = 50f;
		int side = (int)GD.RandRange(0, 3);

		float halfW = _spawnAreaSize.X / 2 + margin;
		float halfH = _spawnAreaSize.Y / 2 + margin;

		Vector2 pos = side switch
		{
			0 => new Vector2((float)GD.RandRange(-halfW, halfW), -halfH),
			1 => new Vector2((float)GD.RandRange(-halfW, halfW), halfH),
			2 => new Vector2(-halfW, (float)GD.RandRange(-halfH, halfH)),
			_ => new Vector2(halfW, (float)GD.RandRange(-halfH, halfH))
		};

		return _spawnAreaCenter + pos;
	}

	private void OnZombieDied(Zombie zombie)
	{
		ZombiesRemaining--;
		EmitSignal(SignalName.ZombiesRemainingChanged, ZombiesRemaining);
	}

	private void CleanupDeadZombies()
	{
		_activeZombies.RemoveAll(z => !IsInstanceValid(z));
	}

	public void Reset()
	{
		CurrentWave = 0;
		ZombiesRemaining = 0;
		IsWaveActive = false;
		_waitingForNextWave = false;
		_zombiesToSpawn = 0;

		foreach (var zombie in _activeZombies)
		{
			if (IsInstanceValid(zombie))
				zombie.QueueFree();
		}
		_activeZombies.Clear();
	}

	public void SetWave(int wave)
	{
		CurrentWave = wave;
	}
}
