using MyFormEditor;
using data;
using game;
using kairo.unity.ui;

namespace form;

public class SubFormGetHobbySub : SubFormGetHobby
{
	private bool isPerforming_;

	private Citizen citizen_;

	private HobbyData hobbyData_;

	private int humanFrame_;

	public SubFormGetHobbySub(Citizen citizen, HobbyData hobbyData)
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

	protected override void OnDrawCitizen(OnDrawData arg)
	{
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	private void Touch()
	{
	}

	protected override void OnFinish()
	{
	}

	protected override void OnTimeLineEvent(TimeLineEventId eventId)
	{
	}
}
