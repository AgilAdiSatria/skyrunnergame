using Godot;
using System;

public partial class PlayerController : CharacterBody3D
{
	[Export] public Node3D[] DaftarModelKarakter;
	[Export] public AnimationPlayer[] DaftarAnimasi;
	
	[ExportGroup("Kamera TPS Settings")]
	[Export] public Node3D PivotKamera;
	[Export] public SpringArm3D LenganKamera;
	
	[ExportGroup("Movement Settings")]
	[Export] public float RunSpeed = 10.0f;
	[Export] public float StrafeSpeed = 5.0f;
	[Export] public float JumpForce = 12.0f;
	[Export] public float Gravity = 45.0f;

	[ExportGroup("Game State")]
	[Export] public int MaxNyawa = 3;
	public int shieldSaatIni = 0;
	[Export] public Node3D efekShieldVisual;

	[ExportGroup("Components")]
	[Export] public GpuParticles3D dustParticles;
	[Export] public GpuParticles3D splashParticles;
	
	[Export] public Camera3D KameraTPS;
	[Export] public Camera3D KameraFPS;
	
	[Export] public float FovNormal = 75.0f; 
	[Export] public float FovLari = 90.0f;    
	[Export] public GpuParticles3D speedLines;

	private AnimationPlayer animPlayerAktif;

	private const string Animasi_Diam = "HumanArmature|Man_Idle";
	private const string Animasi_Lari = "HumanArmature|Man_Run";
	private const string Animasi_Lompat = "HumanArmature|Man_RunningJump";
	private const string Animasi_Mati = "HumanArmature|Man_Death";

	public int nyawaSaatIni;
	public bool IsGameStarted = false;
	public bool IsDead = false;
	public bool isSedangHujan = false;
	
	private ulong waktuTekanTerakhir = 0;
	private bool isSprintLocked = false;
	private const ulong BatasWaktuDoubleTap = 300;

	private TouchScreenButton TombolLariUI;
	private Texture2D teksturLariNormal;
	private Texture2D teksturLariAktif;

	public int modeKamera = 0; 
	
	private float waktuShakeTersisa = 0f;
	private float intensitasShake = 0f;
	private Random pengacakShake = new Random();
	
	public bool isMagnetAktif = false;
	private float waktuMagnetTersisa = 0f;
	private float durasiMaksimalMagnet = 10.0f;
	
	[Export] public Node3D efekMagnetVisual;
	private ShaderMaterial materialMagnet;

	public override void _Ready()
	{
		nyawaSaatIni = MaxNyawa;
		RunSpeed = GlobalData.DapatkanKecepatan();
		
		Input.MouseMode = Input.MouseModeEnum.Visible;
		
		TouchScreenButton tombolCameraUI = GetTree().Root.GetNodeOrNull<TouchScreenButton>("World/CanvasLayer/MobileControls/TombolCamera");
		
		if (PivotKamera != null) PivotKamera.TopLevel = true;
		
		if (tombolCameraUI != null){
			tombolCameraUI.Pressed += GantiKamera;
		}
		
		if (DaftarModelKarakter != null && DaftarModelKarakter.Length > 0)
		{
			for (int i = 0; i < DaftarModelKarakter.Length; i++)
			{
				if (DaftarModelKarakter[i] != null)
				{
					if (i == GlobalData.PilihanKarakter)
					{
						DaftarModelKarakter[i].Visible = true;
						if (DaftarAnimasi != null && i < DaftarAnimasi.Length)
						{
							animPlayerAktif = DaftarAnimasi[i];
						}
					}
					else
					{
						DaftarModelKarakter[i].Visible = false;
					}
				}
			}
		}

		TombolLariUI = GetTree().Root.GetNodeOrNull<TouchScreenButton>("World/CanvasLayer/MobileControls/TombolLari");

		if (TombolLariUI != null)
		{
			teksturLariNormal = TombolLariUI.TextureNormal;
			teksturLariAktif = TombolLariUI.TexturePressed;
		}

		modeKamera = 0;
		if (KameraTPS != null) KameraTPS.Current = true;
		if (KameraFPS != null) KameraFPS.Current = false;

		PlayAnim(Animasi_Diam);
		
		if (efekMagnetVisual is MeshInstance3D cincinMesh)
		{
			materialMagnet = cincinMesh.GetActiveMaterial(0) as ShaderMaterial;
			efekMagnetVisual.Visible = false;
		}
	}

