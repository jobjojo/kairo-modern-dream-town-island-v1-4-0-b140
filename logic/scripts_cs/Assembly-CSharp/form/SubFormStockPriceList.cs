using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormStockPriceList : SubFormEx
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

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId4_;

	protected bool isVisible28_;

	protected int rotRate28_;

	protected int dx28_;

	protected int dy28_;

	protected int width28_;

	protected int height28_;

	protected int frameAmplitude28_;

	protected int alpha28_;

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected int alpha6_;

	protected bool isVisible7_;

	protected int rotRate7_;

	protected int dx7_;

	protected int dy7_;

	protected int width7_;

	protected int height7_;

	protected int frameAmplitude7_;

	protected int scale7_;

	protected int alpha7_;

	protected int frame7_;

	protected int imageId7_;

	protected int loopNum7_;

	protected int[] randImageIds7_;

	public int flipMode7_;

	protected int sebId7_;

	protected bool isVisible8_;

	protected int rotRate8_;

	protected int dx8_;

	protected int dy8_;

	protected int width8_;

	protected int height8_;

	protected int frameAmplitude8_;

	protected string text8_;

	protected int alpha8_;

	protected MyTextLayout[] textLayout8_;

	protected string[] oldTextLayoutText8_;

	private bool isDrawed8_;

	protected bool isVisible13_;

	protected int rotRate13_;

	protected int dx13_;

	protected int dy13_;

	protected int width13_;

	protected int height13_;

	protected int frameAmplitude13_;

	protected int alpha13_;

	protected bool isVisible14_;

	protected int rotRate14_;

	protected int dx14_;

	protected int dy14_;

	protected int width14_;

	protected int height14_;

	protected int frameAmplitude14_;

	protected string text14_;

	protected int alpha14_;

	protected bool isVisible15_;

	protected int rotRate15_;

	protected int dx15_;

	protected int dy15_;

	protected int width15_;

	protected int height15_;

	protected int frameAmplitude15_;

	protected string text15_;

	protected int alpha15_;

	protected bool isVisible32_;

	protected int rotRate32_;

	protected int dx32_;

	protected int dy32_;

	protected int width32_;

	protected int height32_;

	protected int frameAmplitude32_;

	protected int scale32_;

	protected int alpha32_;

	protected int frame32_;

	protected int imageId32_;

	protected int loopNum32_;

	protected int[] randImageIds32_;

	public int flipMode32_;

	protected int sebId32_;

	protected bool isVisible19_;

	protected int rotRate19_;

	protected int dx19_;

	protected int dy19_;

	protected int width19_;

	protected int height19_;

	protected int frameAmplitude19_;

	protected int alpha19_;

	protected bool isVisible18_;

	protected int rotRate18_;

	protected int dx18_;

	protected int dy18_;

	protected int width18_;

	protected int height18_;

	protected int frameAmplitude18_;

	protected string text18_;

	protected int alpha18_;

	protected bool isVisible17_;

	protected int rotRate17_;

	protected int dx17_;

	protected int dy17_;

	protected int width17_;

	protected int height17_;

	protected int frameAmplitude17_;

	protected int alpha17_;

	protected bool isVisible21_;

	protected int rotRate21_;

	protected int dx21_;

	protected int dy21_;

	protected int width21_;

	protected int height21_;

	protected int frameAmplitude21_;

	protected string text21_;

	protected int alpha21_;

	protected bool isVisible9_;

	protected int rotRate9_;

	protected int dx9_;

	protected int dy9_;

	protected int width9_;

	protected int height9_;

	protected int frameAmplitude9_;

	protected string text9_;

	protected int alpha9_;

	protected bool isVisible27_;

	protected int rotRate27_;

	protected int dx27_;

	protected int dy27_;

	protected int width27_;

	protected int height27_;

	protected int frameAmplitude27_;

	protected int alpha27_;

	protected int u27_;

	protected int v27_;

	protected int swidth27_;

	protected int sheight27_;

	public Gauge gauge27_;

	protected bool isVisible25_;

	protected int rotRate25_;

	protected int dx25_;

	protected int dy25_;

	protected int width25_;

	protected int height25_;

	protected int frameAmplitude25_;

	protected string text25_;

	protected int alpha25_;

	protected bool isVisible29_;

	protected int rotRate29_;

	protected int dx29_;

	protected int dy29_;

	protected int width29_;

	protected int height29_;

	protected int frameAmplitude29_;

	protected int alpha29_;

	protected bool isVisible30_;

	protected int rotRate30_;

	protected int dx30_;

	protected int dy30_;

	protected int width30_;

	protected int height30_;

	protected int frameAmplitude30_;

	protected string text30_;

	protected int alpha30_;

	protected MyTextLayout[] textLayout30_;

	protected string[] oldTextLayoutText30_;

	private bool isDrawed30_;

	protected bool isVisible31_;

	protected int rotRate31_;

	protected int dx31_;

	protected int dy31_;

	protected int width31_;

	protected int height31_;

	protected int frameAmplitude31_;

	protected string text31_;

	protected int alpha31_;

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected string text26_;

	protected int alpha26_;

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

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected string text23_;

	protected int alpha23_;

	protected MyBalloon balloon23_;

	protected string[] buildingNameList_;

	protected int[] buildingSebIdList_;

	protected int[] buildingImgIdList_;

	protected int[] haveStockNumRateList_;

	protected int[] monthlyStockPriceList_;

	protected int[] totalStockPriceList_;

	protected string[] diffStockPriceList_;

	protected Color[] diffStockPriceColorList_;

	protected int[] arwList_;

	protected bool[] isStockPriceBonusList_;

	protected bool isListZero_;

	protected float[] haveStockNumRateGauge_;

	protected bool[] isHaveStockZero_;

	protected bool[] isNewList_;

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(kairo.unity.ui.Graphics g)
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

	private void DrawScrollList0(kairo.unity.ui.Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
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
