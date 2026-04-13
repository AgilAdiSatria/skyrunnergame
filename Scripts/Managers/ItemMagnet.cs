using Godot;
using System;

public partial class ItemMagnet : Area3D
{
	public override void _Ready()
	{
		int levelSekarang = GlobalData.LevelSaatIni;
		float peluangMuncul = 15.0f;
		
		if (levelSekarang < 2 || (float)GD.RandRange(0.0, 100.0) > peluangMuncul)
		{
			QueueFree();
			return;
		}
		
		float posisiXAcak = (float)GD.RandRange(-5.0, 5.0);
		Position = new Vector3(posisiXAcak, Position.Y, Position.Z);
		
		BodyEntered += OnBodyEntered;
	}
	
	public override void _Process(double delta){
		RotateY(2.0f * (float)delta);
	}
	
	private void OnBodyEntered(Node3D body)
	{
		if(body is PlayerController player)
		{
			player.AktifkanMagnet(10.0f);
			QueueFree();
		}
	}
}
