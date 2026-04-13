using Godot;
using System;

public partial class ResumeButton : Button
{
	[Export] public Control PausePanel;
	[Export] public Control MobileControls;
	
	public override void _Pressed()
	{
		if (PausePanel != null){
			PausePanel.Visible = false;
		}
		if (MobileControls != null){
			MobileControls.Visible = true;
		}
		
		GetTree().Paused = false;
		
	}
}
