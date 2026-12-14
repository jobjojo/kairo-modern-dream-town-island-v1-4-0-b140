using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormStockPrice : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		top = 0,
		sell = 1,
		buy = 2,
		MAX_ID = 3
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

	protected List<KeyFrame> listKeyFrames79_;

	protected bool isVisible79_;

	protected int rotRate79_;

	protected int dx79_;

	protected int dy79_;

	protected int width79_;

	protected int height79_;

	protected int frameAmplitude79_;

	protected int alpha79_;

	protected List<KeyFrame> listKeyFrames57_;

	protected bool isVisible57_;

	protected int rotRate57_;

	protected int dx57_;

	protected int dy57_;

	protected int width57_;

	protected int height57_;

	protected int frameAmplitude57_;

	protected int value57_;

	private int counter57_;

	protected bool isVisible59_;

	protected int rotRate59_;

	protected int dx59_;

	protected int dy59_;

	protected int width59_;

	protected int height59_;

	protected int frameAmplitude59_;

	protected int alpha59_;

	protected bool isVisible63_;

	protected int rotRate63_;

	protected int dx63_;

	protected int dy63_;

	protected int width63_;

	protected int height63_;

	protected int frameAmplitude63_;

	protected int alpha63_;

	protected bool isVisible64_;

	protected int rotRate64_;

	protected int dx64_;

	protected int dy64_;

	protected int width64_;

	protected int height64_;

	protected int frameAmplitude64_;

	protected int alpha64_;

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected string text42_;

	protected int alpha42_;

	protected List<KeyFrame> listKeyFrames46_;

	protected bool isVisible46_;

	protected int rotRate46_;

	protected int dx46_;

	protected int dy46_;

	protected int width46_;

	protected int height46_;

	protected int frameAmplitude46_;

	protected string text46_;

	protected int alpha46_;

	protected MyBalloon balloon46_;

	protected bool isVisible40_;

	protected int rotRate40_;

	protected int dx40_;

	protected int dy40_;

	protected int width40_;

	protected int height40_;

	protected int frameAmplitude40_;

	protected int alpha40_;

	protected List<KeyFrame> listKeyFrames80_;

	protected bool isVisible80_;

	protected int rotRate80_;

	protected int dx80_;

	protected int dy80_;

	protected int width80_;

	protected int height80_;

	protected int frameAmplitude80_;

	protected string text80_;

	protected int alpha80_;

	protected MyTextLayout textLayout80_;

	protected string oldTextLayoutText80_;

	private bool isDrawed80_;

	protected bool isVisible50_;

	protected int rotRate50_;

	protected int dx50_;

	protected int dy50_;

	protected int width50_;

	protected int height50_;

	protected int frameAmplitude50_;

	protected int alpha50_;

	protected int u50_;

	protected int v50_;

	protected int swidth50_;

	protected int sheight50_;

	protected int imageId50_;

	protected List<KeyFrame> listKeyFrames65_;

	protected bool isVisible65_;

	protected int rotRate65_;

	protected int dx65_;

	protected int dy65_;

	protected int width65_;

	protected int height65_;

	protected int frameAmplitude65_;

	protected string text65_;

	protected int alpha65_;

	protected MyTextLayout textLayout65_;

	protected string oldTextLayoutText65_;

	private bool isDrawed65_;

	protected bool isVisible54_;

	protected int rotRate54_;

	protected int dx54_;

	protected int dy54_;

	protected int width54_;

	protected int height54_;

	protected int frameAmplitude54_;

	protected int alpha54_;

	protected int u54_;

	protected int v54_;

	protected int swidth54_;

	protected int sheight54_;

	protected int imageId54_;

	protected bool isVisible30_;

	protected int rotRate30_;

	protected int dx30_;

	protected int dy30_;

	protected int width30_;

	protected int height30_;

	protected int frameAmplitude30_;

	protected string text30_;

	protected int alpha30_;

	protected MyTextLayout textLayout30_;

	protected string oldTextLayoutText30_;

	private bool isDrawed30_;

	protected bool isVisible31_;

	protected int rotRate31_;

	protected int dx31_;

	protected int dy31_;

	protected int width31_;

	protected int height31_;

	protected int frameAmplitude31_;

	protected int alpha31_;

	protected bool isVisible32_;

	protected int rotRate32_;

	protected int dx32_;

	protected int dy32_;

	protected int width32_;

	protected int height32_;

	protected int frameAmplitude32_;

	protected string text32_;

	protected int alpha32_;

	protected MyTextLayout textLayout32_;

	protected string oldTextLayoutText32_;

	private bool isDrawed32_;

	protected bool isVisible51_;

	protected int rotRate51_;

	protected int dx51_;

	protected int dy51_;

	protected int width51_;

	protected int height51_;

	protected int frameAmplitude51_;

	protected int alpha51_;

	protected int u51_;

	protected int v51_;

	protected int swidth51_;

	protected int sheight51_;

	protected int imageId51_;

	protected bool isVisible67_;

	protected int rotRate67_;

	protected int dx67_;

	protected int dy67_;

	protected int width67_;

	protected int height67_;

	protected int frameAmplitude67_;

	protected int alpha67_;

	protected bool isVisible45_;

	protected int rotRate45_;

	protected int dx45_;

	protected int dy45_;

	protected int width45_;

	protected int height45_;

	protected int frameAmplitude45_;

	protected int scale45_;

	protected int alpha45_;

	protected int frame45_;

	protected int imageId45_;

	protected int loopNum45_;

	protected int[] randImageIds45_;

	public int flipMode45_;

	protected int sebId45_;

	protected List<KeyFrame> listKeyFrames74_;

	protected bool isVisible74_;

	protected int rotRate74_;

	protected int dx74_;

	protected int dy74_;

	protected int width74_;

	protected int height74_;

	protected int frameAmplitude74_;

	protected int alpha74_;

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected int alpha48_;

	protected int u48_;

	protected int v48_;

	protected int swidth48_;

	protected int sheight48_;

	protected int imageId48_;

	protected bool isVisible20_;

	protected int rotRate20_;

	protected int dx20_;

	protected int dy20_;

	protected int width20_;

	protected int height20_;

	protected int frameAmplitude20_;

	protected string text20_;

	protected int alpha20_;

	protected MyTextLayout textLayout20_;

	protected string oldTextLayoutText20_;

	private bool isDrawed20_;

	protected List<KeyFrame> listKeyFrames47_;

	protected bool isVisible47_;

	protected int rotRate47_;

	protected int dx47_;

	protected int dy47_;

	protected int width47_;

	protected int height47_;

	protected int frameAmplitude47_;

	protected string text47_;

	protected int alpha47_;

	protected MyBalloon balloon47_;

	protected List<KeyFrame> listKeyFrames73_;

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected int alpha73_;

	protected bool isVisible49_;

	protected int rotRate49_;

	protected int dx49_;

	protected int dy49_;

	protected int width49_;

	protected int height49_;

	protected int frameAmplitude49_;

	protected int alpha49_;

	protected int u49_;

	protected int v49_;

	protected int swidth49_;

	protected int sheight49_;

	protected int imageId49_;

	protected bool isVisible38_;

	protected int rotRate38_;

	protected int dx38_;

	protected int dy38_;

	protected int width38_;

	protected int height38_;

	protected int frameAmplitude38_;

	protected string text38_;

	protected int alpha38_;

	protected MyTextLayout textLayout38_;

	protected string oldTextLayoutText38_;

	private bool isDrawed38_;

	protected bool isVisible52_;

	protected int rotRate52_;

	protected int dx52_;

	protected int dy52_;

	protected int width52_;

	protected int height52_;

	protected int frameAmplitude52_;

	protected int alpha52_;

	protected int u52_;

	protected int v52_;

	protected int swidth52_;

	protected int sheight52_;

	protected int imageId52_;

	protected bool isVisible33_;

	protected int rotRate33_;

	protected int dx33_;

	protected int dy33_;

	protected int width33_;

	protected int height33_;

	protected int frameAmplitude33_;

	protected string text33_;

	protected int alpha33_;

	protected MyTextLayout textLayout33_;

	protected string oldTextLayoutText33_;

	private bool isDrawed33_;

	protected bool isVisible53_;

	protected int rotRate53_;

	protected int dx53_;

	protected int dy53_;

	protected int width53_;

	protected int height53_;

	protected int frameAmplitude53_;

	protected int alpha53_;

	protected int u53_;

	protected int v53_;

	protected int swidth53_;

	protected int sheight53_;

	protected int imageId53_;

	protected bool isVisible28_;

	protected int rotRate28_;

	protected int dx28_;

	protected int dy28_;

	protected int width28_;

	protected int height28_;

	protected int frameAmplitude28_;

	protected string text28_;

	protected int alpha28_;

	protected MyTextLayout textLayout28_;

	protected string oldTextLayoutText28_;

	private bool isDrawed28_;

	protected bool isVisible29_;

	protected int rotRate29_;

	protected int dx29_;

	protected int dy29_;

	protected int width29_;

	protected int height29_;

	protected int frameAmplitude29_;

	protected int alpha29_;

	protected bool isVisible56_;

	protected int rotRate56_;

	protected int dx56_;

	protected int dy56_;

	protected int width56_;

	protected int height56_;

	protected int frameAmplitude56_;

	protected int scale56_;

	protected int alpha56_;

	protected int frame56_;

	protected int imageId56_;

	protected int loopNum56_;

	protected int[] randImageIds56_;

	public int flipMode56_;

	protected int sebId56_;

	protected List<KeyFrame> listKeyFrames68_;

	protected bool isVisible68_;

	protected int rotRate68_;

	protected int dx68_;

	protected int dy68_;

	protected int width68_;

	protected int height68_;

	protected int frameAmplitude68_;

	protected int alpha68_;

	protected int u68_;

	protected int v68_;

	protected int swidth68_;

	protected int sheight68_;

	protected int imageId68_;

	protected bool isVisible69_;

	protected int rotRate69_;

	protected int dx69_;

	protected int dy69_;

	protected int width69_;

	protected int height69_;

	protected int frameAmplitude69_;

	protected string text69_;

	protected int alpha69_;

	protected MyTextLayout textLayout69_;

	protected string oldTextLayoutText69_;

	private bool isDrawed69_;

	protected bool isVisible70_;

	protected int rotRate70_;

	protected int dx70_;

	protected int dy70_;

	protected int width70_;

	protected int height70_;

	protected int frameAmplitude70_;

	protected int alpha70_;

	protected List<KeyFrame> listKeyFrames66_;

	protected bool isVisible66_;

	protected int rotRate66_;

	protected int dx66_;

	protected int dy66_;

	protected int width66_;

	protected int height66_;

	protected int frameAmplitude66_;

	protected string text66_;

	protected int alpha66_;

	protected MyTextLayout textLayout66_;

	protected string oldTextLayoutText66_;

	private bool isDrawed66_;

	protected bool isVisible78_;

	protected int rotRate78_;

	protected int dx78_;

	protected int dy78_;

	protected int width78_;

	protected int height78_;

	protected int frameAmplitude78_;

	protected string text78_;

	protected int alpha78_;

	protected List<KeyFrame> listKeyFrames83_;

	protected bool isVisible83_;

	protected int rotRate83_;

	protected int dx83_;

	protected int dy83_;

	protected int width83_;

	protected int height83_;

	protected int frameAmplitude83_;

	protected int alpha83_;

	protected bool isVisible81_;

	protected int rotRate81_;

	protected int dx81_;

	protected int dy81_;

	protected int width81_;

	protected int height81_;

	protected int frameAmplitude81_;

	protected int scale81_;

	protected int alpha81_;

	protected int frame81_;

	protected int imageId81_;

	protected int loopNum81_;

	protected int[] randImageIds81_;

	public int flipMode81_;

	protected int sebId81_;

	protected bool isVisible36_;

	protected int rotRate36_;

	protected int dx36_;

	protected int dy36_;

	protected int width36_;

	protected int height36_;

	protected int frameAmplitude36_;

	protected string text36_;

	protected int alpha36_;

	protected MyBalloon balloon36_;

	protected string buildingName_;

	protected int haveStockNumRate_;

	protected int totalStockPrice_;

	protected int monthlyStockPrice_;

	protected string diffStockPrice_;

	protected Color diffStockPriceColor_;

	protected int selectStockNum_;

	protected int price_;

	protected int priceImgId_;

	protected int buildingSebId_;

	protected int buildingImgId_;

	protected int stockPriceChargeRate_;

	protected bool isStockPriceChargeBonus_;

	protected int remainNum_;

	protected string ownerText_;

	protected int buttonBright_;

	protected bool isClose_;

	protected bool isLimited_;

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

	protected virtual void OnChangedValue57(int value)
	{
	}

	protected virtual void OnDrawBox(kairo.unity.ui.Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawBox(OnDrawData arg)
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

	public virtual void GotoTimeLineFrame(TimeLineEventId eventId, bool isPlay, bool isResetOldCurentTimeLineFrameId = false)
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
		return TimeLineEventId.top;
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

	protected override void OnSelectedScrollListForDisable(int id, int scrollListId)
	{
	}

	protected override void PreOnChangeSelectScrollList(int id)
	{
	}

	protected override bool PreOnSelectedScrollList(int id)
	{
		return false;
	}
}
