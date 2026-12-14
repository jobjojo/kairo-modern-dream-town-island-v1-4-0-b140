using System.Collections.Generic;
using kairo.unity.surface;

namespace MyFormEditor;

public class Key
{
	public enum ID
	{
		_0 = 0,
		_1 = 1,
		_2 = 2,
		_3 = 3,
		_4 = 4,
		_5 = 5,
		_6 = 6,
		_7 = 7,
		_8 = 8,
		_9 = 9,
		ASTERISK = 10,
		POUND = 11,
		LEFT = 16,
		UP = 17,
		RIGHT = 18,
		DOWN = 19,
		SELECT = 20,
		SOFT1 = 21,
		SOFT2 = 22,
		SOFT3 = 23,
		SOFT4 = 24,
		USER1 = 25,
		USER2 = 26,
		USER3 = 27,
		BACK = 28,
		CUSTOM = 29,
		SCROLL_LIST_DRAG = 30,
		SCROLL_LIST = 31,
		MAX = 32
	}

	public enum STATE
	{
		CUSTOM_1 = 0,
		KEYCLICK = 4,
		KEYPRESS = 5,
		KEYDOWN = 6,
		KEYUP = 7,
		KEYENTER = 8,
		MAX = 9
	}

	public static Dictionary<STATE, int[]> TOUCHPARAMS;

	public const int VALUE_KEY = 65536;

	public const int VALUE_KEY_SCROLL_LIST = 131072;

	public const int VALUE_KEY_CUSTOM = 196608;

	public static Dictionary<ID, int> canvasKeyId_;

	internal static void OnTouchKeyClick(object sender, SurfaceBase surface, int id, int type, int v, TouchEvent e)
	{
	}

	internal static void OnTouchKeyDown(object sender, SurfaceBase surface, int id, int type, int v, TouchEvent e)
	{
	}

	public static void OnTouchKeyUp(object sender, SurfaceBase surface, int id, int type, int v, TouchEvent e)
	{
	}

	public static void OnTouchKeyEnter(object sender, SurfaceBase surface, int id, int type, int v, TouchEvent e)
	{
	}
}
