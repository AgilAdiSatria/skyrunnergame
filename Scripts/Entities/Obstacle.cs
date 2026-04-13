using Godot;
using System;

public partial class Obstacle : Area3D
{
	public override void _Ready()
	{
		int level = GlobalData.LevelSaatIni;
		float peluangMuncul = 100f;

		if (level == 1) peluangMuncul = 15f;
		else if (level == 2) peluangMuncul = 30f;
		else peluangMuncul = 80f;

		float angkaAcak = (float)GD.RandRange(0.0, 100.0);

		if (angkaAcak > peluangMuncul)
		{
			QueueFree();
			return;
		}

		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is PlayerController) 
		{
			if (body is PlayerController player) 
			{
				player.KenaDamage(1); 
			
				QueueFree();
			}
		}
	}
}
