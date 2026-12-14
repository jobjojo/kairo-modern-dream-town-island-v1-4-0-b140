using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormBuildingRankUp : SubFormEx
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

	protected bool isVisible7_;

	protected int rotRate7_;

	protected int dx7_;

	protected int dy7_;

	protected int width7_;

	protected int height7_;

	protected int frameAmplitude7_;

	protected int alpha7_;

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

	protected bool isVisible13_;

	protected int rotRate13_;

	protected int dx13_;

	protected int dy13_;

	protected int width13_;

	protected int height13_;

	protected int frameAmplitude13_;

	protected int alpha13_;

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

	protected bool isVisible21_;

	protected int rotRate21_;

	protected int dx21_;

	protected int dy21_;

	protected int width21_;

	protected int height21_;

	protected int frameAmplitude21_;

	protected int scale21_;

	protected int alpha21_;

	protected int frame21_;

	protected int imageId21_;

	protected int loopNum21_;

	protected int[] randImageIds21_;

	public int flipMode21_;

	protected int sebId21_;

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

	protected List<KeyFrame> listKeyFrames35_;

	protected bool isVisible35_;

	protected int rotRate35_;

	protected int dx35_;

	protected int dy35_;

	protected int width35_;

	protected int height35_;

	protected int frameAmplitude35_;

	protected int scale35_;

	protected int alpha35_;

	protected int frame35_;

	protected int imageId35_;

	protected int loopNum35_;

	protected int[] randImageIds35_;

	public int flipMode35_;

	protected int sebId35_;

	protected List<KeyFrame> listKeyFrames8_;

	protected bool isVisible8_;

	protected int rotRate8_;

	protected int dx8_;

	protected int dy8_;

	protected int width8_;

	protected int height8_;

	protected int frameAmplitude8_;

	protected List<Particle> listParticles8_;

	protected int counter8_;

	private int particleNum8_;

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

	protected List<KeyFrame> listKeyFrames25_;

	protected bool isVisible25_;

	protected int rotRate25_;

	protected int dx25_;

	protected int dy25_;

	protected int width25_;

	protected int height25_;

	protected int frameAmplitude25_;

	protected int alpha25_;

	protected int u25_;

	protected int v25_;

	protected int swidth25_;

	protected int sheight25_;

	protected int imageId25_;

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected string text4_;

	protected int alpha4_;

	protected MyTextLayout textLayout4_;

	protected string oldTextLayoutText4_;

	private bool isDrawed4_;

	protected List<KeyFrame> listKeyFrames37_;

	protected bool isVisible37_;

	protected int rotRate37_;

	protected int dx37_;

	protected int dy37_;

	protected int width37_;

	protected int height37_;

	protected int frameAmplitude37_;

	protected int scale37_;

	protected int alpha37_;

	protected int frame37_;

	protected int imageId37_;

	protected int loopNum37_;

	protected int[] randImageIds37_;

	public int flipMode37_;

	protected int sebId37_;

	protected List<KeyFrame> listKeyFrames27_;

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

	protected MyTextLayout textLayout26_;

	protected string oldTextLayoutText26_;

	private bool isDrawed26_;

	protected string buildingRankName_;

	protected string buildingName_;

	protected int prevRankFrame_;

	protected int nextRankFrame_;

	protected float buildingScale_;

	protected int buildingSebId_;

	protected int buildingImgId_;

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

	protected virtual void OnDrawBackGround(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawBackGround(OnDrawData arg)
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
