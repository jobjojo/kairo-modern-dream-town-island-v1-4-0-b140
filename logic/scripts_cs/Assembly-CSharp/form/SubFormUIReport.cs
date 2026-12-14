using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormUIReport : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		end = 3,
		p4 = 4,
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

	protected List<KeyFrame> listKeyFrames62_;

	protected bool isVisible62_;

	protected int rotRate62_;

	protected int dx62_;

	protected int dy62_;

	protected int width62_;

	protected int height62_;

	protected int frameAmplitude62_;

	protected int alpha62_;

	protected int u62_;

	protected int v62_;

	protected int swidth62_;

	protected int sheight62_;

	protected int imageId62_;

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected string text5_;

	protected int alpha5_;

	protected bool isVisible55_;

	protected int rotRate55_;

	protected int dx55_;

	protected int dy55_;

	protected int width55_;

	protected int height55_;

	protected int frameAmplitude55_;

	protected int alpha55_;

	protected bool isVisible133_;

	protected int rotRate133_;

	protected int dx133_;

	protected int dy133_;

	protected int width133_;

	protected int height133_;

	protected int frameAmplitude133_;

	protected int scale133_;

	protected int alpha133_;

	protected int frame133_;

	protected int imageId133_;

	protected int loopNum133_;

	protected int[] randImageIds133_;

	public int flipMode133_;

	protected int sebId133_;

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

	protected int alpha59_;

	protected int u59_;

	protected int v59_;

	protected int swidth59_;

	protected int sheight59_;

	public Gauge gauge59_;

	protected bool isVisible61_;

	protected int rotRate61_;

	protected int dx61_;

	protected int dy61_;

	protected int width61_;

	protected int height61_;

	protected int frameAmplitude61_;

	protected int alpha61_;

	protected int u61_;

	protected int v61_;

	protected int swidth61_;

	protected int sheight61_;

	public Gauge gauge61_;

	protected bool isVisible168_;

	protected int rotRate168_;

	protected int dx168_;

	protected int dy168_;

	protected int width168_;

	protected int height168_;

	protected int frameAmplitude168_;

	protected string text168_;

	protected int alpha168_;

	protected MyTextLayout textLayout168_;

	protected string oldTextLayoutText168_;

	private bool isDrawed168_;

	protected bool isVisible65_;

	protected int rotRate65_;

	protected int dx65_;

	protected int dy65_;

	protected int width65_;

	protected int height65_;

	protected int frameAmplitude65_;

	protected int alpha65_;

	protected bool isVisible135_;

	protected int rotRate135_;

	protected int dx135_;

	protected int dy135_;

	protected int width135_;

	protected int height135_;

	protected int frameAmplitude135_;

	protected int scale135_;

	protected int alpha135_;

	protected int frame135_;

	protected int imageId135_;

	protected int loopNum135_;

	protected int[] randImageIds135_;

	public int flipMode135_;

	protected int sebId135_;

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

	protected int alpha69_;

	protected int u69_;

	protected int v69_;

	protected int swidth69_;

	protected int sheight69_;

	public Gauge gauge69_;

	protected bool isVisible71_;

	protected int rotRate71_;

	protected int dx71_;

	protected int dy71_;

	protected int width71_;

	protected int height71_;

	protected int frameAmplitude71_;

	protected int alpha71_;

	protected int u71_;

	protected int v71_;

	protected int swidth71_;

	protected int sheight71_;

	public Gauge gauge71_;

	protected bool isVisible170_;

	protected int rotRate170_;

	protected int dx170_;

	protected int dy170_;

	protected int width170_;

	protected int height170_;

	protected int frameAmplitude170_;

	protected string text170_;

	protected int alpha170_;

	protected MyTextLayout textLayout170_;

	protected string oldTextLayoutText170_;

	private bool isDrawed170_;

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected int alpha73_;

	protected bool isVisible137_;

	protected int rotRate137_;

	protected int dx137_;

	protected int dy137_;

	protected int width137_;

	protected int height137_;

	protected int frameAmplitude137_;

	protected int scale137_;

	protected int alpha137_;

	protected int frame137_;

	protected int imageId137_;

	protected int loopNum137_;

	protected int[] randImageIds137_;

	public int flipMode137_;

	protected int sebId137_;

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

	protected bool isVisible77_;

	protected int rotRate77_;

	protected int dx77_;

	protected int dy77_;

	protected int width77_;

	protected int height77_;

	protected int frameAmplitude77_;

	protected int alpha77_;

	protected int u77_;

	protected int v77_;

	protected int swidth77_;

	protected int sheight77_;

	public Gauge gauge77_;

	protected bool isVisible79_;

	protected int rotRate79_;

	protected int dx79_;

	protected int dy79_;

	protected int width79_;

	protected int height79_;

	protected int frameAmplitude79_;

	protected int alpha79_;

	protected int u79_;

	protected int v79_;

	protected int swidth79_;

	protected int sheight79_;

	public Gauge gauge79_;

	protected bool isVisible172_;

	protected int rotRate172_;

	protected int dx172_;

	protected int dy172_;

	protected int width172_;

	protected int height172_;

	protected int frameAmplitude172_;

	protected string text172_;

	protected int alpha172_;

	protected MyTextLayout textLayout172_;

	protected string oldTextLayoutText172_;

	private bool isDrawed172_;

	protected bool isVisible81_;

	protected int rotRate81_;

	protected int dx81_;

	protected int dy81_;

	protected int width81_;

	protected int height81_;

	protected int frameAmplitude81_;

	protected int alpha81_;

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

	protected bool isVisible85_;

	protected int rotRate85_;

	protected int dx85_;

	protected int dy85_;

	protected int width85_;

	protected int height85_;

	protected int frameAmplitude85_;

	protected int alpha85_;

	protected int u85_;

	protected int v85_;

	protected int swidth85_;

	protected int sheight85_;

	public Gauge gauge85_;

	protected bool isVisible87_;

	protected int rotRate87_;

	protected int dx87_;

	protected int dy87_;

	protected int width87_;

	protected int height87_;

	protected int frameAmplitude87_;

	protected int alpha87_;

	protected int u87_;

	protected int v87_;

	protected int swidth87_;

	protected int sheight87_;

	public Gauge gauge87_;

	protected bool isVisible174_;

	protected int rotRate174_;

	protected int dx174_;

	protected int dy174_;

	protected int width174_;

	protected int height174_;

	protected int frameAmplitude174_;

	protected string text174_;

	protected int alpha174_;

	protected MyTextLayout textLayout174_;

	protected string oldTextLayoutText174_;

	private bool isDrawed174_;

	protected bool isVisible89_;

	protected int rotRate89_;

	protected int dx89_;

	protected int dy89_;

	protected int width89_;

	protected int height89_;

	protected int frameAmplitude89_;

	protected int alpha89_;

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

	protected bool isVisible91_;

	protected int rotRate91_;

	protected int dx91_;

	protected int dy91_;

	protected int width91_;

	protected int height91_;

	protected int frameAmplitude91_;

	protected string text91_;

	protected int alpha91_;

	protected MyTextLayout textLayout91_;

	protected string oldTextLayoutText91_;

	private bool isDrawed91_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected int alpha93_;

	protected int u93_;

	protected int v93_;

	protected int swidth93_;

	protected int sheight93_;

	public Gauge gauge93_;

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

	protected bool isVisible176_;

	protected int rotRate176_;

	protected int dx176_;

	protected int dy176_;

	protected int width176_;

	protected int height176_;

	protected int frameAmplitude176_;

	protected string text176_;

	protected int alpha176_;

	protected MyTextLayout textLayout176_;

	protected string oldTextLayoutText176_;

	private bool isDrawed176_;

	protected bool isVisible97_;

	protected int rotRate97_;

	protected int dx97_;

	protected int dy97_;

	protected int width97_;

	protected int height97_;

	protected int frameAmplitude97_;

	protected int alpha97_;

	protected bool isVisible143_;

	protected int rotRate143_;

	protected int dx143_;

	protected int dy143_;

	protected int width143_;

	protected int height143_;

	protected int frameAmplitude143_;

	protected int scale143_;

	protected int alpha143_;

	protected int frame143_;

	protected int imageId143_;

	protected int loopNum143_;

	protected int[] randImageIds143_;

	public int flipMode143_;

	protected int sebId143_;

	protected bool isVisible99_;

	protected int rotRate99_;

	protected int dx99_;

	protected int dy99_;

	protected int width99_;

	protected int height99_;

	protected int frameAmplitude99_;

	protected string text99_;

	protected int alpha99_;

	protected MyTextLayout textLayout99_;

	protected string oldTextLayoutText99_;

	private bool isDrawed99_;

	protected bool isVisible101_;

	protected int rotRate101_;

	protected int dx101_;

	protected int dy101_;

	protected int width101_;

	protected int height101_;

	protected int frameAmplitude101_;

	protected int alpha101_;

	protected int u101_;

	protected int v101_;

	protected int swidth101_;

	protected int sheight101_;

	public Gauge gauge101_;

	protected bool isVisible103_;

	protected int rotRate103_;

	protected int dx103_;

	protected int dy103_;

	protected int width103_;

	protected int height103_;

	protected int frameAmplitude103_;

	protected int alpha103_;

	protected int u103_;

	protected int v103_;

	protected int swidth103_;

	protected int sheight103_;

	public Gauge gauge103_;

	protected bool isVisible178_;

	protected int rotRate178_;

	protected int dx178_;

	protected int dy178_;

	protected int width178_;

	protected int height178_;

	protected int frameAmplitude178_;

	protected string text178_;

	protected int alpha178_;

	protected MyTextLayout textLayout178_;

	protected string oldTextLayoutText178_;

	private bool isDrawed178_;

	protected bool isVisible105_;

	protected int rotRate105_;

	protected int dx105_;

	protected int dy105_;

	protected int width105_;

	protected int height105_;

	protected int frameAmplitude105_;

	protected int alpha105_;

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected int scale145_;

	protected int alpha145_;

	protected int frame145_;

	protected int imageId145_;

	protected int loopNum145_;

	protected int[] randImageIds145_;

	public int flipMode145_;

	protected int sebId145_;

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

	protected bool isVisible109_;

	protected int rotRate109_;

	protected int dx109_;

	protected int dy109_;

	protected int width109_;

	protected int height109_;

	protected int frameAmplitude109_;

	protected int alpha109_;

	protected int u109_;

	protected int v109_;

	protected int swidth109_;

	protected int sheight109_;

	public Gauge gauge109_;

	protected bool isVisible111_;

	protected int rotRate111_;

	protected int dx111_;

	protected int dy111_;

	protected int width111_;

	protected int height111_;

	protected int frameAmplitude111_;

	protected int alpha111_;

	protected int u111_;

	protected int v111_;

	protected int swidth111_;

	protected int sheight111_;

	public Gauge gauge111_;

	protected bool isVisible180_;

	protected int rotRate180_;

	protected int dx180_;

	protected int dy180_;

	protected int width180_;

	protected int height180_;

	protected int frameAmplitude180_;

	protected string text180_;

	protected int alpha180_;

	protected MyTextLayout textLayout180_;

	protected string oldTextLayoutText180_;

	private bool isDrawed180_;

	protected bool isVisible113_;

	protected int rotRate113_;

	protected int dx113_;

	protected int dy113_;

	protected int width113_;

	protected int height113_;

	protected int frameAmplitude113_;

	protected int alpha113_;

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected int scale147_;

	protected int alpha147_;

	protected int frame147_;

	protected int imageId147_;

	protected int loopNum147_;

	protected int[] randImageIds147_;

	public int flipMode147_;

	protected int sebId147_;

	protected bool isVisible115_;

	protected int rotRate115_;

	protected int dx115_;

	protected int dy115_;

	protected int width115_;

	protected int height115_;

	protected int frameAmplitude115_;

	protected string text115_;

	protected int alpha115_;

	protected MyTextLayout textLayout115_;

	protected string oldTextLayoutText115_;

	private bool isDrawed115_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected int alpha117_;

	protected int u117_;

	protected int v117_;

	protected int swidth117_;

	protected int sheight117_;

	public Gauge gauge117_;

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

	public Gauge gauge119_;

	protected bool isVisible182_;

	protected int rotRate182_;

	protected int dx182_;

	protected int dy182_;

	protected int width182_;

	protected int height182_;

	protected int frameAmplitude182_;

	protected string text182_;

	protected int alpha182_;

	protected MyTextLayout textLayout182_;

	protected string oldTextLayoutText182_;

	private bool isDrawed182_;

	protected List<KeyFrame> listKeyFrames121_;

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

	protected int imageId121_;

	protected bool isVisible123_;

	protected int rotRate123_;

	protected int dx123_;

	protected int dy123_;

	protected int width123_;

	protected int height123_;

	protected int frameAmplitude123_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId123_;

	protected bool isVisible125_;

	protected int rotRate125_;

	protected int dx125_;

	protected int dy125_;

	protected int width125_;

	protected int height125_;

	protected int frameAmplitude125_;

	protected int alpha125_;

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

	protected bool isVisible188_;

	protected int rotRate188_;

	protected int dx188_;

	protected int dy188_;

	protected int width188_;

	protected int height188_;

	protected int frameAmplitude188_;

	protected int alpha188_;

	protected bool isVisible126_;

	protected int rotRate126_;

	protected int dx126_;

	protected int dy126_;

	protected int width126_;

	protected int height126_;

	protected int frameAmplitude126_;

	protected string text126_;

	protected int alpha126_;

	protected MyTextLayout[] textLayout126_;

	protected string[] oldTextLayoutText126_;

	private bool isDrawed126_;

	protected bool isVisible127_;

	protected int rotRate127_;

	protected int dx127_;

	protected int dy127_;

	protected int width127_;

	protected int height127_;

	protected int frameAmplitude127_;

	protected string text127_;

	protected int alpha127_;

	protected MyTextLayout[] textLayout127_;

	protected string[] oldTextLayoutText127_;

	private bool isDrawed127_;

	protected bool isVisible128_;

	protected int rotRate128_;

	protected int dx128_;

	protected int dy128_;

	protected int width128_;

	protected int height128_;

	protected int frameAmplitude128_;

	protected string text128_;

	protected int alpha128_;

	protected MyTextLayout[] textLayout128_;

	protected string[] oldTextLayoutText128_;

	private bool isDrawed128_;

	protected bool isVisible160_;

	protected int rotRate160_;

	protected int dx160_;

	protected int dy160_;

	protected int width160_;

	protected int height160_;

	protected int frameAmplitude160_;

	protected int alpha160_;

	protected int u160_;

	protected int v160_;

	protected int swidth160_;

	protected int sheight160_;

	protected int imageId160_;

	protected bool isVisible122_;

	protected int rotRate122_;

	protected int dx122_;

	protected int dy122_;

	protected int width122_;

	protected int height122_;

	protected int frameAmplitude122_;

	protected string text122_;

	protected int alpha122_;

	protected MyTextLayout textLayout122_;

	protected string oldTextLayoutText122_;

	private bool isDrawed122_;

	protected bool isVisible185_;

	protected int rotRate185_;

	protected int dx185_;

	protected int dy185_;

	protected int width185_;

	protected int height185_;

	protected int frameAmplitude185_;

	protected int alpha185_;

	protected bool isVisible132_;

	protected int rotRate132_;

	protected int dx132_;

	protected int dy132_;

	protected int width132_;

	protected int height132_;

	protected int frameAmplitude132_;

	protected int alpha132_;

	protected int u132_;

	protected int v132_;

	protected int swidth132_;

	protected int sheight132_;

	public Gauge gauge132_;

	protected bool isVisible189_;

	protected int rotRate189_;

	protected int dx189_;

	protected int dy189_;

	protected int width189_;

	protected int height189_;

	protected int frameAmplitude189_;

	protected int alpha189_;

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

	protected bool isVisible131_;

	protected int rotRate131_;

	protected int dx131_;

	protected int dy131_;

	protected int width131_;

	protected int height131_;

	protected int frameAmplitude131_;

	protected string text131_;

	protected int alpha131_;

	protected bool isVisible186_;

	protected int rotRate186_;

	protected int dx186_;

	protected int dy186_;

	protected int width186_;

	protected int height186_;

	protected int frameAmplitude186_;

	protected int scale186_;

	protected int alpha186_;

	protected int frame186_;

	protected int imageId186_;

	protected int loopNum186_;

	protected int[] randImageIds186_;

	public int flipMode186_;

	protected int sebId186_;

	protected List<KeyFrame> listKeyFrames153_;

	protected bool isVisible153_;

	protected int rotRate153_;

	protected int dx153_;

	protected int dy153_;

	protected int width153_;

	protected int height153_;

	protected int frameAmplitude153_;

	protected int alpha153_;

	protected int u153_;

	protected int v153_;

	protected int swidth153_;

	protected int sheight153_;

	protected int imageId153_;

	protected bool isVisible150_;

	protected int rotRate150_;

	protected int dx150_;

	protected int dy150_;

	protected int width150_;

	protected int height150_;

	protected int frameAmplitude150_;

	protected string text150_;

	protected int alpha150_;

	protected bool isVisible151_;

	protected int rotRate151_;

	protected int dx151_;

	protected int dy151_;

	protected int width151_;

	protected int height151_;

	protected int frameAmplitude151_;

	protected int alpha151_;

	protected bool isVisible154_;

	protected int rotRate154_;

	protected int dx154_;

	protected int dy154_;

	protected int width154_;

	protected int height154_;

	protected int frameAmplitude154_;

	protected ScrollList scrollList1_;

	protected bool isEnableScrollListKeyInput1_;

	protected int mouseOverId154_;

	protected bool isVisible156_;

	protected int rotRate156_;

	protected int dx156_;

	protected int dy156_;

	protected int width156_;

	protected int height156_;

	protected int frameAmplitude156_;

	protected int alpha156_;

	protected bool isVisible155_;

	protected int rotRate155_;

	protected int dx155_;

	protected int dy155_;

	protected int width155_;

	protected int height155_;

	protected int frameAmplitude155_;

	protected int scale155_;

	protected int alpha155_;

	protected int frame155_;

	protected int imageId155_;

	protected int loopNum155_;

	protected int[] randImageIds155_;

	public int flipMode155_;

	protected int sebId155_;

	protected bool isVisible157_;

	protected int rotRate157_;

	protected int dx157_;

	protected int dy157_;

	protected int width157_;

	protected int height157_;

	protected int frameAmplitude157_;

	protected string text157_;

	protected int alpha157_;

	protected MyTextLayout[] textLayout157_;

	protected string[] oldTextLayoutText157_;

	private bool isDrawed157_;

	protected bool isVisible158_;

	protected int rotRate158_;

	protected int dx158_;

	protected int dy158_;

	protected int width158_;

	protected int height158_;

	protected int frameAmplitude158_;

	protected string text158_;

	protected int alpha158_;

	protected MyTextLayout[] textLayout158_;

	protected string[] oldTextLayoutText158_;

	private bool isDrawed158_;

	protected bool isVisible159_;

	protected int rotRate159_;

	protected int dx159_;

	protected int dy159_;

	protected int width159_;

	protected int height159_;

	protected int frameAmplitude159_;

	protected int scale159_;

	protected int alpha159_;

	protected int frame159_;

	protected int imageId159_;

	protected int loopNum159_;

	protected int[] randImageIds159_;

	public int flipMode159_;

	protected int sebId159_;

	protected string profit_;

	protected float[] plusGaugeList_;

	protected float[] minusGaugeList_;

	protected string[] seasonNameList_;

	protected string[] buildingNameList_;

	protected int[] buildingLandPriceList_;

	protected int[] buildingSebIdList_;

	protected int[] buildingImgIdList_;

	protected bool[] viewBuildingList_;

	protected int happiness_;

	protected float happinessGauge_;

	protected string addHappiness_;

	protected int[] weatherIconList_;

	protected bool[] viewWeatherList_;

	protected int[] ownerHeadImgIdList_;

	protected string[] ownerNameList_;

	protected int[] ownerStockPirceList_;

	protected int[] ownerStockPriceArw_;

	protected string stockPageText_;

	protected float[] buildingScaleList_;

	protected bool[] viewPlusGaugeList_;

	protected bool[] viewMinusGaugeList_;

	protected bool[] viewProfitList_;

	protected int[] brightList_;

	protected Color profitColor_;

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

	private void DrawScrollList1(kairo.unity.ui.Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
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
