using java.io;
using kairo.unity.util;

namespace game;

public class HighScore : BaseGame, ISerializable
{
	public int mapId_;

	public long value_;

	public void Init(int mapId, long value)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
