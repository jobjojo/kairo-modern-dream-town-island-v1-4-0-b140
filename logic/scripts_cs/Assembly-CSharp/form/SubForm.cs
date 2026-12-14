using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class SubForm : MyFormBase
{
	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_MINI_DIALOG = 2;

	public const int TYPE_SYSTEM_MENU = 3;

	public const int TYPE_CONFIG = 4;

	public const int TYPE_NO_MYMENU = 6;

	public int type_;

	private static readonly int[][] softLabels_;

	private int x_;

	private int y_;

	private int frame_;

	private bool untilActiveHide_;

	private int jingle_;

	private string text_;

	public int value1_;

	public int wait_;

	public int dialogId_;

	public long touchInvalidTime_;

	private int select_;

	private int selected_;

	private int scrollValue_;

	private int page_;

	private string[] selectButtons_;

	private int saveState_;

	public override string ToString()
	{
		return null;
	}

	public SubForm()
		: base(0)
	{
	}

	public SubForm(int type, int x = 0, int y = 0)
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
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

	public void SetSoftLabel(int state)
	{
	}

	private void DrawBlackBack(Graphics g)
	{
	}

	public bool IsViewSoftLabel()
	{
		return false;
	}

	public static SubForm MakeDialog(string text)
	{
		return null;
	}

	public static SubForm MakeDialog(string text, string buttons, int defaultSelect = 0)
	{
		return null;
	}

	public static SubForm MakeNoMymenu(string text)
	{
		return null;
	}

	private void InitDialog(string text, string buttons)
	{
	}

	private bool UpdateDialog()
	{
		return false;
	}

	private void DrawDialog(Graphics g)
	{
	}

	private bool UpdateSave()
	{
		return false;
	}

	public static SubForm MakeMiniDialog(string text)
	{
		return null;
	}

	public bool UpdateMiniDialog()
	{
		return false;
	}

	public void DrawMiniDialog(Graphics g)
	{
	}
}
