using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.graphics;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace game;

public class Psnger : Human, ISerializable
{
	public enum RECRUIT_RESULT
	{
		NONE = -1,
		SUCCESS = 0,
		FAILED = 1
	}

	public enum TALK
	{
		IMPOSSIBLE = 0,
		POSSIBLE = 1,
		READY = 2
	}

	private enum SATISFACTION_ID
	{
		NONE = 0,
		BAD = 1,
		GOOD = 2
	}

	public enum INIT_ACTION_RESULT
	{
		SUCCESS = 0,
		WEATHER = 1,
		TIME_OUT = 2,
		TIRED = 3,
		FAILED = 4,
		WORK_FAILED = 5
	}

	public class PopUp : BaseGame, ISerializable
	{
		public enum TYPE
		{
			ADD_PARAM = 0,
			ADD_POINT = 1,
			NEW_FRIEND = 2,
			PAY = 3,
			ADD_FRIENDSHIP = 4,
			NAKAYOSHI = 5,
			ADD_SATISFACTION = 6,
			HAPPINESS = 7,
			CONDITION = 8,
			ADD_BUILDING_EXP = 9,
			GET_PRODUCT = 10,
			HOUSE_PREVIEW_GAUGE = 11,
			MAX = 12
		}

		public enum EFFECT
		{
			NONE = 0,
			EXECUTE = 1,
			END = 2
		}

		public class Option : BaseGame, ISerializable
		{
			public enum STATUS
			{
				NONE = -1,
				JUMP = 0,
				JUMPED = 1,
				FINISH = 2
			}

			public int x_;

			public int y_;

			public int goalX_;

			public int goalY_;

			public STATUS status_;

			public int wait_;

			public bool view_;

			public void Init(int x, int y, int goalX, int goalY)
			{
			}

			public void Update()
			{
			}

			public void Serialize(OutputStream os)
			{
			}

			public void Deserialize(InputStream stream)
			{
			}
		}

		public bool delete_;

		public int baseX_;

		public int baseY_;

		public int x_;

		public int y_;

		public float value1_;

		public float value2_;

		public float value3_;

		public float value4_;

		public float value5_;

		public float fValue_;

		public int wait_;

		public int index_;

		public TYPE type_;

		public int frame_;

		public int frameMax_;

		public EFFECT effect_;

		public int effectFrame_;

		public List<Option> optionList_;

		public void Init(TYPE type, int x, int y, int frameMax, int value1, int value2, int value3, int value4)
		{
		}

		public void Update()
		{
		}

		public void Draw(Graphics g, int crntX, int crntY, int offX, int offY)
		{
		}

		public static int GetMaxFrame()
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

	public class Ball : BaseGame, ISerializable
	{
		public AppData.Parabola parabola_;

		public int pts_;

