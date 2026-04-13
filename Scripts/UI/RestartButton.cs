using Godot;
using System;

public partial class RestartButton : Button
{
	public override void _Pressed()
	{
		GD.Print("Mengulang Pemainan..");
		
		GetTree().Paused = false;
		
		GetTree().ReloadCurrentScene();
	}
}
