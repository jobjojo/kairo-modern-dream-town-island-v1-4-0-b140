using System.Collections.Generic;
using form;
using kairo.unity.ui;

namespace MyFormEditor;

public class SaveSlotBase : SubFormEx
{
	private class SaveDataInfo
	{
		public string NameAuto { get; private set; }

		public int YearAuto { get; private set; }

		public int MonthAuto { get; private set; }

		public int WeekAuto { get; private set; }

		public long MoneyAuto { get; private set; }

		public SEASON_ID SeasonIdAuto { get; private set; }

		public int HourAuto { get; private set; }

		public int MinutesAuto { get; private set; }

		public string Name { get; private set; }

		public int Year { get; private set; }

		public int Month { get; private set; }

		public int Week { get; private set; }

		public long Money { get; private set; }

		public SEASON_ID SeasonId { get; private set; }

		public int Hour { get; private set; }

		public int Minutes { get; private set; }

		public bool IsRoundPlay { get; private set; }

		public string TimeInfo { get; private set; }

		public SaveDataInfo(string nameAuto, int yearAuto, int monthAuto, int weekAuto, long moneyAuto, string name, int year, int month, int week, long money, bool isRoudPlay = false, SEASON_ID seasonIdAuto = SEASON_ID.春, SEASON_ID seasonId = SEASON_ID.春, int hourAuto = 0, int minutesAuto = 0, int hour = 0, int minutes = 0)
		{
		}

		public SaveDataInfo(string name, int year, int month, int week, long money, bool isRoudPlay = false, SEASON_ID seasonId = SEASON_ID.春, int hour = 0, int minutes = 0)
		{
		}

		public SaveDataInfo(string name, long money, bool isRoudPlay, string timeInfo)
		{
		}
	}

	public enum RESULT
	{
		NONE = -1,
		NEWGAME = 0,
		NEWGAME_OVERWRITE = 1,
		CONTINUE_AUTO = 2,
		CONTINUE_MANUAL = 3,
		DELETE = 4,
		MAX = 5
	}

	public enum SEASON_ID
	{
		春 = 0,
		夏 = 1,
		秋 = 2,
		冬 = 3
	}

	private enum SAVE_SLOT_STATE
	{
		SELECT_SAVE_SLOT = 0,
		SELECT_MENU = 1
	}

	private enum SLOT_TYPE
	{
		NONE = -1,
		AUTO = 0,
		MANUAL = 1,
		MAX = 2
	}

	public const int WAIT_FRAME_PAGE_BUTTON_FIRST = 10;

	public const int WAIT_FRAME_PAGE_BUTTON = 2;

	public static int WINDOW_HEADER_H;

	public static int EXPLAIN_H;

	public static int SLOT_H;

	private Dictionary<SEASON_ID, string> SEASON_NAMES;

	private int page_;

	private List<SaveDataInfo> listSaveDataInfo_;

	private SAVE_SLOT_STATE stateSaveSlot_;

	private EffectSelectKeyFocus effectSelect_;

	private SLOT_TYPE keyFocusSelectSlotId_;

	private SLOT_TYPE mouseOverSlotId_;

	private int keyFocusSelectMenuId_;

	private int mouseOverMenuId_;

	private Finger finger_;

	private MyTextLayout textLayoutCompanyName_;

	private MyTextLayout textLayoutHeader_;

	private MyTextLayout textLayoutFooter_;

	private MyTextLayout textLayoutCleared_;

	private MyTextLayout textLayoutTime_;

	private MyTextLayout textLayoutMoney_;

	private int maxMenuButtonNum_;

	private float oldMouseX_;

	private float oldMouseY_;

	private const Key.ID KEY_ID_SLOT_AUTO = Key.ID._0;

	private const Key.ID KEY_ID_SLOT_MANUAL = Key.ID._1;

	private const Key.ID KEY_ID_CONTINUE = Key.ID._5;

	private const Key.ID KEY_ID_NEWGAME = Key.ID._6;

	private const Key.ID KEY_ID_DELETE = Key.ID._7;

	private const Key.ID KEY_ID_CLOSE = Key.ID._8;

	protected int Page
	{
		set
		{
		}
	}

	protected int WindowWidth { get; set; }

	protected int WindowHeight { get; set; }

	protected int FontColorExplain { get; set; }

	protected int FontColorContent { get; set; }

	protected bool IsDispMonth { get; set; }

	protected bool IsDispWeek { get; set; }

	protected bool IsDispSeason { get; set; }

	protected bool IsDispHourMinutes { get; set; }

	protected bool IsDispDeleteButton { get; set; }

	protected string MoneyUnitName { get; set; }

	public RESULT ResultId { get; private set; }

	public int MenuButtonWidth { get; set; }

	public int MenuButtonHeight { get; set; }

	public bool IsShowKeyFocusFrame { get; set; }

	protected bool IsCloseMenuTouchOutside { get; set; }

	public int PlusButtonBetweenX { get; set; }

	public int PlusPageButtonY { get; set; }

	public int PlusHeaderHeight { get; set; }

	public int PlusSlotHeight { get; set; }

	public int PlusFooterHeight { get; set; }

	public int PlusSubMenuY { get; set; }

	public int PlusWindowWidth { get; set; }

	public int PlusWindowHeight { get; set; }

	public int PlusContentTextX { get; set; }

	protected Rect MarginTouchSubMenu { get; set; }

	public bool IsShowAutoSlot { get; set; }

	protected bool IsUseOtherUnitTextFormat { get; set; }

	protected int MarginTouchLeftPageButton { get; set; }

	protected int MarginTouchRightPageButton { get; set; }

	protected int MarginTouchTopPageButton { get; set; }

	protected int MarginTouchBottomPageButton { get; set; }

	protected bool IsHideMoneyByZeroValue { get; set; }

	protected bool IsDarkBgOnShowMenu { get; set; }

	protected bool IsAlwaysShowMenu { get; set; }

	public override bool Init()
	{
		return false;
	}

	protected void AddSaveData(string nameAuto, int yearAuto, int monthAuto, int weekAuto, long moneyAuto, string name, int year, int month, int week, long money, bool isRoundPlay, SEASON_ID seasonIdAuto = SEASON_ID.春, SEASON_ID seasonId = SEASON_ID.春, int hourAuto = 0, int minutesAuto = 0, int hour = 0, int minutes = 0)
	{
	}

	protected void AddSaveData(string name, int year, int month, int week, long money, bool isRoundPlay, SEASON_ID seasonId = SEASON_ID.春, int hour = 0, int minutes = 0)
	{
	}

	protected void AddSaveData(string name, long money, bool isRoundPlay, string timeInfo)
	{
	}

	protected void ClearSaveData()
	{
	}

	public override bool Update()
	{
		return false;
	}

	protected override bool OnSelectBack()
	{
		return false;
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	private void UpdateTouchMenu(Key.ID keyId)
	{
	}

	private void UpdatePageButton(Key.ID keyId)
	{
	}

	private void UpdateTouchSlot(Key.ID keyId)
	{
	}

	private void UpdateTouchSlotSelect(SLOT_TYPE slotId)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	protected override void OnPress(Key.ID keyId)
	{
	}

	private void DrawContent(Graphics g, int baseX, int baseY, int baseW, int baseH, bool isAuto, SaveDataInfo saveDataInfo)
	{
	}

	private void DrawMenu(Graphics g, int windowX, int windowY, int windowW, int windowH, float mouseX, float mouseY)
	{
	}

	protected virtual bool OnSelected(RESULT resultId, int page)
	{
		return false;
	}

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}
}
