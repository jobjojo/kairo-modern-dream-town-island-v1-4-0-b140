using System.Collections.Generic;
using form;
using kairo.unity.surface;
using kairo.unity.ui;

namespace MyFormEditor;

public class SettingBase : SubFormEx
{
	public enum ITEM_TYPE
	{
		NONE = -1,
		SPIN_BUTTON = 0,
		RADIO_BUTTON = 1
	}

	public enum USAGE_ID
	{
		デフォルト = 0,
		BGM = 1,
		SE = 2,
		回転 = 3,
		画面 = 4,
		スピード = 5
	}

	private const int WINDOW_HEADER_H = 28;

	private const int WINDOW_EXPLAIN_H = 32;

	protected MyTextLayout textLayoutExplain_;

	protected ScrollBar scrollBar_;

	private SettingEx.ITEM_ID startDispItemId_;

	private int touchCounter_;

	protected int touchIdWindowOutside_;

	protected int touchIdWindowInside_;

	protected new TouchEffectControler touchEffectManager_;

	protected SubFormEx subFormBg_;

	protected int WindowWidth { get; set; }

	public int ItemHeight { get; protected set; }

	protected int MaxDispItemNum { get; set; }

	protected List<SettingItem> ListSettingItems { get; set; }

	public int FontColorItem { get; protected set; }

	public int FontColorItemValue { get; protected set; }

	public SettingEx.ITEM_ID ItemIdSelect { get; set; }

	public SettingEx.ITEM_ID ItemIdMouseOver { get; set; }

	public int ColorItemNameSelectBg { get; protected set; }

	protected int FontColorExplain { get; set; }

	protected int FontColorExplainLock { get; set; }

	public bool IsBackOnTouchOutside { get; protected set; }

	protected int MyFontSize { get; set; }

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	private void UpdateTouch()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public virtual void OnDrawButton(Graphics g, MenuEx.BUTTON_ID buttonId, int x, int y)
	{
	}

	protected new virtual bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	private void UpdateScroll()
	{
	}

	public void SetValue(SettingEx.ITEM_ID itemId, int value, string explain = null, string explainLock = null)
	{
	}

	public void SetValue(SettingEx.ITEM_ID itemId, bool isOn, string explain = null, string explainLock = null)
	{
	}

	public void SetLock(SettingEx.ITEM_ID itemId, bool isLock)
	{
	}

	protected virtual void OnChangedValue(SettingEx.ITEM_ID itemId, int value)
	{
	}

	public bool IsDispScrollBar()
	{
		return false;
	}
}
