using Godot;
using System;

public partial class ExitButton : Button
{
	public override void _Pressed()
	{
		GD.Print("Keluar dari Game...");
		GetTree().Quit();
	}
}
