using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormCitizenInfoSub : SubFormCitizenInfo
{
	private List<Citizen> citizenList_;

	private List<Item> itemList_;

	private Map map_;

	private int viewGenerationFrame_;

	private const int VIEW_GENERATION_FRAME_MAX = 20;

	private int generationIndex_;

	private int generationIndexMax_;

	public SubFormCommandSub commandSub_;

	public SubFormCitizenInfoSub(Map map, List<Citizen> citizenList, Citizen citizen)
	{
	}

	private void InitCitizenInfo()
	{
	}

	private void InitIcon()
	{
	}

	private void InitGeneration()
	{
	}

	private void UpdateCitizenInfo()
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

	public override void UpdatePage()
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
