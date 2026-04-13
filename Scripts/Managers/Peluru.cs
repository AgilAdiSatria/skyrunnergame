using Godot;
using System;

public partial class Peluru : Area3D
{
	[Export] public float Kecepatan = 15.0f;
	[Export] public int Damage = 1;

	private float waktuMengejar = 0.5f; 
	private float kecepatanBelok = 2.0f;

	private double waktuHidup = 0;
	private Node3D player;
	
	private bool sudahLewat = false; 

	public override void _Ready()
	{
		GetTree().CreateTimer(3.0f).Timeout += QueueFree;
		BodyEntered += OnBodyEntered;

		player = (Node3D)GetTree().GetFirstNodeInGroup("Player");

		int level = GlobalData.LevelSaatIni;

		Kecepatan += (level * 1.0f);
		waktuMengejar = 0.2f + (level * 0.08f); 
		kecepatanBelok = 1.0f + (level * 0.3f);

		if (player != null)
		{
			LookAt(player.GlobalPosition, Vector3.Up);
		}
	}

	public override void _Process(double delta)
	{
		waktuHidup += delta;
		if (!IsInstanceValid(player)) return;
		if (!IsInsideTree()) return;
		

		if (player != null && !sudahLewat && waktuHidup < waktuMengejar)
		{
			if (GlobalPosition.Z > player.GlobalPosition.Z)
			{
				sudahLewat = true;
			}
			else
			{
				Vector3 arahKePlayer = GlobalPosition.DirectionTo(player.GlobalPosition);
				
				if (arahKePlayer.LengthSquared() > 0.01f)
				{
					Basis targetBasis = Basis.LookingAt(arahKePlayer, Vector3.Up);
					Basis = Basis.Slerp(targetBasis, kecepatanBelok * (float)delta);
				}
			}
		}

		Translate(new Vector3(0, 0, -1) * Kecepatan * (float)delta);
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is PlayerController pc)
		{
			pc.KenaDamage(Damage);
			QueueFree(); 
		}
	}
}
