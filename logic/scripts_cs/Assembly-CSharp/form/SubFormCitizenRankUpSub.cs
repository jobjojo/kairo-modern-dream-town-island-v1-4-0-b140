using MyFormEditor;
using game;
using kairo.unity.ui;

namespace form;

public class SubFormCitizenRankUpSub : SubFormCitizenRankUp
{
	private Citizen citizen_;

	public SubFormCitizenRankUpSub(Citizen citizen)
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

	protected override bool OnClick(Key.ID keyId)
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

	protected override void OnFinish()
	{
	}

	protected override void OnTimeLineEvent(TimeLineEventId eventId)
	{
	}
}
