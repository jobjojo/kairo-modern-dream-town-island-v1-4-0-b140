using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class SubFormContestExecutedSub : SubFormContestExecuted
{
	public delegate void callback();

	public enum RESULT
	{
		SUCCESS = 0,
		FAILED = 1
	}

	public class Point
	{
		public int frame_;

		public int delay_;

		public int duration_;

		public int ofsY_;

		public int dstX_;

		public int dstY_;

		public int rotation_;

		public bool fukidashi_;

		public int score_;

		public bool IsSuccess => false;

		public Point(int dstX, int dstY, int frame, int score = 0, bool fukidashi = false)
		{
		}
	}

	private callback callback_;

	private Contest contest_;

	private Citizen citizen_;

	private int myScore_;

	private int extendSpan_;

	private int judgeFukidashiCount_;

	private int[] judgeExtendCounts_;

	private readonly int[] JUDGE_OFFSET_FRAMES;

	private new RESULT result_;

	private int humanFrame_;

	private int pointFrame_;

	private readonly int GAUGE_NUM;

	private readonly int TOTAL_SPAN;

	private readonly int IDLE_SPAN;

	private readonly int FADEOUT_SPAN;

	private readonly int FIXED_SPAN;

	private readonly int EXTEND_RATIO;

	private readonly int EXTEND_JUDGE_RATIO;

	private readonly int EXTEND_SPAN;

	private readonly int EXTEND_FUKIDASHI_SPAN;

	private readonly int EXTEND_MC_SPAN;

	private readonly int SCORE_UNIT;

	private bool isTouch_;

	private bool isFixed_;

	private bool canExit_;

	private bool cantFastForward_;

	private int auraFrame_;

	private Point[] points_;

	public SubFormContestExecutedSub(RESULT result, Contest contest, Citizen citizen, int[] myScores, int[] paramFrames, callback callback)
	{
	}

	private void UpdateScore(int score = -1)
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

	protected override void OnDrawPoints(Graphics g, int basex, int basey)
	{
	}

	protected override void OnDraw19(OnDrawData arg)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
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
