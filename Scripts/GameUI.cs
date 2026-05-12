using Godot;

public partial class GameUI : Control
{
	private Player _player;

	private ProgressBar _healthBar;
	private Label _healthLabel;
	private Label _waveLabel;
	private Label _zombiesLabel;
	private Label _messageLabel;
	private Label _scoreLabel;
	private ProgressBar _expBar;
	private Label _levelLabel;

	private int _score = 0;

	public override void _Ready()
	{
		AnchorLeft = 0;
		AnchorRight = 1;
		AnchorTop = 0;
		AnchorBottom = 1;
		OffsetLeft = 0;
		OffsetRight = 0;
		OffsetTop = 0;
		OffsetBottom = 0;
		MouseFilter = MouseFilterEnum.Ignore;

		SetupUI();
	}

	private void SetupUI()
	{
		SetupPlayerInfoPanel();
		SetupWaveInfoPanel();
		SetupTipsArea();
		SetupMessageLabel();
	}

	private void SetupPlayerInfoPanel()
	{
		var infoVBox = new VBoxContainer();
		infoVBox.Position = new Vector2(10, 10);
		infoVBox.AddThemeConstantOverride("separation", 6);
		AddChild(infoVBox);

		var healthRow = new HBoxContainer();
		healthRow.AddThemeConstantOverride("separation", 8);
		infoVBox.AddChild(healthRow);

		_healthLabel = new Label();
		_healthLabel.Text = "HP: 100/100";
		_healthLabel.AddThemeFontSizeOverride("font_size", 16);
		_healthLabel.AddThemeColorOverride("font_color", Colors.White);
		_healthLabel.VerticalAlignment = VerticalAlignment.Center;
		healthRow.AddChild(_healthLabel);

		_healthBar = new ProgressBar();
		_healthBar.CustomMinimumSize = new Vector2(160, 14);
		_healthBar.MaxValue = 100;
		_healthBar.Value = 100;
		_healthBar.ShowPercentage = false;

		var bgStyle = new StyleBoxFlat();
		bgStyle.BgColor = new Color(0.3f, 0.1f, 0.1f);
		bgStyle.SetCornerRadiusAll(3);
		_healthBar.AddThemeStyleboxOverride("background", bgStyle);

		var fillStyle = new StyleBoxFlat();
		fillStyle.BgColor = Colors.Green;
		fillStyle.SetCornerRadiusAll(3);
		_healthBar.AddThemeStyleboxOverride("fill", fillStyle);

		healthRow.AddChild(_healthBar);

		var expRow = new HBoxContainer();
		expRow.AddThemeConstantOverride("separation", 8);
		infoVBox.AddChild(expRow);

		_levelLabel = new Label();
		_levelLabel.Text = "Lv.1";
		_levelLabel.AddThemeFontSizeOverride("font_size", 14);
		_levelLabel.AddThemeColorOverride("font_color", new Color(0.8f, 0.5f, 1f));
		_levelLabel.VerticalAlignment = VerticalAlignment.Center;
		_levelLabel.CustomMinimumSize = new Vector2(40, 0);
		expRow.AddChild(_levelLabel);

		_expBar = new ProgressBar();
		_expBar.CustomMinimumSize = new Vector2(160, 10);
		_expBar.MaxValue = 50;
		_expBar.Value = 0;
		_expBar.ShowPercentage = false;

		var expBgStyle = new StyleBoxFlat();
		expBgStyle.BgColor = new Color(0.2f, 0.1f, 0.3f);
		expBgStyle.SetCornerRadiusAll(3);
		_expBar.AddThemeStyleboxOverride("background", expBgStyle);

		var expFillStyle = new StyleBoxFlat();
		expFillStyle.BgColor = new Color(0.7f, 0.3f, 1f);
		expFillStyle.SetCornerRadiusAll(3);
		_expBar.AddThemeStyleboxOverride("fill", expFillStyle);

		expRow.AddChild(_expBar);
	}

