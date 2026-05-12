using Godot;
using System.Collections.Generic;

public enum MapType
{
	Grassland,
	City,
	Graveyard
}

public static class MapDatabase
{
	public static string GetName(MapType map)
	{
		return map switch
		{
			MapType.Grassland => "荒野草地",
			MapType.City => "废弃城市",
			MapType.Graveyard => "暗夜墓地",
			_ => "荒野草地"
		};
	}

	public static string GetDesc(MapType map)
	{
		return map switch
		{
			MapType.Grassland => "开阔的草地\n适合新手\n僵尸密度较低",
			MapType.City => "废弃的城市街道\n有掩体可利用\n僵尸密度中等",
			MapType.Graveyard => "阴森的墓地\n视野较暗\n僵尸密度较高",
			_ => ""
		};
	}

	public static Color GetBgColor(MapType map)
	{
		return map switch
		{
			MapType.Grassland => new Color(0.12f, 0.15f, 0.1f),
			MapType.City => new Color(0.12f, 0.12f, 0.14f),
			MapType.Graveyard => new Color(0.08f, 0.06f, 0.12f),
			_ => new Color(0.12f, 0.15f, 0.1f)
		};
	}

	public static Color GetGridColor(MapType map)
	{
		return map switch
		{
			MapType.Grassland => new Color(0.18f, 0.22f, 0.16f),
			MapType.City => new Color(0.17f, 0.17f, 0.19f),
			MapType.Graveyard => new Color(0.13f, 0.1f, 0.17f),
			_ => new Color(0.18f, 0.22f, 0.16f)
		};
	}

	public static Color GetCardColor(MapType map)
	{
		return map switch
		{
			MapType.Grassland => new Color(0.2f, 0.6f, 0.2f),
			MapType.City => new Color(0.5f, 0.5f, 0.6f),
			MapType.Graveyard => new Color(0.5f, 0.2f, 0.6f),
			_ => Colors.White
		};
	}

	public static Vector2 GetMapSize(MapType map)
	{
		return map switch
		{
			MapType.Grassland => new Vector2(5000, 5000),
			MapType.City => new Vector2(4000, 4000),
			MapType.Graveyard => new Vector2(3500, 3500),
			_ => new Vector2(5000, 5000)
		};
	}

	public static float GetSpawnRateMultiplier(MapType map)
	{
		return map switch
		{
			MapType.Grassland => 1.0f,
			MapType.City => 1.2f,
			MapType.Graveyard => 1.5f,
			_ => 1.0f
		};
	}

	public static Color GetPreviewColor1(MapType map)
	{
		return map switch
		{
			MapType.Grassland => new Color(0.15f, 0.35f, 0.1f),
			MapType.City => new Color(0.25f, 0.25f, 0.28f),
			MapType.Graveyard => new Color(0.15f, 0.08f, 0.22f),
			_ => Colors.White
		};
	}

	public static Color GetPreviewColor2(MapType map)
	{
		return map switch
		{
			MapType.Grassland => new Color(0.2f, 0.5f, 0.15f),
			MapType.City => new Color(0.35f, 0.35f, 0.38f),
			MapType.Graveyard => new Color(0.25f, 0.12f, 0.35f),
			_ => Colors.White
		};
	}
}

public enum GameState
{
	Menu,
	CharacterSelect,
	MapSelect,
	Playing,
	GameOver
}

public enum CharacterType
{
	Soldier,
	Ranger,
	Engineer
}

public static class CharacterDatabase
{
	public static string GetName(CharacterType type) => type switch
	{
		CharacterType.Soldier => "士兵",
		CharacterType.Ranger => "游侠",
		CharacterType.Engineer => "工程师",
		_ => "士兵"
	};

	public static string GetDesc(CharacterType type) => type switch
	{
		CharacterType.Soldier => "均衡型 | HP:100 速度:中等 | 初始武器：手枪",
		CharacterType.Ranger =>
			"游击型 | HP:80 速度:快 | 初始武器：复合弓+小刀",
		CharacterType.Engineer => "防守型 | HP:120 速度:慢 | 初始武器：炮台",
		_ => "均衡型 | HP:100 速度:中等 | 初始武器：手枪"
	};

	public static string GetDetailedDesc(CharacterType type) => type switch
	{
		CharacterType.Soldier =>
			"初始武器：手枪\n弹夹12发，无限弹药\n均衡的属性，适合新手",
		CharacterType.Ranger =>
			"初始武器：复合弓 + 小刀\n弓箭弹药有限(80发)\n小刀近战攻击，无需装弹\n击中僵尸有击退效果\n对精英敌人击退减弱",
		CharacterType.Engineer =>
			"初始武器：炮台\n最多放置2个炮台\n炮台自动攻击附近僵尸\n炮台被摧毁后10秒补充\n擅长阵地防守",
		_ =>
			"初始武器：手枪\n弹夹12发，无限弹药\n均衡的属性，适合新手"
	};

	public static int GetMaxHp(CharacterType type) => type switch
	{
		CharacterType.Soldier => 100,
		CharacterType.Ranger => 80,
		CharacterType.Engineer => 120,
		_ => 100
	};

	public static float GetMoveSpeed(CharacterType type) => type switch
	{
		CharacterType.Soldier => 200f,
		CharacterType.Ranger => 260f,
		CharacterType.Engineer => 160f,
		_ => 200f
	};

	public static Color GetColor(CharacterType type) => type switch
	{
		CharacterType.Soldier => new Color(0.2f, 0.5f, 0.9f),
		CharacterType.Ranger => new Color(0.2f, 0.8f, 0.3f),
		CharacterType.Engineer => new Color(0.7f, 0.5f, 0.2f),
		_ => new Color(0.2f, 0.5f, 0.9f)
	};

	public static WeaponType GetInitialWeapon(CharacterType type) => type switch
	{
		CharacterType.Soldier => WeaponType.Pistol,
		CharacterType.Ranger => WeaponType.CompositeBow,
		CharacterType.Engineer => WeaponType.Turret,
		_ => WeaponType.Pistol
	};
}

public partial class Main : Node2D
{
	private GameState _state = GameState.Menu;
	private CharacterType _selectedCharacter = CharacterType.Soldier;
	private MapType _selectedMap = MapType.Grassland;

	private Player _player;
	private WaveManager _waveManager;
	private GameUI _gameUI;
	private Node2D _gameWorld;
	private Node2D _zombieContainer;
	private Node2D _projectileContainer;
	private Node2D _pickupContainer;
	private Node2D _expOrbContainer;
	private Camera2D _camera;

	private CanvasLayer _menuLayer;
	private Control _menuScreen;
	private CanvasLayer _charSelectLayer;
	private Control _charSelectScreen;
	private CanvasLayer _uiLayer;
	private CanvasLayer _gameOverLayer;
	private Control _gameOverScreen;
	private CanvasLayer _upgradeLayer;
	private Control _upgradeScreen;
	private CanvasLayer _confirmLayer;
	private Control _confirmScreen;
	private CanvasLayer _mapSelectLayer;
	private Control _mapSelectScreen;
	private ColorRect _background;
	private Node2D _gridNode;
	private Node2D _decorationContainer;
	private Label _gameOverScoreLabel;
	private Label _gameOverWaveLabel;

	private Vector2 _viewportSize;
	private float _pickupChance = 0.3f;
	private bool _hasActiveGame = false;
	private Button _continueBtn;

