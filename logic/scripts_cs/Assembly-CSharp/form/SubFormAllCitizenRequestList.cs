using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormAllCitizenRequestList : SubFormEx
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

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected int alpha6_;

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

	protected bool isVisible8_;

	protected int rotRate8_;

	protected int dx8_;

	protected int dy8_;

	protected int width8_;

	protected int height8_;

	protected int frameAmplitude8_;

	protected string text8_;

	protected int alpha8_;

	protected MyTextLayout[] textLayout8_;

	protected string[] oldTextLayoutText8_;

	private bool isDrawed8_;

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

	protected bool isVisible41_;

	protected int rotRate41_;

	protected int dx41_;

	protected int dy41_;

	protected int width41_;

	protected int height41_;

	protected int frameAmplitude41_;

	protected int alpha41_;

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected int alpha42_;

	protected bool isVisible43_;

	protected int rotRate43_;

	protected int dx43_;

	protected int dy43_;

	protected int width43_;

	protected int height43_;

	protected int frameAmplitude43_;

	protected string text43_;

	protected int alpha43_;

	protected MyTextLayout[] textLayout43_;

	protected string[] oldTextLayoutText43_;

	private bool isDrawed43_;

	protected bool isVisible44_;

	protected int rotRate44_;

	protected int dx44_;

	protected int dy44_;

	protected int width44_;

	protected int height44_;

	protected int frameAmplitude44_;

	protected string text44_;

	protected int alpha44_;

	protected MyTextLayout[] textLayout44_;

	protected string[] oldTextLayoutText44_;

	private bool isDrawed44_;

	protected bool isVisible55_;

	protected int rotRate55_;

	protected int dx55_;

	protected int dy55_;

	protected int width55_;

	protected int height55_;

	protected int frameAmplitude55_;

	protected int alpha55_;

	protected bool isVisible56_;

	protected int rotRate56_;

	protected int dx56_;

	protected int dy56_;

	protected int width56_;

	protected int height56_;

	protected int frameAmplitude56_;

	protected int alpha56_;

	protected bool isVisible57_;

	protected int rotRate57_;

	protected int dx57_;

	protected int dy57_;

	protected int width57_;

	protected int height57_;

	protected int frameAmplitude57_;

	protected string text57_;

	protected int alpha57_;

	protected MyTextLayout[] textLayout57_;

	protected string[] oldTextLayoutText57_;

	private bool isDrawed57_;

	protected bool isVisible58_;

	protected int rotRate58_;

	protected int dx58_;

	protected int dy58_;

	protected int width58_;

	protected int height58_;

	protected int frameAmplitude58_;

	protected string text58_;

	protected int alpha58_;

	protected MyTextLayout[] textLayout58_;

	protected string[] oldTextLayoutText58_;

	private bool isDrawed58_;

	protected bool isVisible45_;

	protected int rotRate45_;

	protected int dx45_;

	protected int dy45_;

	protected int width45_;

	protected int height45_;

	protected int frameAmplitude45_;

	protected int alpha45_;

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

	protected string text47_;

	protected int alpha47_;

	protected MyTextLayout[] textLayout47_;

	protected string[] oldTextLayoutText47_;

	private bool isDrawed47_;

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected bool isVisible49_;

	protected int rotRate49_;

	protected int dx49_;

	protected int dy49_;

	protected int width49_;

	protected int height49_;

	protected int frameAmplitude49_;

	protected bool isVisible50_;

	protected int rotRate50_;

	protected int dx50_;

	protected int dy50_;

	protected int width50_;

	protected int height50_;

	protected int frameAmplitude50_;

	protected int scale50_;

	protected int alpha50_;

	protected int frame50_;

	protected int imageId50_;

	protected int loopNum50_;

	protected int[] randImageIds50_;

	public int flipMode50_;

	protected int sebId50_;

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

	protected int scale53_;

	protected int alpha53_;

	protected int frame53_;

	protected int imageId53_;

	protected int loopNum53_;

	protected int[] randImageIds53_;

	public int flipMode53_;

	protected int sebId53_;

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

	protected bool isVisible59_;

	protected int rotRate59_;

	protected int dx59_;

	protected int dy59_;

	protected int width59_;

	protected int height59_;

	protected int frameAmplitude59_;

	protected int alpha59_;

	protected bool isVisible60_;

	protected int rotRate60_;

	protected int dx60_;

	protected int dy60_;

	protected int width60_;

	protected int height60_;

	protected int frameAmplitude60_;

	protected int scale60_;

	protected int alpha60_;

	protected int frame60_;

	protected int imageId60_;

	protected int loopNum60_;

	protected int[] randImageIds60_;

	public int flipMode60_;

	protected int sebId60_;

	protected bool isVisible61_;

	protected int rotRate61_;

	protected int dx61_;

	protected int dy61_;

	protected int width61_;

	protected int height61_;

	protected int frameAmplitude61_;

	protected int alpha61_;

	protected int u61_;

	protected int v61_;

	protected int swidth61_;

	protected int sheight61_;

	public Gauge gauge61_;

	protected bool isVisible62_;

	protected int rotRate62_;

	protected int dx62_;

	protected int dy62_;

	protected int width62_;

	protected int height62_;

	protected int frameAmplitude62_;

	protected int alpha62_;

	protected bool isVisible64_;

	protected int rotRate64_;

	protected int dx64_;

	protected int dy64_;

	protected int width64_;

	protected int height64_;

	protected int frameAmplitude64_;

	protected string text64_;

	protected int alpha64_;

	protected MyTextLayout[] textLayout64_;

	protected string[] oldTextLayoutText64_;

	private bool isDrawed64_;

	protected bool isVisible65_;

	protected int rotRate65_;

	protected int dx65_;

	protected int dy65_;

	protected int width65_;

	protected int height65_;

	protected int frameAmplitude65_;

	protected int scale65_;

	protected int alpha65_;

	protected int frame65_;

	protected int imageId65_;

	protected int loopNum65_;

	protected int[] randImageIds65_;

	public int flipMode65_;

	protected int sebId65_;

	protected bool isVisible66_;

	protected int rotRate66_;

	protected int dx66_;

	protected int dy66_;

	protected int width66_;

	protected int height66_;

	protected int frameAmplitude66_;

	protected int scale66_;

	protected int alpha66_;

	protected int frame66_;

	protected int imageId66_;

	protected int loopNum66_;

	protected int[] randImageIds66_;

	public int flipMode66_;

	protected int sebId66_;

	protected bool isVisible63_;

	protected int rotRate63_;

	protected int dx63_;

	protected int dy63_;

	protected int width63_;

	protected int height63_;

	protected int frameAmplitude63_;

	protected string text63_;

	protected int alpha63_;

	protected MyTextLayout[] textLayout63_;

	protected string[] oldTextLayoutText63_;

	private bool isDrawed63_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected int alpha23_;

	protected bool isVisible68_;

	protected int rotRate68_;

	protected int dx68_;

	protected int dy68_;

	protected int width68_;

	protected int height68_;

	protected int frameAmplitude68_;

	protected bool isVisible76_;

	protected int rotRate76_;

	protected int dx76_;

	protected int dy76_;

	protected int width76_;

	protected int height76_;

	protected int frameAmplitude76_;

	protected int alpha76_;

	protected int u76_;

	protected int v76_;

	protected int swidth76_;

	protected int sheight76_;

	protected int imageId76_;

	protected bool isVisible77_;

	protected int rotRate77_;

	protected int dx77_;

	protected int dy77_;

	protected int width77_;

	protected int height77_;

	protected int frameAmplitude77_;

	protected int alpha77_;

	protected int u77_;

	protected int v77_;

	protected int swidth77_;

	protected int sheight77_;

	protected int imageId77_;

	protected bool isVisible69_;

	protected int rotRate69_;

	protected int dx69_;

	protected int dy69_;

	protected int width69_;

	protected int height69_;

	protected int frameAmplitude69_;

	protected string text69_;

	protected int alpha69_;

	protected MyTextLayout[] textLayout69_;

	protected string[] oldTextLayoutText69_;

	private bool isDrawed69_;

	protected string[][] textsForTab69_;

	protected bool isVisible75_;

	protected int rotRate75_;

	protected int dx75_;

	protected int dy75_;

	protected int width75_;

	protected int height75_;

	protected int frameAmplitude75_;

	protected int alpha75_;

	protected bool isVisible70_;

	protected int rotRate70_;

	protected int dx70_;

	protected int dy70_;

	protected int width70_;

	protected int height70_;

	protected int frameAmplitude70_;

	protected int alpha70_;

	protected bool isVisible72_;

	protected int rotRate72_;

	protected int dx72_;

	protected int dy72_;

	protected int width72_;

	protected int height72_;

	protected int frameAmplitude72_;

	protected int scale72_;

	protected int alpha72_;

	protected int frame72_;

	protected int imageId72_;

	protected int loopNum72_;

	protected int[] randImageIds72_;

	public int flipMode72_;

	protected int sebId72_;

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected string text73_;

	protected int alpha73_;

	protected MyBalloon balloon73_;

	protected bool isVisible74_;

	protected int rotRate74_;

	protected int dx74_;

	protected int dy74_;

	protected int width74_;

	protected int height74_;

	protected int frameAmplitude74_;

	protected string text74_;

	protected int alpha74_;

	protected bool isListZero_;

	protected int[] citizenHeadImgIdList_;

	protected int[] citizenArmImgIdList_;

	protected int[] citizenBodyImgIdList_;

	protected string[] citizenNameList_;

	protected string[] citizenRequestTextList_;

	protected int[] contestParamIdList1_;

	protected bool[] viewRequestCostList_;

	protected string[] requestCostList_;

	protected Color[] requestCostColorList_;

	protected bool[] isContestList_;

	protected int[] contestParamIconFrameList1_;

	protected int[] contestParamIconFrameList2_;

	protected int[] contestMarkIconFrameList1_;

	protected int[] contestMarkIconFrameList2_;

	protected bool[] isGrayOutList_;

	protected int[] contestRankFrameList_;

	protected bool[] isTownMeetingList_;

	protected string[] townMeetingResultTextList_;

	protected bool[] isRecruitList_;

	protected string[] recruitResultTextList_;

	protected bool[] isProposeList_;

	protected int[] friendGaugeImgIdList_;

	protected float[] friendGaugeValueList_;

	protected int[] friendHeadImgIdList_;

	protected string[] friendNameList_;

	protected int[] friendHouseImgIdList_;

	protected bool[] viewTabNumList_;

	protected int[] tabNumList_;

	protected int fontSize_;

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(kairo.unity.ui.Graphics g)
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

	private void DrawScrollList0(kairo.unity.ui.Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
	{
	}

	private void DrawScrollListTab0(kairo.unity.ui.Graphics g, float x, float y, int id, int alpha, int tabWidth, int tabHeight)
	{
	}

	protected virtual void OnSelectedTab0(int id)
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
