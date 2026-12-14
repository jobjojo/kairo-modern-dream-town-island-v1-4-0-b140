using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormBuildingDetailList : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		p4 = 3,
		MAX_ID = 4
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

	protected bool isVisible108_;

	protected int rotRate108_;

	protected int dx108_;

	protected int dy108_;

	protected int width108_;

	protected int height108_;

	protected int frameAmplitude108_;

	protected int alpha108_;

	protected int u108_;

	protected int v108_;

	protected int swidth108_;

	protected int sheight108_;

	protected int imageId108_;

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId4_;

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected int alpha5_;

	protected List<KeyFrame> listKeyFrames93_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected string text93_;

	protected int alpha93_;

	protected MyTextLayout[] textLayout93_;

	protected string[] oldTextLayoutText93_;

	private bool isDrawed93_;

	protected bool isVisible101_;

	protected int rotRate101_;

	protected int dx101_;

	protected int dy101_;

	protected int width101_;

	protected int height101_;

	protected int frameAmplitude101_;

	protected string text101_;

	protected int alpha101_;

	protected MyTextLayout[] textLayout101_;

	protected string[] oldTextLayoutText101_;

	private bool isDrawed101_;

	protected List<KeyFrame> listKeyFrames103_;

	protected bool isVisible103_;

	protected int rotRate103_;

	protected int dx103_;

	protected int dy103_;

	protected int width103_;

	protected int height103_;

	protected int frameAmplitude103_;

	protected int alpha103_;

	protected List<KeyFrame> listKeyFrames105_;

	protected bool isVisible105_;

	protected int rotRate105_;

	protected int dx105_;

	protected int dy105_;

	protected int width105_;

	protected int height105_;

	protected int frameAmplitude105_;

	protected string text105_;

	protected int alpha105_;

	protected List<KeyFrame> listKeyFrames107_;

	protected bool isVisible107_;

	protected int rotRate107_;

	protected int dx107_;

	protected int dy107_;

	protected int width107_;

	protected int height107_;

	protected int frameAmplitude107_;

	protected int scale107_;

	protected int alpha107_;

	protected int frame107_;

	protected int imageId107_;

	protected int loopNum107_;

	protected int[] randImageIds107_;

	public int flipMode107_;

	protected int sebId107_;

	protected bool isVisible110_;

	protected int rotRate110_;

	protected int dx110_;

	protected int dy110_;

	protected int width110_;

	protected int height110_;

	protected int frameAmplitude110_;

	protected int scale110_;

	protected int alpha110_;

	protected int frame110_;

	protected int imageId110_;

	protected int loopNum110_;

	protected int[] randImageIds110_;

	public int flipMode110_;

	protected int sebId110_;

	protected List<KeyFrame> listKeyFrames113_;

	protected bool isVisible113_;

	protected int rotRate113_;

	protected int dx113_;

	protected int dy113_;

	protected int width113_;

	protected int height113_;

	protected int frameAmplitude113_;

	protected int alpha113_;

	protected List<KeyFrame> listKeyFrames115_;

	protected bool isVisible115_;

	protected int rotRate115_;

	protected int dx115_;

	protected int dy115_;

	protected int width115_;

	protected int height115_;

	protected int frameAmplitude115_;

	protected string text115_;

	protected int alpha115_;

	protected List<KeyFrame> listKeyFrames117_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected string text117_;

	protected int alpha117_;

	protected List<KeyFrame> listKeyFrames92_;

	protected bool isVisible92_;

	protected int rotRate92_;

	protected int dx92_;

	protected int dy92_;

	protected int width92_;

	protected int height92_;

	protected int frameAmplitude92_;

	protected string text92_;

	protected int alpha92_;

	protected MyTextLayout textLayout92_;

	protected string oldTextLayoutText92_;

	private bool isDrawed92_;

	protected List<KeyFrame> listKeyFrames102_;

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected string text102_;

	protected int alpha102_;

	protected MyTextLayout textLayout102_;

	protected string oldTextLayoutText102_;

	private bool isDrawed102_;

	protected List<KeyFrame> listKeyFrames104_;

	protected bool isVisible104_;

	protected int rotRate104_;

	protected int dx104_;

	protected int dy104_;

	protected int width104_;

	protected int height104_;

	protected int frameAmplitude104_;

	protected string text104_;

	protected int alpha104_;

	protected MyTextLayout textLayout104_;

	protected string oldTextLayoutText104_;

	private bool isDrawed104_;

	protected List<KeyFrame> listKeyFrames106_;

	protected bool isVisible106_;

	protected int rotRate106_;

	protected int dx106_;

	protected int dy106_;

	protected int width106_;

	protected int height106_;

	protected int frameAmplitude106_;

	protected string text106_;

	protected int alpha106_;

	protected MyTextLayout textLayout106_;

	protected string oldTextLayoutText106_;

	private bool isDrawed106_;

	protected List<KeyFrame> listKeyFrames111_;

	protected bool isVisible111_;

	protected int rotRate111_;

	protected int dx111_;

	protected int dy111_;

	protected int width111_;

	protected int height111_;

	protected int frameAmplitude111_;

	protected string text111_;

	protected int alpha111_;

	protected MyTextLayout textLayout111_;

	protected string oldTextLayoutText111_;

	private bool isDrawed111_;

	protected List<KeyFrame> listKeyFrames114_;

	protected bool isVisible114_;

	protected int rotRate114_;

	protected int dx114_;

	protected int dy114_;

	protected int width114_;

	protected int height114_;

	protected int frameAmplitude114_;

	protected string text114_;

	protected int alpha114_;

	protected MyTextLayout textLayout114_;

	protected string oldTextLayoutText114_;

	private bool isDrawed114_;

	protected List<KeyFrame> listKeyFrames116_;

	protected bool isVisible116_;

	protected int rotRate116_;

	protected int dx116_;

	protected int dy116_;

	protected int width116_;

	protected int height116_;

	protected int frameAmplitude116_;

	protected string text116_;

	protected int alpha116_;

	protected MyTextLayout textLayout116_;

	protected string oldTextLayoutText116_;

	private bool isDrawed116_;

	protected string[] buildingNameList_;

	protected int[] buildingPosXList_;

	protected int[] buildingPosYList_;

	protected int[] buildingPopularList_;

	protected int[] buildingVisitPriceList_;

	protected bool[] viewCitizenHeadList_;

	protected int[] citizenHeadImgIdList_;

	protected bool[] isPossibleRebuildingList_;

	protected string buildingBaseName_;

	protected int[] comfortableLivingList_;

	protected int[] preCitizenNumList_;

	protected int[] landPriceList_;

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
