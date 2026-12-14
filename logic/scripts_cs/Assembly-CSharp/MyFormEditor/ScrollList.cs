using System.Collections.Generic;
using form;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace MyFormEditor;

public class ScrollList
{
	public enum STATE
	{
		START = 0,
		STAY = 1,
		PUSH = 2,
		DRAG = 3,
		DRAG_BAR = 4,
		AUTO_SCROLL = 5
	}

	public enum RESULT_ONCLICK
	{
		NONE = 0,
		CHANGE_SELECT = 1,
		SELECTED = 2,
		CHANGE_TAB = 3
	}

	public enum LoopKindByButtonId
	{
		SCROLL_DISP_NUM = 0,
		SCROLL_ALL_NUM = 1,
		NOT_SCROLL = 2
	}

	public enum SELECT_TYPE
	{
		DOWN = 0,
		UP = 1
	}

	public enum OrientationId
	{
		Vertical = 0,
		Horizontal = 1
	}

	public enum KEY_FOCUS_MODE
	{
		NONE = 0,
		TAB = 1,
		LIST = 2
	}

	public delegate void OnLoopedKeyFocus(Key.ID keyId);

	public enum TAB_TYPE
	{
		NONE = -1,
		TOP = 0,
		LEFT = 1,
		BOTTOM = 2
	}

	private const int DRAG_ASOBI_DISTANCE = 10;

	public const int VALUE_KEY_SCROLL_LIST_ENTER = 262144;

	private State<STATE> state_;

	public const int DEF_SCROLL_BAR_BORDER_COLOR = -1842205;

	public const int DEF_SCROLL_BAR_BG_COLOR = -3557742;

	public const int DEF_SCROLL_BAR_COLOR = -1345024;

	public const int DEF_SCROLL_BAR_KNOB_BORDER_COLOR = -16736479;

	public const int DEF_SCROLL_BAR_KNOB_BG_COLOR = -16717008;

	private readonly int DEFAULT_VALUE_TYPE;

	private int touchScroll_;

	private int dragValue_;

	private int startAutoScroll_;

	private int endAutoScroll_;

	private int startTouchId_;

	private bool isTouchEnable_;

	private Vector<int[]> touchCameraPoint_;

	private int scrollBarAlpha_;

	private static GameView view_;

	private static Canvas canvas_;

	private SubFormEx.EffectData[] effectData_;

	private int XNum_;

	private int YNum_;

	private int dispXNum_;

	private int dispYNum_;

	private int cursorX_;

	private int cursorY_;

	private int lineHeight_;

	private int lineSpace_;

	private int columnSpace_;

	private int[] margin_;

	private int elementWidth_;

	private int elementHeight_;

	private int scrollBarOffset_;

	private int touchingElementIndex_;

	private int valueType_;

	private OrientationId orientation_;

	private int listAreaOffsetX_;

	private int listAreaOffsetY_;

	private int listAreaWidthMax_;

	private int listAreaHeightMax_;

	private bool isDrawsScrollBar_;

	private bool isScrollEnable_;

	private int touchOptionFlag_;

	private Rect touchRect_;

	private Rect touchRectBar_;

	private int dragSpeed_;

	private int selectedId_;

	private int selectingId_;

	private bool isAutoScrollWhenKeyFocusOutside_;

	private int keyFocusId_;

	private int selectEffectCounter_;

	private int requestScroll_;

	private int oldPos_;

	private bool isOneTouchSelect_;

	private bool isShowSelectEffect_;

	private EffectSelect effectSelect_;

	private KeyFocus keyFocus_;

	private int originX_;

	private int originY_;

	private int keyFocusX_;

	private int keyFocusY_;

	private int uid_;

	private int maxPageNum_;

	private bool isKeyFocus_;

	private bool isAutoSelectKeyFocus_;

	private bool isAutoSelected_;

	private int allNum_;

	private LoopKindByButtonId loopKindByButtonId_;

	private int paddingLeft_;

	private int paddingRight_;

	private int paddingTop_;

	private int paddingBottom_;

	private Dictionary<Key.ID, bool> isEnableMoveToOtherFocus_;

	private KEY_FOCUS_MODE keyFocusMode_;

	private TouchOption touchOption_;

	private string messageForEmpty_;

	private int selectingTabId_;

	private bool isAutoUpdateKeyFocusByChangedSelectingTab_;

	public int ScrollBarSize { get; set; }

	public static bool IsKeyFocusSelectEnableOverAllNum { get; set; }

	public static int PaddingTouchLeft { get; private set; }

