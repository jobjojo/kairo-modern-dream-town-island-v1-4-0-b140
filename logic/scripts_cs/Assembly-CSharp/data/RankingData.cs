namespace data;

public class RankingData : BaseData
{
	public string name_ { get; private set; }

	public int[] landPrice_ { get; private set; }

	public int[] rewardValue_ { get; private set; }

	public int num_ { get; private set; }

	public int[][] execScript_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
