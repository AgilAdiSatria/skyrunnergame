using Godot;
using System;

public partial class PilihKarakter : Node3D
{
	[Export] public Node3D[] DaftarKarakter; 
	
	[Export] public string SceneTujuan = "res://scene/main_menu.tscn"; 

	private int indeksSekarang = 0;

	public override void _Ready()
	{
		indeksSekarang = GlobalData.PilihanKarakter;
		UpdateTampilan();
	}

	public void OnTombolKiriDitekan()
	{
		indeksSekarang--;
		if (indeksSekarang < 0)
		{
			indeksSekarang = DaftarKarakter.Length - 1;
		}
		UpdateTampilan();
	}

	public void OnTombolKananDitekan()
	{
		indeksSekarang++;
		if (indeksSekarang >= DaftarKarakter.Length)
		{
			indeksSekarang = 0;
		}
		UpdateTampilan();
	}

	public void OnTombolPilihDitekan()
	{
		GlobalData.PilihanKarakter = indeksSekarang;

		GetTree().ChangeSceneToFile("res://scene/world.tscn");
	}

	private void UpdateTampilan()
	{
		if (DaftarKarakter == null || DaftarKarakter.Length == 0) return;

		for (int i = 0; i < DaftarKarakter.Length; i++)
		{
			if (DaftarKarakter[i] != null)
			{
				DaftarKarakter[i].Visible = (i == indeksSekarang);
			}
		}
	}
}
