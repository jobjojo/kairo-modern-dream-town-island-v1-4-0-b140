using MyFormEditor;
using data;
using game;
using kairo.unity.ui;

namespace form;

public class SubFormBuildingRankUpSub : SubFormBuildingRankUp
{
	private ChipModel chipModel_;

	private ChipModelData groundModel_;

	public SubFormBuildingRankUpSub(ChipModel chipModel)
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

	protected override void OnDrawBackGround(OnDrawData arg)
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
