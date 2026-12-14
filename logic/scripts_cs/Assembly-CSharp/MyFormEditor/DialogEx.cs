namespace MyFormEditor;

public class DialogEx : DialogBase
{
	public DialogEx(string message, DIALOG_TYPE dialogType = DIALOG_TYPE.YES_NO, params string[] buttonTexts)
		: base((string)null, DIALOG_TYPE.OK, (string[])null)
	{
	}
}
