using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormRebuilding : SubFormEx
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

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected int alpha42_;

	protected int u42_;

	protected int v42_;

	protected int swidth42_;

	protected int sheight42_;

	protected int imageId42_;

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected int alpha6_;

	protected int u6_;

	protected int v6_;

	protected int swidth6_;

	protected int sheight6_;

	protected int imageId6_;

	protected bool isVisible7_;

	protected int rotRate7_;

	protected int dx7_;

	protected int dy7_;

	protected int width7_;

	protected int height7_;

	protected int frameAmplitude7_;

	protected string text7_;

	protected int alpha7_;

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected int alpha4_;

	protected bool isVisible41_;

	protected int rotRate41_;

	protected int dx41_;

	protected int dy41_;

	protected int width41_;

	protected int height41_;

	protected int frameAmplitude41_;

	protected int alpha41_;

	protected int u41_;

	protected int v41_;

	protected int swidth41_;

	protected int sheight41_;

	protected int imageId41_;

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected int scale5_;

	protected int alpha5_;

	protected int frame5_;

	protected int imageId5_;

	protected int loopNum5_;

	protected int[] randImageIds5_;

	public int flipMode5_;

	protected int sebId5_;

	protected bool isVisible9_;

	protected int rotRate9_;

	protected int dx9_;

	protected int dy9_;

	protected int width9_;

	protected int height9_;

	protected int frameAmplitude9_;

	protected int alpha9_;

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected int alpha48_;

	protected bool isVisible40_;

	protected int rotRate40_;

	protected int dx40_;

	protected int dy40_;

	protected int width40_;

	protected int height40_;

	protected int frameAmplitude40_;

	protected string text40_;

	protected int alpha40_;

	protected MyTextLayout textLayout40_;

	protected string oldTextLayoutText40_;

	private bool isDrawed40_;

	protected bool isVisible78_;

	protected int rotRate78_;

	protected int dx78_;

	protected int dy78_;

	protected int width78_;

	protected int height78_;

	protected int frameAmplitude78_;

	protected string text78_;

	protected int alpha78_;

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

	protected bool isVisible90_;

	protected int rotRate90_;

	protected int dx90_;

	protected int dy90_;

	protected int width90_;

	protected int height90_;

	protected int frameAmplitude90_;

	protected string text90_;

	protected int alpha90_;

	protected MyTextLayout textLayout90_;

	protected string oldTextLayoutText90_;

	private bool isDrawed90_;

	protected bool isVisible89_;

	protected int rotRate89_;

	protected int dx89_;

	protected int dy89_;

	protected int width89_;

	protected int height89_;

	protected int frameAmplitude89_;

	protected int alpha89_;

	protected int u89_;

	protected int v89_;

	protected int swidth89_;

	protected int sheight89_;

	protected int imageId89_;

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected int scale26_;

	protected int alpha26_;

	protected int frame26_;

	protected int imageId26_;

	protected int loopNum26_;

	protected int[] randImageIds26_;

	public int flipMode26_;

	protected int sebId26_;

	protected bool isVisible27_;

	protected int rotRate27_;

	protected int dx27_;

	protected int dy27_;

	protected int width27_;

	protected int height27_;

	protected int frameAmplitude27_;

	protected int alpha27_;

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

	protected bool isVisible31_;

	protected int rotRate31_;

	protected int dx31_;

	protected int dy31_;

	protected int width31_;

	protected int height31_;

	protected int frameAmplitude31_;

	protected int alpha31_;

	protected bool isVisible33_;

	protected int rotRate33_;

	protected int dx33_;

	protected int dy33_;

	protected int width33_;

	protected int height33_;

	protected int frameAmplitude33_;

	protected int scale33_;

	protected int alpha33_;

	protected int frame33_;

	protected int imageId33_;

	protected int loopNum33_;

	protected int[] randImageIds33_;

	public int flipMode33_;

	protected int sebId33_;

	protected bool isVisible35_;

	protected int rotRate35_;

	protected int dx35_;

	protected int dy35_;

	protected int width35_;

	protected int height35_;

	protected int frameAmplitude35_;

	protected int alpha35_;

	protected bool isVisible37_;

	protected int rotRate37_;

	protected int dx37_;

	protected int dy37_;

	protected int width37_;

	protected int height37_;

	protected int frameAmplitude37_;

	protected int scale37_;

	protected int alpha37_;

	protected int frame37_;

	protected int imageId37_;

	protected int loopNum37_;

	protected int[] randImageIds37_;

	public int flipMode37_;

	protected int sebId37_;

	protected bool isVisible39_;

	protected int rotRate39_;

	protected int dx39_;

	protected int dy39_;

	protected int width39_;

	protected int height39_;

	protected int frameAmplitude39_;

	protected int alpha39_;

	protected bool isVisible65_;

	protected int rotRate65_;

	protected int dx65_;

	protected int dy65_;

	protected int width65_;

	protected int height65_;

	protected int frameAmplitude65_;

	protected int alpha65_;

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

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected int scale93_;

	protected int alpha93_;

	protected int frame93_;

	protected int imageId93_;

	protected int loopNum93_;

	protected int[] randImageIds93_;

	public int flipMode93_;

	protected int sebId93_;

	protected bool isVisible71_;

	protected int rotRate71_;

	protected int dx71_;

	protected int dy71_;

	protected int width71_;

	protected int height71_;

	protected int frameAmplitude71_;

	protected string text71_;

	protected int alpha71_;

	protected MyTextLayout textLayout71_;

	protected string oldTextLayoutText71_;

	private bool isDrawed71_;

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

	protected bool isVisible99_;

	protected int rotRate99_;

	protected int dx99_;

	protected int dy99_;

	protected int width99_;

	protected int height99_;

	protected int frameAmplitude99_;

	protected int scale99_;

	protected int alpha99_;

	protected int frame99_;

	protected int imageId99_;

	protected int loopNum99_;

	protected int[] randImageIds99_;

	public int flipMode99_;

	protected int sebId99_;

	protected bool isVisible75_;

	protected int rotRate75_;

	protected int dx75_;

	protected int dy75_;

	protected int width75_;

	protected int height75_;

	protected int frameAmplitude75_;

	protected string text75_;

	protected int alpha75_;

	protected MyTextLayout textLayout75_;

	protected string oldTextLayoutText75_;

	private bool isDrawed75_;

	protected bool isVisible94_;

	protected int rotRate94_;

	protected int dx94_;

	protected int dy94_;

	protected int width94_;

	protected int height94_;

	protected int frameAmplitude94_;

	protected int scale94_;

	protected int alpha94_;

	protected int frame94_;

	protected int imageId94_;

	protected int loopNum94_;

	protected int[] randImageIds94_;

	public int flipMode94_;

	protected int sebId94_;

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

	protected bool isVisible50_;

	protected int rotRate50_;

	protected int dx50_;

	protected int dy50_;

	protected int width50_;

	protected int height50_;

	protected int frameAmplitude50_;

	protected int alpha50_;

	protected bool isVisible53_;

	protected int rotRate53_;

	protected int dx53_;

	protected int dy53_;

	protected int width53_;

	protected int height53_;

	protected int frameAmplitude53_;

	protected string text53_;

	protected int alpha53_;

	protected MyTextLayout textLayout53_;

	protected string oldTextLayoutText53_;

	private bool isDrawed53_;

	protected bool isVisible55_;

	protected int rotRate55_;

	protected int dx55_;

	protected int dy55_;

	protected int width55_;

	protected int height55_;

	protected int frameAmplitude55_;

	protected string text55_;

	protected int alpha55_;

	protected MyTextLayout textLayout55_;

	protected string oldTextLayoutText55_;

	private bool isDrawed55_;

	protected bool isVisible97_;

	protected int rotRate97_;

	protected int dx97_;

	protected int dy97_;

	protected int width97_;

	protected int height97_;

	protected int frameAmplitude97_;

	protected int scale97_;

	protected int alpha97_;

	protected int frame97_;

	protected int imageId97_;

	protected int loopNum97_;

	protected int[] randImageIds97_;

	public int flipMode97_;

	protected int sebId97_;

	protected bool isVisible57_;

	protected int rotRate57_;

	protected int dx57_;

	protected int dy57_;

	protected int width57_;

	protected int height57_;

	protected int frameAmplitude57_;

	protected string text57_;

	protected int alpha57_;

	protected MyTextLayout textLayout57_;

	protected string oldTextLayoutText57_;

	private bool isDrawed57_;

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

	protected bool isVisible98_;

	protected int rotRate98_;

	protected int dx98_;

	protected int dy98_;

	protected int width98_;

	protected int height98_;

	protected int frameAmplitude98_;

	protected int scale98_;

	protected int alpha98_;

	protected int frame98_;

	protected int imageId98_;

	protected int loopNum98_;

	protected int[] randImageIds98_;

	public int flipMode98_;

	protected int sebId98_;

	protected bool isVisible100_;

	protected int rotRate100_;

	protected int dx100_;

	protected int dy100_;

	protected int width100_;

	protected int height100_;

	protected int frameAmplitude100_;

	protected int scale100_;

	protected int alpha100_;

	protected int frame100_;

	protected int imageId100_;

	protected int loopNum100_;

	protected int[] randImageIds100_;

	public int flipMode100_;

	protected int sebId100_;

	protected bool isVisible47_;

	protected int rotRate47_;

	protected int dx47_;

	protected int dy47_;

	protected int width47_;

	protected int height47_;

	protected int frameAmplitude47_;

	protected int alpha47_;

	protected bool isVisible43_;

	protected int rotRate43_;

	protected int dx43_;

	protected int dy43_;

	protected int width43_;

	protected int height43_;

	protected int frameAmplitude43_;

	protected string text43_;

	protected int alpha43_;

	protected MyTextLayout textLayout43_;

	protected string oldTextLayoutText43_;

	private bool isDrawed43_;

	protected bool isVisible44_;

	protected int rotRate44_;

	protected int dx44_;

	protected int dy44_;

	protected int width44_;

	protected int height44_;

	protected int frameAmplitude44_;

	protected string text44_;

	protected int alpha44_;

	protected MyTextLayout textLayout44_;

	protected string oldTextLayoutText44_;

	private bool isDrawed44_;

	protected bool isVisible46_;

	protected int rotRate46_;

	protected int dx46_;

	protected int dy46_;

	protected int width46_;

	protected int height46_;

	protected int frameAmplitude46_;

	protected string text46_;

	protected int alpha46_;

	protected MyTextLayout textLayout46_;

	protected string oldTextLayoutText46_;

	private bool isDrawed46_;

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

	protected bool isVisible49_;

	protected int rotRate49_;

	protected int dx49_;

	protected int dy49_;

	protected int width49_;

	protected int height49_;

	protected int frameAmplitude49_;

	protected int scale49_;

	protected int alpha49_;

	protected int frame49_;

	protected int imageId49_;

	protected int loopNum49_;

	protected int[] randImageIds49_;

	public int flipMode49_;

	protected int sebId49_;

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

	protected bool isVisible82_;

	protected int rotRate82_;

	protected int dx82_;

	protected int dy82_;

	protected int width82_;

	protected int height82_;

	protected int frameAmplitude82_;

	protected int alpha82_;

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

	protected bool isVisible80_;

	protected int rotRate80_;

	protected int dx80_;

	protected int dy80_;

	protected int width80_;

	protected int height80_;

	protected int frameAmplitude80_;

	protected int alpha80_;

	protected bool isVisible81_;

	protected int rotRate81_;

	protected int dx81_;

	protected int dy81_;

	protected int width81_;

	protected int height81_;

	protected int frameAmplitude81_;

	protected string text81_;

	protected int alpha81_;

	protected MyTextLayout textLayout81_;

	protected string oldTextLayoutText81_;

	private bool isDrawed81_;

	protected bool isVisible84_;

	protected int rotRate84_;

	protected int dx84_;

	protected int dy84_;

	protected int width84_;

	protected int height84_;

	protected int frameAmplitude84_;

	protected int alpha84_;

	protected int u84_;

	protected int v84_;

	protected int swidth84_;

	protected int sheight84_;

	protected int imageId84_;

	protected bool isVisible85_;

	protected int rotRate85_;

	protected int dx85_;

	protected int dy85_;

	protected int width85_;

	protected int height85_;

	protected int frameAmplitude85_;

	protected string text85_;

	protected int alpha85_;

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected int alpha88_;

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

	protected int afterModelImgId_;

	protected int afterModelSebId_;

	protected string afterModelName_;

	protected bool viewRebuildBtn_;

	protected int[] rebuildingCostList_;

	protected int[] rebuildingCostImgIdList_;

	protected bool viewVisitPrice_;

	protected int visitPrice_;

	protected bool viewSalary_;

	protected int salary_;

	protected bool viewRank_;

	protected int rank_;

	protected bool viewCost_;

	protected int cost_;

	protected int condLandPrice_;

	protected string condBuildingName_;

	protected bool isHouse_;

	protected int condComfortableLIving_;

	protected int condCitizenMoney_;

	protected int condLivingNum_;

	protected bool isAfterModelNew_;

	protected bool viewHintBtn_;

	protected int rebuildingNumber_;

	protected string beforeModelName_;

	protected bool once_;

	protected bool onceExecuted_;

	protected bool rebuildBtnValid_;

	protected int rebuildBtnBright_;

	protected int[] condFrameList_;

	protected bool viewRebuildingCost_;

	protected bool viewSecondCondBuilding_;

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
