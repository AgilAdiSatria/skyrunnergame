using Godot;
using System;

public partial class ItemNyawa : Area3D
{
	[Export] public Node3D GambarNyawa;
	[Export] public GpuParticles3D EfekAmbil;
	
	private bool sudahDiambil = false;
	private GameManager gm;

	public override void _Ready()
	{
		float peluangMuncul = 10.0f; 
		float angkaAcak = (float)GD.RandRange(0.0, 100.0);
		
		if (angkaAcak > peluangMuncul)
		{
			QueueFree();
			return;
		}

		float posisiXAcak = (float)GD.RandRange(-5.0, 5.0);
		Position = new Vector3(posisiXAcak, Position.Y, Position.Z);

		BodyEntered += OnBodyEntered;

		gm = GetNodeOrNull<GameManager>("/root/World/GameManager");
	}

	public override void _Process(double delta)
	{
		if (sudahDiambil) return; 

		if (GambarNyawa != null)
		{
			RotateY(3.0f * (float)delta);
		}

		if (gm != null)
		{
			if (gm.currentHP >= gm.MaxHP)
			{
				Visible = false;
			}
			else
			{
				Visible = true;
			}
		}
	}

	private async void OnBodyEntered(Node3D body)
	{
		if (!Visible || sudahDiambil) return;

		if (body is PlayerController player) 
		{
			if (gm != null && gm.currentHP < gm.MaxHP)
			{
				sudahDiambil = true;
				
				gm.TambahDarah();

				if (GambarNyawa != null) GambarNyawa.Visible = false;

				if (EfekAmbil != null)
				{
					EfekAmbil.Emitting = true;
					await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
				}

				QueueFree();
			}
		}
	}
}
