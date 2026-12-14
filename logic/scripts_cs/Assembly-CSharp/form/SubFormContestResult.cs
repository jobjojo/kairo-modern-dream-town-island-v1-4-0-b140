using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormContestResult : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		win = 0,
		lose = 1,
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

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected int alpha4_;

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

	protected List<KeyFrame> listKeyFrames20_;

	protected bool isVisible20_;

	protected int rotRate20_;

	protected int dx20_;

	protected int dy20_;

	protected int width20_;

	protected int height20_;

	protected int frameAmplitude20_;

	protected int alpha20_;

	protected List<KeyFrame> listKeyFrames19_;

	protected bool isVisible19_;

	protected int rotRate19_;

	protected int dx19_;

	protected int dy19_;

	protected int width19_;

	protected int height19_;

	protected int frameAmplitude19_;

	protected int alpha19_;

	protected int u19_;

	protected int v19_;

	protected int swidth19_;

	protected int sheight19_;

	protected int imageId19_;

	protected List<KeyFrame> listKeyFrames10_;

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected int scale10_;

	protected int alpha10_;

	protected int frame10_;

	protected int imageId10_;

	protected int loopNum10_;

	protected int[] randImageIds10_;

	public int flipMode10_;

	protected int sebId10_;

	protected bool isVisible25_;

	protected int rotRate25_;

	protected int dx25_;

	protected int dy25_;

	protected int width25_;

	protected int height25_;

	protected int frameAmplitude25_;

	protected string text25_;

	protected int alpha25_;

	protected MyBalloon balloon25_;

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

	protected List<KeyFrame> listKeyFrames14_;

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

	protected List<KeyFrame> listKeyFrames15_;

	protected bool isVisible15_;

	protected int rotRate15_;

	protected int dx15_;

	protected int dy15_;

	protected int width15_;

	protected int height15_;

	protected int frameAmplitude15_;

	protected int scale15_;

	protected int alpha15_;

	protected int frame15_;

	protected int imageId15_;

	protected int loopNum15_;

	protected int[] randImageIds15_;

	public int flipMode15_;

	protected int sebId15_;

	protected List<KeyFrame> listKeyFrames23_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected List<Particle> listParticles23_;

	protected int counter23_;

	private int particleNum23_;

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected int scale24_;

	protected int alpha24_;

	protected int frame24_;

	protected int imageId24_;

	protected int loopNum24_;

	protected int[] randImageIds24_;

	public int flipMode24_;

	protected int sebId24_;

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

	protected List<KeyFrame> listKeyFrames22_;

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

	protected bool isVisible13_;

	protected int rotRate13_;

	protected int dx13_;

	protected int dy13_;

	protected int width13_;

	protected int height13_;

	protected int frameAmplitude13_;

	protected string text13_;

	protected int alpha13_;

	protected MyTextLayout textLayout13_;

	protected string oldTextLayoutText13_;

	private bool isDrawed13_;

	protected List<KeyFrame> listKeyFrames72_;

	protected bool isVisible72_;

	protected int rotRate72_;

	protected int dx72_;

	protected int dy72_;

	protected int width72_;

	protected int height72_;

	protected int frameAmplitude72_;

	protected int alpha72_;

	protected int u72_;

	protected int v72_;

	protected int swidth72_;

	protected int sheight72_;

	protected int imageId72_;

	protected bool isVisible65_;

	protected int rotRate65_;

	protected int dx65_;

	protected int dy65_;

	protected int width65_;

	protected int height65_;

	protected int frameAmplitude65_;

	protected int alpha65_;

	protected bool isVisible53_;

	protected int rotRate53_;

	protected int dx53_;

	protected int dy53_;

	protected int width53_;

	protected int height53_;

	protected int frameAmplitude53_;

	protected int alpha53_;

	protected int u53_;

	protected int v53_;

	protected int swidth53_;

	protected int sheight53_;

	protected int imageId53_;

	protected bool isVisible54_;

	protected int rotRate54_;

	protected int dx54_;

	protected int dy54_;

	protected int width54_;

	protected int height54_;

	protected int frameAmplitude54_;

	protected int scale54_;

	protected int alpha54_;

	protected int frame54_;

	protected int imageId54_;

	protected int loopNum54_;

	protected int[] randImageIds54_;

	public int flipMode54_;

	protected int sebId54_;

	protected List<KeyFrame> listKeyFrames26_;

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

	protected bool isVisible21_;

	protected int rotRate21_;

	protected int dx21_;

	protected int dy21_;

	protected int width21_;

	protected int height21_;

	protected int frameAmplitude21_;

	protected int alpha21_;

	protected int u21_;

	protected int v21_;

	protected int swidth21_;

	protected int sheight21_;

	protected int imageId21_;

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

	public const int PARAM_LENGTH = 2;

	protected int citizenHeadImgId_;

	protected int citizenBodyImgId_;

	protected int citizenArmImgId_;

	protected string contestName_;

	protected int trophyFrame_;

	protected int citizenSebId_;

	protected int contestRankFrame_;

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
		return TimeLineEventId.win;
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
