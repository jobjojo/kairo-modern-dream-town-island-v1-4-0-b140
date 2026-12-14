using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormMenu : SubFormEx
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

	protected bool isVisible135_;

	protected int rotRate135_;

	protected int dx135_;

	protected int dy135_;

	protected int width135_;

	protected int height135_;

	protected int frameAmplitude135_;

	protected int alpha135_;

	protected int u135_;

	protected int v135_;

	protected int swidth135_;

	protected int sheight135_;

	protected int imageId135_;

	protected bool isVisible181_;

	protected int rotRate181_;

	protected int dx181_;

	protected int dy181_;

	protected int width181_;

	protected int height181_;

	protected int frameAmplitude181_;

	protected int scale181_;

	protected int alpha181_;

	protected int frame181_;

	protected int imageId181_;

	protected int loopNum181_;

	protected int[] randImageIds181_;

	public int flipMode181_;

	protected int sebId181_;

	protected bool isVisible182_;

	protected int rotRate182_;

	protected int dx182_;

	protected int dy182_;

	protected int width182_;

	protected int height182_;

	protected int frameAmplitude182_;

	protected int alpha182_;

	protected bool isVisible136_;

	protected int rotRate136_;

	protected int dx136_;

	protected int dy136_;

	protected int width136_;

	protected int height136_;

	protected int frameAmplitude136_;

	protected int alpha136_;

	protected int u136_;

	protected int v136_;

	protected int swidth136_;

	protected int sheight136_;

	protected int imageId136_;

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

	protected bool isVisible137_;

	protected int rotRate137_;

	protected int dx137_;

	protected int dy137_;

	protected int width137_;

	protected int height137_;

	protected int frameAmplitude137_;

	protected int alpha137_;

	protected int u137_;

	protected int v137_;

	protected int swidth137_;

	protected int sheight137_;

	protected int imageId137_;

	protected bool isVisible108_;

	protected int rotRate108_;

	protected int dx108_;

	protected int dy108_;

	protected int width108_;

	protected int height108_;

	protected int frameAmplitude108_;

	protected string text108_;

	protected int alpha108_;

	protected MyTextLayout textLayout108_;

	protected string oldTextLayoutText108_;

	private bool isDrawed108_;

	protected bool isVisible110_;

	protected int rotRate110_;

	protected int dx110_;

	protected int dy110_;

	protected int width110_;

	protected int height110_;

	protected int frameAmplitude110_;

	protected string text110_;

	protected int alpha110_;

	protected MyTextLayout textLayout110_;

	protected string oldTextLayoutText110_;

	private bool isDrawed110_;

	protected bool isVisible138_;

	protected int rotRate138_;

	protected int dx138_;

	protected int dy138_;

	protected int width138_;

	protected int height138_;

	protected int frameAmplitude138_;

	protected int alpha138_;

	protected int u138_;

	protected int v138_;

	protected int swidth138_;

	protected int sheight138_;

	protected int imageId138_;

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

	protected bool isVisible139_;

	protected int rotRate139_;

	protected int dx139_;

	protected int dy139_;

	protected int width139_;

	protected int height139_;

	protected int frameAmplitude139_;

	protected int alpha139_;

	protected int u139_;

	protected int v139_;

	protected int swidth139_;

	protected int sheight139_;

	protected int imageId139_;

	protected bool isVisible120_;

	protected int rotRate120_;

	protected int dx120_;

	protected int dy120_;

	protected int width120_;

	protected int height120_;

	protected int frameAmplitude120_;

	protected string text120_;

	protected int alpha120_;

	protected MyTextLayout textLayout120_;

	protected string oldTextLayoutText120_;

	private bool isDrawed120_;

	protected bool isVisible122_;

	protected int rotRate122_;

	protected int dx122_;

	protected int dy122_;

	protected int width122_;

	protected int height122_;

	protected int frameAmplitude122_;

	protected string text122_;

	protected int alpha122_;

	protected MyTextLayout textLayout122_;

	protected string oldTextLayoutText122_;

	private bool isDrawed122_;

	protected bool isVisible140_;

	protected int rotRate140_;

	protected int dx140_;

	protected int dy140_;

	protected int width140_;

	protected int height140_;

	protected int frameAmplitude140_;

	protected int alpha140_;

	protected int u140_;

	protected int v140_;

	protected int swidth140_;

	protected int sheight140_;

	protected int imageId140_;

	protected bool isVisible126_;

	protected int rotRate126_;

	protected int dx126_;

	protected int dy126_;

	protected int width126_;

	protected int height126_;

	protected int frameAmplitude126_;

	protected string text126_;

	protected int alpha126_;

	protected MyTextLayout textLayout126_;

	protected string oldTextLayoutText126_;

	private bool isDrawed126_;

	protected bool isVisible128_;

	protected int rotRate128_;

	protected int dx128_;

	protected int dy128_;

	protected int width128_;

	protected int height128_;

	protected int frameAmplitude128_;

	protected string text128_;

	protected int alpha128_;

	protected MyTextLayout textLayout128_;

	protected string oldTextLayoutText128_;

	private bool isDrawed128_;

	protected bool isVisible141_;

	protected int rotRate141_;

	protected int dx141_;

	protected int dy141_;

	protected int width141_;

	protected int height141_;

	protected int frameAmplitude141_;

	protected int alpha141_;

	protected int u141_;

	protected int v141_;

	protected int swidth141_;

	protected int sheight141_;

	protected int imageId141_;

	protected bool isVisible132_;

	protected int rotRate132_;

	protected int dx132_;

	protected int dy132_;

	protected int width132_;

	protected int height132_;

	protected int frameAmplitude132_;

	protected string text132_;

	protected int alpha132_;

	protected MyTextLayout textLayout132_;

	protected string oldTextLayoutText132_;

	private bool isDrawed132_;

	protected bool isVisible134_;

	protected int rotRate134_;

	protected int dx134_;

	protected int dy134_;

	protected int width134_;

	protected int height134_;

	protected int frameAmplitude134_;

	protected string text134_;

	protected int alpha134_;

	protected MyTextLayout textLayout134_;

	protected string oldTextLayoutText134_;

	private bool isDrawed134_;

	protected bool isVisible179_;

	protected int rotRate179_;

	protected int dx179_;

	protected int dy179_;

	protected int width179_;

	protected int height179_;

	protected int frameAmplitude179_;

	protected int scale179_;

	protected int alpha179_;

	protected int frame179_;

	protected int imageId179_;

	protected int loopNum179_;

	protected int[] randImageIds179_;

	public int flipMode179_;

	protected int sebId179_;

	protected bool isVisible183_;

	protected int rotRate183_;

	protected int dx183_;

	protected int dy183_;

	protected int width183_;

	protected int height183_;

	protected int frameAmplitude183_;

	protected string text183_;

	protected int alpha183_;

	protected bool isVisible177_;

	protected int rotRate177_;

	protected int dx177_;

	protected int dy177_;

	protected int width177_;

	protected int height177_;

	protected int frameAmplitude177_;

	protected int alpha177_;

	protected int u177_;

	protected int v177_;

	protected int swidth177_;

	protected int sheight177_;

	public Gauge gauge177_;

	protected bool isVisible180_;

	protected int rotRate180_;

	protected int dx180_;

	protected int dy180_;

	protected int width180_;

	protected int height180_;

	protected int frameAmplitude180_;

	protected int scale180_;

	protected int alpha180_;

	protected int frame180_;

	protected int imageId180_;

	protected int loopNum180_;

	protected int[] randImageIds180_;

	public int flipMode180_;

	protected int sebId180_;

	protected bool isVisible178_;

	protected int rotRate178_;

	protected int dx178_;

	protected int dy178_;

	protected int width178_;

	protected int height178_;

	protected int frameAmplitude178_;

	protected string text178_;

	protected int alpha178_;

	protected int townRank_;

	protected string townRankName_;

	protected int citizenNum_;

	protected int landPrice_;

	protected int popular_;

	protected int comfortableLiving_;

	protected int cost_;

	protected float happinessGauge_;

	protected bool viewPreCitizenNum_;

	protected int preCitizenNum_;

	protected bool isCitizenMax_;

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
