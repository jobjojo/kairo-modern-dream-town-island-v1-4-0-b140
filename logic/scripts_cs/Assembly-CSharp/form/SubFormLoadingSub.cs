using System;
using MyFormEditor;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormLoadingSub : SubFormLoading
{
	private enum STATUS
	{
		NONE = 0,
		START_LOAD = 1,
		FINISH = 2
	}

	private int slotNum_;

	private STATUS status_;

	public SubFormLoadingSub(int slotNum)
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

	private void LoadGame(int slot)
	{
	}

	private void FailedLoad(Exception e)
	{
	}
}
