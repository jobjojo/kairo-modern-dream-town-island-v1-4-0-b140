namespace data;

public class ItemData : BaseData
{
	public enum TYPE
	{
		CITIZEN = 0,
		BUILDING = 1,
		OTHER = 2,
		SEEDS = 3,
		BUILDING_AND_CITIZEN = 4
	}

	public enum CATEGORY
	{
		OTHER = 0,
		BUILDING_LAND_PRICE = 1,
		BUILDING_POPULAR = 2,
		BUILDING_COMFORTABLE_LIVING = 3,
		BUILDING_VISIT_PRICE = 4,
		CITIZEN_PARAM_1 = 5,
		CITIZEN_PARAM_2 = 6,
		CITIZEN_PARAM_3 = 7,
		CITIZEN_PARAM_4 = 8,
		CITIZEN_CURE = 9,
		BUILDING_RANK_UP = 10,
		CITIZEN_FRIENDSHIP = 11,
		CITIZEN_MONEY = 12,
		CITIZEN_FIRED = 13,
		RENAME = 14,
		ALL_CITIZEN_PARAM_1 = 15,
		ALL_CITIZEN_PARAM_2 = 16,
		ALL_CITIZEN_PARAM_3 = 17,
		ALL_CITIZEN_PARAM_4 = 18
	}

	public string name_ { get; private set; }

	public int type_ { get; private set; }

	public int category_ { get; private set; }

	public int icon_ { get; private set; }

	public int haveNum_ { get; private set; }

	public int value_ { get; private set; }

	public bool isPossibleDevelop_ { get; private set; }

	public int[][] developTermScript_ { get; private set; }

	public int developProgressMax_ { get; private set; }

	public int[] developCostList_ { get; private set; }

	public int purchasePointId_ { get; private set; }

	public int purchasePointValue_ { get; private set; }

	public string useItemFukidashi_ { get; private set; }

	public string intro_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public bool IsType(TYPE type)
	{
		return false;
	}

	public bool IsCategory(CATEGORY category)
	{
		return false;
	}

	public bool IsCitizenItem()
	{
		return false;
	}

	public bool IsBuildingItem()
	{
		return false;
	}

	public bool IsAllCitizenItem()
	{
		return false;
	}

	public bool IsPossibleUse()
	{
		return false;
	}
}
