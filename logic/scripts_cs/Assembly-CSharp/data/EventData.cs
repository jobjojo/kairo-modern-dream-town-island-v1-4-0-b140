namespace data;

public class EventData : BaseData
{
	public enum ID
	{
		NONE = -1,
		YEARLY_EVENT = 0,
		RANKING = 1,
		RANKING_GOOD = 2,
		RANKING_BAD = 3,
		RANKING_NG = 4,
		TRADE_POINT = 5,
		GET_RENT_MONEY = 6,
		USE_POINT_ERROR = 7,
		GET_DIVIDENT = 8,
		INVITE_01 = 9,
		INVITE_02 = 10,
		INVITE_03 = 11,
		INVITE_04 = 12,
		DEAL_START = 13,
		DEAL_NG = 14,
		DEAL_CN = 15,
		RECRUIT_SUCCESS = 16,
		RECRUIT_FAILED = 17,
		TEST1 = 18,
		CONTEST_SICK = 19,
		WEDDING_NONE_MONEY = 20,
		ITEM_PURCHASE = 21,
		OPEN_REQUEST_MENU = 22,
		PRE_CITIZEN_NO_48_WOMAN = 23,
		PRE_CITIZEN_NO_1_MAN = 24,
		CITIZEN_ROUTE_FAILED = 25
	}

	public string name_ { get; private set; }

	public bool skip_ { get; private set; }

	public bool once_ { get; private set; }

	public int[][] termScript { get; private set; }

	public int[][] execScript { get; private set; }

	public override void NewGame()
	{
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
