using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using data;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormAreaBonusSub : SubFormAreaBonus
{
	private class AreaBonusRecord
	{
		public enum RecordType
		{
			Item = 0,
			Total = 1
		}

		private readonly RecordType type_;

		private Map.AreaBonusDetail.ChipInfo chipInfo_;

		private readonly int[] bonusRates_;

		private AreaBonusRecord(RecordType type, Map.AreaBonusDetail.ChipInfo chipInfo)
		{
		}

		public static AreaBonusRecord CreateItemRecord(Map.AreaBonusDetail.ChipInfo chipInfo)
		{
			return null;
		}

		public static AreaBonusRecord CreateTotalRecord()
		{
			return null;
		}

		public void AddBonusRate(AreaBonusData.TYPE type, int value)
		{
		}

		public string GetBonusRateString(AreaBonusData.TYPE type)
		{
			return null;
		}

		public Color GetBonusRateColor(AreaBonusData.TYPE type)
		{
			return default;
		}

		public int GetBonusRate(AreaBonusData.TYPE type)
		{
			return 0;
		}

		public string GetName()
		{
			return null;
		}

		public bool ChipEquals(Map.AreaBonusDetail.ChipInfo chipInfo)
		{
			return false;
		}
	}

	private readonly Map map_;

	private readonly Map.Building building_;

	private int matchingCount_;

	public SubFormAreaBonusSub(Map map, Map.Building building)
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

	private void UpdateBottomText()
	{
	}

	public override void Draw(kairo.unity.ui.Graphics g)
	{
	}

	protected override bool OnSelectedScrollList(int id)
	{
		return false;
	}

	protected override void OnChangeSelectScrollList(int id)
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

	public override bool OnTouch(CUSTOM_KEY_ID keyId)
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
