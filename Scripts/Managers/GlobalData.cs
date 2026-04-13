using Godot;
using System;

public partial class GlobalData : Node
{
	public static int PilihanKarakter = 0;
	
	public static int LevelSaatIni = 1;
	public static int SkorSaatIni = 0;
	
	public static float DapatkanKecepatan()
	{
		if (LevelSaatIni == 1) return 10.0f;
		if (LevelSaatIni == 2) return 13.0f;
		return 16.0f;
	}
	
	public static int DapatkanMaksimalDrone()
	{
		if (LevelSaatIni == 1) return 1; 
		return 2; 
	}
	
	public static int DapatkanTargetSkor()
	{
		if (LevelSaatIni == 1) return 200;
		if (LevelSaatIni == 2) return 500;
		return 1000; 
	}

	
	public static int PeluangObstacle()
	{
		if (LevelSaatIni == 1) return 20;
		if (LevelSaatIni == 2) return 30;
		return 85;
	}

	public static int PeluangLubang()
	{
		if (LevelSaatIni == 1) return 0; 
		if (LevelSaatIni == 2) return 25;
		return 50;
	}
}
