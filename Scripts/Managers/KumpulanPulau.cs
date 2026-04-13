using Godot;
using System;

public partial class KumpulanPulau : Node3D
{
	public override void _Ready()
	{
		foreach (Node child in GetChildren())
		{
			if (child is Node3D island)
			{
				if (GD.Randf() > 0.5f)
				{
					island.Visible = false;
					continue;
				}

				float pengaliAcak = (float)GD.RandRange(0.8, 1.3);
				island.Scale = island.Scale * pengaliAcak;

				Vector3 rotasi = island.RotationDegrees;
				rotasi.Y = (float)GD.RandRange(0, 360);
				island.RotationDegrees = rotasi;

				Vector3 posisi = island.Position;
				posisi.X += (float)GD.RandRange(-2.0, 2.0);
				posisi.Y += (float)GD.RandRange(-5.0, 5.0);
				posisi.Z += (float)GD.RandRange(-20.0, 20.0);
				island.Position = posisi;
			}
		}
	}
}
