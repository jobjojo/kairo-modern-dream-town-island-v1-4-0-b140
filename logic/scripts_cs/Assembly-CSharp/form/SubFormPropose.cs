using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormPropose : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		p4 = 3,
		judge_s = 4,
		judge_e = 5,
		success_s = 6,
		success_e = 7,
		failed_s = 8,
		failed_e = 9,
		sns_jdg_s = 10,
		sns_jdg_e = 11,
		sns_failed_s = 12,
		sns_failed_e = 13,
		sns_success_s = 14,
		sns_success_e = 15,
		success_jingle = 16,
		failed_jingle = 17,
		retry = 18,
		sns_retry = 19,
		MAX_ID = 20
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

	protected bool isVisible44_;

	protected int rotRate44_;

	protected int dx44_;

	protected int dy44_;

	protected int width44_;

	protected int height44_;

	protected int frameAmplitude44_;

	protected int alpha44_;

	protected int u44_;

	protected int v44_;

	protected int swidth44_;

	protected int sheight44_;

	private float patternAutoMovePlusX44_;

	private float patternAutoMovePlusY44_;

	protected int imageId44_;

	protected bool isVisible55_;

	protected int rotRate55_;

	protected int dx55_;

	protected int dy55_;

	protected int width55_;

	protected int height55_;

	protected int frameAmplitude55_;

	protected SubFormMainTopBarSub subFormMainTopBar_;

	protected int alpha55_;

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

	protected bool isVisible12_;

	protected int rotRate12_;

	protected int dx12_;

	protected int dy12_;

	protected int width12_;

	protected int height12_;

	protected int frameAmplitude12_;

	protected int alpha12_;

	protected int u12_;

	protected int v12_;

	protected int swidth12_;

	protected int sheight12_;

	protected int imageId12_;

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

	protected List<KeyFrame> listKeyFrames6_;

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

	protected List<KeyFrame> listKeyFrames10_;

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected string text10_;

	protected int alpha10_;

	protected MyBalloon balloon10_;

	protected List<KeyFrame> listKeyFrames42_;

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

	protected bool isVisible38_;

	protected int rotRate38_;

	protected int dx38_;

	protected int dy38_;

	protected int width38_;

	protected int height38_;

	protected int frameAmplitude38_;

	protected int alpha38_;

	protected List<KeyFrame> listKeyFrames5_;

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

	protected List<KeyFrame> listKeyFrames39_;

	protected bool isVisible39_;

	protected int rotRate39_;

	protected int dx39_;

	protected int dy39_;

	protected int width39_;

	protected int height39_;

	protected int frameAmplitude39_;

	protected int scale39_;

	protected int alpha39_;

	protected int frame39_;

	protected int imageId39_;

	protected int loopNum39_;

	protected int[] randImageIds39_;

	public int flipMode39_;

	protected int sebId39_;

	protected List<KeyFrame> listKeyFrames40_;

	protected bool isVisible40_;

	protected int rotRate40_;

	protected int dx40_;

	protected int dy40_;

	protected int width40_;

	protected int height40_;

	protected int frameAmplitude40_;

	protected int scale40_;

	protected int alpha40_;

	protected int frame40_;

	protected int imageId40_;

	protected int loopNum40_;

	protected int[] randImageIds40_;

	public int flipMode40_;

	protected int sebId40_;

	protected List<KeyFrame> listKeyFrames43_;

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

	protected List<KeyFrame> listKeyFrames9_;

	protected bool isVisible9_;

	protected int rotRate9_;

	protected int dx9_;

	protected int dy9_;

	protected int width9_;

	protected int height9_;

	protected int frameAmplitude9_;

	protected string text9_;

	protected int alpha9_;

	protected MyBalloon balloon9_;

	protected List<KeyFrame> listKeyFrames54_;

	protected bool isVisible54_;

	protected int rotRate54_;

	protected int dx54_;

	protected int dy54_;

	protected int width54_;

	protected int height54_;

	protected int frameAmplitude54_;

	protected string text54_;

	protected int alpha54_;

	protected MyBalloon balloon54_;

	protected List<KeyFrame> listKeyFrames14_;

	protected bool isVisible14_;

	protected int rotRate14_;

	protected int dx14_;

	protected int dy14_;

	protected int width14_;

	protected int height14_;

	protected int frameAmplitude14_;

	protected int alpha14_;

	protected bool isVisible37_;

	protected int rotRate37_;

	protected int dx37_;

	protected int dy37_;

	protected int width37_;

	protected int height37_;

	protected int frameAmplitude37_;

	protected int alpha37_;

	protected int u37_;

	protected int v37_;

	protected int swidth37_;

	protected int sheight37_;

	protected int imageId37_;

	protected bool isVisible35_;

	protected int rotRate35_;

	protected int dx35_;

	protected int dy35_;

	protected int width35_;

	protected int height35_;

	protected int frameAmplitude35_;

	protected int alpha35_;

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

	protected List<KeyFrame> listKeyFrames34_;

	protected bool isVisible34_;

	protected int rotRate34_;

	protected int dx34_;

	protected int dy34_;

	protected int width34_;

	protected int height34_;

	protected int frameAmplitude34_;

	protected int scale34_;

	protected int alpha34_;

	protected int frame34_;

	protected int imageId34_;

	protected int loopNum34_;

	protected int[] randImageIds34_;

	public int flipMode34_;

	protected int sebId34_;

	protected bool isVisible45_;

	protected int rotRate45_;

	protected int dx45_;

	protected int dy45_;

	protected int width45_;

	protected int height45_;

	protected int frameAmplitude45_;

	protected int scale45_;

	protected int alpha45_;

	protected int frame45_;

	protected int imageId45_;

	protected int loopNum45_;

	protected int[] randImageIds45_;

	public int flipMode45_;

	protected int sebId45_;

	protected List<KeyFrame> listKeyFrames16_;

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

	protected MyBalloon balloon17_;

	protected List<KeyFrame> listKeyFrames18_;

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

	protected bool isVisible19_;

	protected int rotRate19_;

	protected int dx19_;

	protected int dy19_;

	protected int width19_;

	protected int height19_;

	protected int frameAmplitude19_;

	protected string text19_;

	protected int alpha19_;

	protected MyBalloon balloon19_;

	protected List<KeyFrame> listKeyFrames20_;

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

	protected List<KeyFrame> listKeyFrames23_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected int scale23_;

	protected int alpha23_;

	protected int frame23_;

	protected int imageId23_;

	protected int loopNum23_;

	protected int[] randImageIds23_;

	public int flipMode23_;

	protected int sebId23_;

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected string text24_;

	protected int alpha24_;

	protected MyBalloon balloon24_;

	protected List<KeyFrame> listKeyFrames25_;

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

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected string text26_;

	protected int alpha26_;

	protected MyBalloon balloon26_;

	protected List<KeyFrame> listKeyFrames27_;

	protected bool isVisible27_;

	protected int rotRate27_;

	protected int dx27_;

	protected int dy27_;

	protected int width27_;

	protected int height27_;

	protected int frameAmplitude27_;

	protected int scale27_;

	protected int alpha27_;

	protected int frame27_;

	protected int imageId27_;

	protected int loopNum27_;

	protected int[] randImageIds27_;

	public int flipMode27_;

	protected int sebId27_;

	protected bool isVisible28_;

	protected int rotRate28_;

	protected int dx28_;

	protected int dy28_;

	protected int width28_;

	protected int height28_;

	protected int frameAmplitude28_;

	protected string text28_;

	protected int alpha28_;

	protected MyBalloon balloon28_;

	protected List<KeyFrame> listKeyFrames29_;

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

	protected bool isVisible30_;

	protected int rotRate30_;

	protected int dx30_;

	protected int dy30_;

	protected int width30_;

	protected int height30_;

	protected int frameAmplitude30_;

	protected string text30_;

	protected int alpha30_;

	protected MyBalloon balloon30_;

	protected List<KeyFrame> listKeyFrames52_;

	protected bool isVisible52_;

	protected int rotRate52_;

	protected int dx52_;

	protected int dy52_;

	protected int width52_;

	protected int height52_;

	protected int frameAmplitude52_;

	protected string text52_;

	protected int alpha52_;

	protected MyTextLayout textLayout52_;

	protected string oldTextLayoutText52_;

	private bool isDrawed52_;

	protected int[] citizenHeadImgIdList_;

	protected int[] citizenBodyImgIdList_;

	protected int[] citizenArmImgIdList_;

	protected int proposeSceneImgId_;

	protected string[] citizenName_;

	protected string fukidashi_;

	protected string answerFukidashi_;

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

	protected virtual bool IsVisibleImagePattern44(int chipX, int chipY, int maxChipX, int maxChipY)
	{
		return false;
	}

	protected virtual void OnInitModuleSubFormMainTopBar(SubFormMainTopBarSub module)
	{
	}

	protected virtual void OnTimeLineEventSubFormMainTopBar(SubFormMainTopBar.TimeLineEventId eventId)
	{
	}

	protected virtual SubFormMainTopBarSub MakeSubFormSubFormMainTopBar()
	{
		return null;
	}

	protected virtual void OnDrawHuman(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawHuman(OnDrawData arg)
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
