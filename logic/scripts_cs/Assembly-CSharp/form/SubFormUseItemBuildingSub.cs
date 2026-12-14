using MyFormEditor;
using data;
using ext.util;
using game;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class SubFormUseItemBuildingSub : SubFormUseItemBuilding
{
	public delegate void callback();

	private callback callback_;

	private Item item_;

	private int itemNum_;

	private ChipModel chipModel_;

	private ChipModelData groundModel_;

	private int frame_;

	private bool isTouch_;

	private bool isFixed_;

	private bool canExit_;

	private bool canButtonExit_;

	private Lib.Variator variator_;

	private int addValue_;

	private int[,] values_;

	public SubFormUseItemBuildingSub(Item item, ChipModel chipModel, int itemNum, callback callback)
	{
	}

	private void UpdateBuildingInfo()
	{
	}

	private void InitUseItemBuilding(bool isAfter = false)
	{
	}

	private void UpdateValueText(int value)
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

	protected override void OnDrawBackGround(OnDrawData arg)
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

	private void Touch(bool isButton = false)
	{
	}

	protected override void OnFinish()
	{
	}

	protected override void OnTimeLineEvent(TimeLineEventId eventId)
	{
	}

	protected override void OnDrawPlusValue(OnDrawData arg)
	{
	}
}
