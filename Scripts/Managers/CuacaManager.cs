using Godot;
using System;

public partial class CuacaManager : Node
{
	[ExportGroup("UI & Lingkungan")]
	[Export] public DirectionalLight3D Matahari;
	[Export] public WorldEnvironment Lingkungan;
	[Export] public LevelGenerator LevelGen;
	
	private GpuParticles3D partikelHujan;
	
	private Random pengacak = new Random();
	private Timer timerCuaca;

	private Color warnaCerah = new Color("ffffff"); 
	private Color warnaMendung = new Color("7a8b99"); 

	public override void _Ready()
	{
		var player = GetTree().GetFirstNodeInGroup("Player");
		if (player != null)
		{
			partikelHujan = player.GetNodeOrNull<GpuParticles3D>("HujanPartikel");
		}

		if (Lingkungan != null && Lingkungan.Environment != null)
		{
			Lingkungan.Environment.AdjustmentEnabled = true;
			
			Lingkungan.Environment.FogDensity = 0.0f;
			Lingkungan.Environment.FogSkyAffect = 0.0f; 
		}

		timerCuaca = new Timer();
		AddChild(timerCuaca);
		timerCuaca.WaitTime = 15.0f; 
		timerCuaca.Timeout += GantiCuacaRandom;
		timerCuaca.Start();

		SetCuaca(0); 
	}

	public void GantiCuacaRandom()
	{
		int cuacaBaru = pengacak.Next(0, 4);
		SetCuaca(cuacaBaru);
	}

	public void SetCuaca(int tipeCuaca)
	{
		Tween tween = GetTree().CreateTween();
		tween.SetParallel(true); 

		float targetLightEnergy = 1.0f;
		Color targetLightColor = warnaCerah;
		
		float targetFogDensity = 0.0f; 
		float targetSkyAffect = 0.0f; 
		
		float targetBrightness = 1.0f;
		float targetSaturation = 1.0f;
		
		bool hujanAktif = false;
		float rasioHujan = 0.0f; 
		bool jalanBecek = false;
		string namaCuaca = "";

		switch (tipeCuaca)
		{
			case 0:
				namaCuaca = "Cerah";
				targetLightEnergy = 1.0f;
				targetLightColor = warnaCerah;
				targetFogDensity = 0.0f; 
				targetSkyAffect = 0.0f;
				targetBrightness = 1.0f;
				targetSaturation = 1.0f;
				hujanAktif = false;
				jalanBecek = false;
				break;

			case 1:
				namaCuaca = "Hujan Ringan";
				targetLightEnergy = 0.8f;
				targetLightColor = warnaMendung;
				targetFogDensity = 0.01f; 
				targetSkyAffect = 0.5f;
				targetBrightness = 0.9f;
				targetSaturation = 0.85f;
				hujanAktif = true;
				rasioHujan = 0.2f;
				jalanBecek = true;
				break;

			case 2:
				namaCuaca = "Hujan Normal";
				targetLightEnergy = 0.65f;
				targetLightColor = warnaMendung;
				targetFogDensity = 0.02f; 
				targetSkyAffect = 0.8f;
				targetBrightness = 0.8f;
				targetSaturation = 0.7f;
				hujanAktif = true;
				rasioHujan = 0.5f;
				jalanBecek = true;
				break;

			case 3:
				namaCuaca = "Hujan Badai";
				targetLightEnergy = 0.5f;
				targetLightColor = warnaMendung;
				targetFogDensity = 0.03f; 
				targetSkyAffect = 1.0f;
				targetBrightness = 0.7f;
				targetSaturation = 0.6f;
				hujanAktif = true;
				rasioHujan = 1.0f;
				jalanBecek = true;
				break;
		}

		GD.Print($"[INFO CUACA] Transisi ke: {namaCuaca}");

		if (Matahari != null)
		{
			tween.TweenProperty(Matahari, "light_energy", targetLightEnergy, 4.0f);
			tween.TweenProperty(Matahari, "light_color", targetLightColor, 4.0f);
		}

		if (Lingkungan != null && Lingkungan.Environment != null)
		{
			tween.TweenProperty(Lingkungan.Environment, "fog_light_color", targetLightColor, 4.0f);
			tween.TweenProperty(Lingkungan.Environment, "fog_density", targetFogDensity, 4.0f);
			tween.TweenProperty(Lingkungan.Environment, "fog_sky_affect", targetSkyAffect, 4.0f);
			
			tween.TweenProperty(Lingkungan.Environment, "adjustment_brightness", targetBrightness, 4.0f);
			tween.TweenProperty(Lingkungan.Environment, "adjustment_saturation", targetSaturation, 4.0f);
		}

		if (partikelHujan != null)
		{
			partikelHujan.Emitting = hujanAktif;
			tween.TweenProperty(partikelHujan, "amount_ratio", rasioHujan, 2.0f);
		}

		if (LevelGen != null)
		{
			LevelGen.SedangHujan = jalanBecek; 
			var jembatanAktif = LevelGen.DapatkanSemuaJembatanAktif();
			foreach (var node in jembatanAktif)
			{
				if (node is FloorTile lantai)
				{
					lantai.SetModeBasah(jalanBecek);
				}
			}
		}
		var player = GetTree().GetFirstNodeInGroup("Player");
		if (player != null && player is PlayerController pCtrl)
		{
			pCtrl.isSedangHujan = jalanBecek;
		}
	}
}
