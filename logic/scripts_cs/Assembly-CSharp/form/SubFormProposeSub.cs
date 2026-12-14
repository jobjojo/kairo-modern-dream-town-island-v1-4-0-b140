using System.Collections.Generic;
using MyFormEditor;
using data;
using game;
using kairo.unity.ui;

namespace form;

public class SubFormProposeSub : SubFormPropose
{
	public delegate void callback(SubFormProposeTopSub.RESULT result);

	private callback callback_;

	private int successRate_;

	private new SubFormProposeTopSub.RESULT result_;

	private ProposeMotionData proposeMotionData_;

	private Citizen[] citizens_;

	private int humanFrame_;

	private bool canNext_;

	private int nextFrame_;

	private bool retry_;

	private bool isSNS_;

	public SubFormProposeSub(int successRate, ProposeSceneData proposeSceneData, Citizen citizen1, Citizen citizen2, callback callback)
	{
	}

	private void InitMotion(ProposeMotionData proposeMotionData)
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

	protected override void OnDrawHuman(OnDrawData arg)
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
