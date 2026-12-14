using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormAchievement : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		completed = 0,
		p1 = 1,
		p2 = 2,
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

	protected bool isVisible22_;

	protected int rotRate22_;

	protected int dx22_;

	protected int dy22_;

	protected int width22_;

	protected int height22_;

	protected int frameAmplitude22_;

	protected int alpha22_;

	protected int u22_;

	protected int v22_;

	protected int swidth22_;

	protected int sheight22_;

	protected int imageId22_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected string text23_;

	protected int alpha23_;

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected int alpha4_;

	protected int u4_;

	protected int v4_;

	protected int swidth4_;

	protected int sheight4_;

	protected int imageId4_;

	protected bool isVisible12_;

	protected int rotRate12_;

	protected int dx12_;

	protected int dy12_;

	protected int width12_;

	protected int height12_;

	protected int frameAmplitude12_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId12_;

	protected bool isVisible29_;

	protected int rotRate29_;

	protected int dx29_;

	protected int dy29_;

	protected int width29_;

	protected int height29_;

	protected int frameAmplitude29_;

	protected int alpha29_;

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

	protected bool isVisible16_;

	protected int rotRate16_;

	protected int dx16_;

	protected int dy16_;

	protected int width16_;

	protected int height16_;

	protected int frameAmplitude16_;

	protected string text16_;

	protected int alpha16_;

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected string text24_;

	protected int alpha24_;

	protected MyTextLayout textLayout24_;

	protected string oldTextLayoutText24_;

	private bool isDrawed24_;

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

	protected int scale11_;

	protected int alpha11_;

	protected int frame11_;

	protected int imageId11_;

	protected int loopNum11_;

	protected int[] randImageIds11_;

	public int flipMode11_;

	protected int sebId11_;

	protected bool isVisible14_;

	protected int rotRate14_;

	protected int dx14_;

	protected int dy14_;

	protected int width14_;

	protected int height14_;

	protected int frameAmplitude14_;

	protected int scale14_;

	protected int alpha14_;

	protected int frame14_;

	protected int imageId14_;

	protected int loopNum14_;

	protected int[] randImageIds14_;

	public int flipMode14_;

	protected int sebId14_;

	protected bool isVisible18_;

	protected int rotRate18_;

	protected int dx18_;

	protected int dy18_;

	protected int width18_;

	protected int height18_;

	protected int frameAmplitude18_;

	protected int scale18_;

	protected int alpha18_;

	protected int frame18_;

	protected int imageId18_;

	protected int loopNum18_;

	protected int[] randImageIds18_;

	public int flipMode18_;

	protected int sebId18_;

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected int alpha26_;

	protected bool isVisible25_;

	protected int rotRate25_;

	protected int dx25_;

	protected int dy25_;

	protected int width25_;

	protected int height25_;

	protected int frameAmplitude25_;

	protected int scale25_;

	protected int alpha25_;

	protected int frame25_;

	protected int imageId25_;

	protected int loopNum25_;

	protected int[] randImageIds25_;

	public int flipMode25_;

	protected int sebId25_;

	protected bool isVisible21_;

	protected int rotRate21_;

	protected int dx21_;

	protected int dy21_;

	protected int width21_;

	protected int height21_;

	protected int frameAmplitude21_;

	protected string text21_;

	protected int alpha21_;

	protected MyBalloon balloon21_;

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

	protected List<KeyFrame> listKeyFrames40_;

	protected bool isVisible40_;

	protected int rotRate40_;

	protected int dx40_;

	protected int dy40_;

	protected int width40_;

	protected int height40_;

	protected int frameAmplitude40_;

	protected List<Particle> listParticles40_;

	protected int counter40_;

	private int particleNum40_;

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

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected int scale42_;

	protected int alpha42_;

	protected int frame42_;

	protected int imageId42_;

	protected int loopNum42_;

	protected int[] randImageIds42_;

	public int flipMode42_;

	protected int sebId42_;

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

	protected List<KeyFrame> listKeyFrames30_;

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

	protected List<KeyFrame> listKeyFrames31_;

	protected bool isVisible31_;

	protected int rotRate31_;

	protected int dx31_;

	protected int dy31_;

	protected int width31_;

	protected int height31_;

	protected int frameAmplitude31_;

	protected string text31_;

	protected int alpha31_;

	protected MyTextLayout textLayout31_;

	protected string oldTextLayoutText31_;

	private bool isDrawed31_;

	protected List<KeyFrame> listKeyFrames32_;

	protected bool isVisible32_;

	protected int rotRate32_;

	protected int dx32_;

	protected int dy32_;

	protected int width32_;

	protected int height32_;

	protected int frameAmplitude32_;

	protected int scale32_;

	protected int alpha32_;

	protected int frame32_;

	protected int imageId32_;

	protected int loopNum32_;

	protected int[] randImageIds32_;

	public int flipMode32_;

	protected int sebId32_;

	protected List<KeyFrame> listKeyFrames33_;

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

	public const int REST_SELECTED_ID = 1000;

	protected string[] achievementNameList_;

	protected int[] achievementRateList_;

	protected int[] trophyFrameList_;

	protected string achievementIntro_;

	protected bool[] isAchievementCompleteList_;

	protected bool isAllAchievementComplete_;

	protected bool viewRest_;

	protected int restNum_;

	protected int restAllNum_;

	protected string[] restTagList_;

	protected string[] restNameList_;

	protected int[] chipSebIdList_;

	protected int[] chipImgIdList_;

	protected bool[] viewChipList_;

	protected float[] chipScaleList_;

	protected int[] citizenBodyImgIdList_;

	protected int[] citizenArmImgIdList_;

	protected int[] citizenHeadImgIdList_;

	protected bool viewChip_;

	protected bool viewCitizen_;

	protected bool[] viewGaugeList_;

	protected float[] gaugeList_;

	protected int[] gaugeImgIdList_;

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

	private void DrawEmitter0(Graphics g, int x, int y, Particle particle)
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
		return TimeLineEventId.completed;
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
