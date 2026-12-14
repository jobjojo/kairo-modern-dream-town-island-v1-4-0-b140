using System.Collections.Generic;
using MyFormEditor;
using data;
using game;
using kairo.unity.type;
using kairo.unity.ui;

namespace form;

public class SubFormRankingSub : SubFormRanking
{
	public class Ranking
	{
		public Map.Building building_;

		public int landPrice_;
	}

	public enum RESULT
	{
		WIN = 0,
		LOSE = 1
	}

	protected class Chara
	{
		private SubFormRankingSub parent_;

		public int interval_;

		public int span_;

		public int count_;

		private int sign_;

		private int sebId_;

		private int bodyImgId_;

		private int armImgId_;

		private int headImgId_;

		private int maxFrame_;

		private int draw_;

		public kairo.unity.type.Point pos_;

		private Citizen citizen_;

		public Chara(SubFormRankingSub parent)
		{
		}

		public void Update()
		{
		}

		public void Draw(OnDrawData arg)
		{
		}
	}

	public RankingData rankingData_;

	public List<Ranking> rankingList_;

	public new RESULT result_;

	private int[] rankList_;

	private readonly int COUNTDOWN_HEIGHT;

	private readonly int COUNTDOWN_UNIT;

	private readonly int COUNTDOWN_STANDARD_FRAMES;

	private readonly int COUNTDOWN_SPAN;

	private readonly int COUNTDOWN_SLOW;

	private int countDownSpeed_;

	private int countDownPosition_;

	private int countDownLeft_;

	private int myBuildingIndex_;

	private int nextPosition_;

	private int countDownCount_;

	private int countDownWait_;

	private int[] kiranCountList_;

	private int announcerCount_;

	private bool isBestRank_;

	private ChipModelData[] chipModels_;

	private ChipModelData[] groundModels_;

	private const int WALK_SPAN = 220;

	private Chara[] charas_;

	private Citizen[] citizens_;

	private int citizenIndex_;

	protected Citizen GetVacantCitizen()
	{
		return null;
	}

	private bool StartCountDown()
	{
		return false;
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

	protected override void OnDrawBackGround(OnDrawData arg)
	{
	}

	protected override void OnDrawBackCountDownGround(OnDrawData arg)
	{
	}

	protected override void OnDrawBackTopGround(OnDrawData arg)
	{
	}

	protected override void OnDrawCountDown(OnDrawData arg)
	{
	}

	protected override void OnDrawCitizens(OnDrawData arg)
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
