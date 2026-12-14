using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormContestTopSub : SubFormContestTop
{
	public delegate void callback(bool isSuccess);

	private callback callback_;

	private List<Citizen> citizenList_;

	private Contest contest_;

	private Citizen citizen_;

	private bool isExecuted_;

	private List<Item> itemList_;

	private int myPrize_;

	private int[] paramLevels_;

	private int[] paramScores_;

	private new SubFormContestExecutedSub.RESULT result_;

	public SubFormContestTopSub(Contest contest, Citizen citizen)
	{
	}

	public SubFormContestTopSub(Citizen citizen, callback callback = null)
	{
	}

	private void InitCitizenInfo()
	{
	}

	private void InitCitizenInfo(Citizen citizen, Contest contest)
	{
	}

	public static int GetWinRatio(int score)
	{
		return 0;
	}

	public static int[] GetParameterInfo(Contest contest, Citizen citizen)
	{
		return null;
	}

	private static int GetContestMarkFrame(Contest contest, int level)
	{
		return 0;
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

	protected override bool OnSelectedScrollList(int id)
	{
		return false;
	}

	protected override void OnChangeSelectScrollList(int id)
	{
	}

	public override void UpdatePage()
	{
	}

	protected override void OnChangedPage(int page)
	{
	}

	protected override bool OnClick(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}

	public static SubFormContestExecutedSub.RESULT GetContestResult(int conditionFrame, int[] paramLevels, ref int[] paramScores)
	{
		return SubFormContestExecutedSub.RESULT.SUCCESS;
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
