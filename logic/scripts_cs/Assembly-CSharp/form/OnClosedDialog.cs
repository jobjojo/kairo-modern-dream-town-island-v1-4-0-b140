namespace form;

public class OnClosedDialog
{
	public enum RESULT_ID
	{
		NONE = -1,
		YES = 0,
		NO = 1,
		MAX = 2
	}

	public RESULT_ID ResultId { get; private set; }

	public int Uid { get; private set; }

	public OnClosedDialog(RESULT_ID resultId, int uid)
	{
	}
}
