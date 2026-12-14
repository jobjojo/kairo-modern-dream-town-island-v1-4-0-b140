using data;
using java.io;
using kairo.unity.util;

namespace game;

public class YearlyScore : BaseGame, ISerializable
{
	public YearlyScoreData data_;

	public int lastYearPts_;

	public void Init(YearlyScoreData data)
	{
	}

	public int GetValue()
	{
		return 0;
	}

	public void SetLastYearValue()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static void BackUpScore()
	{
	}
}
