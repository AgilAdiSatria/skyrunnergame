using Godot;
using System;

public partial class ExitButtonPause : Button
{
	public override void _Pressed()
	{
		GD.Print("Kembali ke Main Menu");
		
		GetTree().Paused = false;
		
		GetTree().ChangeSceneToFile("res://scene/main_menu.tscn");
	}
}
