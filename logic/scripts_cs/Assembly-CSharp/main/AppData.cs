using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using ext.util;
using form;
using game;
using java.io;
using java.util;
using kairo.unity.form;
using kairo.unity.ui;
using kairo.unity.util;

namespace main;

public class AppData : SaveRecorder
{
	public enum HOLIDAY
	{
		WEEKDAY = 0,
		WEEKEND = 1
	}

	public enum TIME_ZONE
	{
		MORNING = 0,
		AFTERNOON = 1,
		EVENING = 2,
		NIGHT = 3,
		MAX = 4
	}

	public enum PROPERTY_TYPE
	{
		MONEY = 0,
		PTS1 = 1,
		PTS2 = 2,
		PTS3 = 3,
		PTS4 = 4
	}

	public struct BOX
	{
		public float X;

		public float Y;

		public float W;

		public float H;
	}

	public class Straight
	{
		public bool arrive_;

		public float crntX_;

		public float crntY_;

		private float startX_;

		private float startY_;

		private float endX_;

		private float endY_;

		private int frame_;

		private int len_;

		public void Set(float sx, float sy, float ex, float ey, int len = 5)
		{
		}

		public void Update()
		{
		}
	}

	public class Parabola : BaseGame, ISerializable
	{
		[CompilerGenerated]
		private sealed class _003CUpdate_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Parabola _003C_003E4__this;

			private float _003Cb_003E5__2;

			private float _003Ca_003E5__3;

			private float _003Cx_003E5__4;

			object IEnumerator<object>.Current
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
			public _003CUpdate_003Ed__13(int _003C_003E1__state)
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
		}

		[NonSerialized]
		public Vector3 crntPos;

		[NonSerialized]
		public Vector3 offset;

		[NonSerialized]
		public Vector3 target;

		public bool arrive_;

		private float deg_;

		private float speed_;

		private int flip_;

		private const int FLIP_RIGHT = 0;

		private const int FLIP_LEFT = 1;

		private const float DEF_DEG = 60f;

		private const float DEF_SPEED = 3.5f;

		public void Set(int x, int y, int targetX, int targetY, float deg = 60f, float speed = 3.5f)
		{
		}

		[IteratorStateMachine(typeof(_003CUpdate_003Ed__13))]
		public IEnumerator Update()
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

	public class ExpGauge : BaseGame, ISerializable
	{
		private Status status_;

		private int exp_;

		public bool viewExp_;

		public bool viewLv_;

		private int frame_;

		public bool finish_;

		private const int VIEW_TIME = 20;

		public void Init(Status status, int exp)
		{
		}

		public int Update()
		{
			return 0;
		}

		public void Draw(kairo.unity.ui.Graphics g, int x, int y)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class SeRequest
	{
		public bool exist_;

		public int wait_;

		public int volumeScale_;
	}

	public struct ImageAtlasSetting(int id, int width, int height)
	{
		public readonly int Id = 0;

		public readonly int Width = 0;

		public readonly int Height = 0;
	}

	private static AppData instance_;

	private static Canvas canvas_;

	public const int APP_VER = 140;

	public const int APPLI_VERSION = 140;

	public const int REGIST_WAIT = 1;

	public BootForm frmBoot_;

	public TitleForm frmTitle_;

	public GameForm frmGame_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_TITLE = 1;

	public const int FORMID_GAME = 2;

	public const int FORMID_RANK = 3;

	public const int FORMID_SUB = 4;

	public const int FORMID_DEBUG = 5;

	public static string URL;

	public static string HOST;

	public static string URL_CGI;

	public static string URL_DAT;

	public static string SITE_URL;

	public const int CGI_REGIST = 0;

	public static string[] CGI;

	public string platform_;

	public bool alphaRectPossible_;

	public static int FILL_MARGIN_W;

	public static int FILL_MARGIN_H;

	public static int YES;

	public static int NO;

	public const int TROPHY_KAIROKUN = 0;

	public const int TROPHY_GAMECLEAR = 1;

	public const int TROPHY_RANK = 2;

	public const int TROPHY_MEDAL = 3;

	public const int TROPHY_CHILDBIRTH = 4;

	public const int TROPHY_WELCOME = 5;

	public const int TROPHY_END = 6;

	private const int SENDSTATE_WAIT = 0;

	private const int SENDSTATE_CONNECTING = 1;

	private int sendState_;

	private int[] getEvenlyDivisionArea_tmp_;

	private int[] rotatePoint_tmp;

	public const int SE_VOLUME_MAX = 5;

	public const int BGM_VOLUME_MAX = 5;

	public const int OFF = 0;

	public const int ON = 1;

	public static int currentSaveSlot_;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SAVE2 = 2;

	public const int RSSYS_SYSSAVE_BACKUP = 3;

	public const int RSSYS_SAVE1_BACKUP = 4;

	public const int RSSYS_SAVE2_BACKUP = 5;

	public const int SAVEP_END = 0;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_CURSOR_X = 0;

	public const int SAVEI_CURSOR_Y = 1;

	public const int SAVEI_SCALE = 2;

	public const int SAVEI_YEAR = 3;

	public const int SAVEI_MONTH = 4;

	public const int SAVEI_HOUR = 5;

	public const int SAVEI_TIME = 6;

