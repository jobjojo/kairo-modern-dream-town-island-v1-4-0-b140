namespace data;

public class PopUpData : BaseData
{
	public enum TYPE
	{
		NORMAL = 0,
		CITIZEN = 1,
		PROPOSE = 2
	}

	public enum ID
	{
		LIVING_CITIZEN = 0,
		PAY_BUILDING_COST = 1,
		NEW_PROPOSE = 2,
		LEAVE_CITIZEN = 3,
		PROPOSE_SUCCESS = 4,
		TOWN_REVITALIZATION = 5,
		CONDITION_BAD_HEALTH = 6,
		NEW_MISSION = 7,
		NEW_PRE_CITIZEN = 8,
		BUILDING_LEVEL_UP = 9,
		GET_PLANT = 10,
		FIND_NEW_PRE_CITIZEN = 11,
		ITEM_DEVELOP_FINISH = 12,
		CITIZEN_GET_HOBBY = 13,
		GET_ITEM_POP = 14,
		SHOP_REFLESH = 15,
		START_WEDDING = 16
	}

	public int type_ { get; private set; }

	public string text_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public bool IsType(TYPE type)
	{
		return false;
	}
}
