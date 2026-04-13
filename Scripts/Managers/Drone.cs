using Godot;
using System;

public partial class Drone : Area3D
{
	[Export] public PackedScene PeluruScene;
	[Export] public Marker3D SpawnKiri;
	[Export] public Marker3D SpawnKanan;
	
	[Export] public int LevelMulaiMuncul = 1; 
	
	[Export] public float KecepatanSantai = 5.0f;
	[Export] public float KecepatanNgebut = 55.0f; 
	[Export] public float JarakDiDepan = 20.0f;
	[Export] public float BatasTertinggal = 5.0f;
	
	[Export] public float HoverSpeed = 2.0f;
	[Export] public float HoverDistance = 0.5f;

	private float startY;
	private double time = 0;
	private Node3D player;
	
	private bool isNgebut = false; 
	private float targetX = 0;      
	private bool giliranKiri = true; 
	private Timer timer;

	private int levelTerakhirBerapa = 0; 
	
	private bool sedangTerbangMasuk = false;
	private bool sudahTerbangMasuk = false;

	private float jarakPribadi;

	public override void _Ready()
	{
		AddToGroup("DroneMusuh");

		startY = GlobalPosition.Y;
		targetX = GlobalPosition.X + (float)GD.RandRange(-2.0, 2.0); 
		
		jarakPribadi = JarakDiDepan + (float)GD.RandRange(-2.0, 4.0);

		timer = GetNodeOrNull<Timer>("Timer");
		if (timer != null) timer.Timeout += Tembak;
		
		player = (Node3D)GetTree().GetFirstNodeInGroup("Player");
		
		Visible = false; 
		if (timer != null) timer.Stop();
	}
	
	public override void _Process(double delta)
	{
		if (!IsInstanceValid(player)) return;

		int level = GlobalData.LevelSaatIni;
		int batasMaksimalDrone = GlobalData.DapatkanMaksimalDrone();

		if (level < LevelMulaiMuncul || LevelMulaiMuncul > batasMaksimalDrone)
		{
			if (Visible) Hide(); 
			if (timer != null && !timer.IsStopped()) timer.Stop();
			return; 
		}

		if (!Visible) Show(); 

		PlayerController pc = player as PlayerController;

		if (pc != null && !pc.IsGameStarted)
		{
			if (timer != null && !timer.IsStopped()) timer.Stop();

			Vector3 posisiSembunyi = player.GlobalPosition;
			posisiSembunyi.Y = startY;
			posisiSembunyi.Z -= JarakDiDepan;

			if (targetX >= 0) posisiSembunyi.X += 40.0f;
			else posisiSembunyi.X -= 40.0f;

			GlobalPosition = posisiSembunyi;
			LookAt(player.GlobalPosition, Vector3.Up);
			return; 
		}

		if (pc != null && pc.IsGameStarted && !sudahTerbangMasuk && !sedangTerbangMasuk)
		{
			sedangTerbangMasuk = true;
			AnimasiTerbangDariSamping();
			return;
		}

		if (sedangTerbangMasuk)
		{
			time += delta * HoverSpeed; 
			LookAt(player.GlobalPosition, Vector3.Up); 
			return;
		}

		if (level != levelTerakhirBerapa)
		{
			levelTerakhirBerapa = level;
			UpdateKesulitanTembakan(level);
		}

		var rombonganDrone = GetTree().GetNodesInGroup("DroneMusuh");
		foreach (Node node in rombonganDrone)
		{
			Drone teman = node as Drone;
			if (IsInstanceValid(teman) && teman != this && teman.Visible)
			{
				float jarakDenganTeman = GlobalPosition.DistanceTo(teman.GlobalPosition);
				if (jarakDenganTeman < 3.0f) 
				{
					if (GlobalPosition.X > teman.GlobalPosition.X) targetX += 4.0f * (float)delta; 
					else targetX -= 4.0f * (float)delta; 
					targetX = Mathf.Clamp(targetX, -4.5f, 4.5f);
				}
			}
		}

		time += delta * HoverSpeed;
		float bobbingY = Mathf.Sin((float)time) * HoverDistance;

		Vector3 currentPos = GlobalPosition;
		Vector3 playerPos = player.GlobalPosition;
		float zIdeal = playerPos.Z - jarakPribadi; 
		
		if (currentPos.Z > playerPos.Z + BatasTertinggal)
		{
			if (!isNgebut)
			{
				isNgebut = true;
				targetX = (float)GD.RandRange(-4.0, 4.0); 
			}
		}
		
		if (currentPos.Z < zIdeal + 1.0f) 
		{
			if (isNgebut) isNgebut = false;
		}
		
		float speedSantai = KecepatanSantai + (level * 1.0f); 
		float speedNgebut = KecepatanNgebut + (level * 2.0f);
		float speedFinal = isNgebut ? speedNgebut : speedSantai;

		Vector3 targetLengkap = new Vector3(targetX, startY, zIdeal);
		Vector3 posisiBaru = currentPos.MoveToward(targetLengkap, speedFinal * (float)delta);
		
		posisiBaru.Y = startY + bobbingY;
		GlobalPosition = posisiBaru;
		
		LookAt(playerPos, Vector3.Up);
	}

