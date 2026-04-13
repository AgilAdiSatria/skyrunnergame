using Godot;
using System;

public partial class PivotKamera : Node3D
{
	[Export] public Camera3D KameraPutar;

	[ExportGroup("1. Pengaturan Intro Game")]
	[Export] public Vector3 PosisiAwalSangatJauh = new Vector3(0, 20.0f, 40.0f);
	[Export] public float WaktuMendekat = 2.5f;
	[Export] public float JarakOrbitIntro = 6.0f;
	[Export] public float TinggiOrbitIntro = 3.0f;
	[Export] public float KecepatanPutarIntro = 0.8f;
	[Export] public float WaktuKeTPS = 1.5f;

	[ExportGroup("2. Pengaturan Animasi Menang")]
	[Export] public float WaktuZoomMenang = 3.0f;
	[Export] public float JarakMaksimalMenang = 8.0f;
	[Export] public float TinggiMaksimalMenang = 5.0f;
	[Export] public float KecepatanPutarMenang = 1.0f;

	private Node3D targetPemain;
	private bool sedangOrbitIntro = false;
	private bool sedangAnimasiMenang = false;

	private float sudutOrbit = 0.0f;
	private float jarakSaatIni = 0.0f;
	private float tinggiSaatIni = 0.0f;

	private Tween animasiKamera;

	public override void _Process(double delta)
	{
		// JURUS ANTI HANTU: Pastikan kamera dan pemain masih hidup!
		if (!IsInstanceValid(KameraPutar) || !IsInstanceValid(targetPemain)) return;

		if (sedangOrbitIntro)
		{
			sudutOrbit += KecepatanPutarIntro * (float)delta;
			UpdatePosisiKamera(JarakOrbitIntro, TinggiOrbitIntro);
		}
		else if (sedangAnimasiMenang)
		{
			sudutOrbit += KecepatanPutarMenang * (float)delta;
			UpdatePosisiKamera(jarakSaatIni, tinggiSaatIni);
		}
	}

	private void UpdatePosisiKamera(float jarak, float tinggi)
	{
		if (!IsInstanceValid(KameraPutar) || !IsInstanceValid(targetPemain)) return;

		float x = Mathf.Sin(sudutOrbit) * jarak;
		float z = Mathf.Cos(sudutOrbit) * jarak;

		Vector3 posisiPemain = targetPemain.GlobalPosition;
		KameraPutar.GlobalPosition = new Vector3(posisiPemain.X + x, posisiPemain.Y + tinggi, posisiPemain.Z + z);
		KameraPutar.LookAt(posisiPemain + Vector3.Up * 1.0f, Vector3.Up);
	}

	public void MulaiIntroDariJauh(Node3D referencePlayer)
	{
		if (IsInstanceValid(referencePlayer)) targetPemain = referencePlayer;
		if (!IsInstanceValid(KameraPutar) || !IsInstanceValid(targetPemain)) return;

		KameraPutar.MakeCurrent();

		if (KameraPutar.GetParent() != targetPemain.GetParent())
		{
			KameraPutar.GetParent().RemoveChild(KameraPutar);
			targetPemain.GetParent().AddChild(KameraPutar);
		}

		KameraPutar.GlobalPosition = targetPemain.GlobalPosition + PosisiAwalSangatJauh;
		Vector3 targetOrbit = targetPemain.GlobalPosition + new Vector3(0, TinggiOrbitIntro, JarakOrbitIntro);

		if (animasiKamera != null && animasiKamera.IsValid()) animasiKamera.Kill();
		animasiKamera = GetTree().CreateTween();
		animasiKamera.SetParallel(true);
		
		animasiKamera.TweenProperty(KameraPutar, "global_position", targetOrbit, WaktuMendekat)
			   .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		animasiKamera.TweenMethod(Callable.From<float>(JalankanLookAt), 0.0f, 1.0f, WaktuMendekat);

		animasiKamera.Chain().TweenCallback(Callable.From(() => {
			sudutOrbit = 0.0f;
			sedangOrbitIntro = true;
		}));
	}

	private void JalankanLookAt(float nilai)
	{
		if (IsInstanceValid(KameraPutar) && IsInstanceValid(targetPemain))
			KameraPutar.LookAt(targetPemain.GlobalPosition + Vector3.Up * 1.0f, Vector3.Up);
	}

	public void TransisiMulusKeTPS(Camera3D kameraTujuanTPS, Action onSelesai)
	{
		sedangOrbitIntro = false;
		sedangAnimasiMenang = false;

		if (!IsInstanceValid(KameraPutar) || !IsInstanceValid(kameraTujuanTPS))
		{
			onSelesai?.Invoke();
			return;
		}

		if (animasiKamera != null && animasiKamera.IsValid()) animasiKamera.Kill();
		
		Transform3D transformAwal = KameraPutar.GlobalTransform;

		animasiKamera = GetTree().CreateTween();
		
		animasiKamera.TweenMethod(Callable.From<float>((bobot) => {
			if (IsInstanceValid(KameraPutar) && IsInstanceValid(kameraTujuanTPS))
			{
				KameraPutar.GlobalTransform = transformAwal.InterpolateWith(kameraTujuanTPS.GlobalTransform, bobot);
			}
		}), 0.0f, 1.0f, WaktuKeTPS)
		.SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);

		animasiKamera.TweenCallback(Callable.From(() => {
			if (IsInstanceValid(kameraTujuanTPS)) kameraTujuanTPS.MakeCurrent();
			onSelesai?.Invoke();
		}));
	}

	public void MulaiAnimasiMenang(Node3D referencePlayer)
	{
		sedangOrbitIntro = false; 
		if (IsInstanceValid(referencePlayer)) targetPemain = referencePlayer;

		if (IsInstanceValid(KameraPutar) && IsInstanceValid(targetPemain))
		{
			KameraPutar.MakeCurrent();

			var posisiAwal = KameraPutar.GlobalPosition;
			
			if (KameraPutar.GetParent() != targetPemain.GetParent())
			{
				KameraPutar.GetParent().RemoveChild(KameraPutar);
				targetPemain.GetParent().AddChild(KameraPutar);
			}
			
			Vector3 arahKePemain = posisiAwal - targetPemain.GlobalPosition;
			sudutOrbit = Mathf.Atan2(arahKePemain.X, arahKePemain.Z);
			jarakSaatIni = new Vector2(arahKePemain.X, arahKePemain.Z).Length();
			tinggiSaatIni = arahKePemain.Y; 

			sedangAnimasiMenang = true;

			if (animasiKamera != null && animasiKamera.IsValid()) animasiKamera.Kill();
			animasiKamera = GetTree().CreateTween();
			animasiKamera.SetParallel(true);
			
			animasiKamera.TweenMethod(Callable.From<float>(UpdateJarak), jarakSaatIni, JarakMaksimalMenang, WaktuZoomMenang)
				   .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
				   
			animasiKamera.TweenMethod(Callable.From<float>(UpdateTinggi), tinggiSaatIni, TinggiMaksimalMenang, WaktuZoomMenang)
				   .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
		}
	}

	private void UpdateJarak(float nilaiBaru) { jarakSaatIni = nilaiBaru; }
	private void UpdateTinggi(float nilaiBaru) { tinggiSaatIni = nilaiBaru; }
}
