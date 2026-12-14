using System.Collections.Generic;
using MyFormEditor;
using data;
using kairo.unity.ui;

namespace form;

public class SubFormHighScoreSub : SubFormHighScore
{
	public enum Mode
	{
		Event = 0,
		Menu = 1
	}

	private const int CHARA_MAX = 10;

	private Mode mode_;

	private long score_;

	private int charaNum_;

	private bool viewCharas_;

	private bool isBest_;

	private YearlyScoreRankData rankData_;

	private YearlyScoreRankData highestRankData_;

	public SubFormHighScoreSub(Mode mode = Mode.Event, long prevScore = -1L, long nextScore = -1L)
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

	public override void OnChangedKeyFocus(KeyFocusRect keyFocusRect)
	{
	}

	public override bool OnNextFocus(List<KeyFocusRect> listRect, KeyFocusRect currentRect, Key.ID keyId, out KeyFocusRect nextRect)
	{
		nextRect = null;
		return false;
	}
}