	public static int PaddingTouchRight { get; private set; }

	public static int PaddingTouchTop { get; private set; }

	public static int PaddingTouchBottom { get; private set; }

	public int StartTouchId => 0;

	public SELECT_TYPE SelectType { get; set; }

	public SubFormEx.EffectData[] EffectData => null;

	public int MarginTouchLeft { get; private set; }

	public int MarginTouchRight { get; private set; }

	public int MarginTouchTop { get; private set; }

	public int MarginTouchBottom { get; private set; }

	public OrientationId Orientation => OrientationId.Vertical;

	public int AreaHeightMax
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsDrawScrollBar => false;

	public Rect AllRect { get; set; }

	public int SelectedId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int KeyFocusId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int XNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int YNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int dispXNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int dispYNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool isShowSelectEffect
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool isOneTouchSelect
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int KeyFocusX => 0;

	public int KeyFocusY => 0;

	public int UId => 0;

	public bool IsKeyFocus
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsEnableInputBySelectButton { get; set; }

	public OnLoopedKeyFocus OnLoopedKeyFocus_ { get; set; }

	public bool IsGotoOutFocusWhenLoop { get; set; }

	public bool IsDesselectWhenOutForcus { get; set; }

	public bool IsKeyFocusSelectEnableOverAllNum_ { get; set; }

	public bool IsEnableAutoScrollOnRelease { get; set; }

	public bool IsHideSelectFrameOnScroll { get; set; }

	public bool IsDrawedThisFrame { get; set; }

	public KEY_FOCUS_MODE KeyFocusMode
	{
		get
		{
			return KEY_FOCUS_MODE.NONE;
		}
		set
		{
		}
	}

	public TAB_TYPE TabType { get; private set; }

	public int TabSize { get; private set; }

	public int TabNum { get; private set; }

	public SubFormEx SubFormEx { get; set; }

	public bool IsForcedNextPageOnTouchRight { get; set; }

	public bool IsForcedNextPageOnTouchLeft { get; set; }

	public int elementWidth => 0;

	public int elementHeight => 0;

	public int elementsNum => 0;

	public int scrollBarOffset => 0;

	public int SelectingTabId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsAutoUpdateKeyFocusByChangedSelectingTab
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static void SetTouchPadding(int left, int top, int right, int bottom)
	{
	}

	public ScrollList(int XNum, int YNum, int dispXNum, int dispYNum, int lineHeight, int lineSpace, int valueType, int columnSpace = 0, bool drawsScrollBar = true, int allNum = -1, KeyFocus keyFocus = null, int uid = -1, bool isAutoSelectKeyFocus = false, int maxSizeEffectSelect = 6, LoopKindByButtonId loopKindByButtonId = LoopKindByButtonId.SCROLL_DISP_NUM, bool isAutoSelected = true, bool isEnableMoveToOtherFocusRight = true, bool isEnableMoveToOtherFocusLeft = true, bool isEnableMoveToOtherFocusUp = true, bool isEnableMoveToOtherFocusDown = true, TAB_TYPE tabType = TAB_TYPE.NONE, int tabSize = 32, int tabNum = 3, int touchMarginLeft = 0, int touchMarginRight = 0, int touchMarginTop = 0, int touchMarginBottom = 0, TouchOption touchOption = null, string messageForEmpty = "")
	{
	}

	public void SetFingerPos(KeyFocus.FINGER_POS fingerPos)
	{
	}

	public void InitEffect()
	{
	}

	public void SetPadding(int left, int right, int top, int bottom)
	{
	}

	public void SetKeyFocus(KeyFocus keyFocus)
	{
	}

	public void SetNum(int XNum, int YNum, int allNum = -1)
	{
	}

	private bool IsFocseRelaseSelect()
	{
		return false;
	}

	public ScrollList SetMaxPageNum(int maxPage)
	{
		return null;
	}

	public void SetStartTouchId(int startId)
	{
	}

	public void SetTouchRect(Rect touchRect, bool isShowFocus = true)
	{
	}

	public void RequestAutoScroll(int scrollId)
	{
	}

	public STATE GetState()
	{
		return STATE.START;
	}

	public bool IsScrolling()
	{
		return false;
	}

	public bool Update(bool isTouchEnable = true, bool isTopForm = false)
	{
		return false;
	}

	private bool StateStart()
	{
		return false;
	}

	private bool StateAutoScroll()
	{
		return false;
	}

	public int GetAreaWidth()
	{
		return 0;
	}

	public int GetAreaHeight()
	{
		return 0;
	}

