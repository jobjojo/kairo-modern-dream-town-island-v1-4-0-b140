using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormOwnerDeal : SubFormEx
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
		p7 = 6,
		p8 = 7,
		p9 = 8,
		branch = 9,
		command_end = 10,
		normal = 11,
		normal_end = 12,
		critical = 13,
		critical_end = 14,
		MAX_ID = 15
	}

	private bool isScreenTate_;

	private bool isTouchEnableEx_;

	protected bool isUpdated_;

	protected List<KeyFrame> listKeyFrames2_;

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

	protected bool isVisible54_;

	protected int rotRate54_;

	protected int dx54_;

	protected int dy54_;

	protected int width54_;

	protected int height54_;

	protected int frameAmplitude54_;

	protected int alpha54_;

	protected List<KeyFrame> listKeyFrames5_;

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected int alpha5_;

	protected int u5_;

	protected int v5_;

	protected int swidth5_;

	protected int sheight5_;

	protected int imageId5_;

	protected List<KeyFrame> listKeyFrames140_;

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

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected int scale73_;

	protected int alpha73_;

	protected int frame73_;

	protected int imageId73_;

	protected int loopNum73_;

	protected int[] randImageIds73_;

	public int flipMode73_;

	protected int sebId73_;

	protected bool isVisible71_;

	protected int rotRate71_;

	protected int dx71_;

	protected int dy71_;

	protected int width71_;

	protected int height71_;

	protected int frameAmplitude71_;

	protected int scale71_;

	protected int alpha71_;

	protected int frame71_;

	protected int imageId71_;

	protected int loopNum71_;

	protected int[] randImageIds71_;

	public int flipMode71_;

	protected int sebId71_;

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

	protected List<KeyFrame> listKeyFrames137_;

	protected bool isVisible137_;

	protected int rotRate137_;

	protected int dx137_;

	protected int dy137_;

	protected int width137_;

	protected int height137_;

	protected int frameAmplitude137_;

	protected List<Particle> listParticles137_;

	protected int counter137_;

	private int particleNum137_;

	protected bool isVisible139_;

	protected int rotRate139_;

	protected int dx139_;

	protected int dy139_;

	protected int width139_;

	protected int height139_;

	protected int frameAmplitude139_;

	protected int scale139_;

	protected int alpha139_;

	protected int frame139_;

	protected int imageId139_;

	protected int loopNum139_;

	protected int[] randImageIds139_;

	public int flipMode139_;

	protected int sebId139_;

	protected List<KeyFrame> listKeyFrames61_;

	protected bool isVisible61_;

	protected int rotRate61_;

	protected int dx61_;

	protected int dy61_;

	protected int width61_;

	protected int height61_;

	protected int frameAmplitude61_;

	protected string text61_;

	protected int alpha61_;

	protected MyBalloon balloon61_;

	protected bool isVisible95_;

	protected int rotRate95_;

	protected int dx95_;

	protected int dy95_;

	protected int width95_;

	protected int height95_;

	protected int frameAmplitude95_;

	protected int scale95_;

	protected int alpha95_;

	protected int frame95_;

	protected int imageId95_;

	protected int loopNum95_;

	protected int[] randImageIds95_;

	public int flipMode95_;

	protected int sebId95_;

	protected List<KeyFrame> listKeyFrames48_;

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected int scale48_;

	protected int alpha48_;

	protected int frame48_;

	protected int imageId48_;

	protected int loopNum48_;

	protected int[] randImageIds48_;

	public int flipMode48_;

	protected int sebId48_;

	protected List<KeyFrame> listKeyFrames90_;

	protected bool isVisible90_;

	protected int rotRate90_;

	protected int dx90_;

	protected int dy90_;

	protected int width90_;

	protected int height90_;

	protected int frameAmplitude90_;

	protected int scale90_;

	protected int alpha90_;

	protected int frame90_;

	protected int imageId90_;

	protected int loopNum90_;

	protected int[] randImageIds90_;

	public int flipMode90_;

	protected int sebId90_;

	protected bool isVisible96_;

	protected int rotRate96_;

	protected int dx96_;

	protected int dy96_;

	protected int width96_;

	protected int height96_;

	protected int frameAmplitude96_;

	protected int scale96_;

	protected int alpha96_;

	protected int frame96_;

	protected int imageId96_;

	protected int loopNum96_;

	protected int[] randImageIds96_;

	public int flipMode96_;

	protected int sebId96_;

	protected bool isVisible136_;

	protected int rotRate136_;

	protected int dx136_;

	protected int dy136_;

	protected int width136_;

	protected int height136_;

	protected int frameAmplitude136_;

	protected string text136_;

	protected int alpha136_;

	protected bool isVisible121_;

	protected int rotRate121_;

	protected int dx121_;

	protected int dy121_;

	protected int width121_;

	protected int height121_;

	protected int frameAmplitude121_;

	protected int alpha121_;

	protected int u121_;

	protected int v121_;

	protected int swidth121_;

	protected int sheight121_;

	public Gauge gauge121_;

	protected bool isVisible110_;

	protected int rotRate110_;

	protected int dx110_;

	protected int dy110_;

	protected int width110_;

	protected int height110_;

	protected int frameAmplitude110_;

	protected string text110_;

	protected int alpha110_;

	protected bool isVisible129_;

	protected int rotRate129_;

	protected int dx129_;

	protected int dy129_;

	protected int width129_;

	protected int height129_;

	protected int frameAmplitude129_;

	protected int alpha129_;

	protected List<KeyFrame> listKeyFrames133_;

	protected bool isVisible133_;

	protected int rotRate133_;

	protected int dx133_;

	protected int dy133_;

	protected int width133_;

	protected int height133_;

	protected int frameAmplitude133_;

	protected int alpha133_;

	protected int u133_;

	protected int v133_;

	protected int swidth133_;

	protected int sheight133_;

	protected int imageId133_;

	protected List<KeyFrame> listKeyFrames64_;

	protected bool isVisible64_;

	protected int rotRate64_;

	protected int dx64_;

	protected int dy64_;

	protected int width64_;

	protected int height64_;

	protected int frameAmplitude64_;

	protected string text64_;

	protected int alpha64_;

	protected MyBalloon balloon64_;

	protected List<KeyFrame> listKeyFrames130_;

	protected bool isVisible130_;

	protected int rotRate130_;

	protected int dx130_;

	protected int dy130_;

	protected int width130_;

	protected int height130_;

	protected int frameAmplitude130_;

	protected string text130_;

	protected int alpha130_;

	protected MyBalloon balloon130_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected int alpha93_;

	protected List<KeyFrame> listKeyFrames102_;

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId102_;

	protected bool isVisible113_;

	protected int rotRate113_;

	protected int dx113_;

	protected int dy113_;

	protected int width113_;

	protected int height113_;

	protected int frameAmplitude113_;

	protected int alpha113_;

	protected int u113_;

	protected int v113_;

	protected int swidth113_;

	protected int sheight113_;

	protected int imageId113_;

	protected bool isVisible120_;

	protected int rotRate120_;

	protected int dx120_;

	protected int dy120_;

	protected int width120_;

	protected int height120_;

	protected int frameAmplitude120_;

	protected int alpha120_;

	protected int u120_;

	protected int v120_;

	protected int swidth120_;

	protected int sheight120_;

	protected int imageId120_;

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

	protected bool isVisible105_;

	protected int rotRate105_;

	protected int dx105_;

	protected int dy105_;

	protected int width105_;

	protected int height105_;

	protected int frameAmplitude105_;

	protected string text105_;

	protected int alpha105_;

	protected MyTextLayout[] textLayout105_;

	protected string[] oldTextLayoutText105_;

	private bool isDrawed105_;

	protected bool isVisible106_;

	protected int rotRate106_;

	protected int dx106_;

	protected int dy106_;

	protected int width106_;

	protected int height106_;

	protected int frameAmplitude106_;

	protected int scale106_;

	protected int alpha106_;

	protected int frame106_;

	protected int imageId106_;

	protected int loopNum106_;

	protected int[] randImageIds106_;

	public int flipMode106_;

	protected int sebId106_;

	protected bool isVisible108_;

	protected int rotRate108_;

	protected int dx108_;

	protected int dy108_;

	protected int width108_;

	protected int height108_;

	protected int frameAmplitude108_;

	protected int alpha108_;

	protected bool isVisible111_;

	protected int rotRate111_;

	protected int dx111_;

	protected int dy111_;

	protected int width111_;

	protected int height111_;

	protected int frameAmplitude111_;

	protected int scale111_;

	protected int alpha111_;

	protected int frame111_;

	protected int imageId111_;

	protected int loopNum111_;

	protected int[] randImageIds111_;

	public int flipMode111_;

	protected int sebId111_;

	protected bool isVisible112_;

	protected int rotRate112_;

	protected int dx112_;

	protected int dy112_;

	protected int width112_;

	protected int height112_;

	protected int frameAmplitude112_;

	protected int alpha112_;

	protected List<KeyFrame> listKeyFrames116_;

	protected bool isVisible116_;

	protected int rotRate116_;

	protected int dx116_;

	protected int dy116_;

	protected int width116_;

	protected int height116_;

	protected int frameAmplitude116_;

	protected int alpha116_;

	protected int u116_;

	protected int v116_;

	protected int swidth116_;

	protected int sheight116_;

	protected int imageId116_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected string text117_;

	protected int alpha117_;

	protected MyTextLayout textLayout117_;

	protected string oldTextLayoutText117_;

	private bool isDrawed117_;

	protected bool isVisible142_;

	protected int rotRate142_;

	protected int dx142_;

	protected int dy142_;

	protected int width142_;

	protected int height142_;

	protected int frameAmplitude142_;

	protected int alpha142_;

	protected List<KeyFrame> listKeyFrames131_;

	protected bool isVisible131_;

	protected int rotRate131_;

	protected int dx131_;

	protected int dy131_;

	protected int width131_;

	protected int height131_;

	protected int frameAmplitude131_;

	protected string text131_;

	protected int alpha131_;

	protected MyTextLayout textLayout131_;

	protected string oldTextLayoutText131_;

	private bool isDrawed131_;

	protected List<KeyFrame> listKeyFrames134_;

	protected bool isVisible134_;

	protected int rotRate134_;

	protected int dx134_;

	protected int dy134_;

	protected int width134_;

	protected int height134_;

	protected int frameAmplitude134_;

	protected int alpha134_;

	protected bool isVisible135_;

	protected int rotRate135_;

	protected int dx135_;

	protected int dy135_;

	protected int width135_;

	protected int height135_;

	protected int frameAmplitude135_;

	protected string text135_;

	protected int alpha135_;

	protected MyTextLayout textLayout135_;

	protected string oldTextLayoutText135_;

	private bool isDrawed135_;

	protected bool isVisible141_;

	protected int rotRate141_;

	protected int dx141_;

	protected int dy141_;

	protected int width141_;

	protected int height141_;

	protected int frameAmplitude141_;

	protected int scale141_;

	protected int alpha141_;

	protected int frame141_;

	protected int imageId141_;

	protected int loopNum141_;

	protected int[] randImageIds141_;

	public int flipMode141_;

	protected int sebId141_;

	protected int citizenHeadImgId_;

	protected int citizenArmImgId_;

	protected int citizenBodyImgId_;

	protected int ownerImgId_;

	protected string greetingFukidashi_;

	protected bool viewHeart_;

	protected int citizenSebId_;

	protected string[] commandNameList_;

	protected string[] commandCostList_;

	protected Color[] commandCostColorList_;

	protected int[] commandAddSatisfactionList_;

	protected int currentSatisfaction_;

	protected int satisfactionMax_;

	protected float satisfactionGauge_;

	protected bool viewSatisfaction_;

	protected bool[] viewCommandUpArw_;

	protected bool[] isCommandGrayOut_;

	protected int commandCount_;

	protected string commandFukidashi_;

	protected string ownerFukidashi_;

	protected string citizenName_;

	protected string citizenPersonalityName_;

	protected int bgRenderMode_;

	protected int charaSebId_;

	protected int charaFrame_;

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

	private void DrawEmitter0(kairo.unity.ui.Graphics g, int x, int y, Particle particle)
	{
	}

	protected virtual void OnDraw48(kairo.unity.ui.Graphics g, int x, int y)
	{
	}

	protected virtual void OnDraw48(OnDrawData arg)
	{
	}

	protected virtual void OnDrawPlus(kairo.unity.ui.Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawPlus(OnDrawData arg)
	{
	}

	protected virtual void OnDraw93(kairo.unity.ui.Graphics g, int x, int y)
	{
	}

	protected virtual void OnDraw93(OnDrawData arg)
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

	protected override void OnSelectedScrollListForDisable(int id)
	{
	}
}
