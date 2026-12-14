namespace data;

public class MedalData : BaseData
{
	public enum TYPE
	{
		GO_OUT_NUM = 0,
		EATING_NUM = 1,
		BIG_PURCHASE_NUM = 2,
		TOURIST_NUM = 3,
		FRIEND_NUM = 4,
		PROPOSE_SUCCESS_NUM = 5,
		WEDDING_NUM = 6,
		BORN_BABY_NUM = 7,
		AGED_NUM = 8,
		TOTAL_SALES = 9,
		REBUILDING_NUM = 10,
		HAPPINESS_MAX_NUM = 11,
		STOCK_PRICE = 12,
		WITH_PET_COUNT = 13,
		USE_VEHICLE_COUNT = 14,
		TOWN_REVITALIZATION_COUNT = 15,
		LIVING_COUNT = 16,
		AURA_COUNT = 17,
		USE_PRODUCT_COUNT = 18,
		NATURE_NUM = 19,
		DECORATION_NUM = 20,
		CITIZEN_LEVEL_MAX_COUNT = 21,
		TOWN_RANK = 22,
		BUILDING_TARGET_COMPLETE_RATE = 23,
		PRODUCT_VEHICLE_FIND_RATE = 24,
		PRODUCT_PET_FIND_RATE = 25,
		PRODUCT_GOODS_FIND_RATE = 26
	}

	public string name_ { get; private set; }

	public string word_ { get; private set; }

	public int type_ { get; private set; }

	public int priority_ { get; private set; }

	public int rank_ { get; private set; }

	public int cond_ { get; private set; }

	public string condText_ { get; private set; }

	public int reward_ { get; private set; }

	public int[][] termScript_ { get; private set; }

	public bool isDummy_ { get; private set; }

	public string intro_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