	private void SetupWaveInfoPanel()
	{
		var waveStyle = new StyleBoxFlat();
		waveStyle.BgColor = new Color(0, 0, 0, 0);
		waveStyle.SetContentMarginAll(10);

		var waveWrapper = new Control();
		waveWrapper.AnchorLeft = 0.5f;
		waveWrapper.AnchorRight = 1;
		waveWrapper.AnchorTop = 0;
		waveWrapper.AnchorBottom = 0;
		waveWrapper.OffsetLeft = 0;
		waveWrapper.OffsetRight = -10;
		waveWrapper.OffsetTop = 10;
		waveWrapper.OffsetBottom = 60;
		AddChild(waveWrapper);

		var wavePanel = new PanelContainer();
		wavePanel.SetAnchorsPreset(LayoutPreset.FullRect);
		wavePanel.AddThemeStyleboxOverride("panel", waveStyle);
		waveWrapper.AddChild(wavePanel);

		var waveHBox = new HBoxContainer();
		waveHBox.AddThemeConstantOverride("separation", 20);
		waveHBox.Alignment = BoxContainer.AlignmentMode.Center;
		wavePanel.AddChild(waveHBox);

		_waveLabel = new Label();
		_waveLabel.Text = "波次: 0";
		_waveLabel.AddThemeFontSizeOverride("font_size", 20);
		_waveLabel.AddThemeColorOverride("font_color", Colors.Gold);
		waveHBox.AddChild(_waveLabel);

		_zombiesLabel = new Label();
		_zombiesLabel.Text = "剩余: 0";
		_zombiesLabel.AddThemeFontSizeOverride("font_size", 20);
		_zombiesLabel.AddThemeColorOverride("font_color", Colors.White);
		waveHBox.AddChild(_zombiesLabel);

		_scoreLabel = new Label();
		_scoreLabel.Text = "分数: 0";
		_scoreLabel.AddThemeFontSizeOverride("font_size", 20);
		_scoreLabel.AddThemeColorOverride("font_color", new Color(1f, 0.8f, 0.2f));
		waveHBox.AddChild(_scoreLabel);
	}

	private void SetupTipsArea()
	{
		var tipsStyle = new StyleBoxFlat();
		tipsStyle.BgColor = new Color(0, 0, 0, 0);
		tipsStyle.SetContentMarginAll(8);

		var tipsContainer = new CenterContainer();
		tipsContainer.AnchorLeft = 0;
		tipsContainer.AnchorRight = 1;
		tipsContainer.AnchorTop = 1;
		tipsContainer.AnchorBottom = 1;
		tipsContainer.OffsetLeft = 0;
		tipsContainer.OffsetRight = 0;
		tipsContainer.OffsetTop = -50;
		tipsContainer.OffsetBottom = -5;
		tipsContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(tipsContainer);

		var tipsPanel = new PanelContainer();
		tipsPanel.AddThemeStyleboxOverride("panel", tipsStyle);
		tipsContainer.AddChild(tipsPanel);

		var tipsHBox = new HBoxContainer();
		tipsHBox.AddThemeConstantOverride("separation", 30);
		tipsPanel.AddChild(tipsHBox);

		var tip1 = new Label();
		tip1.Text = "[空格] 闪避";
		tip1.AddThemeFontSizeOverride("font_size", 16);
		tip1.AddThemeColorOverride("font_color", new Color(0.6f, 0.6f, 0.8f));
		tipsHBox.AddChild(tip1);

		var tip2 = new Label();
		tip2.Text = "[Q] 切换武器";
		tip2.AddThemeFontSizeOverride("font_size", 16);
		tip2.AddThemeColorOverride("font_color", new Color(0.6f, 0.6f, 0.8f));
		tipsHBox.AddChild(tip2);

		var tip3 = new Label();
		tip3.Text = "[R] 换弹";
		tip3.AddThemeFontSizeOverride("font_size", 16);
		tip3.AddThemeColorOverride("font_color", new Color(0.6f, 0.6f, 0.8f));
		tipsHBox.AddChild(tip3);
	}

