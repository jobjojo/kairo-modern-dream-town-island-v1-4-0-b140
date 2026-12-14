using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Tourist : BaseGame, ISerializable
{
	public int[] levelList_;

	public void Init()
	{
	}

	public int GetValue(TouristData.ID id)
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
