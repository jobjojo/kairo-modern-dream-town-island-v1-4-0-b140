using MyFormEditor;
using data;
using game;
using kairo.unity.ui;

namespace form;

public class SubFormProposeMotionListSub : SubFormProposeMotionList
{
	public delegate void callback(int proposeMotionId);

	private callback callback_;

	private Citizen[] citizens_;

	private ProposeMotionData[] motions_;

	private int humanFrame_;

	public SubFormProposeMotionListSub(Citizen citizen1, Citizen citizen2, callback callback)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void UpdateList()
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

	protected override void OnDrawHuman(OnDrawData arg)
	{
	}

	protected override void OnTimeLineEvent(TimeLineEventId eventId)
	{
	}
}
