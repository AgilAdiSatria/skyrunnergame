using Godot;
using System;

public partial class ObjectSpawner : Node3D
{
	[ExportGroup("Spawner Settings")]
	[Export] public PackedScene[] ListRintangan;
	[Export] public float SpawnInterval = 0.5f;

	private float timer = 0.0f;
	private Node3D player;

	public override void _Ready()
	{
		player = GetNodeOrNull<Node3D>("../Player");
	}

	public override void _Process(double delta)
	{
		timer += (float)delta;
		
		if (timer > SpawnInterval)
		{
			SpawnObstacle();
			timer = 0.0f;
		}
	}

	private void SpawnObstacle()
	{
		if (ListRintangan == null || ListRintangan.Length == 0) return;
		if (player == null) return;

		int randomIndex = GD.RandRange(0, ListRintangan.Length - 1);
		PackedScene sceneTerpilih = ListRintangan[randomIndex];

		Node3D newObs = sceneTerpilih.Instantiate<Node3D>();
		AddChild(newObs);

		int randomLane = GD.RandRange(-1, 1);
		float spawnZ = player.GlobalPosition.Z - 30.0f;

		newObs.GlobalPosition = new Vector3(randomLane * 3.0f, 0.5f, spawnZ);
	}
}
