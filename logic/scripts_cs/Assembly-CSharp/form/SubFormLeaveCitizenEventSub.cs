using System.Collections.Generic;
using MyFormEditor;
using data;
using game;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormLeaveCitizenEventSub : SubFormLeaveCitizenEvent
{
	private class Player
	{
		public Citizen citizen_;

		public int y_;

		public int delay_;

		public string fukidashiText_;

		public string schoolName_;

		public bool IsActive(int frameCount)
		{
			return false;
		}

		public void Init(Citizen citizen, int y, int delay, string fukiadshiText, SchoolData schoolData)
		{
		}
	}

	private const int APPEAR_SPAN = 50;

	private const int STAY_SPAN = 25;

	private const int DISAPPEAR_SPAN = 30;

	private const int GUEST_SPAN = 105;

	private const int FUKIDASHI_START = 55;

	private const int FUKIDASHI_SPAN = 50;

	private const int GUEST_INTERVAL = 50;

	private const int GUEST_ACTIVE_START = 30;

	private const int GUEST_ACTIVE_END = 80;

	private int boxWidth_;

	private int kirarinCount_;

	private bool isTouch_;

	private bool isTouchCS_;

	private int touchCount_;

	private bool isFixed_;

	private int frameCount_;

	private int fixedFrame_;

	private bool isFastForward_;

	private List<Citizen> citizenList_;

	private List<Player> playerList_;

	private readonly int[] CharaDirs;

	private const int GROW_START_FRAME = 8;

	public SubFormLeaveCitizenEventSub(List<Citizen> citizenList, SchoolData schoolData = null)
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

	protected override void OnDrawCharas(OnDrawData arg)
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

	public override bool OnTouchEvent(TouchEvent e)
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