	public int GetScroll()
	{
		return 0;
	}

	public int GetTopContentsNum()
	{
		return 0;
	}

	public int GetLastContentsNum(bool isAllNum = true)
	{
		return 0;
	}

	private int GetScrollNum()
	{
		return 0;
	}

	public bool AddScroll(int addNum)
	{
		return false;
	}

	public int GetMaxScrollNum()
	{
		return 0;
	}

	public int SetScroll(int contentsNum)
	{
		return 0;
	}

	public void GotoScrollStart()
	{
	}

	public void GotoScrollEnd()
	{
	}

	public bool IsScrollStart()
	{
		return false;
	}

	public bool IsScrollEnd()
	{
		return false;
	}

	public void SetUseScroll(bool isUseScroll)
	{
	}

	public RESULT_ONCLICK OnTouchEvent(TouchEvent e, bool isExistWindow = false)
	{
		return RESULT_ONCLICK.NONE;
	}

	private void OnTouchDrag(TouchEvent e, int scale)
	{
	}

	private RESULT_ONCLICK OnTouchMove(TouchEvent e, int scale)
	{
		return RESULT_ONCLICK.NONE;
	}

	private RESULT_ONCLICK OnTouchDown(TouchEvent e, int scale)
	{
		return RESULT_ONCLICK.NONE;
	}

	private RESULT_ONCLICK OnTouchDownContent(TouchEvent e, int scale)
	{
		return RESULT_ONCLICK.NONE;
	}

	private void UpdateSelect(TouchEvent e, ref RESULT_ONCLICK result, int scale = 100)
	{
	}

	private void OnTouchGridDrag(TouchEvent e, int scale)
	{
	}

	private void DragScrollBar(TouchEvent e, int scale)
	{
	}

	public int GetMaxScroll()
	{
		return 0;
	}

	private void OnTouchClick(TouchEvent e)
	{
	}

	private void OnTouchLost(TouchEvent e)
	{
	}

	private RESULT_ONCLICK OnTouchUp(TouchEvent e)
	{
		return RESULT_ONCLICK.NONE;
	}

	private int GetTouchId(TouchEvent e, int scale = 100)
	{
		return 0;
	}

	public void AddTouch(Graphics g, bool isExistWindow = false)
	{
	}

	private void DrawTouch(Graphics g, int selectId, bool isShowSelectEffect, int scale)
	{
	}

	public void DrawBg(Graphics g, int x, int y, int width, int height, int red, int green, int blue, int alpha, int paddingLeft = 0, int paddingRight = 0, int paddingTop = 0, int paddingBottom = 0)
	{
	}

	public void Draw(Graphics g, bool isTopForm = true, bool isDrawEffect = true, float scrollListX = 0f, float scrollListY = 0f, int scrollListWidth = 0, int scrollListHeight = 0)
	{
	}

	public int GetSelectId(bool isPlusStartTouchId = true)
	{
		return 0;
	}

	public void SetSelectingId(int selectingId = -1)
	{
	}

	public int GetSelectingId()
	{
		return 0;
	}

	public void SetSelectId(int selectId = -1)
	{
	}

	public void OnTouchList(int type, int v, TouchEvent e)
	{
	}

	public void DrawScrollBar(Graphics g, float x, float y, int colorBar = -1345024, int colorBorder = -1842205, int colorBg = -3557742, int touchPaddingLeft = 4, int touchPaddingTop = 4, int touchPaddingRight = 4, int touchPaddingBottom = 4)
	{
	}

	public int GetScrollBarAlpha()
	{
		return 0;
	}

	private int GetColumnsNum()
	{
		return 0;
	}

	private int GetLinesNum()
	{
		return 0;
	}

	private int GetCurrentColumnElementsNum()
	{
		return 0;
	}

	private int GetLineElementsNum(int lineNo)
	{
		return 0;
	}

	private int GetCurrentLineElementsNum()
	{
		return 0;
	}

	public void SetElementsNum(int num)
	{
	}

	public void SetElementsMaxNum(int num)
	{
	}

	public int GetWidth()
	{
		return 0;
	}

	public int GetHeight()
	{
		return 0;
	}

	public void SetXNum(int xNum)
	{
	}

	public void SetYNum(int yNum)
	{
	}

	public int GetCursorIndex()
	{
		return 0;
	}

	public void SetCursorIndex(int index)
	{
	}

	public int GetMaxNum()
	{
		return 0;
	}

	public int GetTouchingElementIndex()
	{
		return 0;
	}

