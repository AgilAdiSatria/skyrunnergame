using Godot;
using System;

public partial class FloorTile : Node3D
{
	[Export] public MeshInstance3D MeshJembatan;
	
	private AnimationPlayer animasiRiak;
	private StandardMaterial3D materialJembatan;
	
	private Texture2D teksturBecek;
	
	public override void _Ready()
	{
		animasiRiak = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
		
		if (MeshJembatan != null)
		{
			var mat = MeshJembatan.MaterialOverride;
			if (mat is StandardMaterial3D)
			{
				materialJembatan = (StandardMaterial3D)mat;
				
				teksturBecek = materialJembatan.RoughnessTexture;
			}
		}
		
		SetModeBasah(false);
	}

	public void SetModeBasah(bool basah)
	{
		if (materialJembatan != null)
		{
			if (basah)
			{
				materialJembatan.RoughnessTexture = teksturBecek;
				materialJembatan.NormalEnabled = true;           
			}
			else
			{
				materialJembatan.RoughnessTexture = null;        
				materialJembatan.NormalEnabled = false;         
			}
		}
		
		if (animasiRiak != null)
		{
			if (basah)
			{
				animasiRiak.Play("RiakHujan");
			}
			else
			{
				animasiRiak.Stop();
			}
		}
	}
}
