using kairo.unity.ui;

namespace MyFormEditor;

public class ScrollBar : BaseScrollBar
{
	private int maxNum_;

	private int selectingNum_;

	public override int MaxNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int ColorBar { get; private set; }

	public int ColorBg { get; private set; }

	public int ColorBorder { get; private set; }

	public ScrollBar(ScrollList.OrientationId orientation, int width, int height, int maxNum, int colorBar, int colorBg, int colorBorder)
		: base(0, 0)
	{
	}

	public override void Draw(Graphics g, float x, float y, int touchPaddingLeft = 8, int touchPaddingTop = 8, int touchPaddingRight = 8, int touchPaddingBottom = 8)
	{
	}

	public bool AddScroll(int addNum)
	{
		return false;
	}

	public void DrawScrollBar(Graphics g, float x, float y, int width, int height, int maxNum, int numView, int pos, int alpha, int colorBar, int colorBg, int colorBorder, int lineHeight)
	{
	}
}
