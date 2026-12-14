using System.Collections.Generic;
using MyFormEditor;
using data;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormGameStartSub : SubFormGameStart
{
	private int slotIdx_;

	private bool doLoop_;

	private int selectedMapDataIdx_;

	private MapData[] mapDataList_;

	private List<CitizenData> citizenDataList_;

	private CitizenPersonaliryData[] personalityDataArray_;

	private int citizenDataIndex_;

	private int personalityIndex_;

	public SubFormGameStartSub(int slotIdx, bool doLoop)
	{
	}

	private void InitGameStart(int selectId)
	{
	}

	private void InitPreCitizen(int index)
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

	protected override void OnChangedValue44(int value, string dispName)
	{
	}

	protected override void OnChangedValue59(int value, string dispName)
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

	private void NewGame()
	{
	}
}
