using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormRebuildingSub : SubFormRebuilding
{
	public delegate void callback(bool isChange);

	private callback callback_;

	private Dictionary<Rebuilding, bool> dictionary_;

	public List<Rebuilding> rebuildingList_;

	private Map map_;

	private Map.Building building_;

	private ChipModel chipModel_;

	public SubFormRebuildingSub(Map map, ChipModel chipModel, List<Rebuilding> rebuildingList, callback callback = null)
	{
	}

	public SubFormRebuildingSub(Map map, Map.Building building, bool includeHint, callback callback = null)
	{
	}

	private void InitList()
	{
	}

	private void InitRebuilding()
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

	public override void UpdatePage()
	{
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

	public override bool OnNextFocus(List<KeyFocusRect> listRect, KeyFocusRect currentRect, Key.ID keyId, out KeyFocusRect nextRect)
	{
		nextRect = null;
		return false;
	}
}
