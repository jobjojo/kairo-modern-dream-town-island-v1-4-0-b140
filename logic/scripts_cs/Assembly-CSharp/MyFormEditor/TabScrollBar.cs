using kairo.unity.ui;

namespace MyFormEditor;

public class TabScrollBar : BaseScrollBar
{
	public int ColorBg { get; private set; }

	public int ColorBgSelect { get; private set; }

	public int ColorFrame { get; private set; }

	public int ColorFrameSelect { get; private set; }

	public TabScrollBar(int width, int height, int maxNum, int colorBg, int colorBgSelect, int colorFrame, int colorFrameSelect)
		: base(0, 0)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public bool AddScroll(int addNum)
	{
		return false;
	}

	public override void Draw(Graphics g, float x, float y, int touchPaddingLeft = 0, int touchPaddingTop = 0, int touchPaddingRight = 0, int touchPaddingBottom = 0)
	{
	}
}
