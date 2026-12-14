using System.Collections.Generic;
using surface;

namespace MyFormEditor;

public class KeyFocusRect
{
	public enum OPTION
	{
		NONE = 0,
		SCROLL_BAR = 1,
		LABEL = 2
	}

	private int x_;

	private int y_;

	private readonly int width_;

	private readonly int height_;

	private int uId_;

	private readonly ScrollList scrollList_;

	private readonly GraphManager graphManager_;

	private Key.ID keyId_;

	private readonly OPTION option_;

	private bool isHiddenKeyFocusAfterSelect_;

	private CUSTOM_KEY_ID customKeyId_;

	private int scrollListElementId_;

	private bool isAutoSelect_;

	private KeyFocus.FINGER_POS fingerPos_;

	public int X
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Y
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

	public int UId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ScrollList ScrollList => null;

	public GraphManager GraphManager => null;

	public Key.ID KeyId => Key.ID._0;

	public OPTION Option => OPTION.NONE;

	public bool IsHiddenKeyFocusAfterSelect => false;

	public CUSTOM_KEY_ID CustomKeyId => (CUSTOM_KEY_ID)0;

	public int ScrollListElementId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsSelectByForcus { get; set; }

	public bool IsForcedNextPageOnTouchRight { get; set; }

	public bool IsForceNextPageOnTouchLeft { get; set; }

	public Key.ID ForceOnTouchKeyIdRight { get; private set; }

	public CUSTOM_KEY_ID ForceOnTouchCustomKeyIdRight { get; private set; }

	public Key.ID ForceOnTouchKeyIdLeft { get; private set; }

	public CUSTOM_KEY_ID ForceOnTouchCustomKeyIdLeft { get; private set; }

	public Dictionary<Key.ID, bool> IsEnableMoveToOtherFocus { get; private set; }

	public bool IsHiddenFocusAlways { get; private set; }

	public bool IsHiddenFingerAlways { get; private set; }

	public int ScaleForScreenYoko { get; private set; }

	public KeyFocus.FINGER_POS FingerPos
	{
		get
		{
			return KeyFocus.FINGER_POS.AUTO;
		}
		private set
		{
		}
	}

	public KeyFocusRect(float x, float y, int width, int height, int uId, ScrollList scrollList = null, Key.ID keyId = Key.ID.MAX, CUSTOM_KEY_ID customKeyId = CUSTOM_KEY_ID.MAX, int scrollListElementId = -1, bool isAutoSelect = false, bool isHiddenKeyFocusAfterSelect = false, OPTION option = OPTION.NONE, bool isForceNextPageOnTouchRight = false, bool isForceNextPageOnTouchLeft = false, Key.ID forceOnTouchKeyIdRight = Key.ID.MAX, CUSTOM_KEY_ID forceOnTouchCustomKeyIdRight = CUSTOM_KEY_ID.MAX, Key.ID forceOnTouchKeyIdLeft = Key.ID.MAX, CUSTOM_KEY_ID forceOnTouchCustomKeyIdLeft = CUSTOM_KEY_ID.MAX, bool isSelectByFocus = false, bool isEnableMoveToOtherFocusRight = true, bool isEnableMoveToOtherFocusLeft = true, bool isEnableMoveToOtherFocusUp = true, bool isEnableMoveToOtherFocusDown = true, bool isHiddenFocusAlways = false, bool isHiddenFingerAlways = false, KeyFocus.FINGER_POS fingerPos = KeyFocus.FINGER_POS.AUTO, int scaleForScreenYoko = 100)
	{
	}

	public KeyFocusRect(float x, float y, int width, int height, int uId, GraphManager graphManager)
	{
	}
}
