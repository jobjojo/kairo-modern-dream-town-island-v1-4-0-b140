using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormTownMeetingExecuteSub : SubFormTownMeetingExecute
{
	public delegate void callback(bool isSuccess);

	private class VOTE
	{
		public enum ANSWER
		{
			AGREE = 0,
			DISAGREE = 1
		}

		public Citizen citizen_;

		public int index_;

		public int delay_;

		public int delayExtend_;

		private TownMeeting townMeeting_;

		public ANSWER answer_;

		public VOTE(int index, Citizen citizen, TownMeeting townMeeting)
		{
		}

		public void VoteExtend()
		{
		}
	}

	private const int CITIZEN_MAX = 30;

	private const int AUTO_NEXT_SPAN = 35;

	private const int VOTE_SPAN = 25;

	private const int EXTEND_SPAN = 40;

	private const int FIXED_SPAN = 15;

	private callback callback_;

	private TownMeeting townMeeting_;

	private ChipModel rewardChipModel_;

	private int voteSpan_;

	private int voteFrame_;

	private int agreeSeWait_;

	private int[] seatSequence_;

	private int auraFrame_;

	private bool[] hasAuraList_;

	private int soft2LockCount_;

	private int autoNextCount_;

	private List<Citizen> citizenList_;

	private List<VOTE> voteList_;

	public SubFormTownMeetingExecuteSub(TownMeeting townMeeting, List<Citizen> citizenList, callback callback)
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

	private void PlayAgreeSe()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	protected override void OnDrawChairs0(OnDrawData arg)
	{
	}

	protected override void OnDrawChairs1(OnDrawData arg)
	{
	}

	protected override void OnDrawChairs2(OnDrawData arg)
	{
	}

	private void DrawChairs(OnDrawData arg, int line)
	{
	}

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}

	private void NextFrame()
	{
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

	public override void OnChangedKeyFocus(KeyFocusRect keyFocusRect)
	{
	}

	public override bool OnNextFocus(List<KeyFocusRect> listRect, KeyFocusRect currentRect, Key.ID keyId, out KeyFocusRect nextRect)
	{
		nextRect = null;
		return false;
	}

	private bool IsMeetingSuccess()
	{
		return false;
	}
}
