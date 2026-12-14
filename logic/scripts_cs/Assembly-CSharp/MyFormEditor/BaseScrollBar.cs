using kairo.unity.surface;
using kairo.unity.ui;

namespace MyFormEditor;

public class BaseScrollBar
{
	protected enum STATE
	{
		STAY = 0,
		DRAG = 1
	}

	private Rect touchRectBar_;

	protected STATE state_;

	protected int scrollValue_;

	private int touchPaddingLeft_;

	private int touchPaddingTop_;

	private int touchPaddingRight_;

	private int touchPaddingBottom_;

	private int selectingNum_;

	public int Width { get; protected set; }

	public int Height { get; protected set; }

	public virtual int MaxNum { get; set; }

	public ScrollList.OrientationId Orientation { get; protected set; }

	public virtual int SelectingNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public BaseScrollBar(int width, int height)
	{
	}

	public bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	protected virtual bool OnTouchDown(TouchEvent e)
	{
		return false;
	}

	private void OnTouchDrag(TouchEvent e)
	{
	}

	public virtual bool Update()
	{
		return false;
	}

	protected void DragScrollBar(TouchEvent e)
	{
	}

	private void OnTouchLost(TouchEvent e)
	{
	}

	public virtual void Draw(Graphics g, float x, float y, int touchPaddingLeft = 8, int touchPaddingTop = 8, int touchPaddingRight = 8, int touchPaddingBottom = 8)
	{
	}
}
