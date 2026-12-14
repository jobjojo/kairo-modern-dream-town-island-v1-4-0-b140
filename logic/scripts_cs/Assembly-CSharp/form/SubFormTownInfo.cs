using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormTownInfo : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		top = 0,
		landPrice = 1,
		citizen = 2,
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

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected int alpha73_;

	protected int u73_;

	protected int v73_;

	protected int swidth73_;

	protected int sheight73_;

	protected int imageId73_;

	protected List<KeyFrame> listKeyFrames93_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected int alpha93_;

	protected bool isVisible72_;

	protected int rotRate72_;

	protected int dx72_;

	protected int dy72_;

	protected int width72_;

	protected int height72_;

	protected int frameAmplitude72_;

	protected string text72_;

	protected int alpha72_;

	protected MyTextLayout textLayout72_;

	protected string oldTextLayoutText72_;

	private bool isDrawed72_;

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

	protected bool isVisible83_;

	protected int rotRate83_;

	protected int dx83_;

	protected int dy83_;

	protected int width83_;

	protected int height83_;

	protected int frameAmplitude83_;

	protected int scale83_;

	protected int alpha83_;

	protected int frame83_;

	protected int imageId83_;

	protected int loopNum83_;

	protected int[] randImageIds83_;

	public int flipMode83_;

	protected int sebId83_;

	protected bool isVisible74_;

	protected int rotRate74_;

	protected int dx74_;

	protected int dy74_;

	protected int width74_;

	protected int height74_;

	protected int frameAmplitude74_;

	protected int alpha74_;

	protected int u74_;

	protected int v74_;

	protected int swidth74_;

	protected int sheight74_;

	protected int imageId74_;

	protected bool isVisible22_;

	protected int rotRate22_;

	protected int dx22_;

	protected int dy22_;

	protected int width22_;

	protected int height22_;

	protected int frameAmplitude22_;

	protected string text22_;

	protected int alpha22_;

	protected MyTextLayout textLayout22_;

	protected string oldTextLayoutText22_;

	private bool isDrawed22_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected string text23_;

	protected int alpha23_;

	protected MyTextLayout textLayout23_;

	protected string oldTextLayoutText23_;

	private bool isDrawed23_;

	protected bool isVisible16_;

	protected int rotRate16_;

	protected int dx16_;

	protected int dy16_;

	protected int width16_;

	protected int height16_;

	protected int frameAmplitude16_;

	protected int scale16_;

	protected int alpha16_;

	protected int frame16_;

	protected int imageId16_;

	protected int loopNum16_;

	protected int[] randImageIds16_;

	public int flipMode16_;

	protected int sebId16_;

	protected bool isVisible168_;

	protected int rotRate168_;

	protected int dx168_;

	protected int dy168_;

	protected int width168_;

	protected int height168_;

	protected int frameAmplitude168_;

	protected ScrollList scrollList1_;

	protected bool isEnableScrollListKeyInput1_;

	protected int mouseOverId168_;

	protected bool isVisible169_;

	protected int rotRate169_;

	protected int dx169_;

	protected int dy169_;

	protected int width169_;

	protected int height169_;

	protected int frameAmplitude169_;

	protected int alpha169_;

	protected int u169_;

	protected int v169_;

	protected int swidth169_;

	protected int sheight169_;

	protected int imageId169_;

	protected bool isVisible170_;

	protected int rotRate170_;

	protected int dx170_;

	protected int dy170_;

	protected int width170_;

	protected int height170_;

	protected int frameAmplitude170_;

	protected string text170_;

	protected int alpha170_;

	protected bool isVisible171_;

	protected int rotRate171_;

	protected int dx171_;

	protected int dy171_;

	protected int width171_;

	protected int height171_;

	protected int frameAmplitude171_;

	protected string text171_;

	protected int alpha171_;

	protected bool isVisible173_;

	protected int rotRate173_;

	protected int dx173_;

	protected int dy173_;

	protected int width173_;

	protected int height173_;

	protected int frameAmplitude173_;

	protected string text173_;

	protected int alpha173_;

	protected List<KeyFrame> listKeyFrames95_;

	protected bool isVisible95_;

	protected int rotRate95_;

	protected int dx95_;

	protected int dy95_;

	protected int width95_;

	protected int height95_;

	protected int frameAmplitude95_;

	protected int alpha95_;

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

	protected bool isVisible141_;

	protected int rotRate141_;

	protected int dx141_;

	protected int dy141_;

	protected int width141_;

	protected int height141_;

	protected int frameAmplitude141_;

	protected int alpha141_;

	protected int u141_;

	protected int v141_;

	protected int swidth141_;

	protected int sheight141_;

	protected int imageId141_;

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected string text147_;

	protected int alpha147_;

	protected MyTextLayout textLayout147_;

	protected string oldTextLayoutText147_;

	private bool isDrawed147_;

	protected bool isVisible166_;

	protected int rotRate166_;

	protected int dx166_;

	protected int dy166_;

	protected int width166_;

	protected int height166_;

	protected int frameAmplitude166_;

	protected int alpha166_;

	protected int u166_;

	protected int v166_;

	protected int swidth166_;

	protected int sheight166_;

	protected int imageId166_;

	protected bool isVisible167_;

	protected int rotRate167_;

	protected int dx167_;

	protected int dy167_;

	protected int width167_;

	protected int height167_;

	protected int frameAmplitude167_;

	protected string text167_;

	protected int alpha167_;

	protected MyTextLayout textLayout167_;

	protected string oldTextLayoutText167_;

	private bool isDrawed167_;

	protected bool isVisible154_;

	protected int rotRate154_;

	protected int dx154_;

	protected int dy154_;

	protected int width154_;

	protected int height154_;

	protected int frameAmplitude154_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId154_;

	protected bool isVisible157_;

	protected int rotRate157_;

	protected int dx157_;

	protected int dy157_;

	protected int width157_;

	protected int height157_;

	protected int frameAmplitude157_;

	protected int alpha157_;

	protected bool isVisible161_;

	protected int rotRate161_;

	protected int dx161_;

	protected int dy161_;

	protected int width161_;

	protected int height161_;

	protected int frameAmplitude161_;

	protected int alpha161_;

	protected bool isVisible156_;

	protected int rotRate156_;

	protected int dx156_;

	protected int dy156_;

	protected int width156_;

	protected int height156_;

	protected int frameAmplitude156_;

	protected int scale156_;

	protected int alpha156_;

	protected int frame156_;

	protected int imageId156_;

	protected int loopNum156_;

	protected int[] randImageIds156_;

	public int flipMode156_;

	protected int sebId156_;

	protected bool isVisible159_;

	protected int rotRate159_;

	protected int dx159_;

	protected int dy159_;

	protected int width159_;

	protected int height159_;

	protected int frameAmplitude159_;

	protected string text159_;

	protected int alpha159_;

	protected MyTextLayout[] textLayout159_;

	protected string[] oldTextLayoutText159_;

	private bool isDrawed159_;

	protected bool isVisible160_;

	protected int rotRate160_;

	protected int dx160_;

	protected int dy160_;

	protected int width160_;

	protected int height160_;

	protected int frameAmplitude160_;

	protected string text160_;

	protected int alpha160_;

	protected MyTextLayout[] textLayout160_;

	protected string[] oldTextLayoutText160_;

	private bool isDrawed160_;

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

	protected bool isVisible163_;

	protected int rotRate163_;

	protected int dx163_;

	protected int dy163_;

	protected int width163_;

	protected int height163_;

	protected int frameAmplitude163_;

	protected string text163_;

	protected int alpha163_;

	protected MyTextLayout[] textLayout163_;

	protected string[] oldTextLayoutText163_;

	private bool isDrawed163_;

	protected bool isVisible165_;

	protected int rotRate165_;

	protected int dx165_;

	protected int dy165_;

	protected int width165_;

	protected int height165_;

	protected int frameAmplitude165_;

	protected string text165_;

	protected int alpha165_;

	protected MyTextLayout textLayout165_;

	protected string oldTextLayoutText165_;

	private bool isDrawed165_;

	protected List<KeyFrame> listKeyFrames174_;

	protected bool isVisible174_;

	protected int rotRate174_;

	protected int dx174_;

	protected int dy174_;

	protected int width174_;

	protected int height174_;

	protected int frameAmplitude174_;

	protected int alpha174_;

	protected bool isVisible209_;

	protected int rotRate209_;

	protected int dx209_;

	protected int dy209_;

	protected int width209_;

	protected int height209_;

	protected int frameAmplitude209_;

	protected int alpha209_;

	protected int u209_;

	protected int v209_;

	protected int swidth209_;

	protected int sheight209_;

	protected int imageId209_;

	protected bool isVisible178_;

	protected int rotRate178_;

	protected int dx178_;

	protected int dy178_;

	protected int width178_;

	protected int height178_;

	protected int frameAmplitude178_;

	protected bool isVisible183_;

	protected int rotRate183_;

	protected int dx183_;

	protected int dy183_;

	protected int width183_;

	protected int height183_;

	protected int frameAmplitude183_;

	protected string text183_;

	protected int alpha183_;

	protected bool isVisible184_;

	protected int rotRate184_;

	protected int dx184_;

	protected int dy184_;

	protected int width184_;

	protected int height184_;

	protected int frameAmplitude184_;

	protected string text184_;

	protected int alpha184_;

	protected bool isVisible185_;

	protected int rotRate185_;

	protected int dx185_;

	protected int dy185_;

	protected int width185_;

	protected int height185_;

	protected int frameAmplitude185_;

	protected int scale185_;

	protected int alpha185_;

	protected int frame185_;

	protected int imageId185_;

	protected int loopNum185_;

	protected int[] randImageIds185_;

	public int flipMode185_;

	protected int sebId185_;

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

	protected bool isVisible187_;

	protected int rotRate187_;

	protected int dx187_;

	protected int dy187_;

	protected int width187_;

	protected int height187_;

	protected int frameAmplitude187_;

	protected int scale187_;

	protected int alpha187_;

	protected int frame187_;

	protected int imageId187_;

	protected int loopNum187_;

	protected int[] randImageIds187_;

	public int flipMode187_;

	protected int sebId187_;

	protected bool isVisible190_;

	protected int rotRate190_;

	protected int dx190_;

	protected int dy190_;

	protected int width190_;

	protected int height190_;

	protected int frameAmplitude190_;

	protected int scale190_;

	protected int alpha190_;

	protected int frame190_;

	protected int imageId190_;

	protected int loopNum190_;

	protected int[] randImageIds190_;

	public int flipMode190_;

	protected int sebId190_;

	protected bool isVisible191_;

	protected int rotRate191_;

	protected int dx191_;

	protected int dy191_;

	protected int width191_;

	protected int height191_;

	protected int frameAmplitude191_;

	protected int alpha191_;

	protected bool isVisible196_;

	protected int rotRate196_;

	protected int dx196_;

	protected int dy196_;

	protected int width196_;

	protected int height196_;

	protected int frameAmplitude196_;

	protected int alpha196_;

	protected bool isVisible197_;

	protected int rotRate197_;

	protected int dx197_;

	protected int dy197_;

	protected int width197_;

	protected int height197_;

	protected int frameAmplitude197_;

	protected int alpha197_;

	protected bool isVisible198_;

	protected int rotRate198_;

	protected int dx198_;

	protected int dy198_;

	protected int width198_;

	protected int height198_;

	protected int frameAmplitude198_;

	protected int alpha198_;

	protected bool isVisible192_;

	protected int rotRate192_;

	protected int dx192_;

	protected int dy192_;

	protected int width192_;

	protected int height192_;

	protected int frameAmplitude192_;

	protected int alpha192_;

	protected bool isVisible193_;

	protected int rotRate193_;

	protected int dx193_;

	protected int dy193_;

	protected int width193_;

	protected int height193_;

	protected int frameAmplitude193_;

	protected int alpha193_;

	protected bool isVisible194_;

	protected int rotRate194_;

	protected int dx194_;

	protected int dy194_;

	protected int width194_;

	protected int height194_;

	protected int frameAmplitude194_;

	protected int alpha194_;

	protected bool isVisible195_;

	protected int rotRate195_;

	protected int dx195_;

	protected int dy195_;

	protected int width195_;

	protected int height195_;

	protected int frameAmplitude195_;

	protected int alpha195_;

	protected bool isVisible207_;

	protected int rotRate207_;

	protected int dx207_;

	protected int dy207_;

	protected int width207_;

	protected int height207_;

	protected int frameAmplitude207_;

	protected int alpha207_;

	protected bool isVisible206_;

	protected int rotRate206_;

	protected int dx206_;

	protected int dy206_;

	protected int width206_;

	protected int height206_;

	protected int frameAmplitude206_;

	protected int alpha206_;

	protected bool isVisible205_;

	protected int rotRate205_;

	protected int dx205_;

	protected int dy205_;

	protected int width205_;

	protected int height205_;

	protected int frameAmplitude205_;

	protected int alpha205_;

	protected bool isVisible204_;

	protected int rotRate204_;

	protected int dx204_;

	protected int dy204_;

	protected int width204_;

	protected int height204_;

	protected int frameAmplitude204_;

	protected int alpha204_;

	protected bool isVisible179_;

	protected int rotRate179_;

	protected int dx179_;

	protected int dy179_;

	protected int width179_;

	protected int height179_;

	protected int frameAmplitude179_;

	protected int scale179_;

	protected int alpha179_;

	protected int frame179_;

	protected int imageId179_;

	protected int loopNum179_;

	protected int[] randImageIds179_;

	public int flipMode179_;

	protected int sebId179_;

	protected bool isVisible180_;

	protected int rotRate180_;

	protected int dx180_;

	protected int dy180_;

	protected int width180_;

	protected int height180_;

	protected int frameAmplitude180_;

	protected int scale180_;

	protected int alpha180_;

	protected int frame180_;

	protected int imageId180_;

	protected int loopNum180_;

	protected int[] randImageIds180_;

	public int flipMode180_;

	protected int sebId180_;

	protected bool isVisible181_;

	protected int rotRate181_;

	protected int dx181_;

	protected int dy181_;

	protected int width181_;

	protected int height181_;

	protected int frameAmplitude181_;

	protected int scale181_;

	protected int alpha181_;

	protected int frame181_;

	protected int imageId181_;

	protected int loopNum181_;

	protected int[] randImageIds181_;

	public int flipMode181_;

	protected int sebId181_;

	protected bool isVisible189_;

	protected int rotRate189_;

	protected int dx189_;

	protected int dy189_;

	protected int width189_;

	protected int height189_;

	protected int frameAmplitude189_;

	protected int scale189_;

	protected int alpha189_;

	protected int frame189_;

	protected int imageId189_;

	protected int loopNum189_;

	protected int[] randImageIds189_;

	public int flipMode189_;

	protected int sebId189_;

	protected bool isVisible200_;

	protected int rotRate200_;

	protected int dx200_;

	protected int dy200_;

	protected int width200_;

	protected int height200_;

	protected int frameAmplitude200_;

	protected int alpha200_;

	protected bool isVisible201_;

	protected int rotRate201_;

	protected int dx201_;

	protected int dy201_;

	protected int width201_;

	protected int height201_;

	protected int frameAmplitude201_;

	protected int alpha201_;

	protected bool isVisible202_;

	protected int rotRate202_;

	protected int dx202_;

	protected int dy202_;

	protected int width202_;

	protected int height202_;

	protected int frameAmplitude202_;

	protected int alpha202_;

	protected bool isVisible203_;

	protected int rotRate203_;

	protected int dx203_;

	protected int dy203_;

	protected int width203_;

	protected int height203_;

	protected int frameAmplitude203_;

	protected int alpha203_;

	protected bool isVisible217_;

	protected int rotRate217_;

	protected int dx217_;

	protected int dy217_;

	protected int width217_;

	protected int height217_;

	protected int frameAmplitude217_;

	protected int scale217_;

	protected int alpha217_;

	protected int frame217_;

	protected int imageId217_;

	protected int loopNum217_;

	protected int[] randImageIds217_;

	public int flipMode217_;

	protected int sebId217_;

	protected bool isVisible218_;

	protected int rotRate218_;

	protected int dx218_;

	protected int dy218_;

	protected int width218_;

	protected int height218_;

	protected int frameAmplitude218_;

	protected int alpha218_;

	protected bool isVisible220_;

	protected int rotRate220_;

	protected int dx220_;

	protected int dy220_;

	protected int width220_;

	protected int height220_;

	protected int frameAmplitude220_;

	protected int scale220_;

	protected int alpha220_;

	protected int frame220_;

	protected int imageId220_;

	protected int loopNum220_;

	protected int[] randImageIds220_;

	public int flipMode220_;

	protected int sebId220_;

	protected bool isVisible222_;

	protected int rotRate222_;

	protected int dx222_;

	protected int dy222_;

	protected int width222_;

	protected int height222_;

	protected int frameAmplitude222_;

	protected int alpha222_;

	protected bool isVisible224_;

	protected int rotRate224_;

	protected int dx224_;

	protected int dy224_;

	protected int width224_;

	protected int height224_;

	protected int frameAmplitude224_;

	protected int scale224_;

	protected int alpha224_;

	protected int frame224_;

	protected int imageId224_;

	protected int loopNum224_;

	protected int[] randImageIds224_;

	public int flipMode224_;

	protected int sebId224_;

	protected bool isVisible226_;

	protected int rotRate226_;

	protected int dx226_;

	protected int dy226_;

	protected int width226_;

	protected int height226_;

	protected int frameAmplitude226_;

	protected int alpha226_;

	protected bool isVisible228_;

	protected int rotRate228_;

	protected int dx228_;

	protected int dy228_;

	protected int width228_;

	protected int height228_;

	protected int frameAmplitude228_;

	protected int scale228_;

	protected int alpha228_;

	protected int frame228_;

	protected int imageId228_;

	protected int loopNum228_;

	protected int[] randImageIds228_;

	public int flipMode228_;

	protected int sebId228_;

	protected bool isVisible230_;

	protected int rotRate230_;

	protected int dx230_;

	protected int dy230_;

	protected int width230_;

	protected int height230_;

	protected int frameAmplitude230_;

	protected int alpha230_;

	protected bool isVisible231_;

	protected int rotRate231_;

	protected int dx231_;

	protected int dy231_;

	protected int width231_;

	protected int height231_;

	protected int frameAmplitude231_;

	protected string text231_;

	protected int alpha231_;

	protected MyTextLayout textLayout231_;

	protected string oldTextLayoutText231_;

	private bool isDrawed231_;

	protected bool isVisible232_;

	protected int rotRate232_;

	protected int dx232_;

	protected int dy232_;

	protected int width232_;

	protected int height232_;

	protected int frameAmplitude232_;

	protected int alpha232_;

	protected bool isVisible212_;

	protected int rotRate212_;

	protected int dx212_;

	protected int dy212_;

	protected int width212_;

	protected int height212_;

	protected int frameAmplitude212_;

	protected int scale212_;

	protected int alpha212_;

	protected int frame212_;

	protected int imageId212_;

	protected int loopNum212_;

	protected int[] randImageIds212_;

	public int flipMode212_;

	protected int sebId212_;

	protected bool isVisible213_;

	protected int rotRate213_;

	protected int dx213_;

	protected int dy213_;

	protected int width213_;

	protected int height213_;

	protected int frameAmplitude213_;

	protected string text213_;

	protected int alpha213_;

	protected MyBalloon balloon213_;

	protected string rankingText_;

	protected int townRank_;

	protected string townRankName_;

	protected string townName_;

	protected int[] rankingSebIdList_;

	protected int[] rankingImgIdList_;

	protected int rankingNum_;

	protected string[] rankingNameList_;

	protected int[] rankingRankList_;

	protected string[] rankingBaseNameList_;

	protected float[] rankingScaleList_;

	protected int[] rankingPriceList_;

	protected bool isRankingEmpty_;

	protected string[] infoNameList_;

	protected string[] infoValueTextList_;

	protected bool[] isMaxList_;

	protected float[] generationGaugeList_;

	protected int[] generationNumList_;

	protected int[] happinessTrophyNumList_;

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

	private void DrawScrollList1(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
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
