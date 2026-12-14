namespace data;

public class BuildingLevelData : BaseData
{
	public int value_ { get; private set; }

	public int bigPurchaseRate_ { get; private set; }

	public int satisfaction_ { get; private set; }

	public static int GetLevelMax()
	{
		return 0;
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
