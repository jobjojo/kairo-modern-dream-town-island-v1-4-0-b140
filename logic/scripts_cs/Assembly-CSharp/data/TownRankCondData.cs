namespace data;

public class TownRankCondData : BaseData
{
	public enum TYPE
	{
		CITIZEN_NUM = 0,
		BUILD_COUNT = 1,
		LAND_PRICE = 2,
		POPULAR = 3,
		COMFORTABLE_LIVING = 4,
		TOWN_REVITALIZATION_COUNT = 5,
		PROPOSE_SUCCESS_NUM = 6,
		WEDDING_NUM = 7,
		CONTEST_WIN_COUNT = 8,
		MEDAL_COMPLETE_RATE = 9,
		MONEY = 10,
		STOCK_PRICE_PURCHASE_NUM = 11,
		TOWN_MEETING_SUCCESS_NUM = 12
	}

	public string name_ { get; private set; }

	public int type_ { get; private set; }

	public int value_ { get; private set; }

	public string intro_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
