using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormChipModelList : SubFormEx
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

	protected bool isVisible195_;

	protected int rotRate195_;

	protected int dx195_;

	protected int dy195_;

	protected int width195_;

	protected int height195_;

	protected int frameAmplitude195_;

	protected int alpha195_;

	protected int u195_;

	protected int v195_;

	protected int swidth195_;

	protected int sheight195_;

	protected int imageId195_;

	protected bool isVisible196_;

	protected int rotRate196_;

	protected int dx196_;

	protected int dy196_;

	protected int width196_;

	protected int height196_;

	protected int frameAmplitude196_;

	protected string text196_;

	protected int alpha196_;

	protected MyTextLayout textLayout196_;

	protected string oldTextLayoutText196_;

	private bool isDrawed196_;

	protected bool isVisible211_;

	protected int rotRate211_;

	protected int dx211_;

	protected int dy211_;

	protected int width211_;

	protected int height211_;

	protected int frameAmplitude211_;

	protected string text211_;

	protected int alpha211_;

	protected bool isVisible214_;

	protected int rotRate214_;

	protected int dx214_;

	protected int dy214_;

	protected int width214_;

	protected int height214_;

	protected int frameAmplitude214_;

	protected int alpha214_;

	protected bool isVisible203_;

	protected int rotRate203_;

	protected int dx203_;

	protected int dy203_;

	protected int width203_;

	protected int height203_;

	protected int frameAmplitude203_;

	protected int scale203_;

	protected int alpha203_;

	protected int frame203_;

	protected int imageId203_;

	protected int loopNum203_;

	protected int[] randImageIds203_;

	public int flipMode203_;

	protected int sebId203_;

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

	protected bool isVisible13_;

	protected int rotRate13_;

	protected int dx13_;

	protected int dy13_;

	protected int width13_;

	protected int height13_;

	protected int frameAmplitude13_;

	protected int alpha13_;

	protected bool isVisible15_;

	protected int rotRate15_;

	protected int dx15_;

	protected int dy15_;

	protected int width15_;

	protected int height15_;

	protected int frameAmplitude15_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId15_;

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

	protected int imageId103_;

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected int alpha102_;

	protected int u102_;

	protected int v102_;

	protected int swidth102_;

	protected int sheight102_;

	protected int imageId102_;

	protected bool isVisible16_;

	protected int rotRate16_;

	protected int dx16_;

	protected int dy16_;

	protected int width16_;

	protected int height16_;

	protected int frameAmplitude16_;

	protected int alpha16_;

	protected bool isVisible146_;

	protected int rotRate146_;

	protected int dx146_;

	protected int dy146_;

	protected int width146_;

	protected int height146_;

	protected int frameAmplitude146_;

	protected int alpha146_;

	protected int u146_;

	protected int v146_;

	protected int swidth146_;

	protected int sheight146_;

	protected int imageId146_;

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected string text147_;

	protected int alpha147_;

	protected MyTextLayout[] textLayout147_;

	protected string[] oldTextLayoutText147_;

	private bool isDrawed147_;

	protected bool isVisible17_;

	protected int rotRate17_;

	protected int dx17_;

	protected int dy17_;

	protected int width17_;

	protected int height17_;

	protected int frameAmplitude17_;

	protected int scale17_;

	protected int alpha17_;

	protected int frame17_;

	protected int imageId17_;

	protected int loopNum17_;

	protected int[] randImageIds17_;

	public int flipMode17_;

	protected int sebId17_;

	protected bool isVisible72_;

	protected int rotRate72_;

	protected int dx72_;

	protected int dy72_;

	protected int width72_;

	protected int height72_;

	protected int frameAmplitude72_;

	protected int alpha72_;

	protected bool isVisible18_;

	protected int rotRate18_;

	protected int dx18_;

	protected int dy18_;

	protected int width18_;

	protected int height18_;

	protected int frameAmplitude18_;

	protected string text18_;

	protected int alpha18_;

	protected MyTextLayout[] textLayout18_;

	protected string[] oldTextLayoutText18_;

	private bool isDrawed18_;

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected int alpha26_;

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

	protected bool isVisible144_;

	protected int rotRate144_;

	protected int dx144_;

	protected int dy144_;

	protected int width144_;

	protected int height144_;

	protected int frameAmplitude144_;

	protected string text144_;

	protected int alpha144_;

	protected MyBalloon balloon144_;

	protected bool isVisible139_;

	protected int rotRate139_;

	protected int dx139_;

	protected int dy139_;

	protected int width139_;

	protected int height139_;

	protected int frameAmplitude139_;

	protected int alpha139_;

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected int alpha145_;

	protected int u145_;

	protected int v145_;

	protected int swidth145_;

	protected int sheight145_;

	protected int imageId145_;

	protected bool isVisible136_;

	protected int rotRate136_;

	protected int dx136_;

	protected int dy136_;

	protected int width136_;

	protected int height136_;

	protected int frameAmplitude136_;

	protected string text136_;

	protected int alpha136_;

	protected bool isVisible138_;

	protected int rotRate138_;

	protected int dx138_;

	protected int dy138_;

	protected int width138_;

	protected int height138_;

	protected int frameAmplitude138_;

	protected int alpha138_;

	protected bool isVisible74_;

	protected int rotRate74_;

	protected int dx74_;

	protected int dy74_;

	protected int width74_;

	protected int height74_;

	protected int frameAmplitude74_;

	protected string text74_;

	protected int alpha74_;

	protected bool isVisible64_;

	protected int rotRate64_;

	protected int dx64_;

	protected int dy64_;

	protected int width64_;

	protected int height64_;

	protected int frameAmplitude64_;

	protected int alpha64_;

	protected bool isVisible133_;

	protected int rotRate133_;

	protected int dx133_;

	protected int dy133_;

	protected int width133_;

	protected int height133_;

	protected int frameAmplitude133_;

	protected bool isVisible118_;

	protected int rotRate118_;

	protected int dx118_;

	protected int dy118_;

	protected int width118_;

	protected int height118_;

	protected int frameAmplitude118_;

	protected int alpha118_;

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

	protected bool isVisible122_;

	protected int rotRate122_;

	protected int dx122_;

	protected int dy122_;

	protected int width122_;

	protected int height122_;

	protected int frameAmplitude122_;

	protected int alpha122_;

	protected int u122_;

	protected int v122_;

	protected int swidth122_;

	protected int sheight122_;

	protected int imageId122_;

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

	protected string[][] textsForTab126_;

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

	protected string[][] textsForTab128_;

	protected bool isVisible134_;

	protected int rotRate134_;

	protected int dx134_;

	protected int dy134_;

	protected int width134_;

	protected int height134_;

	protected int frameAmplitude134_;

	protected int alpha134_;

	protected int u134_;

	protected int v134_;

	protected int swidth134_;

	protected int sheight134_;

	protected int imageId134_;

	protected bool isVisible132_;

	protected int rotRate132_;

	protected int dx132_;

	protected int dy132_;

	protected int width132_;

	protected int height132_;

	protected int frameAmplitude132_;

	protected int alpha132_;

	protected bool isVisible63_;

	protected int rotRate63_;

	protected int dx63_;

	protected int dy63_;

	protected int width63_;

	protected int height63_;

	protected int frameAmplitude63_;

	protected string text63_;

	protected int alpha63_;

	protected bool isVisible149_;

	protected int rotRate149_;

	protected int dx149_;

	protected int dy149_;

	protected int width149_;

	protected int height149_;

	protected int frameAmplitude149_;

	protected int alpha149_;

	protected bool isVisible161_;

	protected int rotRate161_;

	protected int dx161_;

	protected int dy161_;

	protected int width161_;

	protected int height161_;

	protected int frameAmplitude161_;

	protected int scale161_;

	protected int alpha161_;

	protected int frame161_;

	protected int imageId161_;

	protected int loopNum161_;

	protected int[] randImageIds161_;

	public int flipMode161_;

	protected int sebId161_;

	protected bool isVisible163_;

	protected int rotRate163_;

	protected int dx163_;

	protected int dy163_;

	protected int width163_;

	protected int height163_;

	protected int frameAmplitude163_;

	protected int scale163_;

	protected int alpha163_;

	protected int frame163_;

	protected int imageId163_;

	protected int loopNum163_;

	protected int[] randImageIds163_;

	public int flipMode163_;

	protected int sebId163_;

	protected bool isVisible165_;

	protected int rotRate165_;

	protected int dx165_;

	protected int dy165_;

	protected int width165_;

	protected int height165_;

	protected int frameAmplitude165_;

	protected int scale165_;

	protected int alpha165_;

	protected int frame165_;

	protected int imageId165_;

	protected int loopNum165_;

	protected int[] randImageIds165_;

	public int flipMode165_;

	protected int sebId165_;

	protected bool isVisible167_;

	protected int rotRate167_;

	protected int dx167_;

	protected int dy167_;

	protected int width167_;

	protected int height167_;

	protected int frameAmplitude167_;

	protected int scale167_;

	protected int alpha167_;

	protected int frame167_;

	protected int imageId167_;

	protected int loopNum167_;

	protected int[] randImageIds167_;

	public int flipMode167_;

	protected int sebId167_;

	protected bool isVisible168_;

	protected int rotRate168_;

	protected int dx168_;

	protected int dy168_;

	protected int width168_;

	protected int height168_;

	protected int frameAmplitude168_;

	protected int scale168_;

	protected int alpha168_;

	protected int frame168_;

	protected int imageId168_;

	protected int loopNum168_;

	protected int[] randImageIds168_;

	public int flipMode168_;

	protected int sebId168_;

	protected bool isVisible170_;

	protected int rotRate170_;

	protected int dx170_;

	protected int dy170_;

	protected int width170_;

	protected int height170_;

	protected int frameAmplitude170_;

	protected int scale170_;

	protected int alpha170_;

	protected int frame170_;

	protected int imageId170_;

	protected int loopNum170_;

	protected int[] randImageIds170_;

	public int flipMode170_;

	protected int sebId170_;

	protected bool isVisible172_;

	protected int rotRate172_;

	protected int dx172_;

	protected int dy172_;

	protected int width172_;

	protected int height172_;

	protected int frameAmplitude172_;

	protected int scale172_;

	protected int alpha172_;

	protected int frame172_;

	protected int imageId172_;

	protected int loopNum172_;

	protected int[] randImageIds172_;

	public int flipMode172_;

	protected int sebId172_;

	protected bool isVisible174_;

	protected int rotRate174_;

	protected int dx174_;

	protected int dy174_;

	protected int width174_;

	protected int height174_;

	protected int frameAmplitude174_;

	protected int scale174_;

	protected int alpha174_;

	protected int frame174_;

	protected int imageId174_;

	protected int loopNum174_;

	protected int[] randImageIds174_;

	public int flipMode174_;

	protected int sebId174_;

	protected bool isVisible175_;

	protected int rotRate175_;

	protected int dx175_;

	protected int dy175_;

	protected int width175_;

	protected int height175_;

	protected int frameAmplitude175_;

	protected int scale175_;

	protected int alpha175_;

	protected int frame175_;

	protected int imageId175_;

	protected int loopNum175_;

	protected int[] randImageIds175_;

	public int flipMode175_;

	protected int sebId175_;

	protected bool isVisible177_;

	protected int rotRate177_;

	protected int dx177_;

	protected int dy177_;

	protected int width177_;

	protected int height177_;

	protected int frameAmplitude177_;

	protected int scale177_;

	protected int alpha177_;

	protected int frame177_;

	protected int imageId177_;

	protected int loopNum177_;

	protected int[] randImageIds177_;

	public int flipMode177_;

	protected int sebId177_;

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

	protected bool isVisible184_;

	protected int rotRate184_;

	protected int dx184_;

	protected int dy184_;

	protected int width184_;

	protected int height184_;

	protected int frameAmplitude184_;

	protected int scale184_;

	protected int alpha184_;

	protected int frame184_;

	protected int imageId184_;

	protected int loopNum184_;

	protected int[] randImageIds184_;

	public int flipMode184_;

	protected int sebId184_;

	protected bool isVisible185_;

	protected int rotRate185_;

	protected int dx185_;

	protected int dy185_;

	protected int width185_;

	protected int height185_;

	protected int frameAmplitude185_;

	protected string text185_;

	protected int alpha185_;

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

	protected bool isVisible188_;

	protected int rotRate188_;

	protected int dx188_;

	protected int dy188_;

	protected int width188_;

	protected int height188_;

	protected int frameAmplitude188_;

	protected int scale188_;

	protected int alpha188_;

	protected int frame188_;

	protected int imageId188_;

	protected int loopNum188_;

	protected int[] randImageIds188_;

	public int flipMode188_;

	protected int sebId188_;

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

	protected bool isVisible192_;

	protected int rotRate192_;

	protected int dx192_;

	protected int dy192_;

	protected int width192_;

	protected int height192_;

	protected int frameAmplitude192_;

	protected int scale192_;

	protected int alpha192_;

	protected int frame192_;

	protected int imageId192_;

	protected int loopNum192_;

	protected int[] randImageIds192_;

	public int flipMode192_;

	protected int sebId192_;

	protected bool isVisible205_;

	protected int rotRate205_;

	protected int dx205_;

	protected int dy205_;

	protected int width205_;

	protected int height205_;

	protected int frameAmplitude205_;

	protected int alpha205_;

	protected bool isVisible210_;

	protected int rotRate210_;

	protected int dx210_;

	protected int dy210_;

	protected int width210_;

	protected int height210_;

	protected int frameAmplitude210_;

	protected string text210_;

	protected int alpha210_;

	protected MyTextLayout textLayout210_;

	protected string oldTextLayoutText210_;

	private bool isDrawed210_;

	protected bool isVisible212_;

	protected int rotRate212_;

	protected int dx212_;

	protected int dy212_;

	protected int width212_;

	protected int height212_;

	protected int frameAmplitude212_;

	protected int alpha212_;

	protected bool isVisible213_;

	protected int rotRate213_;

	protected int dx213_;

	protected int dy213_;

	protected int width213_;

	protected int height213_;

	protected int frameAmplitude213_;

	protected string text213_;

	protected int alpha213_;

	protected MyTextLayout textLayout213_;

	protected string oldTextLayoutText213_;

	private bool isDrawed213_;

	protected bool isVisible100_;

	protected int rotRate100_;

	protected int dx100_;

	protected int dy100_;

	protected int width100_;

	protected int height100_;

	protected int frameAmplitude100_;

	protected int alpha100_;

	protected bool isVisible98_;

	protected int rotRate98_;

	protected int dx98_;

	protected int dy98_;

	protected int width98_;

	protected int height98_;

	protected int frameAmplitude98_;

	protected string text98_;

	protected int alpha98_;

	protected MyTextLayout textLayout98_;

	protected string oldTextLayoutText98_;

	private bool isDrawed98_;

	protected bool isVisible140_;

	protected int rotRate140_;

	protected int dx140_;

	protected int dy140_;

	protected int width140_;

	protected int height140_;

	protected int frameAmplitude140_;

	protected int alpha140_;

	protected bool isVisible141_;

	protected int rotRate141_;

	protected int dx141_;

	protected int dy141_;

	protected int width141_;

	protected int height141_;

	protected int frameAmplitude141_;

	protected string text141_;

	protected int alpha141_;

	protected MyTextLayout textLayout141_;

	protected string oldTextLayoutText141_;

	private bool isDrawed141_;

	protected bool isVisible142_;

	protected int rotRate142_;

	protected int dx142_;

	protected int dy142_;

	protected int width142_;

	protected int height142_;

	protected int frameAmplitude142_;

	protected int scale142_;

	protected int alpha142_;

	protected int frame142_;

	protected int imageId142_;

	protected int loopNum142_;

	protected int[] randImageIds142_;

	public int flipMode142_;

	protected int sebId142_;

	protected bool isVisible148_;

	protected int rotRate148_;

	protected int dx148_;

	protected int dy148_;

	protected int width148_;

	protected int height148_;

	protected int frameAmplitude148_;

	protected int alpha148_;

	protected int u148_;

	protected int v148_;

	protected int swidth148_;

	protected int sheight148_;

	protected int imageId148_;

	protected string[] chipModelNameList_;

	protected int[] chipModelSebIdList_;

	protected int[] chipModelImgIdList_;

	protected int chipModelBuildCostImgId_;

	protected bool[] viewHaveNumList_;

	protected int[] haveNumList_;

	protected bool[] isUnlimitedList_;

	protected int[] chipModelBuildCostList_;

	protected bool[] viewChipModelBuildCostList_;

	protected bool isListZero_;

	protected bool[] isPossibleList_;

	protected bool[] isSelectTabList_;

	protected int buildingNum_;

	protected string chipModelIntro_;

	protected bool[] isNewTabList_;

	protected bool[] isNewList_;

	protected bool[] viewTabNum_;

	protected int[] tabNum_;

	protected bool[] viewHobbyIcon_;

	protected int[] hobbyIconFrame_;

	protected bool[] viewKindNumList_;

	protected int[] kindNum_;

	protected bool[] isWalkableList_;

	protected bool viewBottom1_;

	protected bool[] viewPointList_;

	protected bool[] viewParamList_;

	protected bool viewBottom2_;

	protected bool viewRank_;

	protected int buildingRank_;

	protected string buildingLevel_;

	protected bool viewLevel_;

	protected bool viewBottom3_;

	protected string bottom3Text_;

	protected string toggleBtnText_;

	protected bool viewBottom4_;

	protected string bottom4Text_;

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
