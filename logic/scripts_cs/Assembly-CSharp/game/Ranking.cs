using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Ranking : BaseGame, ISerializable
{
	public RankingData data_;

	public int bestRank_;

	public int winYear_;

	public ChipModelData modelData_;

	public void Init(RankingData data)
	{
	}

	public bool IsMax()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
