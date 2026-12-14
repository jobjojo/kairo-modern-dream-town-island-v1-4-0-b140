using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormCitizenList : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		p4 = 3,
		p5 = 4,
		p6 = 5,
		MAX_ID = 6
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

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId5_;

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected int alpha6_;

	protected List<KeyFrame> listKeyFrames97_;

	protected bool isVisible97_;

	protected int rotRate97_;

	protected int dx97_;

	protected int dy97_;

	protected int width97_;

	protected int height97_;

	protected int frameAmplitude97_;

	protected int alpha97_;

	protected bool isVisible90_;

	protected int rotRate90_;

	protected int dx90_;

	protected int dy90_;

	protected int width90_;

	protected int height90_;

	protected int frameAmplitude90_;

	protected int alpha90_;

	protected bool isVisible96_;

	protected int rotRate96_;

	protected int dx96_;

	protected int dy96_;

	protected int width96_;

	protected int height96_;

	protected int frameAmplitude96_;

	protected int alpha96_;

	protected bool isVisible94_;

	protected int rotRate94_;

	protected int dx94_;

	protected int dy94_;

	protected int width94_;

	protected int height94_;

	protected int frameAmplitude94_;

	protected int alpha94_;

	protected bool isVisible92_;

	protected int rotRate92_;

	protected int dx92_;

	protected int dy92_;

	protected int width92_;

	protected int height92_;

	protected int frameAmplitude92_;

	protected int alpha92_;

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

	protected bool isVisible31_;

	protected int rotRate31_;

	protected int dx31_;

	protected int dy31_;

	protected int width31_;

	protected int height31_;

	protected int frameAmplitude31_;

	protected int scale31_;

	protected int alpha31_;

	protected int frame31_;

	protected int imageId31_;

	protected int loopNum31_;

	protected int[] randImageIds31_;

	public int flipMode31_;

	protected int sebId31_;

	protected List<KeyFrame> listKeyFrames46_;

	protected bool isVisible46_;

	protected int rotRate46_;

	protected int dx46_;

	protected int dy46_;

	protected int width46_;

	protected int height46_;

	protected int frameAmplitude46_;

	protected int alpha46_;

	protected int u46_;

	protected int v46_;

	protected int swidth46_;

	protected int sheight46_;

	public Gauge gauge46_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected string text117_;

	protected int alpha117_;

	protected bool isVisible58_;

	protected int rotRate58_;

	protected int dx58_;

	protected int dy58_;

	protected int width58_;

	protected int height58_;

	protected int frameAmplitude58_;

	protected int scale58_;

	protected int alpha58_;

	protected int frame58_;

	protected int imageId58_;

	protected int loopNum58_;

	protected int[] randImageIds58_;

	public int flipMode58_;

	protected int sebId58_;

	protected List<KeyFrame> listKeyFrames54_;

	protected bool isVisible54_;

	protected int rotRate54_;

	protected int dx54_;

	protected int dy54_;

	protected int width54_;

	protected int height54_;

	protected int frameAmplitude54_;

	protected int alpha54_;

	protected bool isVisible55_;

	protected int rotRate55_;

	protected int dx55_;

	protected int dy55_;

	protected int width55_;

	protected int height55_;

	protected int frameAmplitude55_;

	protected int alpha55_;

	protected bool isVisible99_;

	protected int rotRate99_;

	protected int dx99_;

	protected int dy99_;

	protected int width99_;

	protected int height99_;

	protected int frameAmplitude99_;

	protected string text99_;

	protected int alpha99_;

	protected bool isVisible56_;

	protected int rotRate56_;

	protected int dx56_;

	protected int dy56_;

	protected int width56_;

	protected int height56_;

	protected int frameAmplitude56_;

	protected int alpha56_;

	protected bool isVisible100_;

	protected int rotRate100_;

	protected int dx100_;

	protected int dy100_;

	protected int width100_;

	protected int height100_;

	protected int frameAmplitude100_;

	protected string text100_;

	protected int alpha100_;

	protected bool isVisible57_;

	protected int rotRate57_;

	protected int dx57_;

	protected int dy57_;

	protected int width57_;

	protected int height57_;

	protected int frameAmplitude57_;

	protected int alpha57_;

	protected bool isVisible101_;

	protected int rotRate101_;

	protected int dx101_;

	protected int dy101_;

	protected int width101_;

	protected int height101_;

	protected int frameAmplitude101_;

	protected string text101_;

	protected int alpha101_;

	protected bool isVisible98_;

	protected int rotRate98_;

	protected int dx98_;

	protected int dy98_;

	protected int width98_;

	protected int height98_;

	protected int frameAmplitude98_;

	protected string text98_;

	protected int alpha98_;

	protected List<KeyFrame> listKeyFrames69_;

	protected bool isVisible69_;

	protected int rotRate69_;

	protected int dx69_;

	protected int dy69_;

	protected int width69_;

	protected int height69_;

	protected int frameAmplitude69_;

	protected int scale69_;

	protected int alpha69_;

	protected int frame69_;

	protected int imageId69_;

	protected int loopNum69_;

	protected int[] randImageIds69_;

	public int flipMode69_;

	protected int sebId69_;

	protected List<KeyFrame> listKeyFrames75_;

	protected bool isVisible75_;

	protected int rotRate75_;

	protected int dx75_;

	protected int dy75_;

	protected int width75_;

	protected int height75_;

	protected int frameAmplitude75_;

	protected string text75_;

	protected int alpha75_;

	protected MyTextLayout[] textLayout75_;

	protected string[] oldTextLayoutText75_;

	private bool isDrawed75_;

	protected List<KeyFrame> listKeyFrames76_;

	protected bool isVisible76_;

	protected int rotRate76_;

	protected int dx76_;

	protected int dy76_;

	protected int width76_;

	protected int height76_;

	protected int frameAmplitude76_;

	protected string text76_;

	protected int alpha76_;

	protected MyTextLayout[] textLayout76_;

	protected string[] oldTextLayoutText76_;

	private bool isDrawed76_;

	protected List<KeyFrame> listKeyFrames78_;

	protected bool isVisible78_;

	protected int rotRate78_;

	protected int dx78_;

	protected int dy78_;

	protected int width78_;

	protected int height78_;

	protected int frameAmplitude78_;

	protected string text78_;

	protected int alpha78_;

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

	protected MyTextLayout[] textLayout80_;

	protected string[] oldTextLayoutText80_;

	private bool isDrawed80_;

	protected List<KeyFrame> listKeyFrames83_;

	protected bool isVisible83_;

	protected int rotRate83_;

	protected int dx83_;

	protected int dy83_;

	protected int width83_;

	protected int height83_;

	protected int frameAmplitude83_;

	protected string text83_;

	protected int alpha83_;

	protected bool isVisible118_;

	protected int rotRate118_;

	protected int dx118_;

	protected int dy118_;

	protected int width118_;

	protected int height118_;

	protected int frameAmplitude118_;

	protected string text118_;

	protected int alpha118_;

	protected List<KeyFrame> listKeyFrames87_;

	protected bool isVisible87_;

	protected int rotRate87_;

	protected int dx87_;

	protected int dy87_;

	protected int width87_;

	protected int height87_;

	protected int frameAmplitude87_;

	protected string text87_;

	protected int alpha87_;

	protected List<KeyFrame> listKeyFrames88_;

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected string text88_;

	protected int alpha88_;

	protected List<KeyFrame> listKeyFrames103_;

	protected bool isVisible103_;

	protected int rotRate103_;

	protected int dx103_;

	protected int dy103_;

	protected int width103_;

	protected int height103_;

	protected int frameAmplitude103_;

	protected string text103_;

	protected int alpha103_;

	protected MyTextLayout[] textLayout103_;

	protected string[] oldTextLayoutText103_;

	private bool isDrawed103_;

	protected List<KeyFrame> listKeyFrames114_;

	protected bool isVisible114_;

	protected int rotRate114_;

	protected int dx114_;

	protected int dy114_;

	protected int width114_;

	protected int height114_;

	protected int frameAmplitude114_;

	protected int alpha114_;

	protected int u114_;

	protected int v114_;

	protected int swidth114_;

	protected int sheight114_;

	protected int imageId114_;

	protected bool isVisible115_;

	protected int rotRate115_;

	protected int dx115_;

	protected int dy115_;

	protected int width115_;

	protected int height115_;

	protected int frameAmplitude115_;

	protected int alpha115_;

	protected List<KeyFrame> listKeyFrames111_;

	protected bool isVisible111_;

	protected int rotRate111_;

	protected int dx111_;

	protected int dy111_;

	protected int width111_;

	protected int height111_;

	protected int frameAmplitude111_;

	protected string text111_;

	protected int alpha111_;

	protected MyTextLayout[] textLayout111_;

	protected string[] oldTextLayoutText111_;

	private bool isDrawed111_;

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected string text10_;

	protected int alpha10_;

	protected List<KeyFrame> listKeyFrames42_;

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected int scale42_;

	protected int alpha42_;

	protected int frame42_;

	protected int imageId42_;

	protected int loopNum42_;

	protected int[] randImageIds42_;

	public int flipMode42_;

	protected int sebId42_;

	protected bool isVisible43_;

	protected int rotRate43_;

	protected int dx43_;

	protected int dy43_;

	protected int width43_;

	protected int height43_;

	protected int frameAmplitude43_;

	protected int scale43_;

	protected int alpha43_;

	protected int frame43_;

	protected int imageId43_;

	protected int loopNum43_;

	protected int[] randImageIds43_;

	public int flipMode43_;

	protected int sebId43_;

	protected bool isVisible44_;

	protected int rotRate44_;

	protected int dx44_;

	protected int dy44_;

	protected int width44_;

	protected int height44_;

	protected int frameAmplitude44_;

	protected int scale44_;

	protected int alpha44_;

	protected int frame44_;

	protected int imageId44_;

	protected int loopNum44_;

	protected int[] randImageIds44_;

	public int flipMode44_;

	protected int sebId44_;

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

	protected bool isVisible63_;

	protected int rotRate63_;

	protected int dx63_;

	protected int dy63_;

	protected int width63_;

	protected int height63_;

	protected int frameAmplitude63_;

	protected string text63_;

	protected int alpha63_;

	protected MyTextLayout textLayout63_;

	protected string oldTextLayoutText63_;

	private bool isDrawed63_;

	protected bool isVisible61_;

	protected int rotRate61_;

	protected int dx61_;

	protected int dy61_;

	protected int width61_;

	protected int height61_;

	protected int frameAmplitude61_;

	protected string text61_;

	protected int alpha61_;

	protected MyTextLayout textLayout61_;

	protected string oldTextLayoutText61_;

	private bool isDrawed61_;

	protected bool isVisible59_;

	protected int rotRate59_;

	protected int dx59_;

	protected int dy59_;

	protected int width59_;

	protected int height59_;

	protected int frameAmplitude59_;

	protected string text59_;

	protected int alpha59_;

	protected MyTextLayout textLayout59_;

	protected string oldTextLayoutText59_;

	private bool isDrawed59_;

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

	protected bool isVisible67_;

	protected int rotRate67_;

	protected int dx67_;

	protected int dy67_;

	protected int width67_;

	protected int height67_;

	protected int frameAmplitude67_;

	protected string text67_;

	protected int alpha67_;

	protected MyTextLayout textLayout67_;

	protected string oldTextLayoutText67_;

	private bool isDrawed67_;

	protected List<KeyFrame> listKeyFrames68_;

	protected bool isVisible68_;

	protected int rotRate68_;

	protected int dx68_;

	protected int dy68_;

	protected int width68_;

	protected int height68_;

	protected int frameAmplitude68_;

	protected string text68_;

	protected int alpha68_;

	protected MyTextLayout textLayout68_;

	protected string oldTextLayoutText68_;

	private bool isDrawed68_;

	protected bool isVisible72_;

	protected int rotRate72_;

	protected int dx72_;

	protected int dy72_;

	protected int width72_;

	protected int height72_;

	protected int frameAmplitude72_;

	protected string text72_;

	protected int alpha72_;

	protected List<KeyFrame> listKeyFrames73_;

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected string text73_;

	protected int alpha73_;

	protected MyTextLayout textLayout73_;

	protected string oldTextLayoutText73_;

	private bool isDrawed73_;

	protected List<KeyFrame> listKeyFrames74_;

	protected bool isVisible74_;

	protected int rotRate74_;

	protected int dx74_;

	protected int dy74_;

	protected int width74_;

	protected int height74_;

	protected int frameAmplitude74_;

	protected string text74_;

	protected int alpha74_;

	protected MyTextLayout textLayout74_;

	protected string oldTextLayoutText74_;

	private bool isDrawed74_;

	protected List<KeyFrame> listKeyFrames77_;

	protected bool isVisible77_;

	protected int rotRate77_;

	protected int dx77_;

	protected int dy77_;

	protected int width77_;

	protected int height77_;

	protected int frameAmplitude77_;

	protected string text77_;

	protected int alpha77_;

	protected MyTextLayout textLayout77_;

	protected string oldTextLayoutText77_;

	private bool isDrawed77_;

	protected List<KeyFrame> listKeyFrames79_;

	protected bool isVisible79_;

	protected int rotRate79_;

	protected int dx79_;

	protected int dy79_;

	protected int width79_;

	protected int height79_;

	protected int frameAmplitude79_;

	protected string text79_;

	protected int alpha79_;

	protected MyTextLayout textLayout79_;

	protected string oldTextLayoutText79_;

	private bool isDrawed79_;

	protected List<KeyFrame> listKeyFrames82_;

	protected bool isVisible82_;

	protected int rotRate82_;

	protected int dx82_;

	protected int dy82_;

	protected int width82_;

	protected int height82_;

	protected int frameAmplitude82_;

	protected string text82_;

	protected int alpha82_;

	protected MyTextLayout textLayout82_;

	protected string oldTextLayoutText82_;

	private bool isDrawed82_;

	protected List<KeyFrame> listKeyFrames85_;

	protected bool isVisible85_;

	protected int rotRate85_;

	protected int dx85_;

	protected int dy85_;

	protected int width85_;

	protected int height85_;

	protected int frameAmplitude85_;

	protected string text85_;

	protected int alpha85_;

	protected MyTextLayout textLayout85_;

	protected string oldTextLayoutText85_;

	private bool isDrawed85_;

	protected List<KeyFrame> listKeyFrames86_;

	protected bool isVisible86_;

	protected int rotRate86_;

	protected int dx86_;

	protected int dy86_;

	protected int width86_;

	protected int height86_;

	protected int frameAmplitude86_;

	protected string text86_;

	protected int alpha86_;

	protected MyTextLayout textLayout86_;

	protected string oldTextLayoutText86_;

	private bool isDrawed86_;

	protected bool isVisible107_;

	protected int rotRate107_;

	protected int dx107_;

	protected int dy107_;

	protected int width107_;

	protected int height107_;

	protected int frameAmplitude107_;

	protected int alpha107_;

	protected bool isVisible108_;

	protected int rotRate108_;

	protected int dx108_;

	protected int dy108_;

	protected int width108_;

	protected int height108_;

	protected int frameAmplitude108_;

	protected string text108_;

	protected int alpha108_;

	protected MyTextLayout textLayout108_;

	protected string oldTextLayoutText108_;

	private bool isDrawed108_;

	protected bool isVisible109_;

	protected int rotRate109_;

	protected int dx109_;

	protected int dy109_;

	protected int width109_;

	protected int height109_;

	protected int frameAmplitude109_;

	protected string text109_;

	protected int alpha109_;

	protected MyTextLayout textLayout109_;

	protected string oldTextLayoutText109_;

	private bool isDrawed109_;

	protected bool isVisible110_;

	protected int rotRate110_;

	protected int dx110_;

	protected int dy110_;

	protected int width110_;

	protected int height110_;

	protected int frameAmplitude110_;

	protected int scale110_;

	protected int alpha110_;

	protected int frame110_;

	protected int imageId110_;

	protected int loopNum110_;

	protected int[] randImageIds110_;

	public int flipMode110_;

	protected int sebId110_;

	protected List<KeyFrame> listKeyFrames112_;

	protected bool isVisible112_;

	protected int rotRate112_;

	protected int dx112_;

	protected int dy112_;

	protected int width112_;

	protected int height112_;

	protected int frameAmplitude112_;

	protected string text112_;

	protected int alpha112_;

	protected MyTextLayout textLayout112_;

	protected string oldTextLayoutText112_;

	private bool isDrawed112_;

	protected List<KeyFrame> listKeyFrames116_;

	protected bool isVisible116_;

	protected int rotRate116_;

	protected int dx116_;

	protected int dy116_;

	protected int width116_;

	protected int height116_;

	protected int frameAmplitude116_;

	protected string text116_;

	protected int alpha116_;

	protected MyTextLayout textLayout116_;

	protected string oldTextLayoutText116_;

	private bool isDrawed116_;

	protected bool isVisible119_;

	protected int rotRate119_;

	protected int dx119_;

	protected int dy119_;

	protected int width119_;

	protected int height119_;

	protected int frameAmplitude119_;

	protected int alpha119_;

	protected int u119_;

	protected int v119_;

	protected int swidth119_;

	protected int sheight119_;

	protected int imageId119_;

	protected string[] paramNameList_;

	protected int[] citizenHeadImgIdList_;

	protected int[] citizenArmImgIdList_;

	protected int[] citizenBodyImgIdList_;

	protected string[] citizenName_;

	protected bool isListZero_;

	protected bool[] isBaby_;

	protected float[] citizenHappinessGaugeList_;

	protected int[] param1List_;

	protected int[] param2List_;

	protected int[] param3List_;

	protected int[] param4List_;

	protected int[] levelList_;

	protected int[] conditionIconFrameList_;

	protected string bottomText_;

	protected int[] landPriceList_;

	protected int[] comfortableLivingList_;

	protected int[] friendNumList_;

	protected string[] workPlaceNameList_;

	protected int[] moneyList_;

	protected string[] personalityNameList_;

	protected string[] hobbyNameList_;

	protected bool viewItemHaveNum_;

	protected int itemHaveNum_;

	protected int[] citizenSebIdList_;

	protected bool[] viewParam1Rect_;

	protected bool[] viewParam2Rect_;

	protected bool[] viewParam3Rect_;

	protected bool[] viewParam4Rect_;

	protected bool[] isParam1MaxList_;

	protected bool[] isParam2MaxList_;

	protected bool[] isParam3MaxList_;

	protected bool[] isParam4MaxList_;

	protected string[] relationshipList_;

	protected string itemName_;

	protected int itemIconFrame_;

	protected string[] houseNameList_;

	protected bool[] hasRequestList_;

	protected int[] requestNumList_;

	protected bool[] isHappinessMaxList_;

	protected bool[] isMoneyMaxList_;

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

	private void DrawScrollList0(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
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
		return TimeLineEventId.p1;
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
