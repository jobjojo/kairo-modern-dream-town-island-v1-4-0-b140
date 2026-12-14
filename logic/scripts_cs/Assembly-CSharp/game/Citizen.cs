using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using form;
using java.io;
using kairo.unity.util;
using main;

namespace game;

public class Citizen : BaseGame, ISerializable
{
	public enum AURA
	{
		NONE = -1,
		_1 = 0
	}

	public enum RECRUIT_TYPE
	{
		AUTO = 0,
		MANUAL = 1
	}

	public delegate void callback(bool isSuccess);

	public class Request
	{
		public enum TYPE
		{
			PROPOSE = 0,
			RECRUIT = 1,
			TOWN_MEETING = 2,
			CONTEST = 3,
			MAX = 4
		}

		public TYPE type_;

		public string citizenId_;

		public int value_;

		public List<Map.Building> buildingList_;

		public Contest contest_;

		public TownMeeting townMeeting_;

		public void Init(TYPE type)
		{
		}

		public void Init(TYPE type, TownMeeting townMeeting)
		{
		}

		public void Init(TYPE type, List<Map.Building> buildingList)
		{
		}

		public void Init(TYPE type, Contest contest)
		{
		}

		public string GetText()
		{
			return null;
		}
	}

	public delegate void callback2();

	public struct CitizenRequest
	{
		public Citizen citizen_;

		public Request request_;
	}

	public class Friend : BaseGame, ISerializable
	{
		public enum LETTER
		{
			NONE = -1,
			POST = 0,
			POSTED = 1
		}

		public CitizenData data_;

		public string citizenId_;

		public int friendship_;

		public int addFriendship_;

		public bool isProposeNG_;

		public bool isExecuteProposeEvent_;

		public bool isExecuteProposePopup_;

		public int proposeWait_;

		public bool isPartner_;

		public int partnerPeriod_;

		public const int PARTNER_PERIOD_MAX = 999;

		public bool isExecuteMarryEvent_;

		public LETTER letter_;

		public const int FRIENDSHIP_MAX = 100;

		public void Init(CitizenData data, string citizenId)
		{
		}

		public void AddFriendship(int value)
		{
		}

		public bool IsFriendshipMax()
		{
			return false;
		}

		public bool IsOverProposeThreshold(bool auto)
		{
			return false;
		}

		private int GetProposeThreshold(bool auto)
		{
			return 0;
		}

		public int GetProposeSuccessRate()
		{
			return 0;
		}

		public bool IsLiving()
		{
			return false;
		}

		public Citizen GetCitizen()
		{
			return null;
		}

