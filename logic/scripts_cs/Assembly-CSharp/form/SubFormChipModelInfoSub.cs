using System.Collections.Generic;
using MyFormEditor;
using data;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormChipModelInfoSub : SubFormChipModelInfo
{
	private Map map_;

	private List<Map.Building> buildingList_;

	private ChipModel chipModel_;

	private ChipModelData groundModel_;

	public SubFormCommandSub commandSub_;

	public SubFormChipModelInfoSub(List<Map.Building> buildingList, Map.Building building)
	{
	}

	private void InitChipModelInfo()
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

	public override void UpdatePage()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	protected override void OnDrawBackGround(OnDrawData arg)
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
