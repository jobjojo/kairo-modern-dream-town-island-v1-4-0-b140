using System.Collections.Generic;
using MyFormEditor;
using data;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormBuildingTargetAllCompleteSub : SubFormBuildingTargetAllComplete
{
	private ChipModel chipModel_;

	private ChipModelData groundModel_;

	public SubFormBuildingTargetAllCompleteSub(ChipModel chipModel)
	{
	}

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

	protected override void OnDrawBackGround(OnDrawData arg)
	{
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	protected override void OnPress(Key.ID keyId)
	{
	}

	protected override void OnPress(CUSTOM_KEY_ID keyId)
	{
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

	protected override void OnChangedNumByScrollBar(int num, int scrollBarId)
	{
	}
}
