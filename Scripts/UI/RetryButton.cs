using Godot;
using System;

public partial class RetryButton : Button
{
	public override void _Pressed(){
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}
}
