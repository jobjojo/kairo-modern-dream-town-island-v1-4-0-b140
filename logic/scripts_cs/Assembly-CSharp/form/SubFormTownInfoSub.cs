using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;

namespace form;

public class SubFormTownInfoSub : SubFormTownInfo
{
	private enum ID
	{
		TOTAL_LAND_PRICE = 0,
		BEST_LAND_PRICE = 1,
		BEST_SEASON_SALES = 2,
		ALL_BUILDING_NUM = 3,
		ALL_CITIZEN_NUM = 4,
		FOUND_HOBBY_NUM = 5
	}

	private List<Map.Building> buildingList_;

	private string[] NAME_LIST;

	private void InitTownInfoPage()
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

	public override void UpdatePage()
	{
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

	protected override bool OnClick(Key.ID keyId)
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
