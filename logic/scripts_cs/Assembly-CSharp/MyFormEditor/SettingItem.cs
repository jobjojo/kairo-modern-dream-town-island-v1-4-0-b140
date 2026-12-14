using System.Collections.Generic;
using kairo.unity.ui;

namespace MyFormEditor;

public class SettingItem
{
	public enum ITEM_TYPE
	{
		NONE = -1,
		SPIN_BUTTON = 0,
		RADIO_BUTTON = 1
	}

	public const int NAME_WIDTH = 50;

	public const int NAME_HEIGHT = 20;

	private const int SCROLL_BAR_SPACE_W = 6;

	private SettingBase settingBase_;

	private MyTextLayout textLayoutName_;

	private MyTextLayout textLayoutButton_;

	private const int DISENABLE_ALPHA_RATE = 128;

	public SettingEx.ITEM_ID ItemId { get; private set; }

	public ITEM_TYPE ItemType { get; private set; }

	public List<string> ListRadioButtonTexts { get; private set; }

	public string Explain { get; set; }

	public string ExplainLock { get; set; }

	public int SelectingValue { get; set; }

	public int MaxValueNum { get; private set; }

	public bool IsLocked { get; private set; }

	public SettingBase.USAGE_ID UsageId { get; private set; }

	public SettingItem(SettingBase settingBase, SettingEx.ITEM_ID itemId, string dispText, ITEM_TYPE itemType, List<string> listRadioButtonTexts = null, int maxValueNum = 5, string explain0 = "", string explain1 = "", string explain0Lock = "", string explain1Lock = "", SettingBase.USAGE_ID usageId = SettingBase.USAGE_ID.デフォルト)
	{
	}

	public bool IsVisible()
	{
		return false;
	}

	public bool Draw(Graphics g, int x, int y, bool isSelecting, int itemHeight, int windowWidth, float mouseX, float mouseY)
	{
		return false;
	}

	private void DrawSpinButton(Graphics g, int x, int y, bool isSelecting, int itemHeight, int windowWidth)
	{
	}

	private void DrawRadioButton(Graphics g, int x, int y, int windowWidth)
	{
	}

	public bool SetValue(int value)
	{
		return false;
	}

	public void SetLock(bool isLock)
	{
	}

	public bool AddValue(int add)
	{
		return false;
	}

	public bool UpdateTouch(int touchCounter)
	{
		return false;
	}

	private bool UpdateTouchSpinButton(int touchCounter)
	{
		return false;
	}

	private bool UpdateTouchRadioButton()
	{
		return false;
	}
}
