using Godot;
using System;
using System.Collections.Generic;

public partial class LevelGenerator : Node3D
{
	[ExportGroup("Level Settings")]
	[Export] public PackedScene FloorTileScene;
	[Export] public PackedScene JalanLubangScene;
	[Export] public int InitialTiles = 12;
	[Export] public float TileLength = 30.0f;
	
	private List<Node3D> activeTiles = new List<Node3D>();
	private Node3D player;
	private float nextSpawnZ = 30.0f;
	
	public bool SedangHujan = false; 
	private Random randomizer = new Random();
	
	public override void _Ready()
	{
		player = GetNodeOrNull<Node3D>("../Player");

		if (player != null)
		{
			for (int i = 0; i < InitialTiles; i++)
			{
				SpawnTile(true); 
			}
		}
	}

	public override void _Process(double delta)
	{
		if (player == null) return;

		if (player.GlobalPosition.Z < nextSpawnZ + (InitialTiles * TileLength) - 35)
		{
			SpawnTile(false);
			DeleteOldTile();
		}
	}

	private void SpawnTile(bool paksaNormal)
	{
		Node3D tile = null;
		
		int peluangLubang = GlobalData.PeluangLubang();
		
		int dadu = randomizer.Next(0, 100);

		if (!paksaNormal && JalanLubangScene != null && dadu < peluangLubang)
		{
			tile = JalanLubangScene.Instantiate<Node3D>();
		}
		else
		{
			if (FloorTileScene != null)
			{
				tile = FloorTileScene.Instantiate<Node3D>();
			}
		}

		if (tile == null) return;

		AddChild(tile);
		tile.GlobalPosition = new Vector3(0, 0, nextSpawnZ);
		
		if (SedangHujan && tile is FloorTile lantai)
		{
			lantai.SetModeBasah(true);
		}
		
		nextSpawnZ -= TileLength;
		activeTiles.Add(tile);
	}

	private void DeleteOldTile()
	{
		if (activeTiles.Count > 0)
		{
			Node3D oldTile = activeTiles[0];
			activeTiles.RemoveAt(0);
			oldTile.QueueFree();
		}
	}
	
	public List<Node3D> DapatkanSemuaJembatanAktif()
	{
		return activeTiles;
	}
}
