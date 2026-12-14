using form;
using kairo.unity.surface;
using kairo.unity.ui;

namespace MyFormEditor;

public class DialogBase : SubFormEx
{
	public enum DIALOG_TYPE
	{
		OK = 0,
		YES_NO = 1,
		MAX = 2
	}

	private const int BUTTON_W = 80;

	protected int windowW_;

	protected int windowH_;

	private string message_;

	private string[] buttonTexts_;

	private DIALOG_TYPE dialogType_;

	private Key.ID selectingKeyId_;

	private Key.ID mouseOverKeyId_;

	private EffectSelectKeyFocus effectSelect_;

	private Finger finger_;

	public OnClosedDialog.RESULT_ID ResultId { get; private set; }

	public DialogBase(string message, DIALOG_TYPE dialogType = DIALOG_TYPE.YES_NO, params string[] buttonTexts)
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

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	private void UpdateTouch()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void DrawButton(Graphics g, string text, int windowX, int windowY, int windowW, int windowH, int buttonX, Key.ID keyId, ref bool isHitMouse)
	{
	}

	public virtual void OnDrawButton(Graphics g, MenuEx.BUTTON_ID buttonId, int x, int y)
	{
	}

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	private void UpdateScroll()
	{
	}
}