	public const int SAVEI_GAME_LOOP_NUM = 7;

	public const int SAVEI_APP_VER = 8;

	public const int SAVEI_ENDING = 9;

	public const int SAVEI_INIT = 10;

	public const int SAVEI_SHOW_INSIDE_BUILDING = 11;

	public const int SAVEI_BUILD_ASSIST_BTN = 12;

	public const int SAVEI_GAME_STATE = 13;

	public const int SAVEI_MAP_IDX = 14;

	public const int SAVEI_ROTATE_IDX = 15;

	public const int SAVEI_HOLIDAY = 16;

	public const int SAVEI_UNLOCK_TOURIST = 17;

	public const int SAVEI_BEST_LAND_PRICE = 18;

	public const int SAVEI_UNLOCK_CHANGE_LAYER = 19;

	public const int SAVEI_SHOP_LEVEL = 20;

	public const int SAVEI_RETIRE_NUM = 21;

	public const int SAVEI_REBUILDING_NUM = 22;

	public const int SAVEI_HAPPINESS_MAX_NUM = 23;

	public const int SAVEI_TMP_HAPPINESS = 24;

	public const int SAVEI_MENU_UNLOCK_FLAG = 25;

	public const int SAVEI_MENU_NEW_FLAG = 26;

	public const int SAVEI_MENU_TAB = 27;

	public const int SAVEI_TOWN_RANK = 28;

	public const int SAVEI_FRIEND_NUM = 29;

	public const int SAVEI_GO_OUT_NUM = 30;

	public const int SAVEI_TOWN_MEETING_COUNT = 31;

	public const int SAVEI_TOWN_REVITALIZATION_COUNT = 32;

	public const int SAVEI_UNLOCK_WORK_OUT = 33;

	public const int SAVEI_TOURIST_NUM = 34;

	public const int SAVEI_PROPOSE_SUCCESS_NUM = 35;

	public const int SAVEI_WEDDING_NUM = 36;

	public const int SAVEI_BORN_BABY_NUM = 37;

	public const int SAVEI_AGING_NUM = 38;

	public const int SAVEI_UNLOCK_ACHIEVEMENT = 39;

	public const int SAVEI_CHANGE_LAND_COUNT = 40;

	public const int SAVEI_SHOP_LINEUP_MAX = 41;

	public const int SAVEI_RECRUIT_FORM = 42;

	public const int SAVEI_BIG_PURCHASE_NUM = 43;

	public const int SAVEI_UNLOCK_RANKING = 44;

	public const int SAVEI_UNLOCK_RECRUIT = 45;

	public const int SAVEI_EATING_NUM = 46;

	public const int SAVEI_TOTAL_SALES = 47;

	public const int SAVEI_WITH_PET_COUNT = 48;

	public const int SAVEI_USE_VEHICLE_COUNT = 49;

	public const int SAVEI_LIVING_COUNT = 50;

	public const int SAVEI_AURA_COUNT = 51;

	public const int SAVEI_UNLOCK_DESTROY = 52;

	public const int SAVEI_UNLOCK_REPLACE = 53;

	public const int SAVEI_COMFORTABLE_LIVING = 54;

	public const int SAVEI_CITIZEN_LEVEL_MAX_COUNT = 55;

	public const int SAVEI_CAMERA_X = 56;

	public const int SAVEI_CAMERA_Y = 57;

	public const int SAVEI_TOWN_MEETING_SUCCESS_NUM = 58;

	public const int SAVEI_TOWN_MEETING_FAILED_NUM = 59;

	public const int SAVEI_RECRUIT_UI_WAIT = 60;

	public const int SAVEI_PINCH_SCALE_VALUE = 61;

	public const int SAVEI_LEAVE_CHILD_NUM = 62;

	public const int SAVEI_RETURN_CHILD_NUM = 63;

	public const int SAVEI_OWNER_EVENT_EXECUTE_INDEX = 64;

	public const int SAVEI_USE_PRODUCT_COUNT = 65;

	public const int SAVEI_BEST_CITIZEN_GENERATION = 66;

	public const int SAVEI_CONTEST_WIN_COUNT = 67;

	public const int SAVEI_STOCK_PRICE_PURCHASE_NUM = 68;

	public const int SAVEI_NATURE_NUM = 69;

	public const int SAVEI_DECOLATION_NUM = 70;

	public const int SAVEI_SORT_CITIZEN_REQUEST_TYPE = 71;

	public const int SAVEI_UNLOCK_ANALYTICS = 72;

	public const int SAVEI_BEST_SEASON_SALES = 73;

	public const int SAVEI_END = 74;

	public static readonly int[] defSaveI_;

	public const int SAVEL_MONEY = 0;

	public const int SAVEL_HIGH_SCORE = 1;

	public const int SAVEL_END = 2;

	public static readonly long[] defSaveL_;

	public const int SAVES_NAME = 0;

	public const int SAVES_END = 1;

	public static readonly string[] defSaveS_;

	public const int SAVEB_EVENT = 0;

	public const int SAVEB_DELAY_EVENTS = 1;

	public const int SAVEB_CHIP_MODEL = 2;

	public const int SAVEB_MAP = 3;

	public const int SAVEB_MAP_FINAL = 4;

