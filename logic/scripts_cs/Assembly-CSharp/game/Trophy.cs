using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Trophy : BaseGame, ISerializable
{
	public TrophyData data_;

	public int haveNum_;

	public const int HAVE_NUM_MAX = 999;

	public void Init(TrophyData data)
	{
	}

	public void AddHaveNum(int value)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
