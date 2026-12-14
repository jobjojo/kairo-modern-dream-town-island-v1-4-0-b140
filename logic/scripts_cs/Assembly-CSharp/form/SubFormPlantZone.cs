using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormPlantZone : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		MAX_ID = 2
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

	protected List<KeyFrame> listKeyFrames84_;

	protected bool isVisible84_;

	protected int rotRate84_;

	protected int dx84_;

	protected int dy84_;

	protected int width84_;

	protected int height84_;

	protected int frameAmplitude84_;

	protected int alpha84_;

	protected bool isVisible80_;

	protected int rotRate80_;

	protected int dx80_;

	protected int dy80_;

	protected int width80_;

	protected int height80_;

	protected int frameAmplitude80_;

	protected int alpha80_;

	protected int u80_;

	protected int v80_;

	protected int swidth80_;

	protected int sheight80_;

	protected int imageId80_;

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

	protected bool isVisible29_;

	protected int rotRate29_;

	protected int dx29_;

	protected int dy29_;

	protected int width29_;

	protected int height29_;

	protected int frameAmplitude29_;

	protected string text29_;

	protected int alpha29_;

	protected MyTextLayout textLayout29_;

	protected string oldTextLayoutText29_;

	private bool isDrawed29_;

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

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId10_;

	protected bool isVisible123_;

	protected int rotRate123_;

	protected int dx123_;

	protected int dy123_;

	protected int width123_;

	protected int height123_;

	protected int frameAmplitude123_;

	protected int alpha123_;

	protected bool isVisible76_;

	protected int rotRate76_;

	protected int dx76_;

	protected int dy76_;

	protected int width76_;

	protected int height76_;

	protected int frameAmplitude76_;

	protected int alpha76_;

	protected bool isVisible120_;

	protected int rotRate120_;

	protected int dx120_;

	protected int dy120_;

	protected int width120_;

	protected int height120_;

	protected int frameAmplitude120_;

	protected int alpha120_;

	protected bool isVisible91_;

	protected int rotRate91_;

	protected int dx91_;

	protected int dy91_;

	protected int width91_;

	protected int height91_;

	protected int frameAmplitude91_;

	protected int scale91_;

	protected int alpha91_;

	protected int frame91_;

	protected int imageId91_;

	protected int loopNum91_;

	protected int[] randImageIds91_;

	public int flipMode91_;

	protected int sebId91_;

	protected bool isVisible92_;

	protected int rotRate92_;

	protected int dx92_;

	protected int dy92_;

	protected int width92_;

	protected int height92_;

	protected int frameAmplitude92_;

	protected string text92_;

	protected int alpha92_;

	protected MyTextLayout[] textLayout92_;

	protected string[] oldTextLayoutText92_;

	private bool isDrawed92_;

	protected bool isVisible105_;

	protected int rotRate105_;

	protected int dx105_;

	protected int dy105_;

	protected int width105_;

	protected int height105_;

	protected int frameAmplitude105_;

	protected int alpha105_;

	protected bool isVisible121_;

	protected int rotRate121_;

	protected int dx121_;

	protected int dy121_;

	protected int width121_;

	protected int height121_;

	protected int frameAmplitude121_;

	protected int alpha121_;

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

	protected bool isVisible122_;

	protected int rotRate122_;

	protected int dx122_;

	protected int dy122_;

	protected int width122_;

	protected int height122_;

	protected int frameAmplitude122_;

	protected string text122_;

	protected int alpha122_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected string text93_;

	protected int alpha93_;

	protected MyTextLayout[] textLayout93_;

	protected string[] oldTextLayoutText93_;

	private bool isDrawed93_;

	protected bool isVisible94_;

	protected int rotRate94_;

	protected int dx94_;

	protected int dy94_;

	protected int width94_;

	protected int height94_;

	protected int frameAmplitude94_;

	protected string text94_;

	protected int alpha94_;

	protected MyTextLayout[] textLayout94_;

	protected string[] oldTextLayoutText94_;

	private bool isDrawed94_;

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

	protected bool isVisible101_;

	protected int rotRate101_;

	protected int dx101_;

	protected int dy101_;

	protected int width101_;

	protected int height101_;

	protected int frameAmplitude101_;

	protected int alpha101_;

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected string text102_;

	protected int alpha102_;

	protected MyTextLayout[] textLayout102_;

	protected string[] oldTextLayoutText102_;

	private bool isDrawed102_;

	protected bool isVisible124_;

	protected int rotRate124_;

	protected int dx124_;

	protected int dy124_;

	protected int width124_;

	protected int height124_;

	protected int frameAmplitude124_;

	protected int scale124_;

	protected int alpha124_;

	protected int frame124_;

	protected int imageId124_;

	protected int loopNum124_;

	protected int[] randImageIds124_;

	public int flipMode124_;

	protected int sebId124_;

	protected bool isVisible108_;

	protected int rotRate108_;

	protected int dx108_;

	protected int dy108_;

	protected int width108_;

	protected int height108_;

	protected int frameAmplitude108_;

	protected int alpha108_;

	protected int u108_;

	protected int v108_;

	protected int swidth108_;

	protected int sheight108_;

	protected int imageId108_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected int alpha117_;

	protected bool isVisible118_;

	protected int rotRate118_;

	protected int dx118_;

	protected int dy118_;

	protected int width118_;

	protected int height118_;

	protected int frameAmplitude118_;

	protected int alpha118_;

	protected int u118_;

	protected int v118_;

	protected int swidth118_;

	protected int sheight118_;

	protected int imageId118_;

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

	protected List<KeyFrame> listKeyFrames125_;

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

	protected List<KeyFrame> listKeyFrames89_;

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

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected int scale88_;

	protected int alpha88_;

	protected int frame88_;

	protected int imageId88_;

	protected int loopNum88_;

	protected int[] randImageIds88_;

	public int flipMode88_;

	protected int sebId88_;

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

	protected bool isVisible126_;

	protected int rotRate126_;

	protected int dx126_;

	protected int dy126_;

	protected int width126_;

	protected int height126_;

	protected int frameAmplitude126_;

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

	protected string text128_;

	protected int alpha128_;

	protected MyTextLayout textLayout128_;

	protected string oldTextLayoutText128_;

	private bool isDrawed128_;

	protected bool isVisible129_;

	protected int rotRate129_;

	protected int dx129_;

	protected int dy129_;

	protected int width129_;

	protected int height129_;

	protected int frameAmplitude129_;

	protected string text129_;

	protected int alpha129_;

	protected MyTextLayout textLayout129_;

	protected string oldTextLayoutText129_;

	private bool isDrawed129_;

	protected bool isVisible130_;

	protected int rotRate130_;

	protected int dx130_;

	protected int dy130_;

	protected int width130_;

	protected int height130_;

	protected int frameAmplitude130_;

	protected string text130_;

	protected int alpha130_;

	protected MyTextLayout textLayout130_;

	protected string oldTextLayoutText130_;

	private bool isDrawed130_;

	protected int landPrice_;

	protected string plantingModelName_;

	protected int plantingModelImgId_;

	protected int plantingModelSebId_;

	protected string[] modelNameList_;

	protected int[] modelSebIdList_;

	protected int[] modelmgIdList_;

	protected string[] itemNameList_;

	protected int[] itemNumList_;

	protected Color[] itemColorList_;

	protected int[] itemIconList_;

	protected int[] modelHaveNumList_;

	protected bool[] isModelFindList_;

	protected bool[] isPossiblePlantList_;

	protected int[] modelLandPriceList_;

	protected bool[] isItemNoneList_;

	protected string selectItemName_;

	protected int selectItemIconFrame_;

	protected int selectItemHaveNum_;

	protected bool isSelect_;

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

	protected virtual void OnDrawBackGround(kairo.unity.ui.Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawBackGround(OnDrawData arg)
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
