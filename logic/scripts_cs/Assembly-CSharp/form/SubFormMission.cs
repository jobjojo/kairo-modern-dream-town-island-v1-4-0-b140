using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormMission : SubFormEx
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

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected int alpha4_;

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

	protected bool isVisible18_;

	protected int rotRate18_;

	protected int dx18_;

	protected int dy18_;

	protected int width18_;

	protected int height18_;

	protected int frameAmplitude18_;

	protected int alpha18_;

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

	protected bool isVisible13_;

	protected int rotRate13_;

	protected int dx13_;

	protected int dy13_;

	protected int width13_;

	protected int height13_;

	protected int frameAmplitude13_;

	protected int scale13_;

	protected int alpha13_;

	protected int frame13_;

	protected int imageId13_;

	protected int loopNum13_;

	protected int[] randImageIds13_;

	public int flipMode13_;

	protected int sebId13_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected int alpha23_;

	protected bool isVisible22_;

	protected int rotRate22_;

	protected int dx22_;

	protected int dy22_;

	protected int width22_;

	protected int height22_;

	protected int frameAmplitude22_;

	protected int scale22_;

	protected int alpha22_;

	protected int frame22_;

	protected int imageId22_;

	protected int loopNum22_;

	protected int[] randImageIds22_;

	public int flipMode22_;

	protected int sebId22_;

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

	protected int imageId9_;

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected string text10_;

	protected int alpha10_;

	protected MyTextLayout textLayout10_;

	protected string oldTextLayoutText10_;

	private bool isDrawed10_;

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

	protected bool isVisible7_;

	protected int rotRate7_;

	protected int dx7_;

	protected int dy7_;

	protected int width7_;

	protected int height7_;

	protected int frameAmplitude7_;

	protected string text7_;

	protected int alpha7_;

	protected MyTextLayout textLayout7_;

	protected string oldTextLayoutText7_;

	private bool isDrawed7_;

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

	protected bool isVisible8_;

	protected int rotRate8_;

	protected int dx8_;

	protected int dy8_;

	protected int width8_;

	protected int height8_;

	protected int frameAmplitude8_;

	protected string text8_;

	protected int alpha8_;

	protected MyTextLayout textLayout8_;

	protected string oldTextLayoutText8_;

	private bool isDrawed8_;

	protected bool isVisible19_;

	protected int rotRate19_;

	protected int dx19_;

	protected int dy19_;

	protected int width19_;

	protected int height19_;

	protected int frameAmplitude19_;

	protected int alpha19_;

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

	private bool isDrawed5_;

	protected string missionName_;

	protected string missionCost_;

	protected Color missionCostColor_;

	protected string missionIntro_;

	protected bool viewCitizen_;

	protected int citizenHeadImgId_;

	protected int citizenArmImgId_;

	protected int citizenBodyImgId_;

	protected bool viewCharacter_;

	protected int characterImgId_;

	protected bool viewBuilding_;

	protected int buildingSebId_;

	protected int buildingImgId_;

	protected float buildingScale_;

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

	protected virtual void OnDrawBackGround(kairo.unity.ui.Graphics g, int x, int y)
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
