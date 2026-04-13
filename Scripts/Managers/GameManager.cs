using Godot;
using System;
using System.Threading.Tasks;

public partial class GameManager : Node
{
	[ExportGroup("UI References")]
	[Export] public Label ScoreLabel;
	[Export] public Label HighScoreLabel;
	[Export] public Label FinalScoreLabel;
	[Export] public Label YouWinScoreLabel; 
	[Export] public Label LevelLabel;
	[Export] public ProgressBar HealthBar;
	
	[Export] public Control GameOverPanel;
	[Export] public Control LevelCompletePanel;
	[Export] public Control YouWinPanel;
	
	[Export] public Control MobileControls;

	[ExportGroup("Game Settings")]
	[Export] public PlayerController Player;
	[Export] public int MaxHP = 3;
	
	public PivotKamera KameraKemenangan; 

	public int currentHP;
	private int score = 0;
	private int highScore = 0;
	private string savePath = "user://highscore.save";
	private bool isGameOver = false;
	
	private bool sedangPindahScene = false;
	private bool sedangTransisiMulai = false;

	public override void _Ready()
	{
		currentHP = MaxHP;
		score = GlobalData.SkorSaatIni;

		LoadHighScore();
		UpdateHealthUI();

		if (GameOverPanel != null) GameOverPanel.Visible = false;
		if (LevelCompletePanel != null) LevelCompletePanel.Visible = false;
		if (YouWinPanel != null) YouWinPanel.Visible = false;

		if (!IsInstanceValid(Player))
		{
			Player = GetNodeOrNull<PlayerController>("../Player");
		}
		
		if (!IsInstanceValid(KameraKemenangan) && IsInstanceValid(Player))
		{
			KameraKemenangan = Player.GetNodeOrNull<PivotKamera>("PivotKamera");
		}

		if (IsInstanceValid(Player)) Player.IsGameStarted = false; 
		
		if (IsInstanceValid(KameraKemenangan)) 
		{
			CallDeferred(MethodName.JalankanIntroKameraAman);
		}
		
		if (LevelLabel != null)
		{
			LevelLabel.Text = $"LEVEL: {GlobalData.LevelSaatIni}";
		}

		UpdateScoreUI();
	}

	private void JalankanIntroKameraAman()
	{
		if (IsInstanceValid(KameraKemenangan) && IsInstanceValid(Player))
		{
			KameraKemenangan.MulaiIntroDariJauh(Player);
		}
	}

	public override void _Process(double delta)
	{
		if (!IsInstanceValid(Player) || !Player.IsGameStarted || isGameOver) return;

		if (Player.GlobalPosition.Y < -5.0f)
		{
			GameOver();
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (IsInstanceValid(Player) && !Player.IsGameStarted && !isGameOver && !sedangPindahScene)
		{
			if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
			{
				MulaiPetualangan();
			}
			else if (@event is InputEventScreenTouch touchEvent && touchEvent.Pressed)
			{
				MulaiPetualangan();
			}
			else if (@event is InputEventKey keyEvent && keyEvent.Pressed && keyEvent.Keycode == Key.Space)
			{
				MulaiPetualangan();
			}
		}
	}

	public void MulaiPetualangan()
	{
		if (!IsInstanceValid(Player) || !IsInstanceValid(KameraKemenangan) || sedangTransisiMulai) return;

		sedangTransisiMulai = true;

		Camera3D kameraTPSAsli = Player.GetNodeOrNull<Camera3D>("CameraTPS");

		if (IsInstanceValid(kameraTPSAsli))
		{
			KameraKemenangan.TransisiMulusKeTPS(kameraTPSAsli, () => {
				if (IsInstanceValid(Player)) 
				{
					Player.IsGameStarted = true; 
					Player.RunSpeed = GlobalData.DapatkanKecepatan(); 
				}
				if (MobileControls != null) MobileControls.Visible = true;
				sedangTransisiMulai = false; 
			});
		}
	}

	public void TambahSkor(int jumlah)
	{
		if (isGameOver) return;
		
		score += jumlah;
		GlobalData.SkorSaatIni = score; 
		
		UpdateScoreUI();

		if (score >= GlobalData.DapatkanTargetSkor())
		{
			if (GlobalData.LevelSaatIni >= 3) GameComplete();
			else LevelComplete(); 
		}
	}

	private void UpdateScoreUI()
	{
		if (ScoreLabel != null)
		{
			ScoreLabel.Text = $"SCORE: {score} / {GlobalData.DapatkanTargetSkor()}";
		}

		if (score > highScore)
		{
			highScore = score;
			if (HighScoreLabel != null) HighScoreLabel.Text = $"BEST: {highScore}";
		}
	}

	public void LevelComplete()
	{
		if (isGameOver) return;
		isGameOver = true;

		SaveHighScore();

		if (IsInstanceValid(Player)) Player.IsDead = true;
		if (MobileControls != null) MobileControls.Visible = false;

		if (LevelCompletePanel != null) LevelCompletePanel.Visible = true;
		
		if (IsInsideTree()) GetTree().Paused = true; 
	}

	public async void GameComplete()
	{
		if (isGameOver) return;
		isGameOver = true;

		SaveHighScore();
		GlobalData.SkorSaatIni = 0; 
		GlobalData.LevelSaatIni = 1;

		if (IsInstanceValid(Player))
		{
			Player.RunSpeed = 0; 
			Player.IsGameStarted = false; 
		}
		
		if (MobileControls != null) MobileControls.Visible = false;

		if (IsInsideTree()) 
			await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);

		if (!IsInsideTree()) return; 

		if (YouWinPanel != null)
		{
			YouWinPanel.Visible = true;
			if (YouWinScoreLabel != null) YouWinScoreLabel.Text = $"Final Score: {score}";
		}

		if (IsInstanceValid(KameraKemenangan) && IsInstanceValid(Player))
		{
			KameraKemenangan.MulaiAnimasiMenang(Player);
		}
	}

