using Godot;
using System;

public partial class StartButton : Button
{
	public override void _Pressed(){
		GetTree().ChangeSceneToFile("res://scene/menu_pilih_karakter.tscn");
	}
}
