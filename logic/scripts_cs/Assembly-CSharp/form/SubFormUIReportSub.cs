using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormUIReportSub : SubFormUIReport
{
	private enum PageType
	{
		Profit = 0,
		LandPrice = 1,
		StockPrice = 2
	}

	public class LocalStockPrice
	{
		public Owner owner_;

		public int oldPrice_;

		public int newPrice_;

		public int addY_;

		public LocalStockPrice(Owner owner, int oldPrice, int newPrice)
		{
		}
	}

	private const int OWNER_LIST_MAX = 8;

	private int pageLength_;

	private int prevPage_;

	private int[] pageFrames_;

	private int frameCount_;

	private int currentPage_;

	private int currentReportIx_;

	private float currentReportGauge_;

	private int profitValue_;

	private readonly int[] FRAMES_SHARE_3PAGES;

	private readonly int[] FRAMES_SHARE_4PAGES;

	public List<LocalStockPrice> localStockPriceList_;

	private void InitOwnerList(int ownerPage)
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

	protected override void OnChangedNumByScrollBar(int num, int scrollBarId)
	{
	}
}
