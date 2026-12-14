using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Matching : BaseGame, ISerializable
{
	public MatchingData data_;

	public bool isComplete_;

	public void Init(MatchingData data)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static int GetMatchingNum(ChipModelData modelData)
	{
		return 0;
	}
}
