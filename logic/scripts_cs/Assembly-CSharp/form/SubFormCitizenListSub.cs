using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormCitizenListSub : SubFormCitizenList
{
	public delegate void callback();

	private callback callback_;

	private List<Citizen> allCitizenList_;

	private List<Citizen> citizenList_;

	private Map map_;

	private Item item_;

	private const int ITEM_LOCK_FRAMES = 15;

	private int itemLockCount_;

	private bool isUpdate_;

	public SubFormCitizenListSub(List<Citizen> citizenList, Item item = null, callback callback = null)
	{
	}

	private void InitCitizenList(List<Citizen> citizenList)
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
