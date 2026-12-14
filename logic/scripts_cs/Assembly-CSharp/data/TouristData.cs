namespace data;

public class TouristData : BaseData
{
	public enum ID
	{
		TOURIST_NUM = 0,
		TOURIST_MAX = 1,
		CHAIN_NUM = 2,
		DISTANCE = 3,
		MAX = 4
	}

	public string name_ { get; private set; }

	public int[][] value_ { get; private set; }

	public int[] modelIdList_ { get; private set; }

	public string intro_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
