namespace data;

public class YearlyScoreRankData : BaseData
{
	public int sebFrame_ { get; private set; }

	public int pts_ { get; private set; }

	public int reward_ { get; private set; }

	public int charaNum_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public static YearlyScoreRankData GetRankData(long pts)
	{
		return null;
	}
}
