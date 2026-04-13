using Godot;
using System;

public partial class Coin : Area3D
{
	[Export] public MeshInstance3D GambarKoin; 
	[Export] public GpuParticles3D EfekLedakan;
	
	private bool sudahDiambil = false;
	private PlayerController playerController;

	public override void _Ready()
	{
		playerController = GetNodeOrNull<PlayerController>("/root/World/Player");
		BodyEntered += OnBodyEntered;

		
		int acakJalur = GD.RandRange(0, 2); 
		
		float jarakJalur = 1.5f; 

		Vector3 posisiBaru = Position;
		
		if (acakJalur == 0) 
		{
			posisiBaru.X = -jarakJalur; 
		}
		else if (acakJalur == 1) 
		{
			posisiBaru.X = 0;           
		}
		else if (acakJalur == 2) 
		{
			posisiBaru.X = jarakJalur; 
		}
		
		Position = posisiBaru;

		if (GD.Randf() < 0.3f)
		{
			QueueFree();
		}
	}

	public override void _Process(double delta)
	{
		if (!sudahDiambil && GambarKoin != null)
		{
			RotateY(3.0f * (float)delta);
		}
		
		if(playerController != null && playerController.isMagnetAktif)
		{
			float jarakKePlayer = GlobalPosition.DistanceTo(playerController.GlobalPosition);
			
			if (jarakKePlayer < 15.0f)
			{
				float kecepatanSedot = 25.0f;
				GlobalPosition = GlobalPosition.MoveToward(playerController.GlobalPosition, kecepatanSedot * (float)delta);
			}
		}
	}

	private async void OnBodyEntered(Node3D body)
	{
		if (body is PlayerController && !sudahDiambil)
		{
			sudahDiambil = true;
			
			GameManager gm = GetNodeOrNull<GameManager>("/root/World/GameManager");
			if (gm != null)
			{
				gm.TambahSkor(1000);
			}

			if (GambarKoin != null) GambarKoin.Visible = false;

			if (EfekLedakan != null)
			{
				EfekLedakan.Emitting = true;
				
				await ToSignal(GetTree().CreateTimer(1.0f), "timeout");
			}

			QueueFree();
		}
	}
}
