using System.Collections.Generic;
using form;
using kairo.unity.ui;

namespace MyFormEditor;

public class KeyFocus
{
	public enum FINGER_POS
	{
		AUTO = 0,
		LEFT = 1,
		RIGHT = 2
	}

	private List<KeyFocusRect> listKeyFocusRects_;

	private bool isGetedKeyFocusRects_;

	private bool isEnable_;

	private bool isVisible_;

	private KeyFocusRect rectFocus_;

	private Key.ID keyId_;

	private int animCounter_;

	private EffectSelectKeyFocus effectSelect_;

	private int fingerCounter_;

	private bool isEnterOnly_;

	private int firstFocusUid_;

	private bool isShowFinger_;

	private bool isShowRect_;

	private bool isHiddenFocusAlways_;

	private bool isHiddenFingerAlways_;

	private bool isSelectingScrollBar_;

	private SubFormEx form_;

	private int forcedUid_;

	private int scaleForScreenYoko_;

	private bool isAutoScroll_;

	public List<KeyFocusRect> ListKeyFocusRects
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsGetedKeyFocusRects
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsEnable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsVisible
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public KeyFocusRect RectFocus
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Key.ID KeyId
	{
		get
		{
			return Key.ID._0;
		}
		set
		{
		}
	}

	public EffectSelectKeyFocus effectSelect => null;

	public bool IsEnterOnly
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int FirstFocusUid
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsShowFinger
	{
		set
		{
		}
	}

	public bool IsShowRect
	{
		set
		{
		}
	}

	public bool IsScrollListScrollLeftRight { get; set; }

	public bool IsScrollListScrollUpDown { get; set; }

	public bool IsChangePageLeftRight { get; set; }

	public bool IsUseHitCheckInNextFocus { get; set; }

	public bool IsOnlyHitCheckInNextFocusLeftRight { get; set; }

	public bool IsOnlyHitCheckInNextFocusUpDown { get; set; }

	public bool IsWindowAutoScale { get; set; }

	public FINGER_POS FingerPos { get; set; }

	public bool IsAutoHideFinger { get; set; }

	public KeyFocus(SubFormEx form)
	{
	}

	public KeyFocus()
	{
	}

	public void HideFinger()
	{
	}

	public void ResetFocus(int uidFocus = -1, bool isForce = false, bool isResetFirstFocusUid = true, bool isResetKeyFocus = true)
	{
	}

	public void OnKeyRepeat(Key.ID keyId)
	{
	}

	public KeyFocusRect OnTouch(Key.ID keyId, bool isFirst = false)
	{
		return null;
	}

	public void UpdateFinger()
	{
	}

	public KeyFocusRect Update(ref bool isLooped, ref bool isExistFocusRect, ref bool isChangedScrollListSelect, out ScrollList.RESULT_ONCLICK resultClick, out int selectScrollListId, bool isChangePageByKeyFocusOut)
	{
		resultClick = default;
		selectScrollListId = default;
		return null;
	}

	private bool AutoScroll(KeyFocusRect nextFocus)
	{
		return false;
	}

	public bool SetFocus(out ScrollList.RESULT_ONCLICK resultClick, KeyFocusRect nextFocus = null, Key.ID keyId = Key.ID.MAX)
	{
		resultClick = default;
		return false;
	}

	private KeyFocusRect GetNextFocus(KeyFocusRect hitCheckRect, Key.ID keyId)
	{
		return null;
	}

	public int GetFocusUId()
	{
		return 0;
	}

	public bool IsForceNextPageOnTouchRight()
	{
		return false;
	}

	public bool IsForceNextPageOnTouchLeft()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void DrawFinger(Graphics g, int FRAME_NUM)
	{
	}

	private void DrawScrollBar(Graphics g, int FRAME_NUM)
	{
	}

	private void DrawRect(Graphics g)
	{
	}
}
