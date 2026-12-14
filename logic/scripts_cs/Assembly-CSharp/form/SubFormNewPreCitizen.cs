using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormNewPreCitizen : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		MAX_ID = 1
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

	protected List<KeyFrame> listKeyFrames3_;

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

	protected bool isVisible38_;

	protected int rotRate38_;

	protected int dx38_;

	protected int dy38_;

	protected int width38_;

	protected int height38_;

	protected int frameAmplitude38_;

	protected int alpha38_;

	protected bool isVisible22_;

	protected int rotRate22_;

	protected int dx22_;

	protected int dy22_;

	protected int width22_;

	protected int height22_;

	protected int frameAmplitude22_;

	protected int alpha22_;

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected int alpha24_;

	protected int u24_;

	protected int v24_;

	protected int swidth24_;

	protected int sheight24_;

	private float patternAutoMovePlusX24_;

	private float patternAutoMovePlusY24_;

	protected int imageId24_;

	protected bool isVisible28_;

	protected int rotRate28_;

	protected int dx28_;

	protected int dy28_;

	protected int width28_;

	protected int height28_;

	protected int frameAmplitude28_;

	protected int scale28_;

	protected int alpha28_;

	protected int frame28_;

	protected int imageId28_;

	protected int loopNum28_;

	protected int[] randImageIds28_;

	public int flipMode28_;

	protected int sebId28_;

	protected bool isVisible30_;

	protected int rotRate30_;

	protected int dx30_;

	protected int dy30_;

	protected int width30_;

	protected int height30_;

	protected int frameAmplitude30_;

	protected int alpha30_;

	protected int u30_;

	protected int v30_;

	protected int swidth30_;

	protected int sheight30_;

	protected int imageId30_;

	protected bool isVisible32_;

	protected int rotRate32_;

	protected int dx32_;

	protected int dy32_;

	protected int width32_;

	protected int height32_;

	protected int frameAmplitude32_;

	protected string text32_;

	protected int alpha32_;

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

	protected bool isVisible15_;

	protected int rotRate15_;

	protected int dx15_;

	protected int dy15_;

	protected int width15_;

	protected int height15_;

	protected int frameAmplitude15_;

	protected string text15_;

	protected int alpha15_;

	protected MyTextLayout textLayout15_;

	protected string oldTextLayoutText15_;

	private bool isDrawed15_;

	protected List<KeyFrame> listKeyFrames39_;

	protected bool isVisible39_;

	protected int rotRate39_;

	protected int dx39_;

	protected int dy39_;

	protected int width39_;

	protected int height39_;

	protected int frameAmplitude39_;

	protected int alpha39_;

	protected int u39_;

	protected int v39_;

	protected int swidth39_;

	protected int sheight39_;

	protected int imageId39_;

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

	protected bool isVisible20_;

	protected int rotRate20_;

	protected int dx20_;

	protected int dy20_;

	protected int width20_;

	protected int height20_;

	protected int frameAmplitude20_;

	protected int alpha20_;

	protected bool isVisible35_;

	protected int rotRate35_;

	protected int dx35_;

	protected int dy35_;

	protected int width35_;

	protected int height35_;

	protected int frameAmplitude35_;

	protected int alpha35_;

	protected int u35_;

	protected int v35_;

	protected int swidth35_;

	protected int sheight35_;

	protected int imageId35_;

	protected bool isVisible36_;

	protected int rotRate36_;

	protected int dx36_;

	protected int dy36_;

	protected int width36_;

	protected int height36_;

	protected int frameAmplitude36_;

	protected string text36_;

	protected int alpha36_;

	protected bool isVisible41_;

	protected int rotRate41_;

	protected int dx41_;

	protected int dy41_;

	protected int width41_;

	protected int height41_;

	protected int frameAmplitude41_;

	protected int scale41_;

	protected int alpha41_;

	protected int frame41_;

	protected int imageId41_;

	protected int loopNum41_;

	protected int[] randImageIds41_;

	public int flipMode41_;

	protected int sebId41_;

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

	protected List<KeyFrame> listKeyFrames44_;

	protected bool isVisible44_;

	protected int rotRate44_;

	protected int dx44_;

	protected int dy44_;

	protected int width44_;

	protected int height44_;

	protected int frameAmplitude44_;

	protected string text44_;

	protected int alpha44_;

	protected MyBalloon balloon44_;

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

	protected bool isVisible17_;

	protected int rotRate17_;

	protected int dx17_;

	protected int dy17_;

	protected int width17_;

	protected int height17_;

	protected int frameAmplitude17_;

	protected string text17_;

	protected int alpha17_;

	protected List<KeyFrame> listKeyFrames37_;

	protected bool isVisible37_;

	protected int rotRate37_;

	protected int dx37_;

	protected int dy37_;

	protected int width37_;

	protected int height37_;

	protected int frameAmplitude37_;

	protected string text37_;

	protected int alpha37_;

	protected MyBalloon balloon37_;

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

	protected int imageId11_;

	protected int citizenHeadImgId_;

	protected int citizenBodyImgId_;

	protected int citizenArmImgId_;

	protected int citizenNumber_;

	protected int condPopular_;

	protected bool isEventForm_;

	protected int citizenSebId_;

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

	protected virtual bool IsVisibleImagePattern24(int chipX, int chipY, int maxChipX, int maxChipY)
	{
		return false;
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
