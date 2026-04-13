using Godot;
using System;

public partial class PausePanel : Panel
{
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_cancel"))
		{
			bool isPaused = GetTree().Paused;

			GetTree().Paused = !isPaused;
			
			Visible = GetTree().Paused;
		}
	}
}
