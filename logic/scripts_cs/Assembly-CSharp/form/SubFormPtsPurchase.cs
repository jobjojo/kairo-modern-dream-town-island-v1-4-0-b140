using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormPtsPurchase : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		MAX_ID = 0
	}

	private bool isScreenTate_;

	private bool isTouchEnableEx_;

	protected bool isUpdated_;

	protected bool isVisible2_;

	protected int rotRate2_;

	protected int dx2_;

	protected int dy2_;

	protected int width2_;

	protected int height2_;

	protected int frameAmplitude2_;

	protected int bgmId_;

	protected int alpha2_;

	protected bool isVisible3_;

	protected int rotRate3_;

	protected int dx3_;

	protected int dy3_;

	protected int width3_;

	protected int height3_;

	protected int frameAmplitude3_;

	protected string text3_;

	public bool isDispPageNumber_;

	public bool isDispPageButton_;

	protected bool isVisible20_;

	protected int rotRate20_;

	protected int dx20_;

	protected int dy20_;

	protected int width20_;

	protected int height20_;

	protected int frameAmplitude20_;

	protected string text20_;

	protected int alpha20_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected int alpha23_;

	protected bool isVisible22_;

	protected int rotRate22_;

	protected int dx22_;

	protected int dy22_;

	protected int width22_;

	protected int height22_;

	protected int frameAmplitude22_;

	protected int scale22_;

	protected int alpha22_;

	protected int frame22_;

	protected int imageId22_;

	protected int loopNum22_;

	protected int[] randImageIds22_;

	public int flipMode22_;

	protected int sebId22_;

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected string text88_;

	protected int alpha88_;

	protected MyTextLayout textLayout88_;

	protected string oldTextLayoutText88_;

	private bool isDrawed88_;

	protected bool isVisible140_;

	protected int rotRate140_;

	protected int dx140_;

	protected int dy140_;

	protected int width140_;

	protected int height140_;

	protected int frameAmplitude140_;

	protected int alpha140_;

	protected int u140_;

	protected int v140_;

	protected int swidth140_;

	protected int sheight140_;

	protected int imageId140_;

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected string text24_;

	protected int alpha24_;

	protected bool isVisible149_;

	protected int rotRate149_;

	protected int dx149_;

	protected int dy149_;

	protected int width149_;

	protected int height149_;

	protected int frameAmplitude149_;

	protected string text149_;

	protected int alpha149_;

	protected MyTextLayout textLayout149_;

	protected string oldTextLayoutText149_;

	private bool isDrawed149_;

	protected bool isVisible151_;

	protected int rotRate151_;

	protected int dx151_;

	protected int dy151_;

	protected int width151_;

	protected int height151_;

	protected int frameAmplitude151_;

	protected int alpha151_;

	protected int u151_;

	protected int v151_;

	protected int swidth151_;

	protected int sheight151_;

	protected int imageId151_;

	protected bool isVisible91_;

	protected int rotRate91_;

	protected int dx91_;

	protected int dy91_;

	protected int width91_;

	protected int height91_;

	protected int frameAmplitude91_;

	protected int alpha91_;

	protected bool isVisible141_;

	protected int rotRate141_;

	protected int dx141_;

	protected int dy141_;

	protected int width141_;

	protected int height141_;

	protected int frameAmplitude141_;

	protected int value141_;

	private int counter141_;

	protected bool isVisible92_;

	protected int rotRate92_;

	protected int dx92_;

	protected int dy92_;

	protected int width92_;

	protected int height92_;

	protected int frameAmplitude92_;

	protected int scale92_;

	protected int alpha92_;

	protected int frame92_;

	protected int imageId92_;

	protected int loopNum92_;

	protected int[] randImageIds92_;

	public int flipMode92_;

	protected int sebId92_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected int alpha93_;

	protected bool isVisible99_;

	protected int rotRate99_;

	protected int dx99_;

	protected int dy99_;

	protected int width99_;

	protected int height99_;

	protected int frameAmplitude99_;

	protected int alpha99_;

	protected bool isVisible143_;

	protected int rotRate143_;

	protected int dx143_;

	protected int dy143_;

	protected int width143_;

	protected int height143_;

	protected int frameAmplitude143_;

	protected int value143_;

	private int counter143_;

	protected bool isVisible101_;

	protected int rotRate101_;

	protected int dx101_;

	protected int dy101_;

	protected int width101_;

	protected int height101_;

	protected int frameAmplitude101_;

	protected int scale101_;

	protected int alpha101_;

	protected int frame101_;

	protected int imageId101_;

	protected int loopNum101_;

	protected int[] randImageIds101_;

	public int flipMode101_;

	protected int sebId101_;

	protected bool isVisible103_;

	protected int rotRate103_;

	protected int dx103_;

	protected int dy103_;

	protected int width103_;

	protected int height103_;

	protected int frameAmplitude103_;

	protected int alpha103_;

	protected bool isVisible113_;

	protected int rotRate113_;

	protected int dx113_;

	protected int dy113_;

	protected int width113_;

	protected int height113_;

	protected int frameAmplitude113_;

	protected int alpha113_;

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected int value145_;

	private int counter145_;

	protected bool isVisible115_;

	protected int rotRate115_;

	protected int dx115_;

	protected int dy115_;

	protected int width115_;

	protected int height115_;

	protected int frameAmplitude115_;

	protected int scale115_;

	protected int alpha115_;

	protected int frame115_;

	protected int imageId115_;

	protected int loopNum115_;

	protected int[] randImageIds115_;

	public int flipMode115_;

	protected int sebId115_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected int alpha117_;

	protected bool isVisible127_;

	protected int rotRate127_;

	protected int dx127_;

	protected int dy127_;

	protected int width127_;

	protected int height127_;

	protected int frameAmplitude127_;

	protected int alpha127_;

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected int value147_;

	private int counter147_;

	protected bool isVisible129_;

	protected int rotRate129_;

	protected int dx129_;

	protected int dy129_;

	protected int width129_;

	protected int height129_;

	protected int frameAmplitude129_;

	protected int scale129_;

	protected int alpha129_;

	protected int frame129_;

	protected int imageId129_;

	protected int loopNum129_;

	protected int[] randImageIds129_;

	public int flipMode129_;

	protected int sebId129_;

	protected bool isVisible131_;

	protected int rotRate131_;

	protected int dx131_;

	protected int dy131_;

	protected int width131_;

	protected int height131_;

	protected int frameAmplitude131_;

	protected int alpha131_;

	protected bool isVisible94_;

	protected int rotRate94_;

	protected int dx94_;

	protected int dy94_;

	protected int width94_;

	protected int height94_;

	protected int frameAmplitude94_;

	protected string text94_;

	protected int alpha94_;

	protected MyTextLayout textLayout94_;

	protected string oldTextLayoutText94_;

	private bool isDrawed94_;

	protected bool isVisible105_;

	protected int rotRate105_;

	protected int dx105_;

	protected int dy105_;

	protected int width105_;

	protected int height105_;

	protected int frameAmplitude105_;

	protected string text105_;

	protected int alpha105_;

	protected MyTextLayout textLayout105_;

	protected string oldTextLayoutText105_;

	private bool isDrawed105_;

	protected bool isVisible119_;

	protected int rotRate119_;

	protected int dx119_;

	protected int dy119_;

	protected int width119_;

	protected int height119_;

	protected int frameAmplitude119_;

	protected string text119_;

	protected int alpha119_;

	protected MyTextLayout textLayout119_;

	protected string oldTextLayoutText119_;

	private bool isDrawed119_;

	protected bool isVisible133_;

	protected int rotRate133_;

	protected int dx133_;

	protected int dy133_;

	protected int width133_;

	protected int height133_;

	protected int frameAmplitude133_;

	protected string text133_;

	protected int alpha133_;

	protected MyTextLayout textLayout133_;

	protected string oldTextLayoutText133_;

	private bool isDrawed133_;

	protected int[] ptsHaveNumList_;

	protected int[] priceList_;

	protected int totalPtsPrice_;

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	protected void InitScrollList(int uid = -1, int dispXNum = -1, int dispYNum = -1)
	{
	}

	protected void InitGraph(int uid = -1)
	{
	}

	public override void SetFormAlpha(int alpha)
	{
	}

	protected override void OnTouchTextInput(Key.ID keyId)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	protected override void PlaySe(CUSTOM_KEY_ID keyId)
	{
	}

	protected override void PlaySe(Key.ID keyId)
	{
	}

	protected override void OnHold(int id)
	{
	}

	protected override void OnHold(Key.ID id)
	{
	}

	protected override void OnHold(CUSTOM_KEY_ID id)
	{
	}

	protected virtual void OnChangedValue141(int value)
	{
	}

	protected virtual void OnChangedValue143(int value)
	{
	}

	protected virtual void OnChangedValue145(int value)
	{
	}

	protected virtual void OnChangedValue147(int value)
	{
	}

	public override void UpdatePage()
	{
	}

	protected override void PlaySeScrollList()
	{
	}

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}

	protected override bool OnClick(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	public override bool OnTouch(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	protected override void OnTimeLineEvent(int eventId)
	{
	}

	protected virtual void OnTimeLineEvent(TimeLineEventId eventId)
	{
	}

	protected override void OnChangedScreenSize()
	{
	}

	public virtual void GotoTimeLineFrame(TimeLineEventId eventId)
	{
	}

	public virtual void GotoTimeLineFrame(TimeLineEventId eventId, bool isPlay)
	{
	}

	protected int GetTimeLineFrame(TimeLineEventId eventId)
	{
		return 0;
	}

	protected bool IsOnTimeLineFrame(TimeLineEventId eventId)
	{
		return false;
	}

	protected TimeLineEventId GetTimeLineEventId()
	{
		return TimeLineEventId.MAX_ID;
	}

	protected virtual void UpdateKeyFrame()
	{
	}

	public override bool UpdateEvent(MyFrameEvent frameEvent)
	{
		return false;
	}

	protected List<int> GetRelationUidList(int uid)
	{
		return null;
	}

	private void ResetKeyFocus(bool isResetKeyFocus = true)
	{
	}

	private void ResetKeyFocusScrollList()
	{
	}

	protected override bool OnSelectedScrollListOrTab(int touchedScrollListId)
	{
		return false;
	}

	protected override bool SetKeyFocus(Key.ID keyId)
	{
		return false;
	}

	public override bool OnNextFocus(List<KeyFocusRect> listRect, KeyFocusRect currentRect, Key.ID keyId, out KeyFocusRect nextRect)
	{
		nextRect = null;
		return false;
	}

	protected override bool OnClickForDisable(Key.ID keyId)
	{
		return false;
	}

	protected override bool OnClickForDisable(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	protected override void OnSelectedScrollListForDisable(int id)
	{
	}
}
