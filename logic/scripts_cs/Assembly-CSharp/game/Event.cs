using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Event : BaseGame, ISerializable
{
	public EventData data_;

	public int execNum_;

	public int count_;

	public void Init(EventData data)
	{
	}

	public bool AlreadyExecute()
	{
		return false;
	}

	public void AddExeNum()
	{
	}

	public void AddCount()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static bool isAlreadyExecute(int eventId)
	{
		return false;
	}
}
