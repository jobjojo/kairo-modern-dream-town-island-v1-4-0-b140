using UnityEngine;
using kairo.unity.ui;

namespace MyFormEditor;

public static class Shape
{
	public enum CORNER_ID
	{
		NONE = 0,
		UP_LEFT = 1,
		UP_RIGHT = 2,
		DOWN_LEFT = 4,
		DOWN_RIGHT = 8,
		MAX = 255
	}

	public static float ExpandNineSlice { get; set; }

	public static void DrawBox(kairo.unity.ui.Graphics g, float x, float y, float w, float h, params int[] colors)
	{
	}

	public static void DrawBox(kairo.unity.ui.Graphics g, float x, float y, float w, float h, bool isFillRect, params int[] colors)
	{
	}

	public static void DrawBoxRoundedCorners(kairo.unity.ui.Graphics g, float x, float y, float width, float height, bool isFillRect, int radius, params int[] colors)
	{
	}

	public static void DrawBoxRoundedCorners(kairo.unity.ui.Graphics g, float x, float y, float width, float height, bool isFillRect, int radius, CORNER_ID roundedCornerId, params int[] colors)
	{
	}

	public static void DrawRect(kairo.unity.ui.Graphics g, float x, float y, float w, float h, params int[] colors)
	{
	}

	public static void DrawParallelogram(kairo.unity.ui.Graphics g, float x, float y, float w, float h, int color)
	{
	}

	public static void DrawNineSlice(kairo.unity.ui.Graphics g, Image image, float x, float y, float width, float height, int u = 0, int v = 0, int swidth = -1, int sheight = -1, float expand = 0f, int rightChipWidth = -1, int leftChipWidth = -1, int topChipHeight = -1, int bottomChipHeight = -1)
	{
	}

	private static void DrawImageForNineSlice(kairo.unity.ui.Graphics g, Image image, float x, float y, int u, int v, int width, int height)
	{
	}

	private static void DrawImageForNineSlice(kairo.unity.ui.Graphics g, Image image, float dx, float dy, float width, float height, int sx, int sy, int swidth, int sheight)
	{
	}

	public static void FillGradationRectV(kairo.unity.ui.Graphics g, float x, float y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static void FillGradationRectH(kairo.unity.ui.Graphics g, float x, float y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static int ExchangeColor(Color color)
	{
		return 0;
	}
}
