using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormBuildingTargetComplete : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		normal = 0,
		souvenir = 1,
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

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected int alpha6_;

	protected int u6_;

	protected int v6_;

	protected int swidth6_;

	protected int sheight6_;

	protected int imageId6_;

	protected bool isVisible14_;

	protected int rotRate14_;

	protected int dx14_;

	protected int dy14_;

	protected int width14_;

	protected int height14_;

	protected int frameAmplitude14_;

	protected int alpha14_;

	protected List<KeyFrame> listKeyFrames7_;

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

	protected List<KeyFrame> listKeyFrames29_;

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

	protected List<KeyFrame> listKeyFrames34_;

	protected bool isVisible34_;

	protected int rotRate34_;

	protected int dx34_;

	protected int dy34_;

	protected int width34_;

	protected int height34_;

	protected int frameAmplitude34_;

	protected int alpha34_;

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

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected int scale26_;

	protected int alpha26_;

	protected int frame26_;

	protected int imageId26_;

	protected int loopNum26_;

	protected int[] randImageIds26_;

	public int flipMode26_;

	protected int sebId26_;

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

	protected bool isVisible31_;

	protected int rotRate31_;

	protected int dx31_;

	protected int dy31_;

	protected int width31_;

	protected int height31_;

	protected int frameAmplitude31_;

	protected int alpha31_;

	protected int u31_;

	protected int v31_;

	protected int swidth31_;

	protected int sheight31_;

	protected int imageId31_;

	protected bool isVisible32_;

	protected int rotRate32_;

	protected int dx32_;

	protected int dy32_;

	protected int width32_;

	protected int height32_;

	protected int frameAmplitude32_;

	protected string text32_;

	protected int alpha32_;

	protected MyTextLayout textLayout32_;

	protected string oldTextLayoutText32_;

	private bool isDrawed32_;

	protected List<KeyFrame> listKeyFrames11_;

	protected bool isVisible11_;

	protected int rotRate11_;

	protected int dx11_;

	protected int dy11_;

	protected int width11_;

	protected int height11_;

	protected int frameAmplitude11_;

	protected string text11_;

	protected int alpha11_;

	protected bool isVisible12_;

	protected int rotRate12_;

	protected int dx12_;

	protected int dy12_;

	protected int width12_;

	protected int height12_;

	protected int frameAmplitude12_;

	protected int scale12_;

	protected int alpha12_;

	protected int frame12_;

	protected int imageId12_;

	protected int loopNum12_;

	protected int[] randImageIds12_;

	public int flipMode12_;

	protected int sebId12_;

	protected bool isVisible8_;

	protected int rotRate8_;

	protected int dx8_;

	protected int dy8_;

	protected int width8_;

	protected int height8_;

	protected int frameAmplitude8_;

	protected int scale8_;

	protected int alpha8_;

	protected int frame8_;

	protected int imageId8_;

	protected int loopNum8_;

	protected int[] randImageIds8_;

	public int flipMode8_;

	protected int sebId8_;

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

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected int alpha10_;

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

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected string text5_;

	protected int alpha5_;

	protected MyTextLayout textLayout5_;

	protected string oldTextLayoutText5_;

	protected long labelStartTime5_;

	private bool isDrawed5_;

	protected string targetName_;

	protected string targetResultName_;

	protected int modelSebId_;

	protected int modelImgId_;

	protected int targetIconFrame_;

	protected float buildingScale_;

	protected string productName_;

	protected int productSebId_;

	protected int productImgId_;

	protected bool viewProductVehicle_;

	protected bool viewProductPet_;

	protected bool viewProductItem_;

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
		return TimeLineEventId.normal;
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
