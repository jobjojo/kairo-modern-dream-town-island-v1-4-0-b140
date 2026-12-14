using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormChipModelListSub : SubFormChipModelList
{
	public class StructChipModel
	{
		public enum TYPE
		{
			DESTROY = 0,
			REPLACE = 1,
			CHANGE_LAYER = 2,
			ROAD = 3,
			SLOPE = 4,
			ANALYTICS = 5,
			CHIP = 6,
			MAX = 7
		}

		public TYPE type_;

		public ChipModel chipModel_;

		public StructChipModel(TYPE type, ChipModel chipModel = null)
		{
		}
	}

	private List<List<StructChipModel>> structChipModelList_;

	private int tab_;

	private const int TAB_MAX = 4;

	private Map map_;

	private int[] buildingNumList_;

	private List<ChipModel> chipModelList_;

	private int bottomIndex_;

	private int BOTTOM_MAX;

	private List<ChipModel> GetChipModelList(int value, string name = "")
	{
		return null;
	}

	private void InitToggle()
	{
	}

	private void InitStructChipModelList()
	{
	}

	private void InitChipModelList()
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

	protected override void OnSelectedTab0(int id)
	{
	}

	private void SwitchTab(int tab)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	protected override bool OnSelectedScrollList(int id)
	{
		return false;
	}

	private void GameFormChangeState(int GameFormState)
	{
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
}