	public const int SAVEB_POPUP = 5;

	public const int SAVEB_MENU = 6;

	public const int SAVEB_MEDAL = 7;

	public const int SAVEB_POINT = 8;

	public const int SAVEB_TUTORIAL = 9;

	public const int SAVEB_ITEM = 10;

	public const int SAVEB_PRE_CITIZEN = 11;

	public const int SAVEB_HOBBY = 12;

	public const int SAVEB_RETIRE_CITIZEN = 13;

	public const int SAVEB_TREASURE = 14;

	public const int SAVEB_TOWN_REVITALIZATION = 15;

	public const int SAVEB_REPORT = 16;

	public const int SAVEB_YEARLY_SCORE = 17;

	public const int SAVEB_SHOP = 18;

	public const int SAVEB_TOWN_MEETING = 19;

	public const int SAVEB_OWNER = 20;

	public const int SAVEB_CONTEST = 21;

	public const int SAVEB_MISSION = 22;

	public const int SAVEB_MATCHING = 23;

	public const int SAVEB_TOWN_RANK = 24;

	public const int SAVEB_TOURIST = 25;

	public const int SAVEB_PRODUCT = 26;

	public const int SAVEB_RECRUIT = 27;

	public const int SAVEB_REBUILDING = 28;

	public const int SAVEB_CURRENT_RANKING = 29;

	public const int SAVEB_FEVER = 30;

	public const int SAVEB_RANKING = 31;

	public const int SAVEB_END = 32;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public const int SYSSAVEP_END = 0;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_SAVE1_DATE = 6;

	public const int SYSSAVEI_SAVE2_DATE = 7;

	public const int SYSSAVEI_CURRENT_SAVE = 8;

	public const int SYSSAVEI_GAME_LOOP_NUM = 9;

	public const int SYSSAVEI_SAVE1_GAME_LOOP_NUM = 10;

	public const int SYSSAVEI_SAVE2_GAME_LOOP_NUM = 11;

	public const int SYSSAVEI_QUALITY = 12;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 13;

	public const int SYSSAVEI_SAVE1_ENDING = 14;

	public const int SYSSAVEI_SAVE2_ENDING = 15;

	public const int SYSSAVEI_FAST_MODE = 16;

	public const int SYSSAVEI_UNLOCK_FAST_MODE = 17;

	public const int SYSSAVEI_ATTENTION = 18;

	public const int SYSSAVEI_PLAY_SOUND = 19;

	public const int SYSSAVEI_SAVE1_TOWN_RANK = 20;

	public const int SYSSAVEI_SAVE2_TOWN_RANK = 21;

	public const int SYSSAVEI_AUTO_SAVE = 22;

	public const int SYSSAVEI_COMPLETE_ALL_CITIZEN_LIVING = 23;

	public const int SYSSAVEI_COMPLETE_ALL_CITIZEN_HAPPINESS_MAX = 24;

	public const int SYSSAVEI_UNLOCK_CHANGE_LAYER = 25;

	public const int SYSSAVEI_FINISH_REVIEW = 26;

	public const int SYSSAVEI_END = 27;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_END = 0;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVES_SAVE1_NAME = 0;

	public const int SYSSAVES_SAVE2_NAME = 1;

	public const int SYSSAVES_SAVE1_MONEY = 2;

	public const int SYSSAVES_SAVE2_MONEY = 3;

	public const int SYSSAVES_ERROR = 4;

	public const int SYSSAVES_END = 5;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_GAME_LOOP_DATA = 0;

	public const int SYSSAVEB_HIGH_SCORE = 1;

	public const int SYSSAVEB_END = 2;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int NEW_GAME = 0;

	public const int LOAD_GAME = 1;

	public const int SAVE_GAME = 2;

	public const int FINAL_LOAD = 3;

	public const int FINAL_SAVE = 4;

	public int timeFrame_;

	public bool quickTime_;

	public int chipModelListBottomIndex_;

	public List<Report> reportList_;

	public List<Event> eventList_;

	public List<Map> mapList_;

	public List<ChipModel> chipModelList_;

	public List<PopUp> popUpList_;

	public List<Menu> menuList_;

	public List<Point> pointList_;

	public List<Tutorial> tutorialList_;

	public List<Item> itemList_;

	public List<PreCitizen> preCitizenList_;

	public List<Citizen> retireCitizenList_;

	public List<TownRevitalization> townRevitalizationList_;

	public List<YearlyScore> yearlyScoreList_;

	public List<Shop> shopList_;

	public List<TownMeeting> townMeetingList_;

	public List<Owner> ownerList_;

	public List<Contest> contestList_;

	public List<Hobby> hobbyList_;

	public List<Mission> missionList_;

	public List<Medal> medalList_;

	public List<Treasure> treasureList_;

	public List<HighScore> highScoreList_;

	public List<Matching> matchingList_;

	public TownRank townRank_;

	public Tourist tourist_;

	public List<Product> productList_;

	public List<Recruit> recruitList_;

	public List<Rebuilding> rebuildingList_;

	public Ranking ranking_;

	public Fever fever_;

	public List<Ranking> rankingList_;

	public Loop loop_;

	public const int GOBJTYPE_HUMAN = 1;

	public const int GOBJTYPE_CHIPMODEL = 2;

