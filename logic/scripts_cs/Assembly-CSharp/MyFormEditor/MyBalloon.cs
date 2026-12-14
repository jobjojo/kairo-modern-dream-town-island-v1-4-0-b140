using System.Collections.Generic;
using UnityEngine;
using kairo.unity.graphics;
using kairo.unity.ui;

namespace MyFormEditor;

public class MyBalloon
{
	public enum Colors
	{
		Blue = -15972869,
		Red = -51144,
		Black = -14803426,
		Shadow = -5460820
	}

	public delegate void BalloonRender(kairo.unity.ui.Graphics g, float y, RectangleF left, RectangleF right);

	public delegate void BalloonRender2(kairo.unity.ui.Graphics g, float y, RectangleF left, RectangleF right, int frame);

	public const int COLOR_BLUE = -15972869;

	public const int COLOR_RED = -51144;

	public const int COLOR_BLACK = -14803426;

	public const int COLOR_SHADOW = -5460820;

	private MyTextLayout textLayout_;

	private const int MARGIN_SIZE = 4;

	private int textColor_;

	private int addLineNum_;

	private bool isFinishedOneByOne_;

	private const int WAIT_FRAME = 2;

	internal float scale2_;

	private string text_;

	private bool isTail_;

	private int leftSpace_;

	private int rightSpace_;

	private int topSpace_;

	private int bottomSpace_;

	private bool isClip_;

	private int shadowColor_;

	private bool isShadow_;

	private Seb leftSpaceSeb_;

	private int leftSpaceSebFrame_;

	private Seb rightSpaceSeb_;

	private int rightSpaceSebFrame_;

	private BalloonRender render_;

	private BalloonRender2 render2_;

	private List<Rectangle> maskList_;

	private RectangleF clip_;

	private RectangleF leftSpaceRect_;

	private RectangleF rightSpaceRect_;

	private static RectangleF Draw_tmp;

	private int frameCounter_;

	private bool isDispOneByOne_;

	private int textWidth_;

	private Font fontBuf_;

	public string Text
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int TextColor
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float Scale { get; set; }

	public Seb Seb { get; set; }

	public int FontSize { get; set; }

	public int WidthMax { get; set; }

	public int Frame { get; set; }

	public bool IsFinishedOneByOne => false;

	public int SpeedOneByOne { get; set; }

	public bool IsDispOneByOne
	{
		set
		{
		}
	}

	public int LineSpace { get; set; }

	public void ResetFrameCounter()
	{
	}

	public MyBalloon(MyBalloon balloon)
	{
	}

	public MyBalloon(string text = "", int color = -15972869)
	{
	}

	public void Init(string text, int color = -15972869)
	{
	}

	public void Init(MyBalloon from)
	{
	}

	public void Init(int width, int height, int size, int lineSpace = 0, int anchor = -1)
	{
	}

	internal void AddMask(int x, int y, int width, int height)
	{
	}

	internal void SetClip(int x, int y, int width, int height)
	{
	}

	public void SetSpace(int left, int right, int top = 0, int bottom = 0, BalloonRender render = null)
	{
	}

	public void SetSpace(int left, int right, int top, int bottom, BalloonRender2 render)
	{
	}

	public void SetSpace(Seb leftSeb, int leftFrame, Seb rightSeb, int rightFrame, int top = 0, int bottom = 0, BalloonRender render = null)
	{
	}

	public void SetSpace(Seb leftSeb, int leftFrame, Seb rightSeb, int rightFrame, int top, int bottom, BalloonRender2 render)
	{
	}

	public void SetTail(bool show)
	{
	}

	public void SetShadow(bool show, int color = -5460820)
	{
	}

	public void Update()
	{
	}

	public void Flush()
	{
	}

	public void Draw(kairo.unity.ui.Graphics g, float x, float y, int anchor = 18, int marginLeft = 0, int marginRight = 0, int marginTop = 0, int marginBottom = 0)
	{
	}

	public void Draw(kairo.unity.ui.Graphics g, float x, float y, Matrix4x4 matrix, int anchor = 18, int marginLeft = 0, int marginRight = 0, int marginTop = 0, int marginBottom = 0)
	{
	}

	private void DrawRepeat(kairo.unity.ui.Graphics g, float x, float y, int width, int height, Seb seb, int frame)
	{
	}

	private static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	private static float ClampMin(float val, float min)
	{
		return 0f;
	}

	private static float ClampMax(float val, float max)
	{
		return 0f;
	}
}
