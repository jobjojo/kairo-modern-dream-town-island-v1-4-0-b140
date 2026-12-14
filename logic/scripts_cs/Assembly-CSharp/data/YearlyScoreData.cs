namespace data;

public class YearlyScoreData : BaseData
{
	public enum ID
	{
		SALES = 0,
		TORIST_NUM = 1,
		LAND_PRICE = 2,
		CITIZEN_MONEY = 3,
		CITIZEN_NUM = 4,
		TOWN_RANK = 5
	}

	public string name_ { get; private set; }

	public int rate_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
