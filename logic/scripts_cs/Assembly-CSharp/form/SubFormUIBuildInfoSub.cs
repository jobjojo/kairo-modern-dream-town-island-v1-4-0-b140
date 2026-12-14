using System;
using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormUIBuildInfoSub : SubFormUIBuildInfo
{
	public enum PAGE
	{
		ROAD = 0,
		MODEL = 1,
		CHANGE_LAYER = 2,
		ANALYTICS = 3
	}

	public POS pos_;

	private Map map_;

	private PAGE page_;

	private Func<string> getOverrideIntro_;

	public SubFormUIBuildInfoSub(PAGE page)
	{
	}

	public SubFormUIBuildInfoSub(PAGE page, Map map, ChipModel chipModel, POS pos, POS excludePos, int preMatchingNum, bool calcPostBuildBonuses, Func<string> getOverrideIntro = null)
	{
	}

	public void ChangeTimeLine(TimeLineEventId timeLine)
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

	protected override bool OnSelectedScrollList(int id)
	{
		return false;
	}

	protected override void OnChangeSelectScrollList(int id)
	{
	}

	protected override void OnChangedPage(int page)
	{
	}

	protected override bool OnClick(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}

	public override bool OnTouch(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	public override bool OnTouch(Key.ID keyId)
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
