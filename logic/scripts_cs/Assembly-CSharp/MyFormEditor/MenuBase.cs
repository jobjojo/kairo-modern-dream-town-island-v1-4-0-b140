using System;
using System.Collections.Generic;
using UnityEngine;
using form;
using java.io;
using kairo.unity.ui;
using main;

namespace MyFormEditor;

public class MenuBase : SubFormEx
{
	private enum STATE_ID
	{
		BUTTON_IN = 0,
		STAY = 1
	}

	public enum MENU_TYPE
	{
		NONE = -1,
		MAIN = 0,
		SUB = 1,
		MAX = 2
	}

	public enum VerticalAlignment
	{
		Top = 0,
		Middle = 1
	}

	public enum HorizontalAlignment
	{
		Left = 0,
		Center = 1,
		Right = 2
	}

	private const int AUTO_SLIDE_MAX_FRAME = 4;

	private const int BOTTOM_MARGIN = 35;

	protected static int[] selectingMenuButtonId_;

	protected List<MenuButton> listMenuButtons_;

	protected new int topY_;

	protected int topYYoko_;

	protected SubFormEx subFormBg_;

	protected bool isBackOnTouchOutside_;

	protected bool isTouchDownForBackOnTouchOutside_;

	protected bool isAutoOpenSubMenuWhenChangeFocus_;

	protected SoftLabel.SOFT softLabelId1_;

	protected int fontColor_;

	protected VerticalAlignment verticalAlignment_;

	protected VerticalAlignment verticalAlignmentYoko_;

	protected bool isVisibleSiteButton_;

	protected int outlineFontColor_;

	private MenuEx.BUTTON_ID pressedButtonId_;

	private bool isTouchedSomething_;

	private State<STATE_ID> myState_;

	private int subformSlideFrame_;

	private MenuEx.BUTTON_ID mouseOverButtonId_;

	private int waitCounterMouseOver_;

	protected Key.ID keyIdForSiteButton_;

	private MyTextLayout textLayoutSite_;

	private float oldMouseX_;

	private float oldMouseY_;

	private Finger finger_;

	private bool isVisibleFingerForIosOrAndroid_;

	public int TextMarginRight { get; set; }

	public int TextMarginLeft { get; set; }

	public int TextMarginRightSub { get; set; }

	public int TextMarginLeftSub { get; set; }

	public int IconMarginRight { get; set; }

	public int NewMargin { get; set; }

	public int NewMarginSub { get; set; }

	public int NumMargin { get; set; }

	public int NumMarginSub { get; set; }

	public bool[] IsSelectedMenu { get; private set; }

	public int FontColor => 0;

	public int TouchMarginTop { get; set; }

	public int TouchMarginBottom { get; set; }

	public int TouchMarginRight { get; set; }

	public int OutlineFontColor
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int FrameCounter { get; private set; }

	public bool IsChangeSelectByMouseOver { get; protected set; }

	public Dictionary<MENU_TYPE, int> MenuFontSize { get; private set; }

	public Dictionary<MENU_TYPE, HorizontalAlignment> MenuTextHorizontalAlignment { get; private set; }

	protected bool IsCloseBySwipeOutside { get; set; }

	protected int MaxFrameFrameIn { get; set; }

	protected int SubMenu1PlusX { get; set; }

	protected int SubMenu2PlusX { get; set; }

	protected bool IsAutoSlideSubMenuButton { get; set; }

	public int ParentMenuBrightness { get; protected set; }

	protected Vector2Int PlusPosSiteButton { get; set; }

	protected Vector2Int PlusPosSiteButtonTate { get; set; }

	public int DefaultFontSize { get; set; }

	public Finger Finger => null;

	public bool IsVisibleFingerForIosOrAndroid
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void InitState()
	{
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private bool StateButtonIn()
	{
		return false;
	}

	private void UpdateTouch()
	{
	}

	protected void EndMenu()
	{
	}

	protected MenuButton GetMenuButton(MenuEx.BUTTON_ID buttonId)
	{
		return null;
	}

	private MenuButton GetMenuButton(MenuEx.BUTTON_ID buttonId, int[] mainId)
	{
		return null;
	}

	private void UpdateKeyUp(int levelId, List<MenuButton> listMenuButtons)
	{
	}

	private void UpdateKeyDown(int levelId, List<MenuButton> listMenuButtons)
	{
	}

	private void UpdateKey()
	{
	}

	private void UpdateKeySelect()
	{
	}

	public override void Draw(kairo.unity.ui.Graphics g)
	{
	}

	private bool IsVisibleSiteButton(bool isScreenTate)
	{
		return false;
	}

	private void DrawButtons(kairo.unity.ui.Graphics g, int x, int y, float mouseX, float mouseY, Res.RESFORMEDITOR_IMG imageId, List<MenuButton> listMenuButtons, int level, ref MenuEx.BUTTON_ID buttonId)
	{
	}

	private bool IsTouchOutside()
	{
		return false;
	}

	private int GetAddY(int topY, int buttonH, int level, List<MenuButton> listMenuButtons)
	{
		return 0;
	}

	private void SetButtonId(MenuEx.BUTTON_ID buttonId)
	{
	}

	protected virtual bool OnSelected(MenuEx.BUTTON_ID buttonId)
	{
		return false;
	}

	public void SetVisible(MenuEx.BUTTON_ID buttonId, bool isVisible)
	{
	}

	public bool IsVisible(MenuEx.BUTTON_ID buttonId)
	{
		return false;
	}

	public void SetDispText(MenuEx.BUTTON_ID buttonId, string text)
	{
	}

	public void SetFontColor(MenuEx.BUTTON_ID buttonId, int r, int g, int b)
	{
	}

	public void SetShowNew(MenuEx.BUTTON_ID buttonId, bool isShow)
	{
	}

	public void SetNum(MenuEx.BUTTON_ID buttonId, int num)
	{
	}

	public void SetEnable(MenuEx.BUTTON_ID buttonId, bool isEnable)
	{
	}

	public bool IsEnable(MenuEx.BUTTON_ID buttonId)
	{
		return false;
	}

	public void SetFontSize(MENU_TYPE menuType, int fontSize)
	{
	}

	public void SetTextHorizontalAlignment(MENU_TYPE menuType, HorizontalAlignment alignment)
	{
	}

	private MenuButton GetButton(List<MenuButton> listButtons, MenuEx.BUTTON_ID buttonId)
	{
		return null;
	}

	public void TouchCheck(MenuEx.BUTTON_ID buttonId)
	{
	}

	public virtual void OnDrawButton(kairo.unity.ui.Graphics g, MenuEx.BUTTON_ID buttonId, int x, int y)
	{
	}

	protected new virtual bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	protected List<MenuButton> GetChildren(MenuEx.BUTTON_ID buttonId)
	{
		return null;
	}

	public virtual void SaveOrLoad(IDisposable stream)
	{
	}

	public void OnSerialize(OutputStream stream)
	{
	}

	public void OnDeserialize(InputStream stream)
	{
	}
}