	public const int GOBJTYPE_MAPCHIP_LOW = 3;

	public const int GOBJTYPE_MAPCHIP = 4;

	public const int GOBJTYPE_PSNGER = 5;

	public const int GOBJTYPE_PET = 6;

	public const int GOBJTYPE_SHIP = 7;

	public const int GOBJTYPE_HOUSE_PET = 8;

	public const int GOBJTYPE_GAME = 9;

	public const int GOBJTYPE_BUILDING_TABLE = 10;

	public const int GOBJTYPE_NUM_IMAGE = 11;

	public static int GOBJTYPEBITS_ALL;

	public static int GOBJP_TYPE;

	public static int GOBJP_ID;

	public static int GOBJP_DEPTH;

	public static int GOBJP_SEB;

	public static int GOBJP_FRAME;

	public static int GOBJP_X;

	public static int GOBJP_Y;

	public static int GOBJP_RENDER;

	public static int GOBJP_LAYER;

	public static int GOBJP_DARK;

	public static int GOBJP_END;

	public int gameObjectPoolIndex_;

	public int[][] gameObjectPool_;

	public static int[][] BRIGHTNESS;

	private const string TOWN_NAME = "<name>";

	public const long MONEY_MAX = 999999999999L;

	public static string[] MONTH_TEXT;

	public static string[] TIME_ZONE_TEXT;

	public const int FLAG_CHG_HOUR = 1;

	public const int FLAG_CHG_MONTH = 2;

	public const int FLAG_CHG_YEAR = 4;

	public const int FLAG_CHG_DAILY = 8;

	public const int FLAG_CHG_TIME_ZONE = 16;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RSRES_XLS = 0;

	public const int RSRES_COM = 1;

	public const int RSRES_SOUND = 2;

	public const int RSRES_HUMAN = 3;

	public const int RSRES_MAP = 4;

	public const int RSRES_GAME = 5;

	public const int RSRES_TITLE = 6;

	public const int RSRES_FORMEDITOR = 7;

	public const int RSRES_CHIPS = 8;

	public const int RSRES_LOAD = 9;

	public const int RSRES_GAUGE = 10;

	public const int RSRES_NUM = 11;

	public const int RSRES_EFFECT = 12;

	public const int RSRES_WINDOW = 13;

	public const int RSRES_EVENT = 14;

	public const int RSRES_IMAGE_ATLAS = 15;

	public const int RSRES_MAX = 16;

	public static readonly string[][] RSFILENAMES;

	public static int[] EXCLUSION_BOOT_RES;

	public ResourceManager resSound_;

	public ResourceManager resCom_;

	public ResourceManager resLoad_;

	public ResourceManager resHuman_;

	public ResourceManager resGame_;

	public ResourceManager resTitle_;

	public ResourceManager resFormEditor_;

	public ResourceManager resChips_;

	public ResourceManager resGauge_;

	public ResourceManager resNum_;

	public ResourceManager resEffect_;

	public ResourceManager resWindow_;

	public ResourceManager resEvent_;

	public static readonly int[] BGM;

	public static readonly int[] JINGLE;

	public static readonly int[] SE;

	public static Dictionary<int, int> SeVolumeTable;

	public const int BgmTitle = 10;

	public const int BgmTownRank0 = 2;

	public const int BgmTownRank1 = 4;

	public const int BgmTownRank2 = 9;

	public const int BgmTownRank3 = 11;

	public const int BgmTownFever = 12;

	public const int BgmCitizenRetire = 0;

	public const int BgmPropose = 3;

	public const int BgmTownMeeting = 6;

	public const int BgmContest = 1;

	public const int BgmOwnerDeal = 5;

	public const int BgmRecruit = 14;

	public const int BgmRanking = 15;

	public const int BgmTownInfo = 13;

	public const int SeKiran = 53;

	public const int SeDrumroll = 48;

	public const int SeBu = 42;

	public const int SeClickAndOpen = 8;

	public const int SeCloseSubForm = 7;

	public const int SeWarn = 64;

	public const int SeStart = 54;

	public const int SeOpenMenu = 8;

	public const int SePayMoney = 49;

	public const int SePopUp = 42;

	public const int SeVariator = 45;

	public const int SeFukidashi = 53;

	public const int SeNewRecord = 61;

	public const int SeClickButton = -1;

	public const int SeBuild = 67;

	public const int SeBuildPlane = 68;

	public const int SeRebuild = 44;

	public const int SeReplace = 67;

	public const int SeReplaceTarget = 39;

	public const int SeDestroy = 70;

	public const int SeRotate = 40;

	public const int SeBuildAssistRotate = 66;

	public const int SeBuildAssistMode = 47;

	public const int SeBuildStart = 69;

	public const int SeBuildLayerUp = 68;

	public const int SeBuildLayerDown = 68;

	public const int SeBuildLandAdd = 68;

	public const int SeBuildLandRemove = 70;

	public const int SeOpenNewArea = 70;

	public const int SePreOpenNewArea = 35;

	public const int SePlant = 46;

	public const int JingleHighScore = 18;

	public const int SeHighScoreCheer = 71;

	public const int SeHighScoreRank = 70;

	public const int JingleNewCitizen = 18;

	public const int JingleNewBaby = 26;

