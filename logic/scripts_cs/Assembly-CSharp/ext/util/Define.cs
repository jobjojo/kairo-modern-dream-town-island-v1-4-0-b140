namespace ext.util;

public class Define
{
	public const string COM_GAME_TITLE = "創造タウンズ島";

	public const int COM_EVENT_CHECK_FRAME = 2;

	public const int COM_FAST_MODE_SPEED = 2;

	public const int COM_INIT_MONEY = 500;

	public const int TIME_FRAME = 200;

	public static readonly int[] TIME_HOUR;

	public const int TIME_HOUR_MAX = 13;

	public const int TIME_MONTH_MAX = 4;

	public const int TOWN_NAME_LENGTH = 16;

	public const int EVENT_RENT_MONEY = 3;

	public const int EVENT_RANKING_MONTH = 2;

	public const int LOOP_MONEY_RATE = 1;

	public const int LOOP_POINT_RATE = 20;

	public const int LOOP_ITEM_HAVE_NUM_MAX = 5;

	public const int FEVER_START_FRAME = 20;

	public const int FEVER_UP_RATE = 300;

	public const string FEVER_HAPPINESS_TEXT = "町の幸福度が高まり・・・";

	public const string FEVER_SCRIPT_TEXT = "町の熱気が高まり・・・";

	public static readonly string[] BUILD_TEXT;

	public static readonly int[] CHANGE_LAYER_UP_COSTS;

	public static readonly int[] CHANGE_LAYER_DOWN_COSTS;

	public const int CHANGE_LAYER_FLAT_COST = 20;

	public const int MISSION_CHECK_FRAME = 10;

	public const int BUILDING_POP_UP_FRAME = 45;

	public static readonly int[] BUILDING_AROUND_SEA_UP_RATE;

	public static readonly int[] BUILDING_GET_PTS_RATES;

	public const int BUILDING_VISIT_PRICE_UP_RATE_WITH_WORKER = 50;

	public const int BUILDING_VISIT_PRICE_WEIGHT = 10;

	public const int BUILDING_BIG_PURCHASE = 3;

	public const int BUILDING_SALARY_WEIGHT = 10;

	public const int BUILDING_STOCK_PROFIT_RATE = 30;

	public const int GET_DIVIDEND_MONTH = 1;

	public static readonly int[] BUILDING_TOURIST_ADD_TIME;

	public const int BUILDING_VACANT_PERIOD = 99;

	public static readonly int[] BUILDING_LV_UP_STRING_COLOR;

	public const int BUILDING_SALES_POPUP_FRAME = 120;

	public const int NATURE_HARVEST_RATE = 12;

	public const int REAL_STATE_STOCK_MAX = 50;

	public static readonly int[] HUMAN_OFFSCREEN_SIZE;

	public static readonly int[] HUMAN_FUKIDASHI_RATE;

	public static readonly int[] HUMAN_FUKIDASHI_RATE_2;

	public const int HUMAN_FUKIDASHI_CITIZEN_NUM = 40;

	public const int PRE_CITIZEN_QUEUE_MAX = 8;

	public const int PRE_CITIZEN_MARRIED_RATE = 3;

	public const int PRE_CITIZEN_LIVING_BONUS_RATE = 50;

	public static readonly int[] CITIZEN_LIVING_BONUS_METHOD;

	public const int CITIZEN_NAME_LENGTH = 8;

	public const int CITIZEN_INIT_MONEY = 10;

	public const int CITIZEN_HOUSE_REST_FRAME = 90;

	public const int CITIZEN_NIGHT_HOUSE_REST_FRAME = 20;

	public const int CITIZEN_NIGHT_WALK_SPEED = 3;

	public static readonly int[] CITIZEN_CONDITION_VALUE;

	public const int CITIZEN_CONDITION_SICK_PERIOD = 2;

	public const int CITIZEN_CONDITION_TIRED_LIMIT = 2;

	public const int CITIZEN_CONDITION_RESET_THRESHOLD = 50;

	public const int CITIZEN_OUT_SALARY = 9;

	public const int CITIZEN_OUT_TIME = 480;

	public const int CITIZEN_POP_UP_FRAME = 40;

