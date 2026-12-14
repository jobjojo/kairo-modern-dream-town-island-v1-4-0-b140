using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormCitizenRecruitExecuteSub : SubFormCitizenRecruitExecute
{
	public delegate void callback();

	public class Result
	{
		public enum TYPE
		{
			SUCCESS = 0,
			FAILED = 1
		}

		public int startY_;

		public int goalY_;

		public TYPE type_;

		public Result(int startY, int goalY, TYPE type)
		{
		}
	}

	private callback callback_;

	private List<Result> resultList_;

	private int count_;

	private bool viewEffect_;

	private int effectFrame_;

	public bool isSuccess_;

	public SubFormCitizenRecruitExecuteSub(bool isSuccess, callback callback)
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

	protected override void OnDraw9(OnDrawData arg)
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
