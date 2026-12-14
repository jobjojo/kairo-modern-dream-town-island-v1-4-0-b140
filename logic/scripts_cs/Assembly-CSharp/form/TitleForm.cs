using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class TitleForm : MyFormBase
{
	private const int STATE_MENU = 0;

	private int state_;

	private SubFormTitleSub titleSub_;

	public bool isDraw_;

	private static int[][] softLabels_;

	public override string ToString()
	{
		return null;
	}

	public TitleForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}
}
