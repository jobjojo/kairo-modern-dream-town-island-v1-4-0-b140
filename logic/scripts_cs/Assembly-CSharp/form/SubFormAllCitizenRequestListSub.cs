using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using main;
using surface;

namespace form;

public class SubFormAllCitizenRequestListSub : SubFormAllCitizenRequestList
{
	public enum PAGE
	{
		DEFAULT = 0,
		POST = 1
	}

	public enum TAB
	{
		PROPOSE = 0,
		RECRUIT = 1,
		CONTEST = 2,
		TOWN_MEETING = 3,
		MAX = 4
	}

	private List<Citizen.CitizenRequest> allCitizenRequestList_;

	private Citizen.CitizenRequest[][] citizenRequestList_;

	private List<Citizen.Request.TYPE> requestTypeList_;

	private int index_;

	private bool isUpdate_;

	private Map.Building building_;

	public TAB tab_;

	public SubFormAllCitizenRequestListSub(PAGE page, Map.Building building = null)
	{
	}

	private void InitAllCitizenRequestList()
	{
	}

	private void UpdateCostText(int index, int cost, AppData.PROPERTY_TYPE costType)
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

	protected override bool OnSelectedScrollList(int id)
	{
		return false;
	}

	protected override void OnSelectedTab0(int id)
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
