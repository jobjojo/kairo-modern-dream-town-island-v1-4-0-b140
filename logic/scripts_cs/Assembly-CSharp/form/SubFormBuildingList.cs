using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormBuildingList : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		p4 = 3,
		p5 = 4,
		MAX_ID = 5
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

	protected bool isVisible104_;

	protected int rotRate104_;

	protected int dx104_;

	protected int dy104_;

	protected int width104_;

	protected int height104_;

	protected int frameAmplitude104_;

	protected int alpha104_;

	protected int u104_;

	protected int v104_;

	protected int swidth104_;

	protected int sheight104_;

	protected int imageId104_;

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

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected int alpha5_;

	protected bool isVisible7_;

	protected int rotRate7_;

	protected int dx7_;

	protected int dy7_;

	protected int width7_;

	protected int height7_;

	protected int frameAmplitude7_;

	protected string text7_;

	protected int alpha7_;

	protected MyTextLayout[] textLayout7_;

	protected string[] oldTextLayoutText7_;

	private bool isDrawed7_;

	protected bool isVisible82_;

	protected int rotRate82_;

	protected int dx82_;

	protected int dy82_;

	protected int width82_;

	protected int height82_;

	protected int frameAmplitude82_;

	protected int scale82_;

	protected int alpha82_;

	protected int frame82_;

	protected int imageId82_;

	protected int loopNum82_;

	protected int[] randImageIds82_;

	public int flipMode82_;

	protected int sebId82_;

	protected List<KeyFrame> listKeyFrames96_;

	protected bool isVisible96_;

	protected int rotRate96_;

	protected int dx96_;

	protected int dy96_;

	protected int width96_;

	protected int height96_;

	protected int frameAmplitude96_;

	protected int alpha96_;

	protected List<KeyFrame> listKeyFrames100_;

	protected bool isVisible100_;

	protected int rotRate100_;

	protected int dx100_;

	protected int dy100_;

	protected int width100_;

	protected int height100_;

	protected int frameAmplitude100_;

	protected string text100_;

	protected int alpha100_;

	protected MyTextLayout[] textLayout100_;

	protected string[] oldTextLayoutText100_;

	private bool isDrawed100_;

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

	protected List<KeyFrame> listKeyFrames110_;

	protected bool isVisible110_;

	protected int rotRate110_;

	protected int dx110_;

	protected int dy110_;

	protected int width110_;

	protected int height110_;

	protected int frameAmplitude110_;

	protected int alpha110_;

	protected int u110_;

	protected int v110_;

	protected int swidth110_;

	protected int sheight110_;

	protected int imageId110_;

	protected bool isVisible111_;

	protected int rotRate111_;

	protected int dx111_;

	protected int dy111_;

	protected int width111_;

	protected int height111_;

	protected int frameAmplitude111_;

	protected int alpha111_;

	protected bool isVisible122_;

	protected int rotRate122_;

	protected int dx122_;

	protected int dy122_;

	protected int width122_;

	protected int height122_;

	protected int frameAmplitude122_;

	protected int alpha122_;

	protected bool isVisible121_;

	protected int rotRate121_;

	protected int dx121_;

	protected int dy121_;

	protected int width121_;

	protected int height121_;

	protected int frameAmplitude121_;

	protected string text121_;

	protected int alpha121_;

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

	protected int scale115_;

	protected int alpha115_;

	protected int frame115_;

	protected int imageId115_;

	protected int loopNum115_;

	protected int[] randImageIds115_;

	public int flipMode115_;

	protected int sebId115_;

	protected List<KeyFrame> listKeyFrames117_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected string text117_;

	protected int alpha117_;

	protected List<KeyFrame> listKeyFrames118_;

	protected bool isVisible118_;

	protected int rotRate118_;

	protected int dx118_;

	protected int dy118_;

	protected int width118_;

	protected int height118_;

	protected int frameAmplitude118_;

	protected string text118_;

	protected int alpha118_;

	protected List<KeyFrame> listKeyFrames120_;

	protected bool isVisible120_;

	protected int rotRate120_;

	protected int dx120_;

	protected int dy120_;

	protected int width120_;

	protected int height120_;

	protected int frameAmplitude120_;

	protected string text120_;

	protected int alpha120_;

	protected List<KeyFrame> listKeyFrames129_;

	protected bool isVisible129_;

	protected int rotRate129_;

	protected int dx129_;

	protected int dy129_;

	protected int width129_;

	protected int height129_;

	protected int frameAmplitude129_;

	protected int alpha129_;

	protected bool isVisible125_;

	protected int rotRate125_;

	protected int dx125_;

	protected int dy125_;

	protected int width125_;

	protected int height125_;

	protected int frameAmplitude125_;

	protected int scale125_;

	protected int alpha125_;

	protected int frame125_;

	protected int imageId125_;

	protected int loopNum125_;

	protected int[] randImageIds125_;

	public int flipMode125_;

	protected int sebId125_;

	protected bool isVisible126_;

	protected int rotRate126_;

	protected int dx126_;

	protected int dy126_;

	protected int width126_;

	protected int height126_;

	protected int frameAmplitude126_;

	protected int scale126_;

	protected int alpha126_;

	protected int frame126_;

	protected int imageId126_;

	protected int loopNum126_;

	protected int[] randImageIds126_;

	public int flipMode126_;

	protected int sebId126_;

	protected bool isVisible127_;

	protected int rotRate127_;

	protected int dx127_;

	protected int dy127_;

	protected int width127_;

	protected int height127_;

	protected int frameAmplitude127_;

	protected int scale127_;

	protected int alpha127_;

	protected int frame127_;

	protected int imageId127_;

	protected int loopNum127_;

	protected int[] randImageIds127_;

	public int flipMode127_;

	protected int sebId127_;

	protected bool isVisible128_;

	protected int rotRate128_;

	protected int dx128_;

	protected int dy128_;

	protected int width128_;

	protected int height128_;

	protected int frameAmplitude128_;

	protected int scale128_;

	protected int alpha128_;

	protected int frame128_;

	protected int imageId128_;

	protected int loopNum128_;

	protected int[] randImageIds128_;

	public int flipMode128_;

	protected int sebId128_;

	protected bool isVisible131_;

	protected int rotRate131_;

	protected int dx131_;

	protected int dy131_;

	protected int width131_;

	protected int height131_;

	protected int frameAmplitude131_;

	protected int scale131_;

	protected int alpha131_;

	protected int frame131_;

	protected int imageId131_;

	protected int loopNum131_;

	protected int[] randImageIds131_;

	public int flipMode131_;

	protected int sebId131_;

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

	protected MyTextLayout textLayout87_;

	protected string oldTextLayoutText87_;

	private bool isDrawed87_;

	protected bool isVisible97_;

	protected int rotRate97_;

	protected int dx97_;

	protected int dy97_;

	protected int width97_;

	protected int height97_;

	protected int frameAmplitude97_;

	protected string text97_;

	protected int alpha97_;

	protected List<KeyFrame> listKeyFrames98_;

	protected bool isVisible98_;

	protected int rotRate98_;

	protected int dx98_;

	protected int dy98_;

	protected int width98_;

	protected int height98_;

	protected int frameAmplitude98_;

	protected string text98_;

	protected int alpha98_;

	protected List<KeyFrame> listKeyFrames94_;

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

	protected List<KeyFrame> listKeyFrames102_;

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected string text102_;

	protected int alpha102_;

	protected MyTextLayout textLayout102_;

	protected string oldTextLayoutText102_;

	private bool isDrawed102_;

	protected List<KeyFrame> listKeyFrames105_;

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

	protected List<KeyFrame> listKeyFrames107_;

	protected bool isVisible107_;

	protected int rotRate107_;

	protected int dx107_;

	protected int dy107_;

	protected int width107_;

	protected int height107_;

	protected int frameAmplitude107_;

	protected string text107_;

	protected int alpha107_;

	protected MyTextLayout textLayout107_;

	protected string oldTextLayoutText107_;

	private bool isDrawed107_;

	protected List<KeyFrame> listKeyFrames113_;

	protected bool isVisible113_;

	protected int rotRate113_;

	protected int dx113_;

	protected int dy113_;

	protected int width113_;

	protected int height113_;

	protected int frameAmplitude113_;

	protected string text113_;

	protected int alpha113_;

	protected MyTextLayout textLayout113_;

	protected string oldTextLayoutText113_;

	private bool isDrawed113_;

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

	protected List<KeyFrame> listKeyFrames119_;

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

	protected List<KeyFrame> listKeyFrames132_;

	protected bool isVisible132_;

	protected int rotRate132_;

	protected int dx132_;

	protected int dy132_;

	protected int width132_;

	protected int height132_;

	protected int frameAmplitude132_;

	protected string text132_;

	protected int alpha132_;

	protected bool isVisible8_;

	protected int rotRate8_;

	protected int dx8_;

	protected int dy8_;

	protected int width8_;

	protected int height8_;

	protected int frameAmplitude8_;

	protected string text8_;

	protected int alpha8_;

	protected bool isVisible123_;

	protected int rotRate123_;

	protected int dx123_;

	protected int dy123_;

	protected int width123_;

	protected int height123_;

	protected int frameAmplitude123_;

	protected int alpha123_;

	protected int u123_;

	protected int v123_;

	protected int swidth123_;

	protected int sheight123_;

	protected int imageId123_;

	protected bool isBuildingListZero_;

	protected string[] buildingNameList_;

	protected int[] buildingNumList_;

	protected int[] buildingVisitPriceList_;

	protected int[] buildingRankList_;

	protected int[] buildingPopularList_;

	protected int[] buildingSalesList_;

	protected int totalSales_;

	protected int totalModelNum_;

	protected int[] workerNumList_;

	protected bool[] viewWorkerIconList_;

	protected int[] buildingLevelList_;

	protected bool[] isBuildingLevelLockList_;

	protected int[] buildingCostList_;

	protected bool[] isPossibleRebuildingList_;

	protected bool[] hasLevelList_;

	protected int[] buildingLandPriceList_;

	protected bool[] viewPresentBoxList1_;

	protected bool[] viewPresentBoxList2_;

	protected bool[] viewPresentBoxList3_;

	protected bool[] viewPresentBoxList4_;

	protected bool[] viewPresentBoxList5_;

	protected int[] presentBoxFrameList1_;

	protected int[] presentBoxFrameList2_;

	protected int[] presentBoxFrameList3_;

	protected int[] presentBoxFrameList4_;

	protected int[] presentBoxFrameList5_;

	protected int presentBoxNum_;

	protected int presentBoxMax_;

	protected int[] presentBoxRenderList1_;

	protected int[] presentBoxRenderList2_;

	protected int[] presentBoxRenderList3_;

	protected int[] presentBoxRenderList4_;

	protected int[] presentBoxRenderList5_;

	protected int presentReceivableNum_;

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