	private void SetupMessageLabel()
	{
		var messageCenter = new CenterContainer();
		messageCenter.AnchorLeft = 0;
		messageCenter.AnchorRight = 1;
		messageCenter.AnchorTop = 0;
		messageCenter.AnchorBottom = 1;
		messageCenter.OffsetLeft = 0;
		messageCenter.OffsetRight = 0;
		messageCenter.OffsetTop = 0;
		messageCenter.OffsetBottom = 0;
		messageCenter.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(messageCenter);

		_messageLabel = new Label();
		_messageLabel.AddThemeFontSizeOverride("font_size", 42);
		_messageLabel.AddThemeColorOverride("font_color", Colors.Gold);
		_messageLabel.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.9f));
		_messageLabel.AddThemeConstantOverride("shadow_offset_x", 2);
		_messageLabel.AddThemeConstantOverride("shadow_offset_y", 2);
		_messageLabel.Visible = false;
		messageCenter.AddChild(_messageLabel);
	}

	public void BindPlayer(Player player)
	{
		_player = player;
		player.HealthChanged += OnHealthChanged;
		player.ExpChanged += OnExpChanged;
	}

	private void OnHealthChanged(int currentHp, int maxHp)
	{
		_healthLabel.Text = $"HP: {currentHp}/{maxHp}";
		_healthBar.MaxValue = maxHp;
		_healthBar.Value = currentHp;

		float ratio = (float)currentHp / maxHp;
		var fillStyle = new StyleBoxFlat();
		fillStyle.SetCornerRadiusAll(3);

		if (ratio > 0.6f)
			fillStyle.BgColor = Colors.Green;
		else if (ratio > 0.3f)
			fillStyle.BgColor = Colors.Yellow;
		else
			fillStyle.BgColor = Colors.Red;

		_healthBar.AddThemeStyleboxOverride("fill", fillStyle);
	}

	private void OnExpChanged(int currentExp, int maxExp, int level)
	{
		_levelLabel.Text = level >= _player.GetMaxLevel() ? "Lv.MAX" : $"Lv.{level}";
		_expBar.MaxValue = maxExp > 0 ? maxExp : 1;
		_expBar.Value = currentExp;

		if (level >= _player.GetMaxLevel())
		{
			_expBar.Value = _expBar.MaxValue;
		}
	}

	public void UpdateWave(int wave)
	{
		_waveLabel.Text = $"波次: {wave}";
	}

	public void UpdateZombiesRemaining(int remaining)
	{
		_zombiesLabel.Text = $"剩余: {remaining}";
	}

	public void AddScore(int amount)
	{
		_score += amount;
		_scoreLabel.Text = $"分数: {_score}";
	}

	public int GetScore()
	{
		return _score;
	}

	public async void ShowMessage(string text, float duration = 2.0f)
	{
		_messageLabel.Text = text;
		_messageLabel.Visible = true;
		_messageLabel.PivotOffset = _messageLabel.Size / 2;
		_messageLabel.Modulate = Colors.White;

		var tween = CreateTween();
		tween.TweenProperty(_messageLabel, "scale", new Vector2(1.2f, 1.2f), 0.2);
		tween.TweenProperty(_messageLabel, "scale", Vector2.One, 0.2);
		await ToSignal(tween, "finished");

		await ToSignal(GetTree().CreateTimer(duration), "timeout");

		var fadeTween = CreateTween();
		fadeTween.TweenProperty(_messageLabel, "modulate:a", 0.0f, 0.5);
		await ToSignal(fadeTween, "finished");

		_messageLabel.Visible = false;
		_messageLabel.Modulate = Colors.White;
	}

	public void Reset()
	{
		_score = 0;
		_scoreLabel.Text = "分数: 0";
		_waveLabel.Text = "波次: 0";
		_zombiesLabel.Text = "剩余: 0";
		_levelLabel.Text = "Lv.1";
		_expBar.MaxValue = 50;
		_expBar.Value = 0;
	}

	public void UpdateHealthUI(int currentHp, int maxHp)
	{
		OnHealthChanged(currentHp, maxHp);
	}
}