		public void Init(AppData.Parabola parabola, int pts)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Goal : BaseGame, ISerializable
	{
		[NonSerialized]
		public Map.Building goalBuilding_;

		public POS pos_;

		public ChipModelData.ACTION buildingAction_;

		public int buildingStayTimeMax_;

		public int buildingStayTime_;

		public bool isSuccess_;

		public void Init(Map.Building goalBuilding, int goalPosX, int goalPosY, ChipModelData.ACTION buildingAction, int buildingStayTime)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class RoadEffect : BaseGame, ISerializable
	{
		public bool delete_;

		public ChipModelData.ROAD_EFFECT_TYPE type_;

		public POS pos_;

		public int frame_;

		public int value_;

		public void Init(ChipModelData.ROAD_EFFECT_TYPE type, POS pos, int value)
		{
		}

		public Seb GetSeb()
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

	public class ROUTE
	{
		public Map.Building goalBuilding_;

		public MapBase.StructPos pos_;

		public VehicleData.CATEGORY vehicleCategory_;

		public int distance_;
	}

	private enum ROUTE_SORT
	{
		RANDOM = 0,
		DISTANCE = 1
	}

	public class Script : BaseGame, ISerializable
	{
		public enum ID
		{
			WAIT = 0,
			WALK = 1,
			FLY = 2,
			MOVE = 3,
			HIDE = 4,
			VIEW = 5,
			DISAPPEAR = 6,
			SET_POS = 7,
			SET_CRNT_POS = 8,
			SET_GOAL = 9,
			SET_SKY_GOAL = 10,
			SET_MOVE = 11,
			START_MOTION = 12,
			VIEW_POP_UP = 13,
			BRING_MONEY = 14,
			TAKE_OFF = 15,
			LANDING = 16,
			GET_ON = 17,
			GET_OFF = 18,
			FUKIDASHI = 19,
			SET_DIR = 20,
			START_TALK = 21,
			TALK = 22,
			FINISH_TALK = 23,
			ADD_SATISFACTION = 24,
			PUSH_FORM = 25,
			PRE_CITIZEN_FOUND = 26,
			GET_ACTION = 27,
			LODGING = 28,
			ADD_BUILDING_EXP = 29,
			INSIDE_VIEW = 30,
			GO_TO_HOME = 100,
			INTO_HOUSE = 101,
			ARRIVE_HOUSE = 102,
			LOST = 103,
			WAPP_TO_HOUSE = 104,
			STAY_HOME = 105,
			EXIT_HOUSE = 106,
			GO_OUT_HOUSE = 107,
			GO_TO_BUILDING = 108,
			INTO_BUILDING = 200,
			WAIT_BUILDING = 201,
			PREVIEW_HOUSE = 202,
			FINISH_PREVIEW = 203,
			WAIT_PREVIEW = 204,
			ARRIVE_BUILDING = 205,
			ENTER_BUILDING = 206,
			GO_BUILDING_IN_DOORS = 207,
			GO_BUILDING_OUT_DOORS = 208,
			BOW = 209,
			PAY = 210,
			STAY_BUILDING = 211,
			FINISH_BUILDING = 212,
			EXIT_BUILDING = 213,
			GO_OUT_BUILDING = 214,
			OUT_OF_BUILDING = 215,
			INVITE_START = 216,
			INVITE_JDG_START = 217,
			INVITE_WAIT_BALLS = 218,
			INVITE_JDG_FINISH = 219,
			INVITE_LEAVE = 220,
			INVITE_FINISH = 221,
			JINGLE = 222
		}

		public ID id_;

		public List<int> value_;

		public const int BACK_UP_MAX = 30;

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	[NonSerialized]
	public Offscreen offscreen_;

	[NonSerialized]
	public Citizen citizen_;

	[NonSerialized]
	public Map.Building myHouse_;

	public List<Script> script_;

	public List<Script> bkScript_;

	public int restFrame_;

	public ProductData productVehicleData_;

	public bool isUseVehicle_;

	public int vehiclePrefX_;

	public int vehiclePrefY_;

	public int vehiclePrefFrame_;

	public float vehicleIntervalX_;

	public float vehicleIntervalY_;

	public float vehicleX_;

	public float vehicleY_;

	public const int VEHICLE_PREF_FRAME_MAX = 10;

	public int highY_;

	public const int HIGH_Y_MAX = 60;

	public const int TAKE_OFF_SPEED = 2;

	public Pet pet_;

	public Goal goal_;

	public List<Goal> goalHistoryList_;

	public Citizen tmpCitizen_;

	public string citizenId_;

	public List<PopUp> popUpList_;

	public bool viewNotice_;

	public bool viewRank_;

	public bool isDirTurn_;

	public bool isInside_;

	public bool isStayingBuilding_;

	public bool viewSatisfactionGauge_;

	public bool isReserved_;

	public bool isHide_;

	public RECRUIT_RESULT recruitResult_;

	public bool viewKiraKira_;

	public int kirakiraFrame_;

	public string talkCitizenId_;

	public TALK talk_;

	private int tmpSatisfaction_;

	private SATISFACTION_ID satisfactionId_;

	public int chainNum_;

	public int chainMax_;

	public List<Ball> ballList_;

	public POS startPos_;

	[NonSerialized]
	public int stackFrame_;

	public const int STACK_FRAME_MAX = 30;

	public List<RoadEffect> roadEffectList_;

	[NonSerialized]
	public Psnger basePsnger_;

	public Psnger buddyPsnger_;

	[NonSerialized]
	public bool debugAura_;

	[NonSerialized]
	public bool isRouteFailed_;

	[NonSerialized]
	public int delay_;

	public void Init(CitizenData.TYPE type, CitizenData.CATEGORY category, int dataId, CitizenData.AGE age)
	{
	}

	public void Init(CitizenData.TYPE type, CitizenData.CATEGORY category, Map map, int dataId, string citizenId, CitizenData.AGE age, POS pos)
	{
	}

	public void InitScript()
	{
	}

	public new void Reset()
	{
	}

	public void Delete()
	{
	}

	public void Finish()
	{
	}

	public void CreatePet(int productDataId)
	{
	}

	public override void Update()
	{
	}

	private void _update()
	{
	}

	public void _executeDailyEvent(bool isNeedDelay)
	{
	}

	public void GameScreenLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public bool RenderGameScreen(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private void DrawInternal(Graphics g, float dx, float dy)
	{
	}

	public override void Draw(Graphics g, float offX, float offY)
	{
	}

	private void _drawCitizenIcon(Graphics g, float x, float y, int citizenDataId, CitizenData.AGE age)
	{
	}

	private void _drawVehicle(Graphics g, float x, float y)
	{
	}

	public void DrawFukidashi(Graphics g, int offX, int offY)
	{
	}

	public void DrawPopUp(Graphics g, int offX, int offY)
	{
	}

	public override int GetHeight()
	{
		return 0;
	}

	public Map.Building GetMyHouse()
	{
		return null;
	}

	public Citizen GetCitizen()
	{
		return null;
	}

	public Map.Building GetPublicTransport()
	{
		return null;
	}

	public Map.Building GetReserveBuilding()
	{
		return null;
	}

	public static int GetFukidashiRate(int index)
	{
		return 0;
	}

	public INIT_ACTION_RESULT InitAction(int posX, int posY, Map.Building excludeBuilding)
	{
		return INIT_ACTION_RESULT.SUCCESS;
	}

	public int GetGoOutRate()
	{
		return 0;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void FinalSerialize(OutputStream os)
	{
	}

	public void FinalDeserialize(InputStream stream)
	{
	}

	private void AddRoadEffect(ChipModelData model, POS pos)
	{
	}

	private MapBase.StructPos GetBuildingPos(POS pos, int crntPosX, int crntPosY, bool checkConstruct)
	{
		return default;
	}

	private MapBase.StructPos GetCrntFrontPos()
	{
		return default;
	}

	public bool isUseVehicle()
	{
		return false;
	}

	public void GetOn()
	{
	}

	public void GetOff()
	{
	}

	public bool hasVehicle()
	{
		return false;
	}

	public VehicleData GetVehicleData()
	{
		return null;
	}

	public bool HasVehicleHead()
	{
		return false;
	}

	public bool isVehicleCategory(VehicleData.CATEGORY category)
	{
		return false;
	}

	public ProductData GetProductVehicleData(int distance, VehicleData.CATEGORY vehicleCategory)
	{
		return null;
	}

	public bool isFlying()
	{
		return false;
	}

	public static ROUTE _getRoute(Map map, int crntFrontPosX, int crntFrontPosY, int goalPosX, int goalPosY, VehicleData.CATEGORY vehicleCategory, bool checkConstruct)
	{
		return null;
	}

	public static ROUTE GetRoute(Map map, int crntFrontPosX, int crntFrontPosY, int goalPosX, int goalPosY, bool isPossibleSky, bool checkConstruct)
	{
		return null;
	}

	private bool executeVehiclePref()
	{
		return false;
	}

	private int GetSpeed()
	{
		return 0;
	}

	private void SetSkyGoal(int posX, int posY)
	{
	}

	public void InitGoal(Map.Building building, int posX, int posY, ChipModelData.ACTION action, int stayTime)
	{
	}

	private void ResetGoal()
	{
	}

	public bool IsWithPet()
	{
		return false;
	}

	private void InitCitizenHousePos(Map.Building myHouse)
	{
	}

	public void StartRandomMotion()
	{
	}

	public void StartHouseMotion()
	{
	}

	public void StartViewPopUp(PopUp.TYPE type, int x, int y, int frameMax, int value1 = -1, int value2 = -1, int value3 = -1, int value4 = -1)
	{
	}

	public List<Map.Building> GetPossibleVisitBuildingList()
	{
		return null;
	}

	public List<Map.Building> GetBuildingList(POS pos, ChipModelData.ACTION buildingAction, int distance, Map.Building excludeBuilding, bool check = true)
	{
		return null;
	}

	private ROUTE GetRouteList(ROUTE_SORT routeSort, List<Map.Building> buildingList, int posX, int posY, bool isPossibleSky, int distance, HobbyData hobbyData)
	{
		return null;
	}

	private Dictionary<ChipModelData.ACTION, ROUTE> GetAction(int crntPosX, int crntPosY, Map.Building excludeBuilding)
	{
		return null;
	}

	public bool IsActivityTime()
	{
		return false;
	}

	public void StartFocus()
	{
	}

	public void AddScript(Script.ID id, int value = 0)
	{
	}

	public void AddScript(Script.ID id, List<int> value)
	{
	}

	private void ExecuteScript()
	{
	}

	public bool IsPossibleTalk(Psnger psnger)
	{
		return false;
	}

	private bool Script_Walk(int value)
	{
		return false;
	}

	private bool Script_Fly()
	{
		return false;
	}

	private bool Script_Move()
	{
		return false;
	}

	private bool Script_Wait(int value)
	{
		return false;
	}

	private bool Script_Hide(int value)
	{
		return false;
	}

	private bool Script_View(int value)
	{
		return false;
	}

	private bool Script_Disappear(int value)
	{
		return false;
	}

	private bool Script_SetPos(List<int> value)
	{
		return false;
	}

	private bool Script_SetCrntPos(List<int> value)
	{
		return false;
	}

	private bool Script_SetGoal(List<int> value)
	{
		return false;
	}

	private bool Script_SetSkyGoal(List<int> value)
	{
		return false;
	}

	private bool Script_SetMove(List<int> value)
	{
		return false;
	}

	private bool Script_StartMotion(List<int> value)
	{
		return false;
	}

	private bool Script_ViewPopUp(List<int> value)
	{
		return false;
	}

	private bool Script_BringMoney(int value)
	{
		return false;
	}

	private bool Script_TakeOff()
	{
		return false;
	}

	private bool Script_Landing()
	{
		return false;
	}

	private bool Script_GetOn()
	{
		return false;
	}

	private bool Script_GetOff()
	{
		return false;
	}

	private bool Script_Fukidashi(List<int> value)
	{
		return false;
	}

	private bool Script_SetDir(int value)
	{
		return false;
	}

	private bool Script_StartTalk(int value)
	{
		return false;
	}

	private bool Script_Talk(int value)
	{
		return false;
	}

	private bool Script_FinishTalk()
	{
		return false;
	}

	private bool Script_AddSatisfaction()
	{
		return false;
	}

	private bool Script_PushForm(int value)
	{
		return false;
	}

	private bool Script_PreCitizenFound()
	{
		return false;
	}

	private bool Script_GetAction()
	{
		return false;
	}

	private bool Script_Lodging()
	{
		return false;
	}

	private bool Script_AddBuildingExp()
	{
		return false;
	}

	private bool Script_InsideView()
	{
		return false;
	}

	private bool Script_GoToHome()
	{
		return false;
	}

	private void SetGoToHomeFukidashi()
	{
	}

	private bool Script_IntoHouse()
	{
		return false;
	}

	private bool Script_ArriveHouse()
	{
		return false;
	}

	private bool Script_Lost()
	{
		return false;
	}

	private bool Script_WarpToHouse()
	{
		return false;
	}

	private bool Script_StayHome()
	{
		return false;
	}

	private bool Script_ExitHouse()
	{
		return false;
	}

	private bool Script_GoOutHouse()
	{
		return false;
	}

	private bool Script_GoToBuilding()
	{
		return false;
	}

	private void SetGoingOutFukidashi()
	{
	}

	private bool Script_IntoBuilding()
	{
		return false;
	}

	private void AddVisitHistory(Map.Building building)
	{
	}

	private bool Script_WaitBuilding()
	{
		return false;
	}

	private bool Script_PreviewHouse()
	{
		return false;
	}

	private bool Script_FinishPreview()
	{
		return false;
	}

	private bool Script_WaitPreview()
	{
		return false;
	}

	private bool Script_ArriveBuilding()
	{
		return false;
	}

	public bool StartBehavior(Map.Building building, int index)
	{
		return false;
	}

	private bool Script_EnterBuilding()
	{
		return false;
	}

	private bool Script_GoBuildingIndoors()
	{
		return false;
	}

	private bool Script_GoBuildingOutdoors()
	{
		return false;
	}

	private bool Script_Bow(int value)
	{
		return false;
	}

	private bool Script_Pay(List<int> value)
	{
		return false;
	}

	private bool Script_StayBuilding()
	{
		return false;
	}

	private bool Script_FinishBuilding()
	{
		return false;
	}

	private bool Script_ExitBuilding()
	{
		return false;
	}

	private bool Script_GoOutBuilding()
	{
		return false;
	}

	private bool Script_OutOfBuilding(int value)
	{
		return false;
	}

	private bool Script_InviteStart()
	{
		return false;
	}

	private bool Script_InviteJdgStart()
	{
		return false;
	}

	private bool Script_InviteWaitBalls()
	{
		return false;
	}

	private bool Script_InviteJdgFinish()
	{
		return false;
	}

	private bool Script_InviteLeave()
	{
		return false;
	}

	private bool Script_InviteFinish()
	{
		return false;
	}

	private bool Script_PlayJingle(int jingleId)
	{
		return false;
	}
}
