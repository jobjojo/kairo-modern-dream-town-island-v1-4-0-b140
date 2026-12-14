using System.Collections.Generic;
using kairo.unity.ui;

namespace MyFormEditor;

public class FormEditorGamePad
{
	public enum ID
	{
		SOFT1 = 0,
		SOFT2 = 1,
		SOFT3 = 2,
		SOFT4 = 3,
		SOFTM = 4,
		WEB = 5,
		UP = 6,
		DOWN = 7,
		LEFT = 8,
		RIGHT = 9,
		SELECT = 10,
		DEBUG = 11,
		SKIP = 12,
		DIALOG = 13,
		HITTEST = 14,
		SLOW = 15,
		OPTION = 16,
		LAYOUT = 17,
		PAUSE = 18,
		CAPTCHA = 19,
		HIDE = 20,
		PAD_ON = 21,
		PAD_OFF = 22,
		INFO = 23,
		PROFILE = 24,
		MAX = 25
	}

	internal static int TEX_BG_SHOW;

	internal static int TEX_BG_HIDE1;

	internal static int TEX_BG_HIDE2_TOP;

	internal static int TEX_BG_HIDE2_BOTTOM;

	internal static int TEX_BUTTON;

	internal static int TEX_BUTTON_L;

	internal static int TEX_BUTTON_H;

	internal static int TEX_SBUTTON;

	internal static int TEX_SBUTTON_L;

	internal static int TEX_SBUTTON_H;

	internal static int TEX_UP_L;

	internal static int TEX_DOWN_L;

	internal static int TEX_LEFT_L;

	internal static int TEX_RIGHT_L;

	internal static int TEX_SELECT_L;

	internal static int TEX_KAIRO1;

	internal static int TEX_KAIRO2;

	internal static int TEX_COPYLIGHT;

	internal static int TEX_COPYLIGHT_EN;

	internal static int TEX_PAD_ON;

	internal static int TEX_PAD_OFF;

	internal static int TEX_SOFT1_FRAME;

	internal static int TEX_SOFT2_FRAME;

	internal static int TEX_AM;

	internal static int TEX_PM;

	internal static int TEX_0;

	internal static int TEX_1;

	internal static int TEX_2;

	internal static int TEX_3;

	internal static int TEX_4;

	internal static int TEX_5;

	internal static int TEX_6;

	internal static int TEX_7;

	internal static int TEX_8;

	internal static int TEX_9;

	internal static int TEX_COLON;

	internal static int TEX_BATTERY0;

	internal static int TEX_BATTERY1;

	internal static int TEX_BATTERY2;

	internal static int TEX_BATTERY3;

	internal static int TEX_BATTERY4;

	internal static int TEX_BATTERY5;

	internal static int TEX_BATTERY6;

	internal static int TEX_BATTERY7;

	internal static int TEX_BATTERY8;

	internal static int TEX_BATTERY9;

	internal static int TEX_BATTERY10;

	internal static int TEX_BATTERY11;

	internal static int TEX_BATTERY12;

	internal static int TEX_BATTERY13;

	internal static int TEX_BATTERY_CHARGE;

	internal static Texture[] TEXTURES;

	internal static Dictionary<ID, int[]> COMPONENTS;

	internal static int C_L;

	internal static int C_R;

	internal static int C_T;

	internal static int C_B;

	internal static int C_TEX;

	internal static int C_TEX_ON;

	internal static int C_TEX_HIDE;

	public static void AddTouch(Graphics g, float x, float y, ID id)
	{
	}

	public static void AddTouch(Graphics g, float x, float y, ID id, int value)
	{
	}

	public static void AddTouch(Graphics g, float x, float y, ID id, int value, bool enable)
	{
	}
}
