using System.Collections.Generic;
using MyFormEditor;
using data;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormInviteResultSub : SubFormInviteResult
{
	public delegate void callback();

	public enum RESULT
	{
		SUCCESS = 0,
		FAILED = 1
	}

	public class Point
	{
		public int delay_;

		public int duration_;

		public int startX_;

		public int startY_;

		public int dstX_;

		public int value_;

		public Point(int startX, int startY, int dstX, int value)
		{
		}
	}

	private callback callback_;

	private new RESULT result_;

	private CitizenData citizenData_;

	private readonly int TOTAL_SPAN;

	private readonly int IDLE_SPAN;

	private readonly int FIXED_SPAN;

	private Point[] points_;

	private int pointFrame_;

	public SubFormInviteResultSub(RESULT result, CitizenData citizenData, int satisfaction, callback callback = null)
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

	protected override void OnDrawBalls(OnDrawData arg)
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

	protected override void OnPress(CUSTOM_KEY_ID keyId)
	{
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
