using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class SubFormOwnerDealPreResultSub : SubFormOwnerDealPreResult
{
	private Owner owner_;

	private readonly int ANGLE_SPEED;

	private readonly int PERIOD_FRAMES;

	private int tmpSatisfaction_;

	private int thinkingFrame_;

	private int thinkingWait_;

	private int targetAngle_;

	private int targetFrame_;

	private bool isTouch_;

	private bool isFixed_;

	private bool canExit_;

	public SubFormOwnerDealPreResultSub(Owner owner, Citizen citizen, int satisfaction, int satisfactionMax, int decisionValue)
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

	public override bool OnTouchEvent(TouchEvent e)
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

	public override void OnChangedKeyFocus(KeyFocusRect keyFocusRect)
	{
	}

	public override bool OnNextFocus(List<KeyFocusRect> listRect, KeyFocusRect currentRect, Key.ID keyId, out KeyFocusRect nextRect)
	{
		nextRect = null;
		return false;
	}
}