	public const int CITIZEN_HAPPINESS_DOWN = -20;

	public static readonly int[] CITIZEN_HAPPINESS;

	public const int CITIZEN_HAPPINESS_POPULAR = 50;

	public const int CITIZEN_PROPOSE_RATE = 100;

	public const int CITIZEN_PROPOSE_THRESHOLD = 40;

	public const int CITIZEN_PROPOSE_MANUAL_THRESHOLD = 20;

	public const int CITIZEN_PROPOSE_FAILED_DOWN_FRIENDSHIP = -10;

	public const int CITIZEN_PROPOSE_WAIT_PERIOD = 3;

	public const int CITIZEN_PARTNER_PERIOD_MARRIED = 2;

	public static readonly int[] CITIZEN_WEDDING_COST;

	public const int CITIZEN_BORN_BABY_PERIOD = 4;

	public const int CITIZEN_BABY_PARAM_RATE = 50;

	public const int CITIZEN_PHONE_INTERVAL = 80;

	public const int CITIZEN_PHONE_RINGING_TIME = 20;

	public const int CITIZEN_PHONE_RTP_TIME = 25;

	public const int CITIZEN_PHONE_TIME_OUT_FRAME = 100;

	public const int CITIZEN_LETTER_RATE = 30;

	public const int CITIZEN_TALK_RATE = 100;

	public const int CITIZEN_WITH_PET_RATE = 60;

	public const int CITIZEN_SELECT_HOBBY_BUILDING_RATE = 50;

	public static readonly string[] CITIZEN_CONDITION_TEXT;

	public static readonly string[] CITIZEN_REQUEST_TEXT;

	public const int CITIZEN_RETURN_MAX = 10;

	public const int CITIZEN_RETUEN_QUEUE_MAX = 300;

	public const int CITIZEN_CHILD_ADD_MONEY = 5;

	public static readonly int[] RECRUIT_ADD_SUCCESS_RATE;

	public static readonly int[] CONTEST_CONDITION_RATE;

	public const int CONTEST_AURA_BONUS = 20;

	public const int CONTEST_MIN_SCORE_TO_WIN = 65;

	public static readonly string[] CONTEST_FUKIDASHI;

	public const int PARK_USE_RATE = 90;

	public const int PARK_TIME_OUT = 800;

	public const int PARK_RANGE = 10;

	public static readonly int[] ITEM_DEVELOP_PROGRESS;

	public const int ITEM_DEVELOP_SUCCESS_RATE = 20;

	public const int SHOP_INIT_LINEUP_NUM = 7;

	public static readonly string[] TOWN_MEETING_RESULT_TEXT;

	public static readonly int[] TOWN_MEETING_HOUR;

	public const int TOWN_MEETING_AURA_RATE = 50;

	public const int OWNER_DEAL_INITIAL_BONUS = 5;

	public const int OWNER_DEAL_CARRY_RATE = 50;

	public static readonly string[] OWNER_DEAL_COMMAND_TEXT;

	public static readonly int[] OWNER_DEAL_COMMAND_VALUE;

	public const int OWNER_DEAL_COMMAND_VALUE_MAX = 50;

	public const int OWNER_DEAL_SATISFACTION_MAX = 100;

	public static readonly string[] OWNER_DEAL_BALLOON_TEXT;

	public static readonly string[] OWNER_DEAL_NORMAL_BALLOON_TEXT;

	public static readonly string[] OWNER_DEAL_CRITICAL_BALLOON_TEXT;

	public const int OWNER_DEAL_PERSONALITY_MATCH_COST_RATE = 50;

	public const int OWNER_DEAL_PERSONALITY_MATCH_HEART_RATE = 50;

	public const int OWNER_DEAL_HOBBY_MATCH_HEART_RATE = 50;

	public const int OWNER_DEAL_CRITICAL_HEART_RATE = 100;

	public const int OWNER_STOCK_PRICE_CHART_MAX = 30;

	public const int SUBFORM_LOCK_FRAME = 30;

	public const int GROUND_CHIP_DEFAULT_DATA_ID = 8;

	public const int CHIPMODEL_NAME_LENGTH = 16;
}