	public const int JinglePreCitizen = 16;

	public const int JingleMissionStart = 22;

	public const int JingleMissionComplete = 25;

	public const int JingleRevitalStart = 57;

	public const int JingleFeverStart = 19;

	public const int JingleEnding = 21;

	public const int JingleTownRankUp = 31;

	public const int JingleCitizenRankUp = 20;

	public const int JingleBuildingRankUp = 20;

	public const int JingleReceive = 60;

	public const int JingleMarryEvent = 33;

	public const int JingleWeddingTop = 29;

	public const int JingleWeddingStart = 26;

	public const int JingleNewBuilding = 32;

	public const int JingleTownMeetingSuccess = 23;

	public const int JingleTownMeetingFailed = 27;

	public const int JingleTownMeetingTheme = 25;

	public const int JingleEventHappy = 23;

	public const int JingleEventSad = 27;

	public const int JingleContestWin = 34;

	public const int JingleContestLose = 30;

	public const int SeContestCheer = 71;

	public const int SeContestRanking = 50;

	public const int SeContestRank1st = 52;

	public const int SeContestRank2nd = 46;

	public const int SeContestPoint = 62;

	public const int SeRanking1st = 24;

	public const int SeRanking2nd = 53;

	public const int SeRankingCount = 7;

	public const int SeRankingEntry = 54;

	public const int JingleNewRanking = 20;

	public const int SeYearlyEventFixed = 36;

	public const int SeYearlyEvent = 43;

	public const int JingleYearlyEvent = 19;

	public const int JingleYearlyEventFixed = 20;

	public const int JingleOwnerDealSuccess = 24;

	public const int JingleOwnerDealFailed = 30;

	public const int JingleOwnerDealReady = 25;

	public const int JingleOwnerDealPreResult = 17;

	public const int SeOwnerDealResult = 42;

	public const int SeOwnerDealGauge = 45;

	public const int JingleOwnerDealCritical = 38;

	public const int JingleOwnerFriendshipUp = 26;

	public const int JingleRecruitSuccess = 34;

	public const int JingleRecruitFailed = 30;

	public const int SeRecruitSlotStart = 65;

	public const int SeRecruitSlotWin = 37;

	public const int SeRecruitSlotLose = 59;

	public const int JingleNews = 25;

	public const int JingleProposeSuccess = 18;

	public const int JingleProposeFailed = 30;

	public const int JingleProposeResult = 42;

	public const int JingleInviteResult = 50;

	public const int JingleInviteSuccess = 34;

	public const int JingleInviteFailed = 30;

	public const int SeInvitePoint = 62;

	public const int SeInviteNoPoint = 55;

	public const int JingleBuildingTarget = 24;

	public const int JingleAchievementComplete = 18;

	public const int JingleGet = 58;

	public const int SeGetChip = 63;

	public const int JingleGetPet = 60;

	public const int JingleGetVehicle = 60;

	public const int JingleGetHobby = 60;

	public const int SeTownMeetingAgree = 62;

	public const int SeRankUpReport1 = 53;

	public const int SeRankUpReportAll = 66;

	public const int JingleReceiveMail = 51;

	public const int JingleTalkIntro = 51;

	public const int SeReportMoney = 53;

	public const int SeRankUp = 56;

	public const int JingleGetDividend = 20;

	public const int SeGetDividend = 56;

	public const int SeEffectHappy = 53;

	public const int SeEffectAura = 45;

	public const int SeEffectCoin = 43;

	public const int SeEffectLevelUp = 56;

	public const int SeFinishConstruct = 44;

	public const int SeMatching = 66;

	public const int SeExclamation = 62;

	public const int SeAddParam = 37;

	public const int SeAddFriendship = 59;

	public const int SeBird = 41;

	public const int JingleInviteHelicopter = 57;

	private readonly int[] BgmTownRank;

	private SeRequest[] seRequestTable_;

	public static readonly ImageAtlasSetting[] ImageAtlasSettings;

	public Vector<DelayEvent> delayEvents_;

	public const int DEVTTYPE_EVENT = 0;

	public const int DEVTPARAM_INTS = 0;

	public const int DEVTPARAM_ARG = 1;

	public const int DEVTPARAM_END = 2;

	public const int DEVTINT_ID = 0;

	public const int DEVTINT_TYPE = 1;

	public const int DEVTINT_LINE = 2;

	public const int DEVTINT_DELAY = 3;

	public const int DEVTINT_HOUR = 4;

	public const int DEVTINT_CHARA = 5;

	public const int DEVTINT_END = 6;

	public const int ID_REVIEW = 340;

	public static List<Script.Type> SKIP_LIST;

	public const int SOFT_NONE = 0;

	public const int SOFT_SYURYOU = 1;

	public const int SOFT_MODORU = 2;

	public const int SOFT_MENU = 3;

	public const int SOFT_SITE = 4;

	public const int SOFT_SAVE = 5;

	public const int SOFT_CHIP_MODEL = 6;

	public const int SOFT_SWITCH = 7;

	public const int SOFT_CANCEL = 8;

	public static string[] softLabels_;

	public AppData()
		: base(existAutoSave: false)
	{
	}

	public new static AppData GetInstance()
	{
		return null;
	}

	private void Init()
	{
	}

