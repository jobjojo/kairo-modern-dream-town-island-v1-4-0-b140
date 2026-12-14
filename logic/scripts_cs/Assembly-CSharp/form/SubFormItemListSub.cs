using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormItemListSub : SubFormItemList
{
	public delegate void callback();

	private enum TYPE
	{
		NONE = -1,
		CHIPMODEL = 0,
		CITIZEN = 1
	}

	private enum TAB
	{
		BUILDING = 0,
		CITIZEN = 1,
		PLANT = 2,
		ALL = 3,
		MAX = 4
	}

	private callback callback_;

	private List<Item> allItemList_;

	private List<Item> itemList_;

	private Map.Building building_;

	private ChipModel chipModel_;

	private Citizen citizen_;

	private new TYPE type_;

	private TAB tab_;

	public SubFormItemListSub(Citizen citizen, List<Item> itemList, callback callback)
	{
	}

	public SubFormItemListSub(Map.Building building, List<Item> itemList, callback callback = null)
	{
	}

	public SubFormItemListSub()
	{
	}

	private void InitItemList()
	{
	}

	private void InitIntro()
	{
	}

	public override bool Init()
	{
		return false;
	}

	public void Reload()
	{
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

	private void ExecuteBuildingItem(Item item, ChipModel chipModel, int itemNum)
	{
	}

	private void ExecuteBuildingItem(Item item)
	{
	}

	private void ExecuteCitizenItem(Item item)
	{
	}

	private void ExecuteComfortableLivingUp(Item item)
	{
	}

	private void _executeComfortableLivingUp(Item item, int itemNum)
	{
	}

	protected override void OnSelectedTab0(int id)
	{
	}

	private void ChangeTab(TAB tab)
	{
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
