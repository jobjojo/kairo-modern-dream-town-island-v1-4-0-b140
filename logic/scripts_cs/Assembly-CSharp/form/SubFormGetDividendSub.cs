using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using game;
using kairo.unity.ui;

namespace form;

public class SubFormGetDividendSub : SubFormGetDividend
{
	private readonly int UNIT_SPAN;

	private readonly int[] SEASON_COLORS;

	private readonly Color[] SEASON_UCOLORS;

	private int[,] seasonStockNums_;

	private int[,] seasonDividends_;

	private int[] totalDividends_;

	private int maxDividend_;

	private int barGraphFrame_;

	private int seasonTop_;

	private void InitDividend(List<Owner.StockPrice.Dividend> list, int index, ref int stockNum, ref int dividend)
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

	public override void Draw(kairo.unity.ui.Graphics g)
	{
	}

	protected override void OnDrawBarGraph(OnDrawData arg)
	{
	}

	protected override bool OnSelectedScrollList(int id)
	{
		return false;
	}

	protected override void OnChangeSelectScrollList(int id)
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

	public override bool OnNextFocus(List<KeyFocusRect> listRect, KeyFocusRect currentRect, Key.ID keyId, out KeyFocusRect nextRect)
	{
		nextRect = null;
		return false;
	}

	protected override void OnChangedNumByScrollBar(int num, int scrollBarId)
	{
	}
}
