using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormPreCitizenList : SubFormEx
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

	protected bool isVisible28_;

	protected int rotRate28_;

	protected int dx28_;

	protected int dy28_;

	protected int width28_;

	protected int height28_;

	protected int frameAmplitude28_;

	protected int alpha28_;

	protected bool isVisible58_;

	protected int rotRate58_;

	protected int dx58_;

	protected int dy58_;

	protected int width58_;

	protected int height58_;

	protected int frameAmplitude58_;

	protected int alpha58_;

	protected bool isVisible57_;

	protected int rotRate57_;

	protected int dx57_;

	protected int dy57_;

	protected int width57_;

	protected int height57_;

	protected int frameAmplitude57_;

	protected int scale57_;

	protected int alpha57_;

	protected int frame57_;

	protected int imageId57_;

	protected int loopNum57_;

	protected int[] randImageIds57_;

	public int flipMode57_;

	protected int sebId57_;

	protected bool isVisible51_;

	protected int rotRate51_;

	protected int dx51_;

	protected int dy51_;

	protected int width51_;

	protected int height51_;

	protected int frameAmplitude51_;

	protected string text51_;

	protected int alpha51_;

	protected MyTextLayout[] textLayout51_;

	protected string[] oldTextLayoutText51_;

	private bool isDrawed51_;

	protected bool isVisible32_;

	protected int rotRate32_;

	protected int dx32_;

	protected int dy32_;

	protected int width32_;

	protected int height32_;

	protected int frameAmplitude32_;

	protected int alpha32_;

	protected int u32_;

	protected int v32_;

	protected int swidth32_;

	protected int sheight32_;

	protected int imageId32_;

	protected bool isVisible29_;

	protected int rotRate29_;

	protected int dx29_;

	protected int dy29_;

	protected int width29_;

	protected int height29_;

	protected int frameAmplitude29_;

	protected int alpha29_;

	protected int u29_;

	protected int v29_;

	protected int swidth29_;

	protected int sheight29_;

	protected int imageId29_;

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected string text26_;

	protected int alpha26_;

	protected MyTextLayout[] textLayout26_;

	protected string[] oldTextLayoutText26_;

	private bool isDrawed26_;

	protected bool isVisible22_;

	protected int rotRate22_;

	protected int dx22_;

	protected int dy22_;

	protected int width22_;

	protected int height22_;

	protected int frameAmplitude22_;

	protected string text22_;

	protected int alpha22_;

	protected MyTextLayout[] textLayout22_;

	protected string[] oldTextLayoutText22_;

	private bool isDrawed22_;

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

	protected bool isVisible19_;

	protected int rotRate19_;

	protected int dx19_;

	protected int dy19_;

	protected int width19_;

	protected int height19_;

	protected int frameAmplitude19_;

	protected int scale19_;

	protected int alpha19_;

	protected int frame19_;

	protected int imageId19_;

	protected int loopNum19_;

	protected int[] randImageIds19_;

	public int flipMode19_;

	protected int sebId19_;

	protected bool isVisible20_;

	protected int rotRate20_;

	protected int dx20_;

	protected int dy20_;

	protected int width20_;

	protected int height20_;

	protected int frameAmplitude20_;

	protected string text20_;

	protected int alpha20_;

	protected MyTextLayout[] textLayout20_;

	protected string[] oldTextLayoutText20_;

	private bool isDrawed20_;

	protected bool isVisible52_;

	protected int rotRate52_;

	protected int dx52_;

	protected int dy52_;

	protected int width52_;

	protected int height52_;

	protected int frameAmplitude52_;

	protected int scale52_;

	protected int alpha52_;

	protected int frame52_;

	protected int imageId52_;

	protected int loopNum52_;

	protected int[] randImageIds52_;

	public int flipMode52_;

	protected int sebId52_;

	protected bool isVisible53_;

	protected int rotRate53_;

	protected int dx53_;

	protected int dy53_;

	protected int width53_;

	protected int height53_;

	protected int frameAmplitude53_;

	protected string text53_;

	protected int alpha53_;

	protected MyTextLayout[] textLayout53_;

	protected string[] oldTextLayoutText53_;

	private bool isDrawed53_;

	protected bool isVisible56_;

	protected int rotRate56_;

	protected int dx56_;

	protected int dy56_;

	protected int width56_;

	protected int height56_;

	protected int frameAmplitude56_;

	protected string text56_;

	protected int alpha56_;

	protected MyBalloon balloon56_;

	protected bool isVisible14_;

	protected int rotRate14_;

	protected int dx14_;

	protected int dy14_;

	protected int width14_;

	protected int height14_;

	protected int frameAmplitude14_;

	protected int alpha14_;

	protected int u14_;

	protected int v14_;

	protected int swidth14_;

	protected int sheight14_;

	protected int imageId14_;

	protected bool isVisible12_;

	protected int rotRate12_;

	protected int dx12_;

	protected int dy12_;

	protected int width12_;

	protected int height12_;

	protected int frameAmplitude12_;

	protected string text12_;

	protected int alpha12_;

	protected MyTextLayout textLayout12_;

	protected string oldTextLayoutText12_;

	private bool isDrawed12_;

	protected bool isVisible27_;

	protected int rotRate27_;

	protected int dx27_;

	protected int dy27_;

	protected int width27_;

	protected int height27_;

	protected int frameAmplitude27_;

	protected int alpha27_;

	protected int u27_;

	protected int v27_;

	protected int swidth27_;

	protected int sheight27_;

	protected int imageId27_;

	protected bool isVisible47_;

	protected int rotRate47_;

	protected int dx47_;

	protected int dy47_;

	protected int width47_;

	protected int height47_;

	protected int frameAmplitude47_;

	protected int alpha47_;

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

	protected bool isVisible18_;

	protected int rotRate18_;

	protected int dx18_;

	protected int dy18_;

	protected int width18_;

	protected int height18_;

	protected int frameAmplitude18_;

	protected string text18_;

	protected int alpha18_;

	protected MyTextLayout textLayout18_;

	protected string oldTextLayoutText18_;

	private bool isDrawed18_;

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

	protected bool isVisible45_;

	protected int rotRate45_;

	protected int dx45_;

	protected int dy45_;

	protected int width45_;

	protected int height45_;

	protected int frameAmplitude45_;

	protected int alpha45_;

	protected int u45_;

	protected int v45_;

	protected int swidth45_;

	protected int sheight45_;

	protected int imageId45_;

	protected bool isVisible40_;

	protected int rotRate40_;

	protected int dx40_;

	protected int dy40_;

	protected int width40_;

	protected int height40_;

	protected int frameAmplitude40_;

	protected string text40_;

	protected int alpha40_;

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected string text42_;

	protected int alpha42_;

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

	protected int imageId46_;

	protected bool isVisible34_;

	protected int rotRate34_;

	protected int dx34_;

	protected int dy34_;

	protected int width34_;

	protected int height34_;

	protected int frameAmplitude34_;

	protected string text34_;

	protected int alpha34_;

	protected bool isVisible36_;

	protected int rotRate36_;

	protected int dx36_;

	protected int dy36_;

	protected int width36_;

	protected int height36_;

	protected int frameAmplitude36_;

	protected string text36_;

	protected int alpha36_;

	protected bool isVisible43_;

	protected int rotRate43_;

	protected int dx43_;

	protected int dy43_;

	protected int width43_;

	protected int height43_;

	protected int frameAmplitude43_;

	protected int alpha43_;

	protected int u43_;

	protected int v43_;

	protected int swidth43_;

	protected int sheight43_;

	protected int imageId43_;

	protected bool isVisible44_;

	protected int rotRate44_;

	protected int dx44_;

	protected int dy44_;

	protected int width44_;

	protected int height44_;

	protected int frameAmplitude44_;

	protected string text44_;

	protected int alpha44_;

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected int scale6_;

	protected int alpha6_;

	protected int frame6_;

	protected int imageId6_;

	protected int loopNum6_;

	protected int[] randImageIds6_;

	public int flipMode6_;

	protected int sebId6_;

	protected bool isVisible7_;

	protected int rotRate7_;

	protected int dx7_;

	protected int dy7_;

	protected int width7_;

	protected int height7_;

	protected int frameAmplitude7_;

	protected string text7_;

	protected int alpha7_;

	protected MyBalloon balloon7_;

	protected int[] citizen1HeadImgIdList_;

	protected string[] citizen1NameList_;

	protected bool isListZero_;

	protected int[] citizen1LevelList_;

	protected string[] livingBonusTextList_;

	protected int landPrice_;

	protected int comfortableLiving_;

	protected string[] citizen1FukidashiList_;

	protected bool[] viewGenelationCountList_;

	protected int[] genelationCountList_;

	protected bool[] viewCitizen2List_;

	protected int[] citizen2HeadImgIdList_;

	protected string[] citizen2NameList_;

	protected int[] citizen2LevelList_;

	protected string[] citizen2FukidashiList_;

	protected int[] houseImgIdList_;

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
