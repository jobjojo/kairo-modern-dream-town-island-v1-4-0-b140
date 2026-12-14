using System;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;

namespace MyFormEditor;

public class MySprite
{
	protected Image image_;

	protected Seb seb_;

	protected Pos pos_;

	private int offsetX_;

	private int offsetY_;

	protected int u_;

	protected int v_;

	protected int uW_;

	protected int vH_;

	private int textLimitWidth_;

	private Pos plusTextPos_;

	private Pos plusTextPosPushing_;

	private Image[] images_;

	private Key.STATE touchId_;

	private int touchValue_;

	private string strText_;

	private int fontColor_;

	private bool bButton_;

	private int sebFrame_;

	private bool bPushing_;

	private int buttonFrame_;

	private int buttonFramePushing_;

	private bool bTextBold_;

	private bool bTextCenter_;

	private int textBoldColor_;

	private int alpha_;

	private bool bVisible_;

	protected int width_;

	protected int height_;

	public MySprite()
	{
	}

	public MySprite(Image image)
	{
	}

	public MySprite(Seb seb, Image[] images, bool bButton = false)
	{
	}

	private void UpdateUv()
	{
	}

	public void UpdatePosCenter()
	{
	}

	public void SetAlpha(int alpha)
	{
	}

	public void SetTextBold(bool bBold, int color)
	{
	}

	public void SetTextCenter(bool bCenter)
	{
	}

	public void SetSebFrame(int frame)
	{
	}

	public void SetSebFrameForButton(int buttonFrame, int buttonFramePushing)
	{
	}

	public int GetTouchValue()
	{
		return 0;
	}

	public virtual void SetImage(Image image)
	{
	}

	public void SetText(string strText, int fontColor, int plusX = 0, int plusY = 0, int textLimitWidth = -1, int plusXPushing = -1, int plusYPushing = -1)
	{
	}

	public bool Update(Vector<TouchEvent> touchEvent = null)
	{
		return false;
	}

	public void SetTouch(Key.STATE id, int value = 0)
	{
	}

	public virtual void SetPos(Pos pos)
	{
	}

	public void SetX(float x)
	{
	}

	public void SetY(float y)
	{
	}

	public int GetX()
	{
		return 0;
	}

	public int GetY()
	{
		return 0;
	}

	public void SaveOrLoad(IDisposable stream)
	{
	}

	public void SetUV(int u, int v, int uW, int vH)
	{
	}

	public int GetOriginalWidth()
	{
		return 0;
	}

	public int GetWidth()
	{
		return 0;
	}

	public int GetOriginalHeight()
	{
		return 0;
	}

	public int GetHeight()
	{
		return 0;
	}

	public void SetVisible(bool bVisible)
	{
	}

	public bool IsVisible()
	{
		return false;
	}

	public void SetWidth(int width)
	{
	}

	public void SetHeight(int height)
	{
	}

	public virtual void Draw(Graphics g)
	{
	}
}
