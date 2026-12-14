using System.Collections.Generic;
using MyFormEditor;
using game;
using kairo.unity.surface;
using kairo.unity.ui;
using main;
using surface;

namespace form;

public class SubFormOwnerDealSub : SubFormOwnerDeal
{
	private enum RESULT
	{
		SUCCESS = 0,
		FAILED = 1
	}

	public class Command
	{
		public string name_;

		public AppData.PROPERTY_TYPE costType_;

		public int cost_;

		public int addSatisfaction_;

		public int count_;

		public Command(string name, AppData.PROPERTY_TYPE costType, int cost, int addSatisfaction)
		{
		}
	}

	private Owner owner_;

	private Mission mission_;

	private Citizen citizen_;

	private int humanFrame_;

	private const int MOVE_SPAN = 16;

	private const int FADE_SPAN = 5;

	private const int FIX_SPAN = 8;

	private const int TOTAL_SPAN = 24;

	private int satisfaction_;

	private int prevSatisfaction_;

	private int nextSatisfaction_;

	private int satisfactionCount_;

	private bool isTouch_;

	private bool isFixed_;

	private bool canExit_;

	private bool cantFastForward_;

	private bool canButtonExit_;

	private readonly AppData.PROPERTY_TYPE[] PROPERTY_TYPES;

	private List<Command> commandList_;

	private int selectCommandId_;

	private bool checkCitizenPersonality_;

	private bool hasSameHobby_;

	private bool isInCriticalEvent_;

	private int criticalCount_;

	private bool viewHobbyMotion_;

	private bool viewGiftMotion_;

	private bool viewMoneyMotion_;

	public SubFormOwnerDealSub(Owner owner, Mission mission, Citizen citizen)
	{
	}

	private void InitCommandList()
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

	protected override void OnDraw48(OnDrawData arg)
	{
	}

	protected override void OnDrawPlus(OnDrawData arg)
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

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}

	private void AddSatisfaction(int value, bool viewHeart = true, int delay = 0)
	{
	}

	private void UpdateSatisfaction()
	{
	}

	public static float ModifyGaugeValue(float value, int width, int edge)
	{
		return 0f;
	}

	public override bool OnTouchEvent(TouchEvent e)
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

	private void ExecuteResult()
	{
	}

	private void AcceptResult(RESULT result)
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