	private void AnimasiTerbangDariSamping()
	{
		if (!IsInstanceValid(player)) return;

		Vector3 playerPos = player.GlobalPosition;
		float zIdeal = playerPos.Z - jarakPribadi; 
		Vector3 targetAkhir = new Vector3(targetX, startY, zIdeal);

		Tween animasiSamping = GetTree().CreateTween();
		
		animasiSamping.TweenProperty(this, "global_position", targetAkhir, 1.2f)
			   .SetTrans(Tween.TransitionType.Sine)
			   .SetEase(Tween.EaseType.Out);

		animasiSamping.TweenCallback(Callable.From(() => {
			sedangTerbangMasuk = false;
			sudahTerbangMasuk = true;

			int level = GlobalData.LevelSaatIni;
			UpdateKesulitanTembakan(level); 
		}));
	}

	private void UpdateKesulitanTembakan(int level)
	{
		if (timer != null)
		{
			float jedaTembak = 2.0f;
			if (level == 2) jedaTembak = 1.2f;
			else if (level == 3) jedaTembak = 0.8f;
			
			float waktuAcak = (float)GD.RandRange(0.0, 0.6);
			timer.WaitTime = jedaTembak + waktuAcak;
			timer.Start(); 
		}
	}
	
	private void Tembak()
	{
		if (!IsInstanceValid(PeluruScene) || !IsInstanceValid(player) || !Visible) return;

		PlayerController pc = player as PlayerController;
		if (pc != null && (!pc.IsGameStarted || pc.IsDead)) return;
		
		if (GlobalPosition.Z < player.GlobalPosition.Z) 
		{
			int level = GlobalData.LevelSaatIni;

			if (level >= 3) 
			{
				if (IsInstanceValid(SpawnKiri)) SpawnPeluru(SpawnKiri.GlobalPosition);
				if (IsInstanceValid(SpawnKanan)) SpawnPeluru(SpawnKanan.GlobalPosition);
			}
			else
			{
				if (giliranKiri && IsInstanceValid(SpawnKiri)) SpawnPeluru(SpawnKiri.GlobalPosition);
				else if (!giliranKiri && IsInstanceValid(SpawnKanan)) SpawnPeluru(SpawnKanan.GlobalPosition);
				giliranKiri = !giliranKiri; 
			}
		}
	}
	
	private void SpawnPeluru(Vector3 posisiMuncul)
	{
		if (!IsInstanceValid(player)) return;

		var peluru = (Area3D)PeluruScene.Instantiate();
		GetTree().Root.AddChild(peluru);
		peluru.GlobalPosition = posisiMuncul;
		
		Vector3 prediksiPosisi = player.GlobalPosition;
		prediksiPosisi.Z -= 8.0f; 
		
		peluru.LookAt(prediksiPosisi, Vector3.Up);
	}
}