	public void KeMainMenu()
	{
		if (sedangPindahScene) return;
		sedangPindahScene = true; 

		GlobalData.SkorSaatIni = 0;
		GlobalData.LevelSaatIni = 1;
		
		if (IsInsideTree())
		{
			GetTree().Paused = false; 
			GetTree().ChangeSceneToFile("res://MainMenu.tscn"); 
		}
	}

	public void LanjutKeLevelBerikutnya()
	{
		if (sedangPindahScene) return;
		sedangPindahScene = true; 

		GlobalData.LevelSaatIni += 1;
		GlobalData.SkorSaatIni = 0;
		
		if (IsInsideTree())
		{
			GetTree().Paused = false; 
			CallDeferred(MethodName.MuatUlangLayar);
		}
	}

	public void UlangiDariAwal()
	{
		if (sedangPindahScene) return;
		sedangPindahScene = true; 

		GlobalData.SkorSaatIni = 0;
		
		if (IsInsideTree())
		{
			GetTree().Paused = false;
			CallDeferred(MethodName.MuatUlangLayar);
		}
	}

	private void MuatUlangLayar()
	{
		if (IsInsideTree())
		{
			GetTree().ReloadCurrentScene();
		}
	}

	public void KurangDarah()
	{
		if (isGameOver) return;
		currentHP -= 1;
		UpdateHealthUI();
		if (currentHP <= 0) GameOver();
	}

	public void TambahDarah()
	{
		if (isGameOver) return;
		if (currentHP < MaxHP)
		{
			currentHP += 1;
			UpdateHealthUI();
		}
	}

	private void UpdateHealthUI()
	{
		if (HealthBar != null) HealthBar.Value = ((float)currentHP / MaxHP) * 100;
	}

	public async void GameOver()
	{
		if (isGameOver) return;
		isGameOver = true;

		SaveHighScore();
		GlobalData.SkorSaatIni = 0;

		if (IsInstanceValid(Player)) Player.GameOver();
		if (MobileControls != null) MobileControls.Visible = false;

		if (IsInsideTree())
			await ToSignal(GetTree().CreateTimer(2.0f), SceneTreeTimer.SignalName.Timeout);

		if (!IsInsideTree()) return;

		if (GameOverPanel != null)
		{
			GameOverPanel.Visible = true;
			if (FinalScoreLabel != null) FinalScoreLabel.Text = $"Score: {score}";
		}

		if (IsInsideTree()) GetTree().Paused = true;
	}
	
	public void TooglePause()
	{
		if (isGameOver) return;
		if (IsInsideTree())
		{
			bool isPaused = GetTree().Paused;
			GetTree().Paused = !isPaused;
			if (MobileControls != null) MobileControls.Visible = isPaused;
		}
	}

	public override void _ExitTree()
	{
		SaveHighScore();
	}

	private void SaveHighScore()
	{
		using var file = FileAccess.Open(savePath, FileAccess.ModeFlags.Write);
		if (file != null) file.Store32((uint)highScore);
	}

	private void LoadHighScore()
	{
		if (FileAccess.FileExists(savePath))
		{
			using var file = FileAccess.Open(savePath, FileAccess.ModeFlags.Read);
			if (file != null)
			{
				highScore = (int)file.Get32();
				if (HighScoreLabel != null) HighScoreLabel.Text = $"BEST: {highScore}";
			}
		}
	}
}
