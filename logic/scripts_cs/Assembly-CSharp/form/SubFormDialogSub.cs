using MyFormEditor;
using data;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormDialogSub : SubFormDialog
{
	public delegate void callback(PUSH push);

	public enum PUSH
	{
		NONE = -1,
		YES = 0,
		NO = 1
	}

	private callback callback_;

	private bool needsWarnSe_;

	public SubFormDialogSub(DialogData.ID id, string arg, callback callback = null)
		: base(null)
	{
	}

	public SubFormDialogSub(string msg, callback callback = null)
		: base(null)
	{
	}

	private void InitDialog(string msg, callback callback = null)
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

	protected override bool OnSelectedScrollList(int id)
	{
		return false;
	}

	protected override void OnChangeSelectScrollList(int id)
	{
	}

	protected override void OnChangedPage(int page)
	{
	}

	protected override bool OnClick(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}

	public override bool OnTouch(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	protected override void OnFinish()
	{
	}

	protected override void OnTimeLineEvent(TimeLineEventId eventId)
	{
	}

	protected override void OnCreateScrollList(ScrollList scrollList, int scrollListId)
	{
	}

	public override void OnChangedKeyFocus(KeyFocusRect keyFocusRect)
	{
	}
}