	public int GetColumnSpace()
	{
		return 0;
	}

	public ScrollList Margin(int left, int right, int top, int bottom)
	{
		return null;
	}

	public int[] GetMargin()
	{
		return null;
	}

	public ScrollList SetElementSize(int width, int height)
	{
		return null;
	}

	public ScrollList SetScrollBarOffset(int offset)
	{
		return null;
	}

	public ScrollList SetOrientation(OrientationId orientation)
	{
		return null;
	}

	public ScrollList SetListAreaWidthMax(int max)
	{
		return null;
	}

	public ScrollList SetListAreaHeightMax(int max)
	{
		return null;
	}

	public ScrollList SetDrawsScrollBar(bool draws)
	{
		return null;
	}

	public void SetEnableScrollBar(bool isEnable)
	{
	}

	public ScrollList SetListAreaOffsetX(int x)
	{
		return null;
	}

	public ScrollList SetListAreaOffsetY(int y)
	{
		return null;
	}

	public ScrollList SetTouchOptionFlag(int flag)
	{
		return null;
	}

	public ScrollList AddTouchOptionFlag(int flag)
	{
		return null;
	}

	public int GetTouchOptionFlag()
	{
		return 0;
	}

	public static void DrawScrollBar(Graphics g, float x, float y, int width, int height, int maxNum, int numView, int pos, int alpha, int colorBar, int colorBg, int colorBorder, int lineHeight)
	{
	}

	public static int GetScrollBarSize(int height, int maxNum, int numView)
	{
		return 0;
	}

	public void DrawHorizontalScrollBar(Graphics g, float x, float y, int width, int height, int max, int numView, int pos, int alpha, int colorScrollBar, int colorBg, int colorBorder)
	{
	}

	public bool OnClick(Key.ID keyId)
	{
		return false;
	}

	public RESULT_ONCLICK OnClickNew(Key.ID keyId)
	{
		return RESULT_ONCLICK.NONE;
	}

	private RESULT_ONCLICK OnClickNewList(Key.ID keyId)
	{
		return RESULT_ONCLICK.NONE;
	}

	public int GetMaxContentsNum()
	{
		return 0;
	}

	private bool MoveSelectPrev(int dispNum, int numByScroll)
	{
		return false;
	}

	private bool MoveSelectNext(int dispNum, int numByScroll)
	{
		return false;
	}

	private int GetMaxFocus()
	{
		return 0;
	}

	private bool MoveSelectNextSub(int numByScroll, Key.ID keyId, ref RESULT_ONCLICK resultOnClick)
	{
		return false;
	}

	private bool MoveSelectPrevSub(int numByScroll, Key.ID keyId, ref RESULT_ONCLICK resultOnClick)
	{
		return false;
	}

	public RESULT_ONCLICK UpdateKeyFocus(bool isShowFocus = true)
	{
		return RESULT_ONCLICK.NONE;
	}

	private RESULT_ONCLICK UpdateKeyFocusList(bool isShowFocus)
	{
		return RESULT_ONCLICK.NONE;
	}

	public int GetElementY(int elementId)
	{
		return 0;
	}

	public void SetKeyFocusLast()
	{
	}

	public void SetKeyFocus(int keyFocusId)
	{
	}

	private void SetKeyFocusList(int keyFocusId)
	{
	}

	public int SetScrollForKeyFocus(int elementId)
	{
		return 0;
	}

	public bool IsOutsideFocusId()
	{
		return false;
	}

	public bool UpdateFocusId(Key.ID keyId, out RESULT_ONCLICK resultClick)
	{
		resultClick = default;
		return false;
	}

	private void UpdateFocusIdList(Key.ID keyId)
	{
	}

	private void UpdateFocusLoopOtherVec(Key.ID keyId)
	{
	}

	private void UpdateFocusIdLoopAllNum(Key.ID keyId)
	{
	}

	private void UpdateKeyFocusLoop(Key.ID keyId)
	{
	}

	private bool IsMultiCoumn()
	{
		return false;
	}

	public void AddSelectingTabId(int addValue)
	{
	}

	private RESULT_ONCLICK UpdatateFocusTab()
	{
		return RESULT_ONCLICK.NONE;
	}

	private void UpdateFocusIdTab(Key.ID keyId)
	{
	}

	private void UpdateFocusIdTabNext()
	{
	}

	private void UpdateFocusIdTabPrev()
	{
	}

	private RESULT_ONCLICK OnClickNewTab(Key.ID keyId)
	{
		return RESULT_ONCLICK.NONE;
	}
}
