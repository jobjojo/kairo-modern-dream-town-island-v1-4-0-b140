namespace data;

public class FukidashiData : BaseData
{
	public enum ID
	{
		NONE = -1,
		SatisfactionMax = 0,
		NoneWay = 1,
		GoToHome = 2,
		AfterMeal = 3,
		StayHome = 4,
		StartWork = 5,
		Aura = 6,
		Recruit_Success = 7,
		Recruit_Failed = 8,
		PrevHouse = 9,
		PrevHouseNG = 10,
		PrevHouseOK = 11,
		Rush = 12,
		TalkA1 = 13,
		TalkB1 = 14,
		Sick = 15,
		Tired = 16,
		LeaveTown = 17,
		ParkA1 = 18,
		ParkB1 = 19,
		ParkA2 = 20,
		ParkB2 = 21,
		PhoneA1 = 22,
		PhoneB1 = 23,
		PhoneA2 = 24,
		PhoneB2 = 25,
		GoingOut = 26,
		GoToWork = 27,
		GoRecruit = 28,
		Post = 29,
		Tour_Ret_Bad = 30,
		Tour_Ret_Good = 31,
		Invite = 32,
		Invite_Ret_OK = 33,
		Invite_Ret_NG = 34,
		MatchingFailed = 35,
		Sleep = 36,
		NoMoney = 37,
		NoJob = 38,
		WantPropose = 39,
		Evening = 40,
		Bad_Weather = 41,
		Leave_Happy = 42,
		Leave_Adult = 43,
		Leave_Child = 44,
		Deal_Success = 45,
		Deal_Failed = 46,
		Deal_PreResult = 47,
		Contest_Judge = 48,
		Work_Failed = 49,
		Born_Baby_Failed = 50
	}

	public string[] textList_ { get; private set; }

	public override void NewGame()
	{
	}

	public static FukidashiData GetData(ID id)
	{
		return null;
	}

	public static string GetRandText(ID id)
	{
		return null;
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
