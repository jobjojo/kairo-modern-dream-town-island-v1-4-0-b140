using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormPreCitizenBook : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		p4 = 3,
		MAX_ID = 4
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

	protected bool isVisible84_;

	protected int rotRate84_;

	protected int dx84_;

	protected int dy84_;

	protected int width84_;

	protected int height84_;

	protected int frameAmplitude84_;

	protected int alpha84_;

	protected bool isVisible85_;

	protected int rotRate85_;

	protected int dx85_;

	protected int dy85_;

	protected int width85_;

	protected int height85_;

	protected int frameAmplitude85_;

	protected int alpha85_;

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected int alpha88_;

	protected int u88_;

	protected int v88_;

	protected int swidth88_;

	protected int sheight88_;

	protected int imageId88_;

	protected bool isVisible89_;

	protected int rotRate89_;

	protected int dx89_;

	protected int dy89_;

	protected int width89_;

	protected int height89_;

	protected int frameAmplitude89_;

	protected string text89_;

	protected int alpha89_;

	protected MyTextLayout textLayout89_;

	protected string oldTextLayoutText89_;

	private bool isDrawed89_;

	protected bool isVisible86_;

	protected int rotRate86_;

	protected int dx86_;

	protected int dy86_;

	protected int width86_;

	protected int height86_;

	protected int frameAmplitude86_;

	protected int alpha86_;

	protected int u86_;

	protected int v86_;

	protected int swidth86_;

	protected int sheight86_;

	protected int imageId86_;

	protected bool isVisible87_;

	protected int rotRate87_;

	protected int dx87_;

	protected int dy87_;

	protected int width87_;

	protected int height87_;

	protected int frameAmplitude87_;

	protected string text87_;

	protected int alpha87_;

	protected MyTextLayout textLayout87_;

	protected string oldTextLayoutText87_;

	private bool isDrawed87_;

	protected bool isVisible90_;

	protected int rotRate90_;

	protected int dx90_;

	protected int dy90_;

	protected int width90_;

	protected int height90_;

	protected int frameAmplitude90_;

	protected int alpha90_;

	protected bool isVisible91_;

	protected int rotRate91_;

	protected int dx91_;

	protected int dy91_;

	protected int width91_;

	protected int height91_;

	protected int frameAmplitude91_;

	protected int alpha91_;

	protected bool isVisible92_;

	protected int rotRate92_;

	protected int dx92_;

	protected int dy92_;

	protected int width92_;

	protected int height92_;

	protected int frameAmplitude92_;

	protected string text92_;

	protected int alpha92_;

	protected MyTextLayout textLayout92_;

	protected string oldTextLayoutText92_;

	private bool isDrawed92_;

	protected bool isVisible95_;

	protected int rotRate95_;

	protected int dx95_;

	protected int dy95_;

	protected int width95_;

	protected int height95_;

	protected int frameAmplitude95_;

	protected int alpha95_;

	protected int u95_;

	protected int v95_;

	protected int swidth95_;

	protected int sheight95_;

	public Gauge gauge95_;

	protected bool isVisible96_;

	protected int rotRate96_;

	protected int dx96_;

	protected int dy96_;

	protected int width96_;

	protected int height96_;

	protected int frameAmplitude96_;

	protected int alpha96_;

	protected int u96_;

	protected int v96_;

	protected int swidth96_;

	protected int sheight96_;

	protected int imageId96_;

	protected bool isVisible97_;

	protected int rotRate97_;

	protected int dx97_;

	protected int dy97_;

	protected int width97_;

	protected int height97_;

	protected int frameAmplitude97_;

	protected string text97_;

	protected int alpha97_;

	protected MyTextLayout textLayout97_;

	protected string oldTextLayoutText97_;

	private bool isDrawed97_;

	protected bool isVisible77_;

	protected int rotRate77_;

	protected int dx77_;

	protected int dy77_;

	protected int width77_;

	protected int height77_;

	protected int frameAmplitude77_;

	protected int alpha77_;

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected int alpha73_;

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

	protected bool isVisible76_;

	protected int rotRate76_;

	protected int dx76_;

	protected int dy76_;

	protected int width76_;

	protected int height76_;

	protected int frameAmplitude76_;

	protected int scale76_;

	protected int alpha76_;

	protected int frame76_;

	protected int imageId76_;

	protected int loopNum76_;

	protected int[] randImageIds76_;

	public int flipMode76_;

	protected int sebId76_;

	protected bool isVisible78_;

	protected int rotRate78_;

	protected int dx78_;

	protected int dy78_;

	protected int width78_;

	protected int height78_;

	protected int frameAmplitude78_;

	protected int alpha78_;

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

	protected bool isVisible80_;

	protected int rotRate80_;

	protected int dx80_;

	protected int dy80_;

	protected int width80_;

	protected int height80_;

	protected int frameAmplitude80_;

	protected int scale80_;

	protected int alpha80_;

	protected int frame80_;

	protected int imageId80_;

	protected int loopNum80_;

	protected int[] randImageIds80_;

	public int flipMode80_;

	protected int sebId80_;

	protected bool isVisible81_;

	protected int rotRate81_;

	protected int dx81_;

	protected int dy81_;

	protected int width81_;

	protected int height81_;

	protected int frameAmplitude81_;

	protected int alpha81_;

	protected int u81_;

	protected int v81_;

	protected int swidth81_;

	protected int sheight81_;

	protected int imageId81_;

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

	protected bool isVisible83_;

	protected int rotRate83_;

	protected int dx83_;

	protected int dy83_;

	protected int width83_;

	protected int height83_;

	protected int frameAmplitude83_;

	protected string text83_;

	protected int alpha83_;

	protected MyTextLayout textLayout83_;

	protected string oldTextLayoutText83_;

	private bool isDrawed83_;

	protected bool isVisible13_;

	protected int rotRate13_;

	protected int dx13_;

	protected int dy13_;

	protected int width13_;

	protected int height13_;

	protected int frameAmplitude13_;

	protected int alpha13_;

	protected int u13_;

	protected int v13_;

	protected int swidth13_;

	protected int sheight13_;

	protected int imageId13_;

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

	protected List<KeyFrame> listKeyFrames105_;

	protected bool isVisible105_;

	protected int rotRate105_;

	protected int dx105_;

	protected int dy105_;

	protected int width105_;

	protected int height105_;

	protected int frameAmplitude105_;

	protected int alpha105_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected int alpha23_;

	protected bool isVisible21_;

	protected int rotRate21_;

	protected int dx21_;

	protected int dy21_;

	protected int width21_;

	protected int height21_;

	protected int frameAmplitude21_;

	protected int alpha21_;

	protected bool isVisible7_;

	protected int rotRate7_;

	protected int dx7_;

	protected int dy7_;

	protected int width7_;

	protected int height7_;

	protected int frameAmplitude7_;

	protected int alpha7_;

	protected bool isVisible28_;

	protected int rotRate28_;

	protected int dx28_;

	protected int dy28_;

	protected int width28_;

	protected int height28_;

	protected int frameAmplitude28_;

	protected int alpha28_;

	protected bool isVisible29_;

	protected int rotRate29_;

	protected int dx29_;

	protected int dy29_;

	protected int width29_;

	protected int height29_;

	protected int frameAmplitude29_;

	protected int scale29_;

	protected int alpha29_;

	protected int frame29_;

	protected int imageId29_;

	protected int loopNum29_;

	protected int[] randImageIds29_;

	public int flipMode29_;

	protected int sebId29_;

	protected bool isVisible27_;

	protected int rotRate27_;

	protected int dx27_;

	protected int dy27_;

	protected int width27_;

	protected int height27_;

	protected int frameAmplitude27_;

	protected int alpha27_;

	protected bool isVisible9_;

	protected int rotRate9_;

	protected int dx9_;

	protected int dy9_;

	protected int width9_;

	protected int height9_;

	protected int frameAmplitude9_;

	protected int scale9_;

	protected int alpha9_;

	protected int frame9_;

	protected int imageId9_;

	protected int loopNum9_;

	protected int[] randImageIds9_;

	public int flipMode9_;

	protected int sebId9_;

	protected bool isVisible11_;

	protected int rotRate11_;

	protected int dx11_;

	protected int dy11_;

	protected int width11_;

	protected int height11_;

	protected int frameAmplitude11_;

	protected int alpha11_;

	protected int u11_;

	protected int v11_;

	protected int swidth11_;

	protected int sheight11_;

	public Gauge gauge11_;

	protected bool isVisible100_;

	protected int rotRate100_;

	protected int dx100_;

	protected int dy100_;

	protected int width100_;

	protected int height100_;

	protected int frameAmplitude100_;

	protected int alpha100_;

	protected bool isVisible99_;

	protected int rotRate99_;

	protected int dx99_;

	protected int dy99_;

	protected int width99_;

	protected int height99_;

	protected int frameAmplitude99_;

	protected string text99_;

	protected int alpha99_;

	protected MyTextLayout[] textLayout99_;

	protected string[] oldTextLayoutText99_;

	private bool isDrawed99_;

	protected bool isVisible20_;

	protected int rotRate20_;

	protected int dx20_;

	protected int dy20_;

	protected int width20_;

	protected int height20_;

	protected int frameAmplitude20_;

	protected int scale20_;

	protected int alpha20_;

	protected int frame20_;

	protected int imageId20_;

	protected int loopNum20_;

	protected int[] randImageIds20_;

	public int flipMode20_;

	protected int sebId20_;

	protected bool isVisible72_;

	protected int rotRate72_;

	protected int dx72_;

	protected int dy72_;

	protected int width72_;

	protected int height72_;

	protected int frameAmplitude72_;

	protected int scale72_;

	protected int alpha72_;

	protected int frame72_;

	protected int imageId72_;

	protected int loopNum72_;

	protected int[] randImageIds72_;

	public int flipMode72_;

	protected int sebId72_;

	protected bool isVisible12_;

	protected int rotRate12_;

	protected int dx12_;

	protected int dy12_;

	protected int width12_;

	protected int height12_;

	protected int frameAmplitude12_;

	protected int alpha12_;

	protected bool isVisible15_;

	protected int rotRate15_;

	protected int dx15_;

	protected int dy15_;

	protected int width15_;

	protected int height15_;

	protected int frameAmplitude15_;

	protected string text15_;

	protected int alpha15_;

	protected MyTextLayout[] textLayout15_;

	protected string[] oldTextLayoutText15_;

	private bool isDrawed15_;

	protected bool isVisible17_;

	protected int rotRate17_;

	protected int dx17_;

	protected int dy17_;

	protected int width17_;

	protected int height17_;

	protected int frameAmplitude17_;

	protected string text17_;

	protected int alpha17_;

	protected MyTextLayout[] textLayout17_;

	protected string[] oldTextLayoutText17_;

	private bool isDrawed17_;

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

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected bool isVisible101_;

	protected int rotRate101_;

	protected int dx101_;

	protected int dy101_;

	protected int width101_;

	protected int height101_;

	protected int frameAmplitude101_;

	protected int alpha101_;

	protected bool isVisible104_;

	protected int rotRate104_;

	protected int dx104_;

	protected int dy104_;

	protected int width104_;

	protected int height104_;

	protected int frameAmplitude104_;

	protected int alpha104_;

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

	protected string[][] textsForTab103_;

	protected List<KeyFrame> listKeyFrames106_;

	protected bool isVisible106_;

	protected int rotRate106_;

	protected int dx106_;

	protected int dy106_;

	protected int width106_;

	protected int height106_;

	protected int frameAmplitude106_;

	protected int alpha106_;

	protected bool isVisible107_;

	protected int rotRate107_;

	protected int dx107_;

	protected int dy107_;

	protected int width107_;

	protected int height107_;

	protected int frameAmplitude107_;

	protected string text107_;

	protected int alpha107_;

	protected MyTextLayout[] textLayout107_;

	protected string[] oldTextLayoutText107_;

	private bool isDrawed107_;

	protected bool isVisible116_;

	protected int rotRate116_;

	protected int dx116_;

	protected int dy116_;

	protected int width116_;

	protected int height116_;

	protected int frameAmplitude116_;

	protected int scale116_;

	protected int alpha116_;

	protected int frame116_;

	protected int imageId116_;

	protected int loopNum116_;

	protected int[] randImageIds116_;

	public int flipMode116_;

	protected int sebId116_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected int alpha117_;

	protected List<KeyFrame> listKeyFrames109_;

	protected bool isVisible109_;

	protected int rotRate109_;

	protected int dx109_;

	protected int dy109_;

	protected int width109_;

	protected int height109_;

	protected int frameAmplitude109_;

	protected int alpha109_;

	protected bool isVisible112_;

	protected int rotRate112_;

	protected int dx112_;

	protected int dy112_;

	protected int width112_;

	protected int height112_;

	protected int frameAmplitude112_;

	protected int scale112_;

	protected int alpha112_;

	protected int frame112_;

	protected int imageId112_;

	protected int loopNum112_;

	protected int[] randImageIds112_;

	public int flipMode112_;

	protected int sebId112_;

	protected bool isVisible110_;

	protected int rotRate110_;

	protected int dx110_;

	protected int dy110_;

	protected int width110_;

	protected int height110_;

	protected int frameAmplitude110_;

	protected string text110_;

	protected int alpha110_;

	protected MyTextLayout[] textLayout110_;

	protected string[] oldTextLayoutText110_;

	private bool isDrawed110_;

	protected bool isVisible119_;

	protected int rotRate119_;

	protected int dx119_;

	protected int dy119_;

	protected int width119_;

	protected int height119_;

	protected int frameAmplitude119_;

	protected int alpha119_;

	protected List<KeyFrame> listKeyFrames113_;

	protected bool isVisible113_;

	protected int rotRate113_;

	protected int dx113_;

	protected int dy113_;

	protected int width113_;

	protected int height113_;

	protected int frameAmplitude113_;

	protected int alpha113_;

	protected bool isVisible114_;

	protected int rotRate114_;

	protected int dx114_;

	protected int dy114_;

	protected int width114_;

	protected int height114_;

	protected int frameAmplitude114_;

	protected string text114_;

	protected int alpha114_;

	protected MyTextLayout[] textLayout114_;

	protected string[] oldTextLayoutText114_;

	private bool isDrawed114_;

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

	protected bool isVisible118_;

	protected int rotRate118_;

	protected int dx118_;

	protected int dy118_;

	protected int width118_;

	protected int height118_;

	protected int frameAmplitude118_;

	protected int alpha118_;

	protected int[] preCitizenHeadImgIdList_;

	protected int[] preCitizenArmImgIdList_;

	protected int[] preCitizenBodyImgIdList_;

	protected int[] preCitizenNumberList_;

	protected bool[] viewGaugeList_;

	protected float[] gaugeList_;

	protected int[] gaugeImgIdList_;

	protected bool[] isFindList_;

	protected bool[] isLockList_;

	protected int[] spawnMapIdList_;

	protected bool[] viewTrophyList_;

	protected int[] trophyFrameList_;

	protected bool[] isLivingList_;

	protected bool viewFooter_;

	protected int footerPreCitizenNumber_;

	protected bool viewFooterTrophy_;

	protected int footerTrophyFrame_;

	protected bool viewFooterGauge_;

	protected float footerGauge_;

	protected int footerGaugeImgId_;

	protected bool isMaxHappiness_;

	protected bool viewFooterLiving_;

	protected bool viewFooterNotLiving_;

	protected bool viewFooterPossibleSpawn_;

	protected bool viewFooterImpossibleSpawn_;

	protected bool[] viewRankList_;

	protected int[] rankFrameList_;

	protected bool isSelectCitizenFind_;

	protected int selectCitizenRankFrame_;

	protected int selectCitizenTrophyFrame_;

	protected bool viewSelectCitizenTrophy_;

	protected bool[] viewFocusList_;

	protected int[] list_;

	protected string[] vehicleNameList_;

	protected int[] vehicleSebIdList_;

	protected int[] vehicleImgIdList_;

	protected bool[] isVehicleFindList_;

	protected string[] petNameList_;

	protected int[] petImgIdList_;

	protected bool[] isPetFindList_;

	protected string[] goodsNameList_;

	protected int[] goodsImgIdList_;

	protected bool[] isGoodsFindList_;

	protected int[] petFrameList_;

	protected int[] petSebIdList_;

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

	private void DrawScrollListTab0(Graphics g, float x, float y, int id, int alpha, int tabWidth, int tabHeight)
	{
	}

	protected virtual void OnSelectedTab0(int id)
	{
	}

	protected virtual void OnDrawFront109(Graphics g, int x, int y, int idByScrollList)
	{
	}

	protected virtual void OnDrawFront109(OnDrawData arg)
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
