using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.form;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormEx : SubForm
{
	public enum FORM_EDITOR
	{
		BackGround = 0,
		Boot = 1,
		BuildingInfo = 2,
		BuildingLevelUp = 3,
		BuildingList = 4,
		BuildingWorkerSetting = 5,
		ChipModelList = 6,
		CitizenInfo = 7,
		CitizenList = 8,
		CitizenRetireList = 9,
		ContestTop = 10,
		DialogOK = 11,
		DialogSave = 12,
		Dialog = 13,
		Ending = 14,
		EventMsg = 15,
		GameStart = 16,
		GetChipModel = 17,
		GetItem = 18,
		Get = 19,
		House = 20,
		ItemList = 21,
		Loading = 22,
		MainBtmBar = 23,
		MainTopBar = 24,
		Manual = 25,
		MarryEvent = 26,
		Menu = 27,
		MsgBox = 28,
		NewBaby = 29,
		NewCitizen = 30,
		News = 31,
		PowerUp_Citizen = 32,
		Propose = 33,
		PtsPurchase = 34,
		Ranking = 35,
		Rebuilding = 36,
		ItemDevelopList = 37,
		SaveSlotSelect = 38,
		SaveSlot = 39,
		Shop = 40,
		Talk = 41,
		Title = 42,
		TownInfo = 43,
		TownRevitalization = 44,
		UIChipModelList = 45,
		UIWidenMap = 46,
		UseItemBuilding = 47,
		YearlyEvent = 48,
		Max = 49
	}

	public enum ScreenEffectType
	{
		DEFAULT = 0
	}

	protected enum STATE
	{
		HIDE = 0,
		FADE_IN = 1,
		STAY = 2,
		FADE_OUT = 3
	}

	public enum EVENT_ID
	{
		START = 0,
		OPENED = 1,
		END = 2,
		MAX = 3
	}

	public enum UNITY_ID
	{
		ANDROID = 0,
		IOS = 1,
		SWITCH = 2,
		PS4 = 3,
		STANDALONE = 4
	}

	public enum IMAGE_NUM_APPEARANCE_TYPE
	{
		なし = 0,
		フレームイン_上から下 = 1,
		フレームイン_下から上 = 2
	}

	public class EffectData
	{
		private int alpha_;

		private int scale_;

		private int addX_;

		private int addY_;

		private int frame_;

		private int width_;

		private int height_;

		public int Alpha
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Scale
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int AddX
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int AddY
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Frame
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Width => 0;

		public int Height => 0;

		public EffectData(int width = 0, int height = 0)
		{
		}
	}

	protected class ImageDataByKeyId
	{
		public Image image_;

		public int u_;

		public int v_;

		public int w_;

		public int h_;

		public int marginX_;

		public int marginY_;

		public bool isFlipHorizontal_;

		public bool isFlipVertical_;

		public bool isNineSlice_;

		public int swidth_;

		public int sheight_;

		public bool isInWindow_;

		public ImageDataByKeyId(Image image, int u = 0, int v = 0, int w = -1, int h = -1, int marginX = 0, int marginY = 0, bool isFlipHorizontal = false, bool isFlipVertical = false, bool isNineSlice = false, int swidth = -1, int sheight = -1, bool isInWindow = true)
		{
		}
	}

	protected class SebDataByKeyId
	{
		public Seb seb_;

		public int marginX_;

		public int marginY_;

		public int frame_;

		public int flipMode_;

		public int imgId_;

		public bool isInWindow_;

		public SebDataByKeyId(Seb seb, int marginX = 0, int marginY = 0, int frame = 0, int flipMode = 0, int imgId = -1, bool isInWindow = true)
		{
		}
	}

	protected class BoxDataByKeyId
	{
		public int marginX_;

		public int marginY_;

		public Image image_;

		public bool isInWindow_;

		public BoxDataByKeyId(Color color, int marginX, int marginY, int width, int height, bool isInWindow = true)
		{
		}
	}

	public const int START_SCREEN_EFFECT_FRAME = 30;

	public const int FINISH_SCREEN_EFFECT_FRAME = 30;

	public const int VALUE_KEY_SCROLL_LIST = 131072;

	public const int VALUE_KEY_CUSTOM = 196608;

	public const int WINDOW_FLAG_CANCEL_BUTTON = 1;

	public const int WINDOW_FLAG_NO_EFFECT = 2;

	public static bool IsInOffscreen;

	public static OnEvent onEvent_;

	public static readonly Dictionary<Key.STATE, int> KeyIds;

	protected static bool isSpeedPriority_;

	private static bool isOriginalTouchEffectControler_;

	protected static TouchEffectControler touchEffectManager_;

	protected static TouchEffectControler touchEffectManagerFor独立_;

	private static KeyPadBase keyPad_;

	private bool isExistForcusRect_;

	protected bool isTouchEnableByLayoutText_;

	private bool isFirstDraw_;

	protected bool isUseBlur_;

	protected EffectData buttonEffect_;

	protected Dictionary<EVENT_ID, bool> isEnableEvent_;

	private bool isDoneInit;

	protected KeyFocus keyFocus_;

	protected Key.ID keyIdPageLeft_;

	protected Key.ID keyIdPageRight_;

	private bool isChangePageByKeyFocusOut_;

	protected bool isModule_;

	protected bool isUseScreenFadeOut_;

	protected bool isUseScreenFadeIn_;

	protected bool isEnableScreenFadeOutOnBack_;

	protected int fadeFrameMax_;

	protected bool isUseFinishProduction_;

	protected ScreenEffectType screenEffectTypeOpen_;

	protected ScreenEffectType screenEffectTypeClose_;

	protected bool isIncludeKeyInputOnTouch_;

	private int waitFrameCounter_;

	private int screenWidth_;

	private int screenHeight_;

	private bool isEndEventEnd_;

	protected bool isNotEffectStartOrEnd_;

	protected int loopCounterEx_;

	protected int maxTimeLineFrameNum_;

	protected int currentTimeLineFrameId_;

	protected float fCurrentTimeLineFrameId_;

	protected int oldCurrentTimeLineFrameId_;

	protected bool bScrollListStay_;

	protected bool isHideWhenNotTopForm_;

	private const int WAIT_SELECT_FRAME = 6;

	protected State<STATE> subFormState_;

	protected int waitSelectCounter_;

	protected Key.ID keyId_;

	protected SubFormEx callerSubForm_;

	private CUSTOM_KEY_ID customKeyId_;

	private bool debug_;

	protected string subFormName_;

	protected string subFormNameFull_;

	protected Key.ID touchedKeyId_;

	protected int touchedScrollListId_;

	protected Dictionary<Key.ID, int> uidByKeyId_;

	protected Dictionary<CUSTOM_KEY_ID, int> uidByCustomKeyId_;

	protected Dictionary<Key.ID, SebDataByKeyId> sebByKeyId_;

	protected Dictionary<CUSTOM_KEY_ID, SebDataByKeyId> sebByCustomKeyId_;

	protected Dictionary<Key.ID, ImageDataByKeyId> imageByKeyId_;

	protected Dictionary<CUSTOM_KEY_ID, ImageDataByKeyId> imageByCustomKeyId_;

	protected Dictionary<Key.ID, BoxDataByKeyId> boxByKeyId_;

	protected Dictionary<Key.ID, int> imageScaleByKeyId_;

	protected Dictionary<CUSTOM_KEY_ID, int> imageScaleByCustomKeyId_;

	protected FormBase topForm_;

	private bool isPressed_;

	private bool isHolded_;

	protected int leftX_;

	protected int topY_;

	private bool bEnd_;

	private MySprite spBtnDebugLeft_;

	private MySprite spBtnDebugRight_;

	public int pageNum_;

	public int maxPage_;

	protected bool isSelectBack_;

	protected string oldSoftLabelLeft_;

	protected string oldSoftLabelRight_;

	protected bool isFinished_;

	public int finishFrame_;

	protected bool isPlayTimeLine_;

	protected int maxTimeLineEventId;

	protected List<MyFrameEvent> listFrameEvents_;

	protected bool isExistWindow_;

	protected bool isSubForm_;

	private int oldScreenWidth_;

	private int oldScreenHeight_;

	public SoftLabel.SOFT softId1_;

	public SoftLabel.SOFT softId2_;

	public SoftLabel.SOFT softId3_;

	protected SoftLabel.SOFT defaultSoftId1_;

	protected SoftLabel.SOFT defaultSoftId2_;

	private List<Key.ID> listKeyIds_;

	protected bool isChangedMousePos_;

	protected float mouseX_;

	protected float mouseY_;

	protected bool isDragging_;

	protected List<Key.ID> listDisableTouchKeyIds_;

	protected List<CUSTOM_KEY_ID> listDisableTouchCustomKeyIds_;

	private MiniMessage miniMessage_;

	protected bool isShowKeyPad_;

	public static readonly int START_PRODCTION_TIME;

	public static readonly int FINISH_PRODCTION_TIME;

	public static readonly int BUTTON_START_FRAME;

	public static readonly int BUTTON_END_FRAME;

	public static readonly int SCROLL_LIST_FRAME;

	public static string LastOpenedSubFormNameForDebug { get; set; }

	public static bool IsSpeedPriority
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static bool IsClearCustomKeyBuffer { get; set; }

	public static UNITY_ID UnityId { get; set; }

	public static bool IsEnableBackKeyByAnySoftLabel { get; set; }

	public static bool IsShowKeyForcusAtFirst { get; set; }

	public static bool IsShowKeyFocusRectInScrollList { get; set; }

	public static bool IsWindowPageButtonAutoMove { get; set; }

	public static bool IsShowKeyFocusFinger { get; set; }

	public static bool IsShowKeyFocusRect { get; set; }

	public static float PageButtonAutoMoveFrame { get; set; }

	public static float PageButtonAutoMoveWidth { get; set; }

	public static bool IsReleaseKeyFocusOnTouchOther { get; set; }

	public static int SubFormNameYForDebug { get; set; }

	public static bool IsResetKeyFocusOnChangedTimeLineCurrentFrame { get; set; }

	public static int MouseWheelOrientation { get; protected set; }

	public static bool IsInputPageByFormEditor { get; set; }

	public static bool IsEnableMouseOverForEditor { get; set; }

	public static bool IsForceDisableMouseOver { get; set; }

	public static bool IsBlur { get; set; }

	public static KeyPadBase KeyPad
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public KeyFocus KeyFocus_ => null;

	public Key.ID KeyIdPageLeft
	{
		get
		{
			return Key.ID._0;
		}
		set
		{
		}
	}

	public Key.ID KeyIdPageRight
	{
		get
		{
			return Key.ID._0;
		}
		set
		{
		}
	}

	public bool IsChangePageByKeyFocusOut
	{
		get
		{
			return false;
		}
		protected set
		{
		}
	}

	public bool IsModule
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected bool IsCloseBySoftKeyModoru { get; set; }

	public bool IsVisibleEx { get; set; }

	protected float TimeLineFramePlusValue { get; set; }

	public bool IsNotEffectStartOrEnd => false;

	public bool IsHideWhenNotTopForm
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SubFormEx CallerSubForm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Key.ID KeyId => Key.ID._0;

	public FormBase TopForm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected int PressCounter { get; private set; }

	protected bool IsPressed => false;

	protected int HoldCounter { get; private set; }

	public int leftX
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int topY
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool bEnd => false;

	public bool IsFinished => false;

	public bool IsPlayTimeLine
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsSelectBack => false;

	public bool IsSubForm => false;

	protected bool IsChangedScreenSize { get; private set; }

	public int SpecialInputUid { get; protected set; }

	protected int KeyFocusStartFrame { get; set; }

	public bool IsForcusedAutoKeyFocus { get; private set; }

	protected bool IsAutoResetLoopCounterExByUpdatePage { get; set; }

	public bool IsOnScrollDraging { get; set; }

	public int ScrollDragingUid { get; set; }

	protected MiniMessage MiniMessage
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected int MouseOverUid { get; set; }

	protected bool IsCloseFormOnInput { get; set; }

	public static SubFormEx MakeFormEditor(FORM_EDITOR formEditorId)
	{
		return null;
	}

	private void DrawScreenEffectStart(kairo.unity.ui.Graphics g, int frameNum, ScreenEffectType screenType)
	{
	}

	private void DrawScreenEffectEnd(kairo.unity.ui.Graphics g, int frameNum, ScreenEffectType screenType)
	{
	}

	private void UpdateScreenEffectStart(int frameNum, ScreenEffectType screenType)
	{
	}

	private void UpdateScreenEffectEnd(int frameNum, ScreenEffectType screenType)
	{
	}

	public virtual void PlayTimeLine()
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	private void SetCurrentTimeLineFrameId(int frameId)
	{
	}

	public virtual bool Final(bool immediately = false)
	{
		return false;
	}

	protected virtual bool Pop(bool immediately = false)
	{
		return false;
	}

	public bool UpdateFinishProduction()
	{
		return false;
	}

	private bool Finishing(bool isForcedFinish = false)
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private void UpdateScreenChangeCheck()
	{
	}

	private bool StateFadeIn()
	{
		return false;
	}

	private bool StateFadeOut()
	{
		return false;
	}

	private bool StateStay()
	{
		return false;
	}

	protected virtual bool PreOnSelectedScrollList(int id)
	{
		return false;
	}

	protected virtual void PreOnChangeSelectScrollList(int id)
	{
	}

	protected void PlusPage()
	{
	}

	private void UpdatePageCommon()
	{
	}

	protected void MinusPage()
	{
	}

	private void StateStayFocusFirst()
	{
	}

	public int GetCurrentFrameEvent()
	{
		return 0;
	}

	protected bool IsOpenEffect()
	{
		return false;
	}

	public virtual bool UpdateEvent(MyFrameEvent frameEvent)
	{
		return false;
	}

	protected void DrawBefore(kairo.unity.ui.Graphics g)
	{
	}

	private void UpdateMousePos()
	{
	}

	protected void UpdateScreenSize()
	{
	}

	public override void Draw(kairo.unity.ui.Graphics g)
	{
	}

	protected virtual void DrawAfter(kairo.unity.ui.Graphics g)
	{
	}

	protected virtual void OnTouchTextInput(Key.ID keyId)
	{
	}

	public virtual bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	public virtual bool OnTouch(CUSTOM_KEY_ID customKeyId)
	{
		return false;
	}

	public void RequestEnd()
	{
	}

	protected virtual void OnHold(CUSTOM_KEY_ID id)
	{
	}

	protected virtual void OnHold(int id)
	{
	}

	protected virtual void OnHold(Key.ID id)
	{
	}

	protected virtual void OnPress(Key.ID id)
	{
	}

	protected virtual void OnPress(CUSTOM_KEY_ID id)
	{
	}

	protected virtual void PlaySe(CUSTOM_KEY_ID keyId)
	{
	}

	protected virtual void PlaySe(Key.ID id)
	{
	}

	protected virtual void PlaySeScrollList()
	{
	}

	protected virtual bool OnClick(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	protected virtual void OnFinish()
	{
	}

	protected virtual void OnFinish(Key.ID keyId)
	{
	}

	protected virtual void OnFinish(CUSTOM_KEY_ID keyId)
	{
	}

	protected virtual void OnTimeLineEvent(int eventId)
	{
	}

	protected virtual void OnCreateScrollList(ScrollList scrollList, int scrollListId)
	{
	}

	protected void GotoTimeLineFrame(int eventId, bool isResetOldCurentTimeLineFrameId = false)
	{
	}

	protected int GetTimeLineFrame(int eventId)
	{
		return 0;
	}

	protected bool IsOnTimeLineFrame(int eventId)
	{
		return false;
	}

	protected virtual bool OnSelectBack()
	{
		return false;
	}

	protected virtual bool OnClick(Key.ID keyId)
	{
		return false;
	}

	public bool SetClick(Key.ID keyId)
	{
		return false;
	}

	public bool SetTouch(Key.ID keyId)
	{
		return false;
	}

	public bool SetClick(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	public bool SetTouch(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	private TouchComponent GetTouchComponent(Key.ID keyId)
	{
		return null;
	}

	private TouchComponent GetTouchComponent(CUSTOM_KEY_ID keyId)
	{
		return null;
	}

	private int GetWindowScale()
	{
		return 0;
	}

	public static int GetWindowScale(bool isExistWindow)
	{
		return 0;
	}

	protected virtual bool OnSelectedScrollList(int id)
	{
		return false;
	}

	protected virtual void OnChangeSelectScrollList(int id)
	{
	}

	public bool SetSelectedScrollList(int id)
	{
		return false;
	}

	public virtual void UpdatePage()
	{
	}

	public Key.ID GetTouchId()
	{
		return Key.ID._0;
	}

	public int GetTouchScrollListId()
	{
		return 0;
	}

	public void ShowDebugButton(string subFormName, bool bShowButtons)
	{
	}

	private bool StateStaySub()
	{
		return false;
	}

	private void EndStaySub()
	{
	}

	protected virtual bool OnSelectedScrollListOrTab(int touchedScrollListId)
	{
		return false;
	}

	private bool StateStaySubBackButton()
	{
		return false;
	}

	private bool SelectBack()
	{
		return false;
	}

	protected bool InputKeyIdForPage(Key.ID keyId)
	{
		return false;
	}

	protected virtual bool SetKeyFocus(Key.ID keyId)
	{
		return false;
	}

	public bool InputKey(Key.ID keyId, bool isHideAfterSelect, bool isPlaySe = true)
	{
		return false;
	}

	protected virtual bool OnClickForDisable(Key.ID keyId)
	{
		return false;
	}

	protected virtual bool OnClickForDisable(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	protected bool InputKey(CUSTOM_KEY_ID keyId, bool isHideAfterSelect)
	{
		return false;
	}

	protected bool InputCustomKey(CUSTOM_KEY_ID keyId, bool isHideAfterSelect)
	{
		return false;
	}

	private bool SetOnTouch()
	{
		return false;
	}

	private void UpdateEffect(Key.ID keyId)
	{
	}

	private void UpdateEffect(CUSTOM_KEY_ID keyId)
	{
	}

	private void UpdateEffectSeb(TouchComponent tab, SebDataByKeyId sebData, int scale = 100)
	{
	}

	private void UpdateEffectImage(TouchComponent tab, ImageDataByKeyId imageData, int scale = 100)
	{
	}

	public virtual void SetPos(int dx, int dy)
	{
	}

	protected bool DrawWindow(kairo.unity.ui.Graphics g, string title, int flag = 0, Image imageWindow = null, Image imageCancel = null, float addX = 0f, float addY = 0f, int scaleCancel = 100, EffectData buttonEffect = null, int windowWidth = -1, int windowHeight = -1, int plusXCancelButton = 0, int plusYCancelButton = 0, int cancelButtonMarginTop = 15, int cancelButtonMarginBottom = 15, int cancelButtonMarginLeft = 5, int cancelButtonMarginRight = 15, int rightChipWidth = -1, int leftChipWidth = -1, int topChipHeight = -1, int bottomChipHeight = -1)
	{
		return false;
	}

	private void _DrawWindow(kairo.unity.ui.Graphics g, string title, int ofy = 0, int flag = 0, Image imageWindow = null, Image imageCancel = null, float addX = 0f, float addY = 0f, int scaleCancel = 100, EffectData windowEffect = null, EffectData buttonEffect = null, int windowWidth = -1, int windowHeight = -1, int plusXCancelButton = 0, int plusYCancelButton = 0, int cancelButtonMarginTop = 15, int cancelButtonMarginBottom = 15, int cancelButtonMarginLeft = 5, int cancelButtonMarginRight = 15, int rightChipWidth = -1, int leftChipWidth = -1, int topChipHeight = -1, int bottomChipHeight = -1)
	{
	}

	public void DrawArrowLR(kairo.unity.ui.Graphics g, int touchAnchor, bool bEnableButton = true, Image imageLR = null)
	{
	}

	public void DrawArrowLR(kairo.unity.ui.Graphics g, int touchAnchor, float betweenX = 70f, float topY = 14f, bool bEnableButton = true, Image imageLR = null, EffectData effectLr = null, Key.STATE keyState = Key.STATE.KEYENTER, int marginLeftX = 0, int marginTopY = 0, int marginRightX = 0, int marginBottomY = 0, int joystickIndexRight = -1, int addXJoystickIconRight = 0, int addYJoystickIconRight = 0, int joystickIndexLeft = -1, int addXJoystickIconLeft = 0, int addYJoystickIconLeft = 0, int marginLeftXLeft = -1, int marginTopYLeft = -1, int marginRightXLeft = -1, int marginBottomYLeft = -1)
	{
	}

	public void SetSoftLabel(SoftLabel.SOFT soft1, SoftLabel.SOFT soft2, bool isWaitWindowOpen = true)
	{
	}

	public void Draw(kairo.unity.ui.Graphics g, float x, float y)
	{
	}

	public bool Push(FormBase form, bool isHideWhenNotTopForm)
	{
		return false;
	}

	public virtual void SetCurrentTimeLineFrame(int frame, bool isPlay = false)
	{
	}

	public void AddCurrentTimeLineFrame(int addFrame, bool isPlay = false)
	{
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	protected bool IsScreenTate()
	{
		return false;
	}

	protected bool IsOpenSpaceLeftRight()
	{
		return false;
	}

	protected bool IsPushSoftLabel(SoftLabel.SOFT softlabel)
	{
		return false;
	}

	protected int GetGameWidth()
	{
		return 0;
	}

	protected int GetGameHeight()
	{
		return 0;
	}

	public static bool IsSystemLanguage()
	{
		return false;
	}

	public virtual bool OnNextFocus(List<KeyFocusRect> list, KeyFocusRect current, Key.ID keyId, out KeyFocusRect next)
	{
		next = null;
		return false;
	}

	public virtual void OnChangedKeyFocus(KeyFocusRect keyFocusRect)
	{
	}

	protected virtual void OnChangedNumByScrollBar(int num, int scrollBarId)
	{
	}

	protected virtual void OnStart()
	{
	}

	public static string ExchangePlusValue(long value)
	{
		return null;
	}

	public static string ExchangePlusAndComma(long value)
	{
		return null;
	}

	public static string ExchangePlusValue(float value)
	{
		return null;
	}

	public static void DrawTouchEffect(kairo.unity.ui.Graphics g)
	{
	}

	public virtual void SetFormAlpha(int alpha)
	{
	}

	protected virtual void OnChangedScreenSize()
	{
	}

	protected void SetScreenEffectTypeOpen(ScreenEffectType type)
	{
	}

	protected void SetScreenEffectTypeClose(ScreenEffectType type)
	{
	}

	protected void SetIsUseScreenEffectOpen(bool isUse)
	{
	}

	protected void SetIsUseScreenEffectClose(bool isUse)
	{
	}

	protected void SerIsUseWindowEffectClose(bool isUse)
	{
	}

	private void OnEndEvent()
	{
	}

	protected void OnChangedPage()
	{
	}

	protected virtual void OnChangedPage(int pageNum)
	{
	}

	protected bool PushMatrix(kairo.unity.ui.Graphics g, float scaleX, float scaleY)
	{
		return false;
	}

	protected void PopMatrix(kairo.unity.ui.Graphics g)
	{
	}

	public void SetIsExistWindow(bool isExist)
	{
	}

	protected virtual int GetNextFocusUid(KeyFocusRect current, Key.ID keyId)
	{
		return 0;
	}

	public virtual bool OnClickForModule(Key.ID keyId)
	{
		return false;
	}

	public bool IsRunningLayoutText()
	{
		return false;
	}

	protected bool IsExistSoftLabel(Key.ID keyId, SoftLabel.SOFT softId)
	{
		return false;
	}

	protected virtual void OnSelectedScrollListForDisable(int contentId, int scrolllistId)
	{
	}

	protected virtual void OnSelectedScrollListForDisable(int contentId)
	{
	}

	public static void SetTouchEffectControler(TouchEffectControler touchEffectControler)
	{
	}

	private void WindowEffectOpen(EffectData windowEffect)
	{
	}

	private void WindowEffectClose(EffectData windowEffect)
	{
	}

	private void ButtonEffectOpen(EffectData buttonEffect)
	{
	}

	protected void ScrollListEffectOpen(EffectData[] effectData, ScrollList scrollList)
	{
	}

	protected void ImageEffectOpen(EffectData effectData)
	{
	}
}
