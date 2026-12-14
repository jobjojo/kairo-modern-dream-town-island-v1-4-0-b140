using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Contest : BaseGame, ISerializable
{
	public ContestData data_;

	public int joinCount_;

	public const int JOIN_COUNT_MAX = 9999;

	public void Init(ContestData data)
	{
	}

	public void AddJoinCount()
	{
	}

	public TrophyData GetTrophyData()
	{
		return null;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
