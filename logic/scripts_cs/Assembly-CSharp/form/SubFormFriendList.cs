using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormFriendList : SubFormEx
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

	protected bool isVisible14_;

	protected int rotRate14_;

	protected int dx14_;

	protected int dy14_;

	protected int width14_;

	protected int height14_;

	protected int frameAmplitude14_;

	protected string text14_;

	protected int alpha14_;

	protected MyTextLayout textLayout14_;

	protected string oldTextLayoutText14_;

	private bool isDrawed14_;

	protected bool isVisible53_;

	protected int rotRate53_;

	protected int dx53_;

	protected int dy53_;

	protected int width53_;

	protected int height53_;

	protected int frameAmplitude53_;

	protected string text53_;

	protected int alpha53_;

	protected MyTextLayout textLayout53_;

	protected string oldTextLayoutText53_;

	private bool isDrawed53_;

	protected bool isVisible51_;

	protected int rotRate51_;

	protected int dx51_;

	protected int dy51_;

	protected int width51_;

	protected int height51_;

	protected int frameAmplitude51_;

	protected int scale51_;

	protected int alpha51_;

	protected int frame51_;

	protected int imageId51_;

	protected int loopNum51_;

	protected int[] randImageIds51_;

	public int flipMode51_;

	protected int sebId51_;

	protected bool isVisible41_;

	protected int rotRate41_;

	protected int dx41_;

	protected int dy41_;

	protected int width41_;

	protected int height41_;

	protected int frameAmplitude41_;

	protected string text41_;

	protected int alpha41_;

	protected MyTextLayout textLayout41_;

	protected string oldTextLayoutText41_;

	private bool isDrawed41_;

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

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected int alpha10_;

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

	protected bool isVisible46_;

	protected int rotRate46_;

	protected int dx46_;

	protected int dy46_;

	protected int width46_;

	protected int height46_;

	protected int frameAmplitude46_;

	protected int alpha46_;

	protected bool isVisible47_;

	protected int rotRate47_;

	protected int dx47_;

	protected int dy47_;

	protected int width47_;

	protected int height47_;

	protected int frameAmplitude47_;

	protected int alpha47_;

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

	protected bool isVisible9_;

	protected int rotRate9_;

	protected int dx9_;

	protected int dy9_;

	protected int width9_;

	protected int height9_;

	protected int frameAmplitude9_;

	protected int alpha9_;

	protected int u9_;

	protected int v9_;

	protected int swidth9_;

	protected int sheight9_;

	public Gauge gauge9_;

	protected bool isVisible11_;

	protected int rotRate11_;

	protected int dx11_;

	protected int dy11_;

	protected int width11_;

	protected int height11_;

	protected int frameAmplitude11_;

	protected string text11_;

	protected int alpha11_;

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected int alpha48_;

	protected bool isVisible58_;

	protected int rotRate58_;

	protected int dx58_;

	protected int dy58_;

	protected int width58_;

	protected int height58_;

	protected int frameAmplitude58_;

	protected int scale58_;

	protected int alpha58_;

	protected int frame58_;

	protected int imageId58_;

	protected int loopNum58_;

	protected int[] randImageIds58_;

	public int flipMode58_;

	protected int sebId58_;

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

	public Gauge gauge22_;

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected string text24_;

	protected int alpha24_;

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

	protected bool isVisible49_;

	protected int rotRate49_;

	protected int dx49_;

	protected int dy49_;

	protected int width49_;

	protected int height49_;

	protected int frameAmplitude49_;

	protected string text49_;

	protected int alpha49_;

	protected MyTextLayout[] textLayout49_;

	protected string[] oldTextLayoutText49_;

	private bool isDrawed49_;

	protected bool isVisible55_;

	protected int rotRate55_;

	protected int dx55_;

	protected int dy55_;

	protected int width55_;

	protected int height55_;

	protected int frameAmplitude55_;

	protected string text55_;

	protected int alpha55_;

	protected MyTextLayout[] textLayout55_;

	protected string[] oldTextLayoutText55_;

	private bool isDrawed55_;

	protected bool isVisible56_;

	protected int rotRate56_;

	protected int dx56_;

	protected int dy56_;

	protected int width56_;

	protected int height56_;

	protected int frameAmplitude56_;

	protected int alpha56_;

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

	protected bool isVisible7_;

	protected int rotRate7_;

	protected int dx7_;

	protected int dy7_;

	protected int width7_;

	protected int height7_;

	protected int frameAmplitude7_;

	protected string text7_;

	protected int alpha7_;

	protected MyTextLayout[] textLayout7_;

	protected string[] oldTextLayoutText7_;

	private bool isDrawed7_;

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

	protected int[] citizenHeadImgIdList_;

	protected string[] citizenNameList_;

	protected int[] heartImgIdList_;

	protected float[] heartGaugeList_;

	protected bool[] isGrayOutList_;

	protected int[] friendshipList_;

	protected string citizenName_;

	protected int citizenHeadImgId_;

	protected int[] friendshipListFromMyselfToFriend_;

	protected float[] heartGaugeListFromMyselfToFriend_;

	protected int[] heartImgIdListFromMyselfToFriend_;

	protected int citizenGeneration_;

	protected int citizenLevelFrame_;

	protected int[] citizenGenerationList_;

	protected int[] citizenLevelFrameList_;

	protected int citizenBodyImgId_;

	protected int citizenArmImgId_;

	protected int[] citizenBodyImgIdList_;

	protected int[] citizenArmImgIdList_;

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

	protected override void OnSelectedScrollListForDisable(int id)
	{
	}
}