	public override void _Ready()
	{
		_viewportSize = GetViewport().GetVisibleRect().Size;

		ProcessMode = ProcessModeEnum.Always;

		SetupGameWorld();
		SetupUILayer();
		SetupMenuScreen();
		SetupCharSelectScreen();
		SetupMapSelectScreen();
		SetupGameOverScreen();
		SetupUpgradeScreen();
		SetupConfirmScreen();

		ShowMenu();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_camera != null && _camera.IsCurrent() && _player != null)
		{
			_camera.GlobalPosition = _player.GlobalPosition;
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey key && key.Pressed)
		{
			if (key.Keycode == Key.Escape)
			{
				if (_state == GameState.Playing)
				{
					SaveGame();
					_hasActiveGame = true;
					ShowMenu();
				}
				else if (_state == GameState.MapSelect)
				{
					ShowCharSelect();
				}
				else if (_state == GameState.CharacterSelect)
				{
					ShowMenu();
				}
				else if (_state == GameState.Menu && _hasActiveGame)
				{
					ResumeGame();
				}
			}

			if (_state == GameState.GameOver && key.Keycode == Key.Enter)
			{
				RestartGame();
			}
		}
	}

	private void SetupGameWorld()
	{
		_gameWorld = new Node2D();
		_gameWorld.Visible = false;
		_gameWorld.ProcessMode = ProcessModeEnum.Pausable;
		AddChild(_gameWorld);

		_background = new ColorRect();
		_background.Color = MapDatabase.GetBgColor(MapType.Grassland);
		_background.Size = new Vector2(5000, 5000);
		_background.Position = new Vector2(-2500, -2500);
		_background.ZIndex = -10;
		_gameWorld.AddChild(_background);

		_gridNode = new Node2D();
		DrawGrid(MapType.Grassland);

		_decorationContainer = new Node2D();
		_decorationContainer.ZIndex = -3;
		_gameWorld.AddChild(_decorationContainer);

		_projectileContainer = new Node2D();
		_gameWorld.AddChild(_projectileContainer);

		_zombieContainer = new Node2D();
		_gameWorld.AddChild(_zombieContainer);

		_pickupContainer = new Node2D();
		_gameWorld.AddChild(_pickupContainer);

		_expOrbContainer = new Node2D();
		_gameWorld.AddChild(_expOrbContainer);

		_player = new Player();
		_player.Position = Vector2.Zero;
		_player.SetProjectileParent(_projectileContainer);
		_gameWorld.AddChild(_player);

		_camera = new Camera2D();
		_camera.Zoom = new Vector2(1.0f, 1.0f);
		_camera.PositionSmoothingEnabled = false;
		_gameWorld.AddChild(_camera);

		_waveManager = new WaveManager();
		_waveManager.Setup(_player, _zombieContainer, Vector2.Zero, new Vector2(1920, 1080));
		_gameWorld.AddChild(_waveManager);

		_player.PlayerDied += OnPlayerDied;
		_player.LevelUp += OnPlayerLevelUp;
		_waveManager.WaveStarted += OnWaveStarted;
		_waveManager.WaveCompleted += OnWaveCompleted;
		_waveManager.ZombiesRemainingChanged += OnZombiesRemainingChanged;
		_waveManager.ZombieSpawned += OnZombieSpawned;
	}

	private void SetupUILayer()
	{
		_uiLayer = new CanvasLayer();
		_uiLayer.Layer = 1;
		AddChild(_uiLayer);

		_gameUI = new GameUI();
		_uiLayer.AddChild(_gameUI);
		_gameUI.BindPlayer(_player);

		_uiLayer.Visible = false;
	}

	private void DrawGrid(MapType mapType)
	{
		if (_gridNode.GetParent() != null)
			_gridNode.GetParent().RemoveChild(_gridNode);

		foreach (var child in _gridNode.GetChildren())
			child.QueueFree();

		_gridNode.ZIndex = -5;

		var gridSize = MapDatabase.GetMapSize(mapType);
		float halfW = gridSize.X / 2f;
		float halfH = gridSize.Y / 2f;
		var gridColor = MapDatabase.GetGridColor(mapType);

		for (float x = -halfW; x <= halfW; x += 100)
		{
			var line = new ColorRect();
			line.Size = new Vector2(1, gridSize.Y);
			line.Position = new Vector2(x, -halfH);
			line.Color = gridColor;
			_gridNode.AddChild(line);
		}

		for (float y = -halfH; y <= halfH; y += 100)
		{
			var line = new ColorRect();
			line.Size = new Vector2(gridSize.X, 1);
			line.Position = new Vector2(-halfW, y);
			line.Color = gridColor;
			_gridNode.AddChild(line);
		}

		_gameWorld.AddChild(_gridNode);
	}

	private void SetupMenuScreen()
	{
		_menuLayer = new CanvasLayer();
		_menuLayer.Layer = 10;
		_menuLayer.ProcessMode = ProcessModeEnum.Always;
		AddChild(_menuLayer);

		_menuScreen = new Control();
		_menuScreen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_menuLayer.AddChild(_menuScreen);

		var bg = new ColorRect();
		bg.Color = new Color(0.05f, 0.08f, 0.05f);
		bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_menuScreen.AddChild(bg);

		var center = new CenterContainer();
		center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_menuScreen.AddChild(center);

		var mainVBox = new VBoxContainer();
		mainVBox.AddThemeConstantOverride("separation", 25);
		center.AddChild(mainVBox);

		var titleLabel = new Label();
		titleLabel.Text = "僵尸生存大战";
		titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		titleLabel.AddThemeFontSizeOverride("font_size", 56);
		titleLabel.AddThemeColorOverride("font_color", new Color(0.8f, 0.2f, 0.2f));
		mainVBox.AddChild(titleLabel);

		var subtitleLabel = new Label();
		subtitleLabel.Text = "Zombie Survival Battle";
		subtitleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		subtitleLabel.AddThemeFontSizeOverride("font_size", 22);
		subtitleLabel.AddThemeColorOverride("font_color", new Color(0.6f, 0.6f, 0.6f));
		mainVBox.AddChild(subtitleLabel);

		mainVBox.AddChild(new Control { CustomMinimumSize = new Vector2(0, 30) });

		_continueBtn = new Button();
		_continueBtn.Text = "继续游戏";
		_continueBtn.CustomMinimumSize = new Vector2(280, 65);
		var continueStyle = new StyleBoxFlat();
		continueStyle.BgColor = new Color(0.15f, 0.4f, 0.15f);
		continueStyle.SetContentMarginAll(14);
		continueStyle.SetCornerRadiusAll(10);
		continueStyle.SetBorderWidthAll(2);
		continueStyle.BorderColor = new Color(0.3f, 0.7f, 0.3f);
		_continueBtn.AddThemeStyleboxOverride("normal", continueStyle);

		var continueHoverStyle = new StyleBoxFlat();
		continueHoverStyle.BgColor = new Color(0.2f, 0.5f, 0.2f);
		continueHoverStyle.SetContentMarginAll(14);
		continueHoverStyle.SetCornerRadiusAll(10);
		continueHoverStyle.SetBorderWidthAll(2);
		continueHoverStyle.BorderColor = Colors.Gold;
		_continueBtn.AddThemeStyleboxOverride("hover", continueHoverStyle);

		_continueBtn.AddThemeFontSizeOverride("font_size", 26);
		_continueBtn.AddThemeColorOverride("font_color", Colors.White);
		_continueBtn.Visible = false;
		mainVBox.AddChild(_continueBtn);
		_continueBtn.Pressed += OnContinuePressed;

		var startBtn = new Button();
		startBtn.Text = "开始游戏";
		startBtn.CustomMinimumSize = new Vector2(280, 65);
		var btnStyle = new StyleBoxFlat();
		btnStyle.BgColor = new Color(0.6f, 0.15f, 0.1f);
		btnStyle.SetContentMarginAll(14);
		btnStyle.SetCornerRadiusAll(10);
		btnStyle.SetBorderWidthAll(2);
		btnStyle.BorderColor = new Color(0.8f, 0.3f, 0.2f);
		startBtn.AddThemeStyleboxOverride("normal", btnStyle);

		var hoverStyle = new StyleBoxFlat();
		hoverStyle.BgColor = new Color(0.7f, 0.2f, 0.15f);
		hoverStyle.SetContentMarginAll(14);
		hoverStyle.SetCornerRadiusAll(10);
		hoverStyle.SetBorderWidthAll(2);
		hoverStyle.BorderColor = Colors.Gold;
		startBtn.AddThemeStyleboxOverride("hover", hoverStyle);

		startBtn.AddThemeFontSizeOverride("font_size", 26);
		startBtn.AddThemeColorOverride("font_color", Colors.White);
		mainVBox.AddChild(startBtn);
		startBtn.Pressed += OnStartGamePressed;

		mainVBox.AddChild(new Control { CustomMinimumSize = new Vector2(0, 40) });

		var controlsLabel = new Label();
		controlsLabel.Text = "WASD - 移动    鼠标 - 瞄准    左键 - 射击\n空格 - 闪避    1~7/Q - 切换武器    R - 换弹    ESC - 退出";
		controlsLabel.HorizontalAlignment = HorizontalAlignment.Center;
		controlsLabel.AddThemeFontSizeOverride("font_size", 18);
		controlsLabel.AddThemeColorOverride("font_color", new Color(0.5f, 0.6f, 0.5f));
		mainVBox.AddChild(controlsLabel);
	}

	private void SetupCharSelectScreen()
	{
		_charSelectLayer = new CanvasLayer();
		_charSelectLayer.Layer = 10;
		_charSelectLayer.ProcessMode = ProcessModeEnum.Always;
		_charSelectLayer.Visible = false;
		AddChild(_charSelectLayer);

		_charSelectScreen = new Control();
		_charSelectScreen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_charSelectLayer.AddChild(_charSelectScreen);

		var bg = new ColorRect();
		bg.Color = new Color(0.05f, 0.08f, 0.05f);
		bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_charSelectScreen.AddChild(bg);

		var center = new CenterContainer();
		center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_charSelectScreen.AddChild(center);

		var mainVBox = new VBoxContainer();
		mainVBox.AddThemeConstantOverride("separation", 30);
		center.AddChild(mainVBox);

		var titleLabel = new Label();
		titleLabel.Text = "选择角色";
		titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		titleLabel.AddThemeFontSizeOverride("font_size", 42);
		titleLabel.AddThemeColorOverride("font_color", Colors.Gold);
		mainVBox.AddChild(titleLabel);

		var charHBox = new HBoxContainer();
		charHBox.AddThemeConstantOverride("separation", 30);
		mainVBox.AddChild(charHBox);

		CharacterType[] types = { CharacterType.Soldier, CharacterType.Ranger, CharacterType.Engineer };
		foreach (var charType in types)
		{
			var cardBg = new PanelContainer();
			cardBg.CustomMinimumSize = new Vector2(180, 320);
			var cardStyle = new StyleBoxFlat();
			cardStyle.BgColor = new Color(0.1f, 0.12f, 0.1f, 0.9f);
			cardStyle.SetContentMarginAll(16);
			cardStyle.SetCornerRadiusAll(12);
			cardStyle.SetBorderWidthAll(2);
			cardStyle.BorderColor = CharacterDatabase.GetColor(charType);
			cardBg.AddThemeStyleboxOverride("panel", cardStyle);

			var cardContent = new VBoxContainer();
			cardContent.AddThemeConstantOverride("separation", 8);
			cardBg.AddChild(cardContent);

			var charPreview = new ColorRect();
			charPreview.Size = new Vector2(50, 50);
			charPreview.Color = CharacterDatabase.GetColor(charType);
			var previewCenter = new CenterContainer();
			previewCenter.CustomMinimumSize = new Vector2(50, 50);
			previewCenter.AddChild(charPreview);
			charPreview.Position = Vector2.Zero;
			cardContent.AddChild(previewCenter);

			var nameLabel = new Label();
			nameLabel.Text = CharacterDatabase.GetName(charType);
			nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
			nameLabel.AddThemeFontSizeOverride("font_size", 24);
			nameLabel.AddThemeColorOverride("font_color", CharacterDatabase.GetColor(charType));
			cardContent.AddChild(nameLabel);

			var descLabel = new Label();
			descLabel.Text = CharacterDatabase.GetDesc(charType);
			descLabel.HorizontalAlignment = HorizontalAlignment.Center;
			descLabel.AddThemeFontSizeOverride("font_size", 13);
			descLabel.AddThemeColorOverride("font_color", new Color(0.8f, 0.8f, 0.8f));
			cardContent.AddChild(descLabel);

			var detailLabel = new Label();
			detailLabel.Text = CharacterDatabase.GetDetailedDesc(charType);
			detailLabel.HorizontalAlignment = HorizontalAlignment.Center;
			detailLabel.AddThemeFontSizeOverride("font_size", 12);
			detailLabel.AddThemeColorOverride("font_color", new Color(0.6f, 0.7f, 0.6f));
			cardContent.AddChild(detailLabel);

			var spacer = new Control();
			spacer.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
			cardContent.AddChild(spacer);

			var selectBtn = new Button();
			selectBtn.Text = "选择";
			selectBtn.CustomMinimumSize = new Vector2(120, 40);
			var selStyle = new StyleBoxFlat();
			selStyle.BgColor = new Color(0.2f, 0.5f, 0.2f);
			selStyle.SetContentMarginAll(8);
			selStyle.SetCornerRadiusAll(8);
			selectBtn.AddThemeStyleboxOverride("normal", selStyle);
			selectBtn.AddThemeFontSizeOverride("font_size", 18);
			selectBtn.AddThemeColorOverride("font_color", Colors.White);
			var capturedType = charType;
			selectBtn.Pressed += () => OnCharacterSelected(capturedType);
			cardContent.AddChild(selectBtn);

			charHBox.AddChild(cardBg);
		}

		mainVBox.AddChild(new Control { CustomMinimumSize = new Vector2(0, 10) });

		var backLabel = new Label();
		backLabel.Text = "按 ESC 返回主菜单";
		backLabel.HorizontalAlignment = HorizontalAlignment.Center;
		backLabel.AddThemeFontSizeOverride("font_size", 16);
		backLabel.AddThemeColorOverride("font_color", new Color(0.4f, 0.4f, 0.4f));
		mainVBox.AddChild(backLabel);
	}

	private void SetupMapSelectScreen()
	{
		_mapSelectLayer = new CanvasLayer();
		_mapSelectLayer.Layer = 10;
		_mapSelectLayer.ProcessMode = ProcessModeEnum.Always;
		_mapSelectLayer.Visible = false;
		AddChild(_mapSelectLayer);

		_mapSelectScreen = new Control();
		_mapSelectScreen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_mapSelectLayer.AddChild(_mapSelectScreen);

		var bg = new ColorRect();
		bg.Color = new Color(0.05f, 0.08f, 0.05f);
		bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_mapSelectScreen.AddChild(bg);

		var center = new CenterContainer();
		center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_mapSelectScreen.AddChild(center);

		var mainVBox = new VBoxContainer();
		mainVBox.AddThemeConstantOverride("separation", 30);
		center.AddChild(mainVBox);

		var titleLabel = new Label();
		titleLabel.Text = "选择地图";
		titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		titleLabel.AddThemeFontSizeOverride("font_size", 42);
		titleLabel.AddThemeColorOverride("font_color", Colors.Gold);
		mainVBox.AddChild(titleLabel);

		var mapHBox = new HBoxContainer();
		mapHBox.AddThemeConstantOverride("separation", 30);
		mainVBox.AddChild(mapHBox);

		MapType[] maps = { MapType.Grassland, MapType.City, MapType.Graveyard };
		foreach (var mapType in maps)
		{
			var cardBg = new PanelContainer();
			cardBg.CustomMinimumSize = new Vector2(200, 340);
			var cardStyle = new StyleBoxFlat();
			cardStyle.BgColor = new Color(0.1f, 0.12f, 0.1f, 0.9f);
			cardStyle.SetContentMarginAll(16);
			cardStyle.SetCornerRadiusAll(12);
			cardStyle.SetBorderWidthAll(2);
			cardStyle.BorderColor = MapDatabase.GetCardColor(mapType);
			cardBg.AddThemeStyleboxOverride("panel", cardStyle);

			var cardContent = new VBoxContainer();
			cardContent.AddThemeConstantOverride("separation", 8);
			cardBg.AddChild(cardContent);

			var previewBox = new PanelContainer();
			previewBox.CustomMinimumSize = new Vector2(160, 100);
			var previewStyle = new StyleBoxFlat();
			previewStyle.BgColor = MapDatabase.GetPreviewColor1(mapType);
			previewStyle.SetContentMarginAll(0);
			previewStyle.SetCornerRadiusAll(8);
			previewBox.AddThemeStyleboxOverride("panel", previewStyle);

			var previewInner = new VBoxContainer();
			previewInner.AddThemeConstantOverride("separation", 2);
			previewBox.AddChild(previewInner);

			var ground = new ColorRect();
			ground.CustomMinimumSize = new Vector2(140, 40);
			ground.Color = MapDatabase.GetPreviewColor2(mapType);
			var groundCenter = new CenterContainer();
			groundCenter.CustomMinimumSize = new Vector2(140, 40);
			groundCenter.AddChild(ground);
			ground.Position = Vector2.Zero;
			previewInner.AddChild(groundCenter);

			var mapIcon = new Label();
			mapIcon.Text = mapType switch
			{
				MapType.Grassland => "🌿",
				MapType.City => "🏗️",
				MapType.Graveyard => "⚰️",
				_ => ""
			};
			mapIcon.HorizontalAlignment = HorizontalAlignment.Center;
			mapIcon.AddThemeFontSizeOverride("font_size", 28);
			previewInner.AddChild(mapIcon);

			cardContent.AddChild(previewBox);

			var nameLabel = new Label();
			nameLabel.Text = MapDatabase.GetName(mapType);
			nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
			nameLabel.AddThemeFontSizeOverride("font_size", 24);
			nameLabel.AddThemeColorOverride("font_color", MapDatabase.GetCardColor(mapType));
			cardContent.AddChild(nameLabel);

			var descLabel = new Label();
			descLabel.Text = MapDatabase.GetDesc(mapType);
			descLabel.HorizontalAlignment = HorizontalAlignment.Center;
			descLabel.AddThemeFontSizeOverride("font_size", 13);
			descLabel.AddThemeColorOverride("font_color", new Color(0.8f, 0.8f, 0.8f));
			cardContent.AddChild(descLabel);

			var spacer = new Control();
			spacer.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
			cardContent.AddChild(spacer);

			var selectBtn = new Button();
			selectBtn.Text = "选择";
			selectBtn.CustomMinimumSize = new Vector2(120, 40);
			var selStyle = new StyleBoxFlat();
			selStyle.BgColor = MapDatabase.GetCardColor(mapType) with { A = 0.6f };
			selStyle.SetContentMarginAll(8);
			selStyle.SetCornerRadiusAll(8);
			selectBtn.AddThemeStyleboxOverride("normal", selStyle);
			selectBtn.AddThemeFontSizeOverride("font_size", 18);
			selectBtn.AddThemeColorOverride("font_color", Colors.White);
			var capturedMap = mapType;
			selectBtn.Pressed += () => OnMapSelected(capturedMap);
			cardContent.AddChild(selectBtn);

			mapHBox.AddChild(cardBg);
		}

		mainVBox.AddChild(new Control { CustomMinimumSize = new Vector2(0, 10) });

		var backLabel = new Label();
		backLabel.Text = "按 ESC 返回角色选择";
		backLabel.HorizontalAlignment = HorizontalAlignment.Center;
		backLabel.AddThemeFontSizeOverride("font_size", 16);
		backLabel.AddThemeColorOverride("font_color", new Color(0.4f, 0.4f, 0.4f));
		mainVBox.AddChild(backLabel);
	}

	private void SetupGameOverScreen()
	{
		_gameOverLayer = new CanvasLayer();
		_gameOverLayer.Layer = 10;
		_gameOverLayer.ProcessMode = ProcessModeEnum.Always;
		_gameOverLayer.Visible = false;
		AddChild(_gameOverLayer);

		_gameOverScreen = new Control();
		_gameOverScreen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_gameOverLayer.AddChild(_gameOverScreen);

		var bg = new ColorRect();
		bg.Color = new Color(0, 0, 0, 0.75f);
		bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_gameOverScreen.AddChild(bg);

		var center = new CenterContainer();
		center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_gameOverScreen.AddChild(center);

		var mainVBox = new VBoxContainer();
		mainVBox.AddThemeConstantOverride("separation", 20);
		center.AddChild(mainVBox);

		var titleLabel = new Label();
		titleLabel.Text = "游戏结束";
		titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		titleLabel.AddThemeFontSizeOverride("font_size", 52);
		titleLabel.AddThemeColorOverride("font_color", Colors.Red);
		mainVBox.AddChild(titleLabel);

		var scoreLabel = new Label();
		scoreLabel.Name = "ScoreLabel";
		scoreLabel.Text = "最终分数: 0";
		scoreLabel.HorizontalAlignment = HorizontalAlignment.Center;
		scoreLabel.AddThemeFontSizeOverride("font_size", 28);
		scoreLabel.AddThemeColorOverride("font_color", Colors.Gold);
		mainVBox.AddChild(scoreLabel);
		_gameOverScoreLabel = scoreLabel;

		var waveLabel = new Label();
		waveLabel.Name = "WaveLabel";
		waveLabel.Text = "存活波次: 0";
		waveLabel.HorizontalAlignment = HorizontalAlignment.Center;
		waveLabel.AddThemeFontSizeOverride("font_size", 24);
		waveLabel.AddThemeColorOverride("font_color", Colors.White);
		mainVBox.AddChild(waveLabel);
		_gameOverWaveLabel = waveLabel;

		mainVBox.AddChild(new Control { CustomMinimumSize = new Vector2(0, 20) });

		var restartBtn = new Button();
		restartBtn.Text = "重新开始";
		restartBtn.CustomMinimumSize = new Vector2(240, 55);
		var btnStyle = new StyleBoxFlat();
		btnStyle.BgColor = new Color(0.2f, 0.4f, 0.2f);
		btnStyle.SetContentMarginAll(12);
		btnStyle.SetCornerRadiusAll(10);
		restartBtn.AddThemeStyleboxOverride("normal", btnStyle);
		restartBtn.AddThemeFontSizeOverride("font_size", 22);
		restartBtn.AddThemeColorOverride("font_color", Colors.White);
		mainVBox.AddChild(restartBtn);
		restartBtn.Pressed += RestartGame;

		var menuBtn = new Button();
		menuBtn.Text = "返回主菜单";
		menuBtn.CustomMinimumSize = new Vector2(240, 55);
		var menuBtnStyle = new StyleBoxFlat();
		menuBtnStyle.BgColor = new Color(0.3f, 0.3f, 0.3f);
		menuBtnStyle.SetContentMarginAll(12);
		menuBtnStyle.SetCornerRadiusAll(10);
		menuBtn.AddThemeStyleboxOverride("normal", menuBtnStyle);
		menuBtn.AddThemeFontSizeOverride("font_size", 22);
		menuBtn.AddThemeColorOverride("font_color", Colors.White);
		mainVBox.AddChild(menuBtn);
		menuBtn.Pressed += ShowMenu;
	}

	private void ShowMenu()
	{
		_state = GameState.Menu;
		_menuLayer.Visible = true;
		_charSelectLayer.Visible = false;
		_mapSelectLayer.Visible = false;
		_gameOverLayer.Visible = false;
		_gameWorld.Visible = false;
		_uiLayer.Visible = false;

		if (_hasActiveGame)
			GetTree().Paused = true;

		UpdateContinueButton();
	}

	private void UpdateContinueButton()
	{
		_continueBtn.Visible = _hasActiveGame || HasSaveData();
	}

	private void ShowCharSelect()
	{
		_hasActiveGame = false;
		DeleteSaveData();
		GetTree().Paused = false;

		_state = GameState.CharacterSelect;
		_menuLayer.Visible = false;
		_charSelectLayer.Visible = true;
		_mapSelectLayer.Visible = false;
		_gameOverLayer.Visible = false;
		_gameWorld.Visible = false;
		_uiLayer.Visible = false;
	}

	private void OnCharacterSelected(CharacterType type)
	{
		_selectedCharacter = type;
		ShowMapSelect();
	}

	private void ShowMapSelect()
	{
		_state = GameState.MapSelect;
		_menuLayer.Visible = false;
		_charSelectLayer.Visible = false;
		_mapSelectLayer.Visible = true;
		_gameOverLayer.Visible = false;
		_gameWorld.Visible = false;
		_uiLayer.Visible = false;
	}

	private void OnMapSelected(MapType map)
	{
		_selectedMap = map;
		StartGame();
	}

	private void StartGame()
	{
		_state = GameState.Playing;
		_hasActiveGame = true;
		_menuLayer.Visible = false;
		_charSelectLayer.Visible = false;
		_mapSelectLayer.Visible = false;
		_gameOverLayer.Visible = false;
		_gameWorld.Visible = true;
		_uiLayer.Visible = true;
		GetTree().Paused = false;

		ResetGame();

		_waveManager.StartNextWave();
	}

	private void ResetGame()
	{
		ClearChildren(_zombieContainer);
		ClearChildren(_projectileContainer);
		ClearChildren(_pickupContainer);
		ClearChildren(_expOrbContainer);

		ApplyMapTheme();

		_player.Position = Vector2.Zero;
		_player.MaxHp = CharacterDatabase.GetMaxHp(_selectedCharacter);
		_player.CurrentHp = _player.MaxHp;
		_player.MoveSpeed = CharacterDatabase.GetMoveSpeed(_selectedCharacter);
		_player.SetCharacterColor(CharacterDatabase.GetColor(_selectedCharacter));
		_player.SetCharacterType(_selectedCharacter);
		_player.ResetHealTimer();
		_player.ResetLevel();

		var mapSize = MapDatabase.GetMapSize(_selectedMap);
		_waveManager.Setup(_player, _zombieContainer, Vector2.Zero, new Vector2(1920, 1080));
		_waveManager.SetSpawnRateMultiplier(MapDatabase.GetSpawnRateMultiplier(_selectedMap));
		_waveManager.Reset();
		_gameUI.Reset();
		_gameUI.BindPlayer(_player);
	}

	private void ApplyMapTheme()
	{
		_background.Color = MapDatabase.GetBgColor(_selectedMap);
		var mapSize = MapDatabase.GetMapSize(_selectedMap);
		_background.Size = mapSize;
		_background.Position = -mapSize / 2f;
		DrawGrid(_selectedMap);
		GenerateDecorations(_selectedMap);
	}

	private void GenerateDecorations(MapType mapType)
	{
		foreach (var child in _decorationContainer.GetChildren())
			child.QueueFree();

		var mapSize = MapDatabase.GetMapSize(_selectedMap);
		float halfW = mapSize.X / 2f;
		float halfH = mapSize.Y / 2f;

		if (mapType == MapType.City)
		{
			for (int i = 0; i < 25; i++)
			{
				float x = (float)GD.RandRange(-halfW + 100, halfW - 100);
				float y = (float)GD.RandRange(-halfH + 100, halfH - 100);
				if (Mathf.Abs(x) < 200 && Mathf.Abs(y) < 200) continue;

				float w = (float)GD.RandRange(40, 100);
				float h = (float)GD.RandRange(40, 100);
				var building = new ColorRect();
				building.Size = new Vector2(w, h);
				building.Position = new Vector2(x - w / 2, y - h / 2);
				float shade = (float)GD.RandRange(0.14f, 0.2f);
				building.Color = new Color(shade, shade, shade + 0.02f, 0.7f);
				_decorationContainer.AddChild(building);

				var border = new ColorRect();
				border.Size = new Vector2(w + 2, h + 2);
				border.Position = new Vector2(x - w / 2 - 1, y - h / 2 - 1);
				border.Color = new Color(0.25f, 0.25f, 0.27f, 0.5f);
				border.ZIndex = -4;
				_decorationContainer.AddChild(border);
			}
		}
		else if (mapType == MapType.Graveyard)
		{
			for (int i = 0; i < 40; i++)
			{
				float x = (float)GD.RandRange(-halfW + 80, halfW - 80);
				float y = (float)GD.RandRange(-halfH + 80, halfH - 80);
				if (Mathf.Abs(x) < 150 && Mathf.Abs(y) < 150) continue;

				var stone = new ColorRect();
				stone.Size = new Vector2(8, 14);
				stone.Position = new Vector2(x - 4, y - 7);
				stone.Color = new Color(0.3f, 0.28f, 0.35f, 0.6f);
				_decorationContainer.AddChild(stone);

				var stoneTop = new ColorRect();
				stoneTop.Size = new Vector2(12, 4);
				stoneTop.Position = new Vector2(x - 6, y - 9);
				stoneTop.Color = new Color(0.35f, 0.33f, 0.4f, 0.6f);
				_decorationContainer.AddChild(stoneTop);
			}

			for (int i = 0; i < 8; i++)
			{
				float x = (float)GD.RandRange(-halfW + 200, halfW - 200);
				float y = (float)GD.RandRange(-halfH + 200, halfH - 200);
				if (Mathf.Abs(x) < 250 && Mathf.Abs(y) < 250) continue;

				var tree = new ColorRect();
				tree.Size = new Vector2(6, 30);
				tree.Position = new Vector2(x - 3, y - 15);
				tree.Color = new Color(0.2f, 0.12f, 0.15f, 0.5f);
				_decorationContainer.AddChild(tree);

				var canopy = new ColorRect();
				canopy.Size = new Vector2(24, 20);
				canopy.Position = new Vector2(x - 12, y - 30);
				canopy.Color = new Color(0.1f, 0.08f, 0.18f, 0.4f);
				_decorationContainer.AddChild(canopy);
			}
		}
		else
		{
			for (int i = 0; i < 15; i++)
			{
				float x = (float)GD.RandRange(-halfW + 100, halfW - 100);
				float y = (float)GD.RandRange(-halfH + 100, halfH - 100);
				if (Mathf.Abs(x) < 200 && Mathf.Abs(y) < 200) continue;

				var bush = new ColorRect();
				float size = (float)GD.RandRange(8, 16);
				bush.Size = new Vector2(size, size * 0.7f);
				bush.Position = new Vector2(x - size / 2, y - size * 0.35f);
				float g = (float)GD.RandRange(0.15f, 0.25f);
				bush.Color = new Color(g * 0.5f, g, g * 0.3f, 0.5f);
				_decorationContainer.AddChild(bush);
			}
		}
	}

	private void ClearChildren(Node node)
	{
		foreach (var child in node.GetChildren())
		{
			if (child is Node n)
				n.QueueFree();
		}
	}

	private void OnPlayerDied()
	{
		_state = GameState.GameOver;
		_hasActiveGame = false;
		DeleteSaveData();
		GetTree().Paused = false;
		_gameOverLayer.Visible = true;

		if (_gameOverScoreLabel != null && IsInstanceValid(_gameOverScoreLabel))
			_gameOverScoreLabel.Text = $"最终分数: {_gameUI.GetScore()}";

		if (_gameOverWaveLabel != null && IsInstanceValid(_gameOverWaveLabel))
			_gameOverWaveLabel.Text = $"存活波次: {_waveManager.CurrentWave}";
	}

	private void OnWaveStarted(int waveNumber)
	{
		_gameUI.UpdateWave(waveNumber);
		_gameUI.ShowMessage($"第 {waveNumber} 波!", 1.5f);
	}

	private void OnWaveCompleted(int waveNumber)
	{
		_gameUI.ShowMessage($"第 {waveNumber} 波 完成!", 2.0f);
	}

	private void OnZombiesRemainingChanged(int remaining)
	{
		_gameUI.UpdateZombiesRemaining(remaining);
	}

	private void OnZombieSpawned(Zombie zombie)
	{
		zombie.Died += OnZombieKilled;
	}

	private void OnZombieKilled(Zombie zombie)
	{
		_gameUI.AddScore(zombie.ExpReward);

		SpawnExpOrb(zombie.GlobalPosition, zombie.ExpReward);

		if (GD.Randf() < _pickupChance)
		{
			Vector2 pos = zombie.GlobalPosition;
			CallDeferred(MethodName.SpawnPickup, pos);
		}
	}

	private void SpawnExpOrb(Vector2 position, int expAmount)
	{
		var orb = new ExpOrb();
		orb.Setup(expAmount);
		orb.SetPlayer(_player);
		orb.GlobalPosition = position + new Vector2((float)GD.RandRange(-15, 15), (float)GD.RandRange(-15, 15));
		_expOrbContainer.AddChild(orb);
	}

	private void SpawnPickup(Vector2 position)
	{
		float roll = (float)GD.RandRange(0.0, 1.0);
		var pickup = new PickupItem();

		if (_player.GetCharacterType() == CharacterType.Ranger)
		{
			int arrowAmount = 10;
			pickup.Setup(PickupType.Ammo, arrowAmount, WeaponType.CompositeBow);
		}
		else if (roll < 0.6f)
		{
			int ammoAmount = _player.GetCurrentWeaponMagazineSize() * 2;
			pickup.Setup(PickupType.Ammo, ammoAmount);
		}
		else
		{
			var availableWeapons = new List<WeaponType>();
			foreach (WeaponType type in WeaponDatabase.GetAllTypes())
			{
				if (type != WeaponType.Pistol && type != WeaponType.CompositeBow && type != WeaponType.Turret && type != WeaponType.Knife && !_player.HasWeapon(type))
				{
					availableWeapons.Add(type);
				}
			}

			if (availableWeapons.Count > 0)
			{
				int idx = (int)GD.RandRange(0, availableWeapons.Count - 1);
				pickup.Setup(PickupType.Weapon, 0, availableWeapons[idx]);
			}
			else
			{
				int ammoAmount = _player.GetCurrentWeaponMagazineSize() * 2;
				pickup.Setup(PickupType.Ammo, ammoAmount);
			}
		}

		pickup.GlobalPosition = position;
		_pickupContainer.AddChild(pickup);
	}

	private void RestartGame()
	{
		_gameOverLayer.Visible = false;
		StartGame();
	}

	private void OnContinuePressed()
	{
		if (_hasActiveGame)
		{
			ResumeGame();
		}
		else
		{
			ContinueGame();
		}
	}

	private void ResumeGame()
	{
		_state = GameState.Playing;
		_menuLayer.Visible = false;
		_charSelectLayer.Visible = false;
		_gameOverLayer.Visible = false;
		_gameWorld.Visible = true;
		_uiLayer.Visible = true;
		GetTree().Paused = false;
	}

	private void ContinueGame()
	{
		var saveData = LoadSaveData();
		if (saveData == null) return;

		_selectedCharacter = (CharacterType)(int)(long)saveData["character_type"];

		_state = GameState.Playing;
		_hasActiveGame = true;
		_menuLayer.Visible = false;
		_charSelectLayer.Visible = false;
		_gameOverLayer.Visible = false;
		_gameWorld.Visible = true;
		_uiLayer.Visible = true;
		GetTree().Paused = false;

		ResetGame();

		_player.CurrentHp = (int)(long)saveData["player_hp"];
		_player.MaxHp = (int)(long)saveData["player_max_hp"];
		_player.GlobalPosition = new Vector2((float)saveData["player_pos_x"], (float)saveData["player_pos_y"]);

		var weaponsArray = (Godot.Collections.Array)saveData["weapons"];
		var weaponTypes = new List<WeaponType>();
		foreach (var w in weaponsArray)
			weaponTypes.Add((WeaponType)(int)(long)w);

		var ammoDict = (Godot.Collections.Dictionary)saveData["ammo"];
		var ammo = new Dictionary<WeaponType, int>();
		foreach (var kv in ammoDict)
			ammo[(WeaponType)int.Parse(kv.Key.ToString())] = (int)(long)kv.Value;

		var magazineDict = (Godot.Collections.Dictionary)saveData["magazine"];
		var magazine = new Dictionary<WeaponType, int>();
		foreach (var kv in magazineDict)
			magazine[(WeaponType)int.Parse(kv.Key.ToString())] = (int)(long)kv.Value;

		_player.LoadWeaponState(weaponTypes, ammo, magazine, (WeaponType)(int)(long)saveData["current_weapon"]);

		int savedWave = (int)(long)saveData["wave"];
		_waveManager.SetWave(savedWave - 1);
		_waveManager.StartNextWave();

		int savedScore = (int)(long)saveData["score"];
		_gameUI.AddScore(savedScore);

		_gameUI.BindPlayer(_player);
		_gameUI.UpdateHealthUI(_player.CurrentHp, _player.MaxHp);
	}

	private void SaveGame()
	{
		var saveData = new Godot.Collections.Dictionary
		{
			{ "wave", _waveManager.CurrentWave },
			{ "score", _gameUI.GetScore() },
			{ "character_type", (int)_selectedCharacter },
			{ "player_hp", _player.CurrentHp },
			{ "player_max_hp", _player.MaxHp },
			{ "player_pos_x", _player.GlobalPosition.X },
			{ "player_pos_y", _player.GlobalPosition.Y },
			{ "current_weapon", (int)_player.GetCurrentWeaponType() },
		};

		var weaponsArray = new Godot.Collections.Array();
		foreach (var w in _player.GetOwnedWeaponTypes())
			weaponsArray.Add((int)w);
		saveData["weapons"] = weaponsArray;

		var ammoDict = new Godot.Collections.Dictionary();
		foreach (var kv in _player.GetAmmoState())
			ammoDict[((int)kv.Key).ToString()] = kv.Value;
		saveData["ammo"] = ammoDict;

		var magazineDict = new Godot.Collections.Dictionary();
		foreach (var kv in _player.GetMagazineState())
			magazineDict[((int)kv.Key).ToString()] = kv.Value;
		saveData["magazine"] = magazineDict;

		string json = Json.Stringify(saveData, "\t");
		var file = FileAccess.Open("user://save_game.json", FileAccess.ModeFlags.Write);
		if (file != null)
		{
			file.StoreString(json);
			file.Close();
		}
	}

	private bool HasSaveData()
	{
		return FileAccess.FileExists("user://save_game.json");
	}

	private void DeleteSaveData()
	{
		if (HasSaveData())
		{
			DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath("user://save_game.json"));
		}
	}

	private Godot.Collections.Dictionary LoadSaveData()
	{
		if (!HasSaveData()) return null;

		var file = FileAccess.Open("user://save_game.json", FileAccess.ModeFlags.Read);
		if (file == null) return null;

		string json = file.GetAsText();
		file.Close();

		var result = Json.ParseString(json);
		if (result.VariantType == Variant.Type.Nil) return null;

		return (Godot.Collections.Dictionary)result;
	}

	private void SetupUpgradeScreen()
	{
		_upgradeLayer = new CanvasLayer();
		_upgradeLayer.Layer = 10;
		_upgradeLayer.ProcessMode = ProcessModeEnum.Always;
		_upgradeLayer.Visible = false;
		AddChild(_upgradeLayer);

		_upgradeScreen = new Control();
		_upgradeScreen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_upgradeScreen.ProcessMode = ProcessModeEnum.Always;
		_upgradeLayer.AddChild(_upgradeScreen);
	}

	private void OnPlayerLevelUp(int level)
	{
		GetTree().Paused = true;
		CallDeferred(MethodName.ShowUpgradeScreen, level);
	}

	private void ShowUpgradeScreen(int level)
	{
		_upgradeLayer.Visible = true;

		foreach (var child in _upgradeScreen.GetChildren())
		{
			if (child is Node n)
				n.QueueFree();
		}

		var bg = new ColorRect();
		bg.Color = new Color(0, 0, 0, 0.7f);
		bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_upgradeScreen.AddChild(bg);

		var center = new CenterContainer();
		center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_upgradeScreen.AddChild(center);

		var mainVBox = new VBoxContainer();
		mainVBox.AddThemeConstantOverride("separation", 20);
		center.AddChild(mainVBox);

		var charType = _player.GetCharacterType();
		string charName = CharacterDatabase.GetName(charType);

		var titleLabel = new Label();
		titleLabel.Text = $"升级! Lv.{level}";
		titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		titleLabel.AddThemeFontSizeOverride("font_size", 42);
		titleLabel.AddThemeColorOverride("font_color", Colors.Gold);
		mainVBox.AddChild(titleLabel);

		var descLabel = new Label();
		descLabel.Text = $"选择一项{charName}专属强化";
		descLabel.HorizontalAlignment = HorizontalAlignment.Center;
		descLabel.AddThemeFontSizeOverride("font_size", 20);
		descLabel.AddThemeColorOverride("font_color", new Color(0.8f, 0.8f, 0.8f));
		mainVBox.AddChild(descLabel);

		mainVBox.AddChild(new Control { CustomMinimumSize = new Vector2(0, 10) });

		string[] upgradeNames;
		string[] upgradeDescs;
		Color[] upgradeColors;

		switch (charType)
		{
			case CharacterType.Soldier:
				upgradeNames = new[] { "弹夹扩容", "伤害提升", "射速提升" };
				upgradeDescs = new[]
				{
					$"手枪弹夹容量 +10\n(当前加成: +{_player.GetPistolMagBonus()})",
					$"手枪伤害 +10%\n(当前加成: +{_player.GetPistolDamageBonus():P0})",
					$"手枪射速 +10%\n(当前加成: +{_player.GetPistolFireRateBonus():P0})"
				};
				upgradeColors = new[]
				{
					new Color(0.2f, 0.5f, 0.8f),
					new Color(0.8f, 0.2f, 0.2f),
					new Color(0.2f, 0.8f, 0.3f)
				};
				break;

			case CharacterType.Ranger:
				upgradeNames = new[] { "穿透箭矢", "击退增强", "射速提升" };
				upgradeDescs = new[]
				{
					$"箭矢可穿透敌人\n(当前: {(_player.GetBowPiercing() ? "已激活" : "未激活")})",
					$"复合弓击退力 +80\n(当前加成: +{_player.GetBowKnockbackBonus():F0})",
					$"复合弓射速 +10%\n(当前加成: +{_player.GetBowFireRateBonus():P0})"
				};
				upgradeColors = new[]
				{
					new Color(0.4f, 1f, 0.6f),
					new Color(1f, 0.5f, 0.2f),
					new Color(0.2f, 0.8f, 0.3f)
				};
				break;

			case CharacterType.Engineer:
				upgradeNames = new[] { "护盾炮台", "火力强化", "自我修复" };
				upgradeDescs = new[]
				{
					$"炮台获得1层护盾\n可抵挡一次攻击\n(当前护盾层数: {_player.GetTurretShieldBonus()})",
					$"炮台伤害 +5\n(当前加成: +{_player.GetTurretDamageBonus()})",
					$"炮台每秒恢复1点HP\n(当前回复: {_player.GetTurretHpRegenBonus():F0}/秒)"
				};
				upgradeColors = new[]
				{
					new Color(0.3f, 0.6f, 1f),
					new Color(1f, 0.3f, 0.1f),
					new Color(0.2f, 0.9f, 0.4f)
				};
				break;

			default:
				upgradeNames = new[] { "弹夹扩容", "伤害提升", "射速提升" };
				upgradeDescs = new[]
				{
					"手枪弹夹容量 +10",
					"手枪伤害 +10%",
					"手枪射速 +10%"
				};
				upgradeColors = new[]
				{
					new Color(0.2f, 0.5f, 0.8f),
					new Color(0.8f, 0.2f, 0.2f),
					new Color(0.2f, 0.8f, 0.3f)
				};
				break;
		}

		var upgradeHBox = new HBoxContainer();
		upgradeHBox.AddThemeConstantOverride("separation", 25);
		mainVBox.AddChild(upgradeHBox);

		for (int i = 0; i < 3; i++)
		{
			int capturedIndex = i;

			var card = new PanelContainer();
			card.CustomMinimumSize = new Vector2(180, 280);
			var cardStyle = new StyleBoxFlat();
			cardStyle.BgColor = new Color(0.1f, 0.12f, 0.1f, 0.95f);
			cardStyle.SetContentMarginAll(16);
			cardStyle.SetCornerRadiusAll(12);
			cardStyle.SetBorderWidthAll(2);
			cardStyle.BorderColor = upgradeColors[i];
			card.AddThemeStyleboxOverride("panel", cardStyle);

			var cardContent = new VBoxContainer();
			cardContent.AddThemeConstantOverride("separation", 8);
			card.AddChild(cardContent);

			var iconRect = new ColorRect();
			iconRect.CustomMinimumSize = new Vector2(50, 50);
			iconRect.Color = upgradeColors[i];
			var iconCenter = new CenterContainer();
			iconCenter.CustomMinimumSize = new Vector2(50, 50);
			iconCenter.AddChild(iconRect);
			iconRect.Position = Vector2.Zero;
			cardContent.AddChild(iconCenter);

			var nameLabel = new Label();
			nameLabel.Text = upgradeNames[i];
			nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
			nameLabel.AddThemeFontSizeOverride("font_size", 20);
			nameLabel.AddThemeColorOverride("font_color", Colors.White);
			cardContent.AddChild(nameLabel);

			var descL = new Label();
			descL.Text = upgradeDescs[i];
			descL.HorizontalAlignment = HorizontalAlignment.Center;
			descL.AddThemeFontSizeOverride("font_size", 14);
			descL.AddThemeColorOverride("font_color", new Color(0.7f, 0.7f, 0.7f));
			cardContent.AddChild(descL);

			var spacer = new Control();
			spacer.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
			cardContent.AddChild(spacer);

			var selectBtn = new Button();
			selectBtn.Text = "选择";
			selectBtn.CustomMinimumSize = new Vector2(120, 40);
			var selStyle = new StyleBoxFlat();
			selStyle.BgColor = upgradeColors[i];
			selStyle.SetContentMarginAll(8);
			selStyle.SetCornerRadiusAll(8);
			selectBtn.AddThemeStyleboxOverride("normal", selStyle);
			selectBtn.AddThemeFontSizeOverride("font_size", 18);
			selectBtn.AddThemeColorOverride("font_color", Colors.White);
			selectBtn.Pressed += () => OnUpgradeSelected(capturedIndex);
			cardContent.AddChild(selectBtn);

			upgradeHBox.AddChild(card);
		}
	}

	private void OnUpgradeSelected(int upgradeIndex)
	{
		_player.ApplyUpgrade(upgradeIndex);
		_upgradeLayer.Visible = false;
		GetTree().Paused = false;
	}

	private void SetupConfirmScreen()
	{
		_confirmLayer = new CanvasLayer();
		_confirmLayer.Layer = 15;
		_confirmLayer.ProcessMode = ProcessModeEnum.Always;
		_confirmLayer.Visible = false;
		AddChild(_confirmLayer);

		_confirmScreen = new Control();
		_confirmScreen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_confirmScreen.ProcessMode = ProcessModeEnum.Always;
		_confirmLayer.AddChild(_confirmScreen);

		var bg = new ColorRect();
		bg.Color = new Color(0, 0, 0, 0.7f);
		bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_confirmScreen.AddChild(bg);

		var center = new CenterContainer();
		center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		_confirmScreen.AddChild(center);

		var dialogPanel = new PanelContainer();
		var dialogStyle = new StyleBoxFlat();
		dialogStyle.BgColor = new Color(0.12f, 0.14f, 0.12f, 0.98f);
		dialogStyle.SetContentMarginAll(24);
		dialogStyle.SetCornerRadiusAll(12);
		dialogStyle.SetBorderWidthAll(2);
		dialogStyle.BorderColor = new Color(0.8f, 0.6f, 0.2f);
		dialogPanel.AddThemeStyleboxOverride("panel", dialogStyle);
		center.AddChild(dialogPanel);

		var vBox = new VBoxContainer();
		vBox.AddThemeConstantOverride("separation", 16);
		dialogPanel.AddChild(vBox);

		var titleLabel = new Label();
		titleLabel.Text = "提示";
		titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
		titleLabel.AddThemeFontSizeOverride("font_size", 24);
		titleLabel.AddThemeColorOverride("font_color", Colors.Gold);
		vBox.AddChild(titleLabel);

		var msgLabel = new Label();
		msgLabel.Text = "检测到已有游戏进度，开始新游戏将清除当前进度。\n是否确定？";
		msgLabel.HorizontalAlignment = HorizontalAlignment.Center;
		msgLabel.AddThemeFontSizeOverride("font_size", 18);
		msgLabel.AddThemeColorOverride("font_color", Colors.White);
		vBox.AddChild(msgLabel);

		var btnRow = new HBoxContainer();
		btnRow.AddThemeConstantOverride("separation", 20);
		btnRow.Alignment = BoxContainer.AlignmentMode.Center;
		vBox.AddChild(btnRow);

		var confirmBtn = new Button();
		confirmBtn.Text = "确定";
		confirmBtn.CustomMinimumSize = new Vector2(120, 40);
		var confirmStyle = new StyleBoxFlat();
		confirmStyle.BgColor = new Color(0.6f, 0.2f, 0.1f);
		confirmStyle.SetContentMarginAll(8);
		confirmStyle.SetCornerRadiusAll(8);
		confirmBtn.AddThemeStyleboxOverride("normal", confirmStyle);
		confirmBtn.AddThemeFontSizeOverride("font_size", 18);
		confirmBtn.AddThemeColorOverride("font_color", Colors.White);
		confirmBtn.Pressed += OnConfirmNewGame;
		btnRow.AddChild(confirmBtn);

		var cancelBtn = new Button();
		cancelBtn.Text = "取消";
		cancelBtn.CustomMinimumSize = new Vector2(120, 40);
		var cancelStyle = new StyleBoxFlat();
		cancelStyle.BgColor = new Color(0.3f, 0.3f, 0.3f);
		cancelStyle.SetContentMarginAll(8);
		cancelStyle.SetCornerRadiusAll(8);
		cancelBtn.AddThemeStyleboxOverride("normal", cancelStyle);
		cancelBtn.AddThemeFontSizeOverride("font_size", 18);
		cancelBtn.AddThemeColorOverride("font_color", Colors.White);
		cancelBtn.Pressed += OnCancelNewGame;
		btnRow.AddChild(cancelBtn);
	}

	private void OnStartGamePressed()
	{
		if (_hasActiveGame || HasSaveData())
		{
			_confirmLayer.Visible = true;
		}
		else
		{
			ShowCharSelect();
		}
	}

	private void OnConfirmNewGame()
	{
		_confirmLayer.Visible = false;
		_hasActiveGame = false;
		DeleteSaveData();
		ShowCharSelect();
	}

	private void OnCancelNewGame()
	{
		_confirmLayer.Visible = false;
	}
}