		public Res.RESGAUGE_IMG GetHeartGaugeImgId(Citizen partner)
		{
			return Res.RESGAUGE_IMG.GAUGE;
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Param : BaseGame, ISerializable
	{
		public CitizenParamData data_;

		public int value_;

		public int valueMax_;

		public const int VALUE_MAX = 999;

		public void Init(CitizenParamData data, int value, int valueMax)
		{
		}

		public int GetValue()
		{
			return 0;
		}

		public void AddValueMax(int value)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Product : BaseGame, ISerializable
	{
		public ProductData data_;

		public string dymmy_;

		public int haveNum_;

		public const int HAVE_NUM_MAX = 9;

		public bool isBusy_;

		public void Init(ProductData data, int haveNum)
		{
		}

		public void AddHaveNum(int value)
		{
		}

		public int GetHaveMax()
		{
			return 0;
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class VisitHistory : BaseGame, ISerializable
	{
		public ChipModelData data_;

		public int value_;

		public const int VALUE_MAX = 999;

		public void Init(ChipModelData data)
		{
		}

		public void AddValue(int value)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Letter : BaseGame, ISerializable
	{
		public string fromCitizenId_;

		public string toCitizenId_;

		public void Init(string fromCitizenId, string toCitizenId)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Diary : BaseGame, ISerializable
	{
		public CitizenDiaryData data_;

		public ChipModelData modelData_;

		public int value_;

		public CitizenData citizenData_;

		public CitizenData.AGE age_;

		public string name_;

		public int year_;

		public int season_;

		public bool isHoliday_;

		public int addHappiness_;

		public void Init(CitizenDiaryData.ID id, int addHappiness, string name)
		{
		}

		public void Init(CitizenDiaryData.ID id, int addHappiness, CitizenData citizenData, CitizenData.AGE age, string name)
		{
		}

		public void Init(CitizenDiaryData.ID id, int addHappiness, ChipModelData modelData, int value)
		{
		}

		private void _init(CitizenDiaryData.ID id, int addHappiness)
		{
		}

		public string GetText()
		{
			return null;
		}

		public string GetEffectText()
		{
			return null;
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Condition : BaseGame, ISerializable
	{
		public enum ID
		{
			TIRED = 0,
			NORMAL = 1,
			FINE = 2,
			SICK = 3
		}

		public int value_;

		public int max_;

		public int sickPeriod_;

		public int tiredPeriod_;

		public const int CONDITION_TIRED_RATE = 50;

		public static string[] CONDITION_TEXT;

		public void Init(int max)
		{
		}

		public ID GetConditionId()
		{
			return ID.TIRED;
		}

		public void SetBadCondition()
		{
		}

		public bool IsCondition(ID id)
		{
			return false;
		}

		public void ResetBadCondition()
		{
		}

		public bool IsTired()
		{
			return false;
		}

		public bool IsConditionMax()
		{
			return false;
		}

		public void AddValue(int value)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Generation : BaseGame, ISerializable
	{
		public enum TYPE
		{
			FATHER_GRAND_FATHER = 0,
			FATHER_GRAND_MOTHER = 1,
			MOTHER_GRAND_FATHER = 2,
			MOTHER_GRAND_MOTHER = 3,
			FATHER = 4,
			MOTHER = 5,
			PARTNER = 6,
			CHILD = 7,
			MAX = 8
		}

		public string name_;

		public CitizenData data_;

		public TYPE type_;

		public string citizenId_;

		public void Init(string name, CitizenData data, TYPE type, string citizenId)
		{
		}

		public bool IsType(TYPE type)
		{
			return false;
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateRequests_003Ed__166 : IEnumerable<Request>, IEnumerable, IEnumerator<Request>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Request _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Citizen _003C_003E4__this;

		Request IEnumerator<Request>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateRequests_003Ed__166(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Request> IEnumerable<Request>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[NonSerialized]
	public Map.Building workBuilding_;

	public string id_;

	public CitizenData data_;

	public CitizenPersonaliryData citizenPersonalityData_;

	public HobbyData hobbyData_;

	public int hobbyExp_;

	public string familyName_;

	public string lastName_;

	public int money_;

	public int yearlyMoney_;

	public const int YEARLY_MONEY_MAX = 999999999;

	public List<Friend> friendList_;

	public CitizenLevelData levelData_;

	public Param[] param_;

	public List<Product> productList_;

	public CitizenData.AGE age_;

	public int life_;

	public bool isLeave_;

	public int period_;

	public int PERIOD_MAX;

	public List<Generation> generationList_;

	public int generationCount_;

	public const int GENERATION_COUNT_MAX = 999;

	public List<string> talkList_;

	public List<string> communicationList_;

	public int tmpHappiness_;

	public int happiness_;

	public bool isChargeHappiness_;

	public List<Diary> diaryList_;

	public const int DIARY_LIST_MAX = 100;

	public int diaryCount_;

	public int eatingNum_;

	public int totalEatingNum_;

	public const int EATING_MAX = 999;

	public int goOutNum_;

	public int totalGoOutNum_;

	public const int GO_OUT_MAX = 999;

	public int recruitNum_;

	public const int RECRUIT_MAX = 1;

	public int workOutNum_;

	public const int WORK_OUT_MAX = 1;

	public Condition condition_;

	public List<VisitHistory> visitHistoryList_;

	public AURA aura_;

	public TownMeetingData townMeetingData_;

	public int houseModelDataIdWhenLeft_;

	public int appearCount_;

	public Citizen tmpPartnerCitizen_;

	public bool isPossibleReturn_;

	[NonSerialized]
	public bool hasRequest_;

	public void Init(CitizenData data, CitizenData.AGE age = CitizenData.AGE.ADULT)
	{
	}

	public void Init(CitizenData data, CitizenData.AGE age, string id, string familyName = "", CitizenPersonaliryData personaliryData = null, string[] excludeLastNameList = null)
	{
	}

	private void InitMoney()
	{
	}

	public void Reset()
	{
	}

	public void _executeHourlyEvent()
	{
	}

	public void _executeTimeZoneEvent()
	{
	}

	public void _executeDailyEvent()
	{
	}

	public void _executeMonthlyEvent()
	{
	}

	public void _executeYearlyEvent()
	{
	}

	public void InitName(CitizenData data, string familyName = "", string[] excludeLastNameList = null)
	{
	}

	public string GetName()
	{
		return null;
	}

	public void ChangeFamilyName(string newFamilyName)
	{
	}

	public int GetImgId(CitizenData.IMG_ID_PARTS parts)
	{
		return 0;
	}

	public List<Human.ICON> GetIconList()
	{
		return null;
	}

	public Map.Building GetWorkPlace()
	{
		return null;
	}

	public List<Map.Building> GetRecruitList()
	{
		return null;
	}

	public int GetRecruitSuccessRate(RECRUIT_TYPE recruitType, Map.Building building)
	{
		return 0;
	}

	public void StartRecruit(MyFormBase form, RECRUIT_TYPE recruitType, Map.Building building, bool isSimple, callback callback)
	{
	}

	private void ExecuteRecruit(Map.Building building, bool isSuccess)
	{
	}

	public bool AddHobby(HobbyData hobbyData)
	{
		return false;
	}

	public bool HasHobby()
	{
		return false;
	}

	public bool IsHobby(HobbyData hobbyData)
	{
		return false;
	}

	public bool IsMatchHobby(ChipModelData modelData)
	{
		return false;
	}

	public void AddHobbyExp(int value)
	{
	}

	public int GetHobbyExpMax()
	{
		return 0;
	}

	public bool IsHobbyExpMax()
	{
		return false;
	}

	public bool IsMoneyMax()
	{
		return false;
	}

	public int GetMoneyMax()
	{
		return 0;
	}

	public bool HasMoney()
	{
		return false;
	}

	public void AddMoney(int money)
	{
	}

	public int GetBaseDistance()
	{
		return 0;
	}

	public int GetDistance()
	{
		return 0;
	}

	public bool IsPossibleUseVehicle()
	{
		return false;
	}

	public bool IsPossibleSky()
	{
		return false;
	}

	public List<T> GetProductTypeList<T>(ProductData.TYPE type)
	{
		return null;
	}

	public bool HasProduct(ProductData productData)
	{
		return false;
	}

	public bool IsPossibleMakeFriend()
	{
		return false;
	}

	public bool IsFriend(string citizenId)
	{
		return false;
	}

	public Friend GetFriend(string citizenId)
	{
		return null;
	}

	public bool IsFriendshipMax(string citizenId)
	{
		return false;
	}

	public int GetAddFriendship(Citizen other)
	{
		return 0;
	}

	public int GetAddFriendship(Param param, int baseAddValue)
	{
		return 0;
	}

	public int GetFriendshipBaseAddValue()
	{
		return 0;
	}

	public List<Friend> GetSingleFriendList()
	{
		return null;
	}

	public void AddFriend(CitizenData data, string citizenId)
	{
	}

	public void AddFriendship(string citizenId, int value)
	{
	}

	public bool IsFamily(Citizen citizen)
	{
		return false;
	}

	public bool IsProductMax()
	{
		return false;
	}

	public void AddProduct(ProductData productData, int num)
	{
	}

	public List<Product> GetProductList(ProductData.TYPE type)
	{
		return null;
	}

	public bool IsAge(CitizenData.AGE age)
	{
		return false;
	}

	public int GetLifeMax()
	{
		return 0;
	}

	public bool IsLifeMax()
	{
		return false;
	}

	public void AddLife()
	{
	}

	public void Grow()
	{
	}

	public bool IsPossibleWork()
	{
		return false;
	}

	public int GetRecruitAddSuccessRate(CitizenParamData.ID id)
	{
		return 0;
	}

	public Generation GetMarriedPartner()
	{
		return null;
	}

	public bool IsSingle()
	{
		return false;
	}

	public Friend GetPartner()
	{
		return null;
	}

	public bool HasPartner()
	{
		return false;
	}

	public bool IsPartner(string partnerCitizenId)
	{
		return false;
	}

	public void SetPartner(string partnerCitizenId)
	{
	}

	public Param GetParam(CitizenParamData.ID id)
	{
		return null;
	}

	public void AddParamValue(CitizenParamData.ID id, int value, bool isPersonalityOffset, int itemNum = 1)
	{
	}

	public void AddParamValue(CitizenParamData.ID paramId, int value)
	{
	}

	public bool IsParamValueMax(CitizenParamData.ID paramId)
	{
		return false;
	}

	public int GetParamValueMax(CitizenParamData.ID paramId)
	{
		return 0;
	}

	public int[] GetParamGetRateList()
	{
		return null;
	}

	public int GetParamAvarage()
	{
		return 0;
	}

	public int GetLevel()
	{
		return 0;
	}

	public bool IsLevelMax()
	{
		return false;
	}

	public int GetLevelMax()
	{
		return 0;
	}

	public void LevelUp()
	{
	}

	public void AddTmpHappiness(int value)
	{
	}

	public void AddHappiness(int value)
	{
	}

	public bool IsHappinessMax()
	{
		return false;
	}

	public int GetHappinessMax()
	{
		return 0;
	}

	public List<Friend> GetProposeList(bool auto)
	{
		return null;
	}

	public bool IsPossiblePropose(Friend friend, bool auto)
	{
		return false;
	}

	public void ExecutePropose(MyFormBase form, Friend myFriend, callback2 callback)
	{
	}

	public bool IsPossibleMarried()
	{
		return false;
	}

	public bool IsHouseFull()
	{
		return false;
	}

	public void Married(Citizen partner)
	{
	}

	public bool IsMarried()
	{
		return false;
	}

	public void AddPartnerPeriod()
	{
	}

	public void AddGeneration(Citizen citizen, Generation.TYPE generationType)
	{
	}

	public void AddGeneration(string name, CitizenData citizenData, Generation.TYPE generationType, string citizenId)
	{
	}

	public bool IsFirstGeneration()
	{
		return false;
	}

	public void UpdateGeneration()
	{
	}

	public bool IsPossibleJoinTownMeeting()
	{
		return false;
	}

	public bool IsRequestTownMeeting(TownMeeting townMeeting)
	{
		return false;
	}

	public int GetTownMeetingAgreeRate(TownMeeting townMeeting)
	{
		return 0;
	}

	public int GetTownMeetingAgreeRatio(TownMeeting townMeeting)
	{
		return 0;
	}

	public bool IsTownMeetingAgree(TownMeeting townMeeting)
	{
		return false;
	}

	public int GetAuraRate()
	{
		return 0;
	}

	public void ResetAura()
	{
	}

	public void SetAura(AURA aura)
	{
	}

	public bool HasAura()
	{
		return false;
	}

	public bool HasAura(AURA aura)
	{
		return false;
	}

	public void AddDiary(CitizenDiaryData.ID diaryId, int addHappiness, string name)
	{
	}

	public void AddDiary(CitizenDiaryData.ID diaryId, int addHappiness, CitizenData citizenData, CitizenData.AGE age, string name)
	{
	}

	public void AddDiary(CitizenDiaryData.ID diaryId, int addHappiness, ChipModelData modelData, int value = -1)
	{
	}

	private void _addDiary(Diary diary)
	{
	}

	public void AddEatingNum()
	{
	}

	public void AddGoOutNum()
	{
	}

	public int GetChainNum()
	{
		return 0;
	}

	public bool IsPossibleHaveTownMeeting(TownMeetingData townMeetingData)
	{
		return false;
	}

	public bool IsActivityTime()
	{
		return false;
	}

	public bool OnRequestChange()
	{
		return false;
	}

	public List<Request> GetRequestList()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateRequests_003Ed__166))]
	public IEnumerable<Request> EnumerateRequests()
	{
		return null;
	}

	public void ExecuteRequest(Request request, MyFormBase form, callback2 callback)
	{
	}

	private void ExecuteUseItem(MyFormBase form, Item item, int itemNum, List<Friend> friendList, callback2 callback)
	{
	}

	public void UseItem(MyFormBase form, Item item, callback2 callback)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static int GetProposeRate()
	{
		return 0;
	}

	public static int GetMarriedCost()
	{
		return 0;
	}

	public static void UsePublicItem(MyFormBase form, Item item, int itemNum, callback2 callback)
	{
	}

	public static bool HasCitizenRequest()
	{
		return false;
	}

	public static List<CitizenRequest> GetAllRequestList()
	{
		return null;
	}
}
