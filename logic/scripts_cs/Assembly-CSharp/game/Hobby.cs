using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Hobby : BaseGame, ISerializable
{
	public HobbyData data_;

	public bool isFind_;

	public int count_;

	public static int COUNT_MAX;

	public void Init(HobbyData data)
	{
	}

	public void AddCount()
	{
	}

	public int GetFindRate()
	{
		return 0;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
