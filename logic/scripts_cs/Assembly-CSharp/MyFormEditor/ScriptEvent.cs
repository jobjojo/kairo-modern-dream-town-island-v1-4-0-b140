namespace MyFormEditor;

public class ScriptEvent
{
	public bool IsWaitForClick { get; private set; }

	public int WaitFrame { get; private set; }

	public int EventId { get; private set; }

	public int EventIdEnd { get; private set; }

	public ScriptEvent(int waitFrame, bool isWaitForClick, int eventId = -1, int eventIdEnd = -1)
	{
	}
}
