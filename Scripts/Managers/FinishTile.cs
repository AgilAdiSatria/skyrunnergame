using Godot;
using System;

public partial class FinishTile : Node3D
{
	public void _on_area_finish_body_entered(Node3D body)
	{
		if (body is PlayerController) 
		{
			GameManager GM = GetNodeOrNull<GameManager>("/root/World/GameManager");
			if (GM != null)
			{
				GM.LevelComplete();
			}
		}
	}
}