	private string GetCgiUrl(int cgiId)
	{
		return null;
	}

	public byte[][] PhpDlFile(string dir, string file)
	{
		return null;
	}

	public byte[] CgiRegist(string cm, string r)
	{
		return null;
	}

	public string CgiRegistURL(string cm, string r)
	{
		return null;
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public void SendSaveData(string text)
	{
	}

	public void SendSaveData(string text, bool allSp)
	{
	}

	private void Draw()
	{
	}

	private void Post(string url, string file, string index, string date, byte[] data)
	{
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static float ClampMin(float val, float min)
	{
		return 0f;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static float ClampMax(float val, float max)
	{
		return 0f;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static string CommaSeparate(long value)
	{
		return null;
	}

	public static long Sqrt(long c)
	{
		return 0L;
	}

	public static bool ColRect(int x, int y, int left, int top, int right, int bottom)
	{
		return false;
	}

	public static bool ColRect(int left1, int top1, int right1, int bottom1, int left2, int top2, int right2, int bottom2)
	{
		return false;
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public int[] Bezier(long x1, long y1, long x2, long y2, long x3, long y3, int t, int[] result)
	{
		return null;
	}

	public int[] IntegerVectorToIntAry(Vector ary)
	{
		return null;
	}

	public long IntsToLong(int hi, int lo)
	{
		return 0L;
	}

	public bool CheckHitRect(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2)
	{
		return false;
	}

	public int Pow(int x, int y)
	{
		return 0;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public int[] RotatePoint(int x, int y, int dir)
	{
		return null;
	}

	public static int Max(int v1, int v2)
	{
		return 0;
	}

	public static int Min(int v1, int v2)
	{
		return 0;
	}

	public bool IsNarrow(int rate = 66)
	{
		return false;
	}

	public bool IsPortrait()
	{
		return false;
	}

	public void DrawWindow(kairo.unity.ui.Graphics g, int GWidth, int GHeight, string T_S)
	{
	}

	public void DrawWindow(kairo.unity.ui.Graphics g, int GWidth, int GHeight, string T_S, int center)
	{
	}

	public void DrawBox(kairo.unity.ui.Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBox(kairo.unity.ui.Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2, int head)
	{
	}

	public void DrawArcRect(kairo.unity.ui.Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void FillArcRect(kairo.unity.ui.Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void DrawFillArcRect(kairo.unity.ui.Graphics g, int x, int y, int w, int h, int r, int r0, int g0, int b0, int r1, int g1, int b1)
	{
	}

	public void Draw3DBox(kairo.unity.ui.Graphics g, int offset_x, int offset_y, int width, int height, int[][] colors)
	{
	}

	public int DrawSeb(kairo.unity.ui.Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000)
	{
		return 0;
	}

	public int DrawSeb(kairo.unity.ui.Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000, int maxWidth, int maxHeight)
	{
		return 0;
	}

	public void DrawSeb(kairo.unity.ui.Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int ucnt)
	{
	}

	public void DrawSebV(kairo.unity.ui.Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int vcnt)
	{
	}

	public void DrawSebScale(kairo.unity.ui.Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public kairo.unity.ui.Graphics BeginTempRender(kairo.unity.ui.Graphics g)
	{
		return null;
	}

	public kairo.unity.ui.Graphics EndTempRender(kairo.unity.ui.Graphics g, int height)
	{
		return null;
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public bool ChangeCurrentForm(FormBase form)
	{
		return false;
	}

	public static string[] split(string txt, char sep)
	{
		return null;
	}

	public static string[] split(string txt, char sep, bool zeroSkip)
	{
		return null;
	}

	public bool isViewDbg()
	{
		return false;
	}

	public bool isDbg(bool ptw = false)
	{
		return false;
	}

	public int GetDbgY()
	{
		return 0;
	}

	public void ChangeResolution()
	{
	}

	public void SwitchQuality(int value)
	{
	}

	public void SetSEVolume(int value)
	{
	}

	public void SetBGMVolume(int value)
	{
	}

	public static float GetValue(int min, int max, int value, int valueMax)
	{
		return 0f;
	}

	public void SendSave(Exception e, string text)
	{
	}

	public static bool isTrial()
	{
		return false;
	}

	public static void JumpFullVersion()
	{
	}

	public static bool isPlayOnSwitch()
	{
		return false;
	}

	public static bool isPlayOnPs4()
	{
		return false;
	}

	public static bool isPlayOnSteam()
	{
		return false;
	}

	public static bool isPlayOnCS()
	{
		return false;
	}

	public static void DrawKairoLibButton(kairo.unity.ui.Graphics g, float x, float y, int frame, int layer = 0, int anchor = 34, float scale = 0.2f)
	{
	}

	public static float RateConvert(float x, float c1_min, float c1_max, float c2_min, float c2_max, bool ch_limit)
	{
		return 0f;
	}

	public static int GetSaveMax()
	{
		return 0;
	}

	public void InitSystemSaveData()
	{
	}

	public void NewGame(int slot, bool doLoop)
	{
	}

	public bool LoadSystem(byte[] data = null)
	{
		return false;
	}

	public void LoadGame(int slot, byte[] data = null)
	{
	}

	public override void OnSaveSystem()
	{
	}

	public void OnSaveGame()
	{
	}

	public override void OnSaveGame(bool auto)
	{
	}

	public void SysSaveProc_Loop(int type)
	{
	}

	public void SysSaveProc_HighScore(int type)
	{
	}

	private void SaveProc_Event(int type)
	{
	}

	private void SaveProc_DelayEvent(int type)
	{
	}

	public void SaveProc_ChipModel(int type)
	{
	}

	private void SaveProc_Map(int type)
	{
	}

	private void SaveProc_PopUp(int type)
	{
	}

	private void SaveProc_Medal(int type)
	{
	}

	private void SaveProc_Point(int type)
	{
	}

	private void SaveProc_Tutorial(int type)
	{
	}

	private void SaveProc_Item(int type)
	{
	}

	private void SaveProc_PreCitizen(int type)
	{
	}

	private void SaveProc_Hobby(int type)
	{
	}

	private void SaveProc_RetireCitizen(int type)
	{
	}

	private void SaveProc_Treasure(int type)
	{
	}

	private void SaveProc_TownRevitalization(int type)
	{
	}

	private void SaveProc_Report(int type)
	{
	}

	private void SaveProc_YearlyScore(int type)
	{
	}

	private void SaveProc_Shop(int type)
	{
	}

	private void SaveProc_TownMeeting(int type)
	{
	}

	private void SaveProc_Owner(int type)
	{
	}

	private void SaveProc_Contest(int type)
	{
	}

	private void SaveProc_Mission(int type)
	{
	}

	private void SaveProc_Matching(int type)
	{
	}

	private void SaveProc_TownRank(int type)
	{
	}

	private void SaveProc_Tourist(int type)
	{
	}

	private void SaveProc_Product(int type)
	{
	}

	private void SaveProc_Recruit(int type)
	{
	}

	private void SaveProc_Rebuilding(int type)
	{
	}

	private void SaveProc_CurrentRanking(int type)
	{
	}

	private void SaveProc_Fever(int type)
	{
	}

	private void SaveProc_Ranking(int type)
	{
	}

	private void Deserialize<T>(int saveId, List<T> list) where T : ISerializable, new()
	{
	}

	private void Serialize<T>(int saveId, List<T> list) where T : ISerializable
	{
	}

	public static bool hasBackupSystem()
	{
		return false;
	}

	public bool IsEndDemoTime()
	{
		return false;
	}

	public void ClearZSortObjects()
	{
	}

	public void InsertGameObject(int type, int id, float depth, int seb, int frame, int x, int y, bool render = false, int layer = -1, bool dark = false)
	{
	}

	public void DrawZSortObjects(kairo.unity.ui.Graphics g, bool offscreen, int typeBits)
	{
	}

	private void DrawZSort_Game(kairo.unity.ui.Graphics g, int[] obj, bool render)
	{
	}

	private void DrawZSort_BuildingTable(kairo.unity.ui.Graphics g, int[] obj)
	{
	}

	private void DrawZSort_ChipModel(kairo.unity.ui.Graphics g, int[] obj, bool render)
	{
	}

	private void DrawZSort_Human(kairo.unity.ui.Graphics g, int[] obj)
	{
	}

	private void DrawZSort_MapChip(kairo.unity.ui.Graphics g, int[] obj, bool render, int type)
	{
	}

	private void DrawZSort_NumImage(kairo.unity.ui.Graphics g, int[] obj)
	{
	}

	public int[] GetBrightness()
	{
		return null;
	}

	private void DrawZSort_Psnger(kairo.unity.ui.Graphics g, int[] obj)
	{
	}

	private void DrawZSort_Pet(kairo.unity.ui.Graphics g, int[] obj)
	{
	}

	private void DrawZSort_Ship(kairo.unity.ui.Graphics g, int[] obj)
	{
	}

	private void DrawZSort_Motion(kairo.unity.ui.Graphics g, int[] obj)
	{
	}

	private void DrawZSort_HousePet(kairo.unity.ui.Graphics g, int[] obj)
	{
	}

	public void DrawSeb(kairo.unity.ui.Graphics g, float x, float y, Seb seb, Image img, int frame, int layer = 0)
	{
	}

	public void DrawFukidashi(kairo.unity.ui.Graphics g, string text, float x, float y, int color = -15972869)
	{
	}

	public void DrawGauge(kairo.unity.ui.Graphics g, float x, float y, int sebId, int val, int max, float scale, int anchor = 2, bool rightAlign = false)
	{
	}

	public void DrawGauge(kairo.unity.ui.Graphics g, float x, float y, int sebId, int imgId, int val, int max, float scale, int anchor = 2, bool rightAlign = false)
	{
	}

	public void DrawRepeat(kairo.unity.ui.Graphics g, Seb seb, Image[] img, int x, int y, int w, int frame)
	{
	}

	public float DrawNumImage(kairo.unity.ui.Graphics g, Res.RESNUM_SEB sebId, string value, float x, float y, float padding = 0f, int anchor = 17)
	{
		return 0f;
	}

	public float DrawNumImage(kairo.unity.ui.Graphics g, Res.RESNUM_SEB sebId, Res.RESNUM_IMG imgId, string value, float x, float y, float padding = 0f, int anchor = 17)
	{
		return 0f;
	}

	public void DrawImage(kairo.unity.ui.Graphics g, int[] sp, Image img, float x, float y)
	{
	}

	public POS GetTransPosOnSeb(Seb seb, int frame, int layer)
	{
		return null;
	}

	public string GetReplaceText(string text)
	{
		return null;
	}

	public void StartEnding()
	{
	}

	public bool isFinishEnding()
	{
		return false;
	}

	public Map GetMap()
	{
		return null;
	}

	public long GetMoney()
	{
		return 0L;
	}

	public void AddMoney(long money, bool isPlaySE = false)
	{
	}

	public void SetMoney(long money)
	{
	}

	public int GetMonth()
	{
		return 0;
	}

	public int GetLastMonth()
	{
		return 0;
	}

	public int GetYear()
	{
		return 0;
	}

	public int GetHour()
	{
		return 0;
	}

	public int GetTime()
	{
		return 0;
	}

	public bool isHoliday()
	{
		return false;
	}

	public bool IsTimeZone(TIME_ZONE timeZone)
	{
		return false;
	}

	public TIME_ZONE GetTimeZone()
	{
		return TIME_ZONE.MORNING;
	}

	public static int GetHourMax()
	{
		return 0;
	}

	public bool IsActivityTime()
	{
		return false;
	}

	public int UpdateTime(int timeFrame)
	{
		return 0;
	}

	public static int GetRandIndex(List<int> list)
	{
		return 0;
	}

	public void AddProperty(PROPERTY_TYPE type, int value)
	{
	}

	public string GetPropertyString(PROPERTY_TYPE type, int value)
	{
		return null;
	}

	public long GetProperty(PROPERTY_TYPE type)
	{
		return 0L;
	}

	public static void Replace<T>(List<T> self, int index1, int index2)
	{
	}

	public static int GetRateValue(int rate, int value)
	{
		return 0;
	}

	public static long GetRateValue(int rate, long value)
	{
		return 0L;
	}

	public void LoadRes(ref int loadCnt)
	{
	}

	private void _loadRes(ref ResourceManager res, ref int loadCnt, int id)
	{
	}

	public bool isMute()
	{
		return false;
	}

	public void SwitchPlaySound()
	{
	}

	public void UpdateGameBgm()
	{
	}

	public int GetPlayingBgm()
	{
		return 0;
	}

	public bool IsPlaying(int id)
	{
		return false;
	}

	public void PlayBgm(int bgm, bool loop = true)
	{
	}

	public void StopBgm(int bgm)
	{
	}

	public void StopBgm()
	{
	}

	public bool PlaySeInScreen(int se, POS pos, bool lowVolume, int delay = 0)
	{
		return false;
	}

	public bool PlaySeInScreen(int se, POS pos, int volumeScale = -1, int delay = 0)
	{
		return false;
	}

	public bool PlaySeInScreen(int se, int crntX, int crntY, bool lowVolume, int delay = 0)
	{
		return false;
	}

	public bool PlaySeInScreen(int se, int crntX, int crntY, int volumeScale = -1, int delay = 0)
	{
		return false;
	}

	private bool IsInScreen(POS pos)
	{
		return false;
	}

	private bool IsInScreen(int crntX, int crntY)
	{
		return false;
	}

	public void PlaySe(int se, bool lowVolume, int delay = 0)
	{
	}

	public void PlaySe(int se, int volumeScale = -1, int delay = 0)
	{
	}

	public void PlaySeFinal()
	{
	}

	public void PlayJingle(int jingle, int volumeScale = 0, int wait = 20)
	{
	}

	public void PlayJingleNotBusy(int jingle)
	{
	}

	public void StopJingle()
	{
	}

	public void StopSe(int se)
	{
	}

	public void StopAllSe()
	{
	}

	public SoundBase GetSound(int id)
	{
		return null;
	}

	public string GetSourceMap(string name)
	{
		return null;
	}

	public void InitImageAtlas()
	{
	}

	public FormBase ExecEvent()
	{
		return null;
	}

	public bool CheckTerm(int id)
	{
		return false;
	}

	public bool CheckTerm(int[][] script, bool allowNoTerm, bool isSubFormEvent = false, int execNum = 0)
	{
		return false;
	}

	public bool CheckTerm(int[] scr, bool isSubFormTerm, int execNum)
	{
		return false;
	}

	public bool CheckTerm(int[] scr, bool isSubFormEvent, int execNum, out long[] progress)
	{
		progress = null;
		return false;
	}

	private bool Compare(long val1, long val2, int comparer, ref long[] progress)
	{
		return false;
	}

	public FormBase ExecEvent(int evtId, string arg = "")
	{
		return null;
	}

	public static string[][] ReadScript(string src)
	{
		return null;
	}

	public FormBase ExecuteScript(int[][] script, string arg = "", int[] argi = null, int line = 0, bool skip = false)
	{
		return null;
	}

	public FormBase ExecuteScript(int[] scr, Script.Type scrId, string arg, bool skip)
	{
		return null;
	}

	public bool OnSubFormEvent(string subFormName, SubFormEx subForm, SubFormEx.EVENT_ID subformEventId)
	{
		return false;
	}

	private bool IsTermScriptSubFormOn(int[][] termScript, string subFormName, SubFormEx.EVENT_ID subFormEventId)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}
}
