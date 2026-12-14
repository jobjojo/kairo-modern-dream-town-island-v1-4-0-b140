using MyFormEditor;
using data;

namespace form;

public class SubFormDialogSave : SubFormDialogSub
{
	public SubFormDialogSave(string msg = "")
		: base(DialogData.ID._0, null)
	{
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	protected override void UpdateKeyFrame()
	{
	}
}
