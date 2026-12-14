using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class SubFormYearlyEventSub : SubFormYearlyEvent
{
	private const int IDLE_SPAN = 20;

	private const int APPEAR_SPAN = 20;

	private const int COUNT_SPAN = 20;

	private const int ITEM_SPAN = 40;

	private const int ITEM_INTERVAL = 25;

	private int itemNum_;

	private int[] finalPtsList_;

	private int calculationFrame_;

	private bool isNewRecord_;

	private int newRecordFrame_;

	private long prevBestOrg_;

	private bool isTouch_;

	private bool isFixed_;

	private bool canExit_;

	private bool canButtonExit_;

	public override bool Init()
	{
		return false;
	}

	protected override void OnStart()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	private void Touch(bool isButton = false)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	protected override void OnFinish()
	{
	}

	protected override void OnTimeLineEvent(TimeLineEventId eventId)
	{
	}

	protected override void OnCreateScrollList(ScrollList scrollList, int scrollListId)
	{
	}

	public override void OnChangedKeyFocus(KeyFocusRect keyFocusRect)
	{
	}

	public override bool OnNextFocus(List<KeyFocusRect> listRect, KeyFocusRect currentRect, Key.ID keyId, out KeyFocusRect nextRect)
	{
		nextRect = null;
		return false;
	}
}
