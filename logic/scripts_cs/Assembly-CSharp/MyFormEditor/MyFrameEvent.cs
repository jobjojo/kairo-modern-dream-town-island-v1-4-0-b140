namespace MyFormEditor;

public class MyFrameEvent
{
	private int seId_;

	private int frameId_;

	private bool isStop_;

	private int eventId_;

	private int gotoEventId_;

	private bool isEnd_;

	private bool isWait_;

	private int waitFrame_;

	private bool isJingle_;

	public int frameId => 0;

	public int eventId => 0;

	public int seId => 0;

	public int gotoEventId => 0;

	public bool isStop => false;

	public bool IsEnd
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsWait => false;

	public int WaitFrame => 0;

	public bool IsJingle => false;

	public MyFrameEvent(int frameId, int eventId, int gotoEventId, bool isStop, bool isEnd = false, int seId = -1, bool isWait = false, int waitFrame = 1, bool isJingle = false)
	{
	}
}
