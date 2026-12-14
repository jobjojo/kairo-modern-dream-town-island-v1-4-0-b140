using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormItemBuildingList : SubFormEx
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

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected string text6_;

	protected int alpha6_;

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected string text10_;

	protected int alpha10_;

	protected bool isVisible15_;

	protected int rotRate15_;

	protected int dx15_;

	protected int dy15_;

	protected int width15_;

	protected int height15_;

	protected int frameAmplitude15_;

	protected int alpha15_;

	protected int u15_;

	protected int v15_;

	protected int swidth15_;

	protected int sheight15_;

	protected int imageId15_;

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

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected int alpha24_;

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

	protected bool isVisible9_;

	protected int rotRate9_;

	protected int dx9_;

	protected int dy9_;

	protected int width9_;

	protected int height9_;

	protected int frameAmplitude9_;

	protected string text9_;

	protected int alpha9_;

	protected MyTextLayout[] textLayout9_;

	protected string[] oldTextLayoutText9_;

	private bool isDrawed9_;

	protected bool isVisible11_;

	protected int rotRate11_;

	protected int dx11_;

	protected int dy11_;

	protected int width11_;

	protected int height11_;

	protected int frameAmplitude11_;

	protected string text11_;

	protected int alpha11_;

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

	protected bool isVisible34_;

	protected int rotRate34_;

	protected int dx34_;

	protected int dy34_;

	protected int width34_;

	protected int height34_;

	protected int frameAmplitude34_;

	protected string text34_;

	protected int alpha34_;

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

	protected bool isVisible31_;

	protected int rotRate31_;

	protected int dx31_;

	protected int dy31_;

	protected int width31_;

	protected int height31_;

	protected int frameAmplitude31_;

	protected int scale31_;

	protected int alpha31_;

	protected int frame31_;

	protected int imageId31_;

	protected int loopNum31_;

	protected int[] randImageIds31_;

	public int flipMode31_;

	protected int sebId31_;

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

	protected bool isVisible36_;

	protected int rotRate36_;

	protected int dx36_;

	protected int dy36_;

	protected int width36_;

	protected int height36_;

	protected int frameAmplitude36_;

	protected int scale36_;

	protected int alpha36_;

	protected int frame36_;

	protected int imageId36_;

	protected int loopNum36_;

	protected int[] randImageIds36_;

	public int flipMode36_;

	protected int sebId36_;

	protected bool isVisible16_;

	protected int rotRate16_;

	protected int dx16_;

	protected int dy16_;

	protected int width16_;

	protected int height16_;

	protected int frameAmplitude16_;

	protected int alpha16_;

	protected bool isVisible8_;

	protected int rotRate8_;

	protected int dx8_;

	protected int dy8_;

	protected int width8_;

	protected int height8_;

	protected int frameAmplitude8_;

	protected string text8_;

	protected int alpha8_;

	protected bool isVisible17_;

	protected int rotRate17_;

	protected int dx17_;

	protected int dy17_;

	protected int width17_;

	protected int height17_;

	protected int frameAmplitude17_;

	protected int alpha17_;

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

	protected bool isVisible19_;

	protected int rotRate19_;

	protected int dx19_;

	protected int dy19_;

	protected int width19_;

	protected int height19_;

	protected int frameAmplitude19_;

	protected string text19_;

	protected int alpha19_;

	protected MyTextLayout textLayout19_;

	protected string oldTextLayoutText19_;

	private bool isDrawed19_;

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

	protected bool isListZero_;

	protected string[] buildingNameList_;

	protected string[] buildingValueList_;

	protected string itemTypeName_;

	protected string itemName_;

	protected int itemHaveNum_;

	protected bool[] isGrayOut_;

	protected int itemIconFrame_;

	protected bool viewCoin_;

	protected bool[] viewTargetRewardList1_;

	protected bool[] viewTargetRewardList2_;

	protected bool[] viewTargetRewardList3_;

	protected bool[] viewTargetRewardList4_;

	protected int[] targetRewardFrameList1_;

	protected int[] targetRewardFrameList2_;

	protected int[] targetRewardFrameList3_;

	protected int[] targetRewardFrameList4_;

	protected bool[] isLevelLockList_;

	protected bool[] viewBuildingRankList_;

	protected int[] buildingRankFrameList_;

	protected int[] buildingLevelList_;

	protected bool[] viewLevelList_;

	protected bool[] viewTargetRewardList5_;

	protected int[] targetRewardFrameList5_;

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
