using System.Collections.Generic;
using MyFormEditor;
using data;
using ext.util;
using game;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class SubFormUseItemCitizenSub : SubFormUseItemCitizen
{
	public delegate void callback();

	private callback callback_;

	private Item item_;

	private int itemNum_;

	private Citizen citizen_;

	private Citizen[] citizens_;

	private bool isTouch_;

	private bool isFixed_;

	private bool canExit_;

	private bool canButtonExit_;

	private Lib.Variator variator_;

	private int addValue_;

	private int bonusValue_;

	private int[,] values_;

	private int plusFrame_;

	private List<Citizen.Friend> friendList_;

	private static readonly Dictionary<ItemData.CATEGORY, int> ParamIconFrames;

	public SubFormUseItemCitizenSub(Item item, List<Citizen> citizens, int itemNum, callback callback)
	{
	}

	public SubFormUseItemCitizenSub(Item item, Citizen citizen, int itemNum, List<Citizen.Friend> friendList, callback callback)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void InitUseItemCitizen(bool isAfter = false)
	{
	}

	private void UpdateValueText(int value)
	{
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
