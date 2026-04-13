using Godot;
using System;

public partial class ItemShield : Area3D
{
	private PlayerController playerController;

	public override void _Ready()
	{
		int levelSekarang = GlobalData.LevelSaatIni;
		
		float peluangMuncul = 10.0f; 

		if (levelSekarang < 2)
		{
			QueueFree(); 
			return;
		}

		float angkaAcak = (float)GD.RandRange(0.0, 100.0);
		if (angkaAcak > peluangMuncul)
		{
			QueueFree(); 
			return;
		}

		float posisiXAcak = (float)GD.RandRange(-6.0, 6.0);
		Position = new Vector3(posisiXAcak, Position.Y, Position.Z);

		BodyEntered += OnBodyEntered;
		
		playerController = GetNodeOrNull<PlayerController>("/root/World/Player");
	}

	public override void _Process(double delta)
	{
		RotateY(2.0f * (float)delta);
		
		
		if (playerController != null)
		{
			if (playerController.shieldSaatIni >= 1)
			{
				Visible = false;
			}
			else
			{
				Visible = true;
			}
		}
	}

	private void OnBodyEntered(Node3D body)
	{
		if (!Visible) return;

		if (body is PlayerController player) 
		{
			player.TambahShield(1); 
			
			QueueFree();
		}
	}
}