	public void GantiKamera()
	{
		modeKamera++;
		if (modeKamera > 1) modeKamera = 0; // Hanya batas mode 0 (TPS) dan 1 (FPS)

		if (modeKamera == 0)
		{
			if (KameraTPS != null) KameraTPS.Current = true;
			if (KameraFPS != null) KameraFPS.Current = false;
			GD.Print("Mode Kamera: TPS (Mengikuti Karakter)");
		}
		else if (modeKamera == 1)
		{
			if (KameraTPS != null) KameraTPS.Current = false;
			if (KameraFPS != null) KameraFPS.Current = true;
			GD.Print("Mode Kamera: FPS (Orang Pertama)");
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey eventKey && eventKey.Pressed && !eventKey.Echo)
		{
			if (eventKey.Keycode == Key.C) GantiKamera();
		}
		// Logika geser layar khusus kamera 360 sudah dibuang
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;
		
		if (isMagnetAktif)
		{
			waktuMagnetTersisa -= (float)delta;
			if (materialMagnet != null)
			{
				float persentase = waktuMagnetTersisa / durasiMaksimalMagnet;
				materialMagnet.SetShaderParameter("progress", persentase);
			}
			
			if (waktuMagnetTersisa <= 0)
			{
				isMagnetAktif = false;
				if (efekMagnetVisual != null) efekMagnetVisual.Visible = false;
				GD.Print("Magnet Habis");
			}
		}

		if (!IsOnFloor())
		{
			velocity.Y -= Gravity * (float)delta;
		}

		if (GlobalPosition.Y < -10.0f && !IsDead)
		{
			KenaDamage(0);
			return;
		}

		if (IsDead)
		{
			velocity.X = 0;
			velocity.Z = 0;
			
			if (dustParticles != null) dustParticles.Emitting = false;
			if (splashParticles != null) splashParticles.Emitting = false;
			
			Velocity = velocity;
			MoveAndSlide();
			UpdatePosisiKamera(delta);
			UpdateScreenShake(delta);
			
			return;
		}

		if (!IsGameStarted)
		{
			velocity.X = 0;
			velocity.Z = 0;
			PlayAnim(Animasi_Diam);

			if (Input.IsActionJustPressed("ui_accept"))
			{
				IsGameStarted = true;
			}
		}
		else
		{
			if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
			{
				velocity.Y = JumpForce;
				PlayAnim(Animasi_Lompat);
			}

			if (Input.IsActionJustPressed("lari"))
			{
				ulong waktuSekarang = Time.GetTicksMsec();
				if (waktuSekarang - waktuTekanTerakhir <= BatasWaktuDoubleTap)
				{
					isSprintLocked = true;
				}
				else
				{
					if (isSprintLocked) isSprintLocked = false;
				}
				waktuTekanTerakhir = waktuSekarang;
			}

			bool isSprinting = isSprintLocked || Input.IsActionPressed("lari");

			if (TombolLariUI != null)
			{
				TombolLariUI.TextureNormal = isSprintLocked ? teksturLariAktif : teksturLariNormal;
			}

			float kecepatanAktif = RunSpeed;
			float kecepatanAnim = 1.0f;
			
			if (isSprinting)
			{
				kecepatanAktif = RunSpeed * 1.5f;
				kecepatanAnim = 1.5f;
			}
			
			velocity.Z = -kecepatanAktif;

			float targetX = Input.GetAxis("ui_left", "ui_right") * StrafeSpeed;
			velocity.X = Mathf.Lerp(velocity.X, targetX, 10.0f * (float)delta);

			if (IsOnFloor() && velocity.Y <= 0)
			{
				PlayAnim(Animasi_Lari, kecepatanAnim);
			}
		}

		Velocity = velocity;
		MoveAndSlide();
		
		UpdatePosisiKamera(delta);
		UpdateScreenShake(delta);
		
		if (dustParticles != null) dustParticles.Emitting = false;
		if (splashParticles != null) splashParticles.Emitting = false;

		if (IsOnFloor() && Velocity.Length() > 1.0f)
		{
			bool isSprintingNow = isSprintLocked || Input.IsActionPressed("lari");
			float targetRatio = isSprintingNow ? 1.0f : 0.4f;
			float targetSpeed = isSprintingNow ? 2.0f : 1.0f;

			if (isSedangHujan)
			{
				if (splashParticles != null)
				{
					splashParticles.Emitting = true;
					splashParticles.AmountRatio = targetRatio;
					splashParticles.SpeedScale = targetSpeed;
				}
			}
			else
			{
				if (dustParticles != null)
				{
					dustParticles.Emitting = true;
					dustParticles.AmountRatio = targetRatio;
					dustParticles.SpeedScale = targetSpeed;
				}
			}
		}
		
		Camera3D kameraAktif = null;
		if (modeKamera == 0) kameraAktif = KameraTPS;
		else if (modeKamera == 1) kameraAktif = KameraFPS;

		if (kameraAktif != null)
		{
			bool isSprintingNow = isSprintLocked || Input.IsActionPressed("lari");
			float targetFov = isSprintingNow ? FovLari : FovNormal;
			kameraAktif.Fov = Mathf.Lerp(kameraAktif.Fov, targetFov, 8.0f * (float)delta);
		}
		
		if (speedLines != null)
		{
			bool isSprintingNow = isSprintLocked || Input.IsActionPressed("lari");
			if (isSprintingNow && IsOnFloor() && Velocity.Length() > RunSpeed)
			{
				speedLines.Emitting = true;
				speedLines.Visible = true; 
			}
			else
			{
				speedLines.Emitting = false;
				speedLines.Visible = false;
			}
		}
	}

