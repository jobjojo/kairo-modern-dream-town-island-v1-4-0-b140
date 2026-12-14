using java.io;
using kairo.unity.util;

namespace game;

public class Fever : BaseGame, ISerializable
{
	public enum TriggerType
	{
		None = 0,
		Happiness = 1,
		Script = 2
	}

	private static readonly string[] triggerTypeToStartText_;

	public int value_;

	public bool isActive_;

	public bool isEffect_;

	private TriggerType triggerType_;

	private int elapsedHours_;

	public int GetMax()
	{
		return 0;
	}

	public void _update()
	{
	}

	public void _executeFrameEvent()
	{
	}

	public void _executeHourlyEvent()
	{
	}

	public bool IsFever()
	{
		return false;
	}

	public void StartFever(TriggerType triggerType)
	{
	}

	public void StopFever()
	{
	}

	private bool CanStartByHappiness()
	{
		return false;
	}

	public void AddValue(int value)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
