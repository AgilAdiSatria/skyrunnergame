using Godot;
using System;

public partial class HudPauseButton : Button
{
	[Export] public Control PausePanel;
	[Export] public Control MobileControls;

	public override void _Pressed()
	{
		if (PausePanel != null)
		{
			PausePanel.Visible = true;
		}

		if (MobileControls != null)
		{
			MobileControls.Visible = false;
		}

		GetTree().Paused = true;
	}
}