	private void UpdatePosisiKamera(double delta)
	{
		if (PivotKamera != null && modeKamera == 0)
		{
			Vector3 targetPos = GlobalPosition + new Vector3(0, 1.0f, 0);

			float smoothX = Mathf.Lerp(PivotKamera.GlobalPosition.X, targetPos.X, 15.0f * (float)delta);
			float smoothY = Mathf.Lerp(PivotKamera.GlobalPosition.Y, targetPos.Y, 15.0f * (float)delta);

			PivotKamera.GlobalPosition = new Vector3(smoothX, smoothY, targetPos.Z);

			if (modeKamera == 0 && LenganKamera != null)
			{
				PivotKamera.Rotation = PivotKamera.Rotation.Lerp(Vector3.Zero, 10.0f * (float)delta);

				Vector3 rotLengan = LenganKamera.RotationDegrees;
				rotLengan.X = Mathf.Lerp(rotLengan.X, -15f, 10.0f * (float)delta);
				LenganKamera.RotationDegrees = rotLengan;

				LenganKamera.SpringLength = Mathf.Lerp(LenganKamera.SpringLength, 4.0f, 10.0f * (float)delta);
			}
		}
	}
	
	public void TambahKecepatan(float tambahan)
	{
		RunSpeed += tambahan;
	}

	public void GameOver()
	{
		if (IsDead) return;

		IsDead = true;
		if (animPlayerAktif != null) animPlayerAktif.Play(Animasi_Mati);
		
		GD.Print("PLAYER MATI - GAME OVER");

		var gameOverUI = GetTree().Root.GetNodeOrNull<Control>("World/CanvasLayer/GameOverPanel");
		if (gameOverUI != null) gameOverUI.Visible = true;
	}

	private void PlayAnim(string nama, float speed = 1.0f)
	{
		if(animPlayerAktif != null)
		{
			animPlayerAktif.SpeedScale = speed;
			if (nama.Contains("Jump")){
				animPlayerAktif.Play(nama);
			}
			else if (animPlayerAktif.CurrentAnimation != nama){
				if(animPlayerAktif.HasAnimation(nama)) animPlayerAktif.Play(nama);
			}
		}
	}
	
	public void KenaDamage(int jumlah)
	{
		if (IsDead) return;
		
		if(shieldSaatIni > 0)
		{
			shieldSaatIni -= jumlah;
			MulaiScreenShake (0.3f, 0.05f);
			GD.Print("Damage Tertahan! Sisa Shield: " + shieldSaatIni);
			
			if(shieldSaatIni <= 0)
			{
				shieldSaatIni = 0;
				if (efekShieldVisual != null) efekShieldVisual.Visible = false;
			}
			return;
		}	
		
		MulaiScreenShake(0.5f, 0.1f);
		GameManager GM = GetNodeOrNull<GameManager>("/root/World/GameManager");
		
		if (GM != null)
		{
			for (int i = 0; i < jumlah; i++)
			{
				GM.KurangDarah();
			}
		}
		else
		{
			nyawaSaatIni -= jumlah;
			if (nyawaSaatIni <= 0) GameOver();
		}
	}
	
	public void TambahShield(int jumlah = 1)
	{
		if (shieldSaatIni >= 1) return; 

		shieldSaatIni = 1;
		if (efekShieldVisual != null) efekShieldVisual.Visible = true;
		
		GD.Print("DAPAT SHIELD! Total Shield: " + shieldSaatIni);
	}
	
	public void AktifkanMagnet(float durasi = 10.0f)
	{
		isMagnetAktif = true;
		durasiMaksimalMagnet = durasi;
		waktuMagnetTersisa = durasi;
		
		if (efekMagnetVisual != null){
			efekMagnetVisual.Visible = true;
		}
		GD.Print("Magnet Aktif");
	}
	
	public void MulaiScreenShake (float durasi = 0.4f, float intensitas = 0.4f)
	{
		waktuShakeTersisa = durasi;
		intensitasShake = intensitas;
	}
	
	private void UpdateScreenShake(double delta)
	{
		Camera3D kameraAktif = null;
		if (modeKamera == 0) kameraAktif = KameraTPS;
		else if (modeKamera == 1) kameraAktif = KameraFPS;
		
		if (kameraAktif != null){
			if (waktuShakeTersisa > 0)
			{
				waktuShakeTersisa -= (float)delta;
				float acakX = ((float)pengacakShake.NextDouble() * 2f - 1f) * intensitasShake;
				float acakY = ((float)pengacakShake.NextDouble() * 2f - 1f) * intensitasShake;
				
				kameraAktif.HOffset = acakX;
				kameraAktif.VOffset = acakY;
				
				intensitasShake = Mathf.Lerp(intensitasShake, 0f, 5f * (float)delta);
			}
			else {
				kameraAktif.HOffset = 0;
				kameraAktif.VOffset = 0;
			}
		}
	}
}
