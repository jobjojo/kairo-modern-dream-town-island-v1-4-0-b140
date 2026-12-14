using System.Collections.Generic;
using MyFormEditor;
using data;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormBuildingInfoSub : SubFormBuildingInfo
{
	public delegate void callback();

	private callback callback_;

	private List<Map.Building> buildingList_;

	private List<Item> itemList_;

	private Map map_;

	private List<TimeLineEventId> timeLineList_;

	private bool isCheckTarget_;

	private ChipModel chipModel_;

	private ChipModelData groundModel_;

	public SubFormCommandSub commandSub_;

	public SubFormBuildingInfoSub(Map.Building building, callback callback = null)
	{
	}

	private void InitBuildingInfo()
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

	public override void Draw(Graphics g)
	{
	}

	protected override void OnDrawGround(OnDrawData arg)
	{
	}

	public override void UpdatePage()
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
}
