using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormCitizenRecruit : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		success_s = 3,
		success_e = 4,
		failed_s = 5,
		failed_e = 6,
		MAX_ID = 7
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

	protected List<KeyFrame> listKeyFrames243_;

	protected bool isVisible243_;

	protected int rotRate243_;

	protected int dx243_;

	protected int dy243_;

	protected int width243_;

	protected int height243_;

	protected int frameAmplitude243_;

	protected int alpha243_;

	protected bool isVisible263_;

	protected int rotRate263_;

	protected int dx263_;

	protected int dy263_;

	protected int width263_;

	protected int height263_;

	protected int frameAmplitude263_;

	protected int alpha263_;

	protected int u263_;

	protected int v263_;

	protected int swidth263_;

	protected int sheight263_;

	protected int imageId263_;

	protected bool isVisible262_;

	protected int rotRate262_;

	protected int dx262_;

	protected int dy262_;

	protected int width262_;

	protected int height262_;

	protected int frameAmplitude262_;

	protected string text262_;

	protected int alpha262_;

	protected MyTextLayout textLayout262_;

	protected string oldTextLayoutText262_;

	private bool isDrawed262_;

	protected List<KeyFrame> listKeyFrames245_;

	protected bool isVisible245_;

	protected int rotRate245_;

	protected int dx245_;

	protected int dy245_;

	protected int width245_;

	protected int height245_;

	protected int frameAmplitude245_;

	protected int alpha245_;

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

	protected List<KeyFrame> listKeyFrames274_;

	protected bool isVisible274_;

	protected int rotRate274_;

	protected int dx274_;

	protected int dy274_;

	protected int width274_;

	protected int height274_;

	protected int frameAmplitude274_;

	protected int alpha274_;

	protected int u274_;

	protected int v274_;

	protected int swidth274_;

	protected int sheight274_;

	protected int imageId274_;

	protected List<KeyFrame> listKeyFrames275_;

	protected bool isVisible275_;

	protected int rotRate275_;

	protected int dx275_;

	protected int dy275_;

	protected int width275_;

	protected int height275_;

	protected int frameAmplitude275_;

	protected int alpha275_;

	protected int u275_;

	protected int v275_;

	protected int swidth275_;

	protected int sheight275_;

	protected int imageId275_;

	protected bool isVisible41_;

	protected int rotRate41_;

	protected int dx41_;

	protected int dy41_;

	protected int width41_;

	protected int height41_;

	protected int frameAmplitude41_;

	protected int alpha41_;

	protected List<KeyFrame> listKeyFrames242_;

	protected bool isVisible242_;

	protected int rotRate242_;

	protected int dx242_;

	protected int dy242_;

	protected int width242_;

	protected int height242_;

	protected int frameAmplitude242_;

	protected int scale242_;

	protected int alpha242_;

	protected int frame242_;

	protected int imageId242_;

	protected int loopNum242_;

	protected int[] randImageIds242_;

	public int flipMode242_;

	protected int sebId242_;

	protected List<KeyFrame> listKeyFrames8_;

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

	protected bool isVisible36_;

	protected int rotRate36_;

	protected int dx36_;

	protected int dy36_;

	protected int width36_;

	protected int height36_;

	protected int frameAmplitude36_;

	protected int alpha36_;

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

	protected bool isVisible35_;

	protected int rotRate35_;

	protected int dx35_;

	protected int dy35_;

	protected int width35_;

	protected int height35_;

	protected int frameAmplitude35_;

	protected string text35_;

	protected int alpha35_;

	protected MyTextLayout textLayout35_;

	protected string oldTextLayoutText35_;

	private bool isDrawed35_;

	protected List<KeyFrame> listKeyFrames38_;

	protected bool isVisible38_;

	protected int rotRate38_;

	protected int dx38_;

	protected int dy38_;

	protected int width38_;

	protected int height38_;

	protected int frameAmplitude38_;

	protected int scale38_;

	protected int alpha38_;

	protected int frame38_;

	protected int imageId38_;

	protected int loopNum38_;

	protected int[] randImageIds38_;

	public int flipMode38_;

	protected int sebId38_;

	protected List<KeyFrame> listKeyFrames265_;

	protected bool isVisible265_;

	protected int rotRate265_;

	protected int dx265_;

	protected int dy265_;

	protected int width265_;

	protected int height265_;

	protected int frameAmplitude265_;

	protected string text265_;

	protected int alpha265_;

	protected MyBalloon balloon265_;

	protected List<KeyFrame> listKeyFrames4_;

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected string text4_;

	protected int alpha4_;

	protected MyBalloon balloon4_;

	protected List<KeyFrame> listKeyFrames5_;

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected string text5_;

	protected int alpha5_;

	protected MyBalloon balloon5_;

	protected bool isVisible269_;

	protected int rotRate269_;

	protected int dx269_;

	protected int dy269_;

	protected int width269_;

	protected int height269_;

	protected int frameAmplitude269_;

	protected int alpha269_;

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected string text26_;

	protected int alpha26_;

	protected bool isVisible231_;

	protected int rotRate231_;

	protected int dx231_;

	protected int dy231_;

	protected int width231_;

	protected int height231_;

	protected int frameAmplitude231_;

	protected int alpha231_;

	protected int u231_;

	protected int v231_;

	protected int swidth231_;

	protected int sheight231_;

	protected int imageId231_;

	protected bool isVisible233_;

	protected int rotRate233_;

	protected int dx233_;

	protected int dy233_;

	protected int width233_;

	protected int height233_;

	protected int frameAmplitude233_;

	protected int scale233_;

	protected int alpha233_;

	protected int frame233_;

	protected int imageId233_;

	protected int loopNum233_;

	protected int[] randImageIds233_;

	public int flipMode233_;

	protected int sebId233_;

	protected bool isVisible235_;

	protected int rotRate235_;

	protected int dx235_;

	protected int dy235_;

	protected int width235_;

	protected int height235_;

	protected int frameAmplitude235_;

	protected int alpha235_;

	protected bool isVisible253_;

	protected int rotRate253_;

	protected int dx253_;

	protected int dy253_;

	protected int width253_;

	protected int height253_;

	protected int frameAmplitude253_;

	protected string text253_;

	protected int alpha253_;

	protected MyTextLayout textLayout253_;

	protected string oldTextLayoutText253_;

	private bool isDrawed253_;

	protected List<KeyFrame> listKeyFrames237_;

	protected bool isVisible237_;

	protected int rotRate237_;

	protected int dx237_;

	protected int dy237_;

	protected int width237_;

	protected int height237_;

	protected int frameAmplitude237_;

	protected int alpha237_;

	protected bool isVisible239_;

	protected int rotRate239_;

	protected int dx239_;

	protected int dy239_;

	protected int width239_;

	protected int height239_;

	protected int frameAmplitude239_;

	protected string text239_;

	protected int alpha239_;

	protected MyBalloon balloon239_;

	protected bool isVisible241_;

	protected int rotRate241_;

	protected int dx241_;

	protected int dy241_;

	protected int width241_;

	protected int height241_;

	protected int frameAmplitude241_;

	protected string text241_;

	protected int alpha241_;

	protected MyBalloon balloon241_;

	protected bool isVisible219_;

	protected int rotRate219_;

	protected int dx219_;

	protected int dy219_;

	protected int width219_;

	protected int height219_;

	protected int frameAmplitude219_;

	protected int alpha219_;

	protected int u219_;

	protected int v219_;

	protected int swidth219_;

	protected int sheight219_;

	protected int imageId219_;

	protected bool isVisible221_;

	protected int rotRate221_;

	protected int dx221_;

	protected int dy221_;

	protected int width221_;

	protected int height221_;

	protected int frameAmplitude221_;

	protected int scale221_;

	protected int alpha221_;

	protected int frame221_;

	protected int imageId221_;

	protected int loopNum221_;

	protected int[] randImageIds221_;

	public int flipMode221_;

	protected int sebId221_;

	protected bool isVisible223_;

	protected int rotRate223_;

	protected int dx223_;

	protected int dy223_;

	protected int width223_;

	protected int height223_;

	protected int frameAmplitude223_;

	protected int alpha223_;

	protected bool isVisible251_;

	protected int rotRate251_;

	protected int dx251_;

	protected int dy251_;

	protected int width251_;

	protected int height251_;

	protected int frameAmplitude251_;

	protected string text251_;

	protected int alpha251_;

	protected MyTextLayout textLayout251_;

	protected string oldTextLayoutText251_;

	private bool isDrawed251_;

	protected List<KeyFrame> listKeyFrames225_;

	protected bool isVisible225_;

	protected int rotRate225_;

	protected int dx225_;

	protected int dy225_;

	protected int width225_;

	protected int height225_;

	protected int frameAmplitude225_;

	protected int alpha225_;

	protected bool isVisible227_;

	protected int rotRate227_;

	protected int dx227_;

	protected int dy227_;

	protected int width227_;

	protected int height227_;

	protected int frameAmplitude227_;

	protected string text227_;

	protected int alpha227_;

	protected MyBalloon balloon227_;

	protected bool isVisible229_;

	protected int rotRate229_;

	protected int dx229_;

	protected int dy229_;

	protected int width229_;

	protected int height229_;

	protected int frameAmplitude229_;

	protected string text229_;

	protected int alpha229_;

	protected MyBalloon balloon229_;

	protected bool isVisible207_;

	protected int rotRate207_;

	protected int dx207_;

	protected int dy207_;

	protected int width207_;

	protected int height207_;

	protected int frameAmplitude207_;

	protected int alpha207_;

	protected int u207_;

	protected int v207_;

	protected int swidth207_;

	protected int sheight207_;

	protected int imageId207_;

	protected bool isVisible209_;

	protected int rotRate209_;

	protected int dx209_;

	protected int dy209_;

	protected int width209_;

	protected int height209_;

	protected int frameAmplitude209_;

	protected int scale209_;

	protected int alpha209_;

	protected int frame209_;

	protected int imageId209_;

	protected int loopNum209_;

	protected int[] randImageIds209_;

	public int flipMode209_;

	protected int sebId209_;

	protected bool isVisible211_;

	protected int rotRate211_;

	protected int dx211_;

	protected int dy211_;

	protected int width211_;

	protected int height211_;

	protected int frameAmplitude211_;

	protected int alpha211_;

	protected bool isVisible249_;

	protected int rotRate249_;

	protected int dx249_;

	protected int dy249_;

	protected int width249_;

	protected int height249_;

	protected int frameAmplitude249_;

	protected string text249_;

	protected int alpha249_;

	protected MyTextLayout textLayout249_;

	protected string oldTextLayoutText249_;

	private bool isDrawed249_;

	protected List<KeyFrame> listKeyFrames213_;

	protected bool isVisible213_;

	protected int rotRate213_;

	protected int dx213_;

	protected int dy213_;

	protected int width213_;

	protected int height213_;

	protected int frameAmplitude213_;

	protected int alpha213_;

	protected bool isVisible215_;

	protected int rotRate215_;

	protected int dx215_;

	protected int dy215_;

	protected int width215_;

	protected int height215_;

	protected int frameAmplitude215_;

	protected string text215_;

	protected int alpha215_;

	protected MyBalloon balloon215_;

	protected bool isVisible217_;

	protected int rotRate217_;

	protected int dx217_;

	protected int dy217_;

	protected int width217_;

	protected int height217_;

	protected int frameAmplitude217_;

	protected string text217_;

	protected int alpha217_;

	protected MyBalloon balloon217_;

	protected bool isVisible195_;

	protected int rotRate195_;

	protected int dx195_;

	protected int dy195_;

	protected int width195_;

	protected int height195_;

	protected int frameAmplitude195_;

	protected int alpha195_;

	protected int u195_;

	protected int v195_;

	protected int swidth195_;

	protected int sheight195_;

	protected int imageId195_;

	protected bool isVisible197_;

	protected int rotRate197_;

	protected int dx197_;

	protected int dy197_;

	protected int width197_;

	protected int height197_;

	protected int frameAmplitude197_;

	protected int scale197_;

	protected int alpha197_;

	protected int frame197_;

	protected int imageId197_;

	protected int loopNum197_;

	protected int[] randImageIds197_;

	public int flipMode197_;

	protected int sebId197_;

	protected bool isVisible199_;

	protected int rotRate199_;

	protected int dx199_;

	protected int dy199_;

	protected int width199_;

	protected int height199_;

	protected int frameAmplitude199_;

	protected int alpha199_;

	protected bool isVisible247_;

	protected int rotRate247_;

	protected int dx247_;

	protected int dy247_;

	protected int width247_;

	protected int height247_;

	protected int frameAmplitude247_;

	protected string text247_;

	protected int alpha247_;

	protected MyTextLayout textLayout247_;

	protected string oldTextLayoutText247_;

	private bool isDrawed247_;

	protected List<KeyFrame> listKeyFrames201_;

	protected bool isVisible201_;

	protected int rotRate201_;

	protected int dx201_;

	protected int dy201_;

	protected int width201_;

	protected int height201_;

	protected int frameAmplitude201_;

	protected int alpha201_;

	protected bool isVisible203_;

	protected int rotRate203_;

	protected int dx203_;

	protected int dy203_;

	protected int width203_;

	protected int height203_;

	protected int frameAmplitude203_;

	protected string text203_;

	protected int alpha203_;

	protected MyBalloon balloon203_;

	protected bool isVisible205_;

	protected int rotRate205_;

	protected int dx205_;

	protected int dy205_;

	protected int width205_;

	protected int height205_;

	protected int frameAmplitude205_;

	protected string text205_;

	protected int alpha205_;

	protected MyBalloon balloon205_;

	protected bool isVisible280_;

	protected int rotRate280_;

	protected int dx280_;

	protected int dy280_;

	protected int width280_;

	protected int height280_;

	protected int frameAmplitude280_;

	protected int alpha280_;

	protected int u280_;

	protected int v280_;

	protected int swidth280_;

	protected int sheight280_;

	protected int imageId280_;

	protected bool isVisible272_;

	protected int rotRate272_;

	protected int dx272_;

	protected int dy272_;

	protected int width272_;

	protected int height272_;

	protected int frameAmplitude272_;

	protected string text272_;

	protected int alpha272_;

	protected List<KeyFrame> listKeyFrames266_;

	protected bool isVisible266_;

	protected int rotRate266_;

	protected int dx266_;

	protected int dy266_;

	protected int width266_;

	protected int height266_;

	protected int frameAmplitude266_;

	protected int alpha266_;

	protected bool isVisible246_;

	protected int rotRate246_;

	protected int dx246_;

	protected int dy246_;

	protected int width246_;

	protected int height246_;

	protected int frameAmplitude246_;

	protected int alpha246_;

	protected int u246_;

	protected int v246_;

	protected int swidth246_;

	protected int sheight246_;

	protected int imageId246_;

	protected bool isVisible34_;

	protected int rotRate34_;

	protected int dx34_;

	protected int dy34_;

	protected int width34_;

	protected int height34_;

	protected int frameAmplitude34_;

	protected string text34_;

	protected int alpha34_;

	protected MyTextLayout textLayout34_;

	protected string oldTextLayoutText34_;

	private bool isDrawed34_;

	protected bool isVisible270_;

	protected int rotRate270_;

	protected int dx270_;

	protected int dy270_;

	protected int width270_;

	protected int height270_;

	protected int frameAmplitude270_;

	protected int alpha270_;

	protected bool isVisible259_;

	protected int rotRate259_;

	protected int dx259_;

	protected int dy259_;

	protected int width259_;

	protected int height259_;

	protected int frameAmplitude259_;

	protected int alpha259_;

	protected bool isVisible260_;

	protected int rotRate260_;

	protected int dx260_;

	protected int dy260_;

	protected int width260_;

	protected int height260_;

	protected int frameAmplitude260_;

	protected string text260_;

	protected int alpha260_;

	protected MyTextLayout textLayout260_;

	protected string oldTextLayoutText260_;

	private bool isDrawed260_;

	protected bool isVisible256_;

	protected int rotRate256_;

	protected int dx256_;

	protected int dy256_;

	protected int width256_;

	protected int height256_;

	protected int frameAmplitude256_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId256_;

	protected bool isVisible279_;

	protected int rotRate279_;

	protected int dx279_;

	protected int dy279_;

	protected int width279_;

	protected int height279_;

	protected int frameAmplitude279_;

	protected int alpha279_;

	protected bool isVisible257_;

	protected int rotRate257_;

	protected int dx257_;

	protected int dy257_;

	protected int width257_;

	protected int height257_;

	protected int frameAmplitude257_;

	protected int scale257_;

	protected int alpha257_;

	protected int frame257_;

	protected int imageId257_;

	protected int loopNum257_;

	protected int[] randImageIds257_;

	public int flipMode257_;

	protected int sebId257_;

	protected bool isVisible258_;

	protected int rotRate258_;

	protected int dx258_;

	protected int dy258_;

	protected int width258_;

	protected int height258_;

	protected int frameAmplitude258_;

	protected string text258_;

	protected int alpha258_;

	protected MyTextLayout[] textLayout258_;

	protected string[] oldTextLayoutText258_;

	private bool isDrawed258_;

	protected bool isVisible261_;

	protected int rotRate261_;

	protected int dx261_;

	protected int dy261_;

	protected int width261_;

	protected int height261_;

	protected int frameAmplitude261_;

	protected string text261_;

	protected int alpha261_;

	protected bool isVisible278_;

	protected int rotRate278_;

	protected int dx278_;

	protected int dy278_;

	protected int width278_;

	protected int height278_;

	protected int frameAmplitude278_;

	protected int alpha278_;

	protected bool isVisible273_;

	protected int rotRate273_;

	protected int dx273_;

	protected int dy273_;

	protected int width273_;

	protected int height273_;

	protected int frameAmplitude273_;

	protected string text273_;

	protected int alpha273_;

	protected MyTextLayout[] textLayout273_;

	protected string[] oldTextLayoutText273_;

	private bool isDrawed273_;

	protected List<KeyFrame> listKeyFrames255_;

	protected bool isVisible255_;

	protected int rotRate255_;

	protected int dx255_;

	protected int dy255_;

	protected int width255_;

	protected int height255_;

	protected int frameAmplitude255_;

	protected int scale255_;

	protected int alpha255_;

	protected int frame255_;

	protected int imageId255_;

	protected int loopNum255_;

	protected int[] randImageIds255_;

	public int flipMode255_;

	protected int sebId255_;

	protected List<KeyFrame> listKeyFrames268_;

	protected bool isVisible268_;

	protected int rotRate268_;

	protected int dx268_;

	protected int dy268_;

	protected int width268_;

	protected int height268_;

	protected int frameAmplitude268_;

	protected string text268_;

	protected int alpha268_;

	protected MyBalloon balloon268_;

	protected int buildingSebId_;

	protected int buildingImgId_;

	protected string buildingName_;

	protected int citizenBodyImgId_;

	protected int citizenArmImgId_;

	protected int citizenHeadImgId_;

	protected string citizenName_;

	protected int[] condParamList_;

	protected bool[] isCondOK_;

	protected string[] citizenParamNameList_;

	protected int[] citizenParamList_;

	protected int successRate_;

	protected int[] citizenParamIdList_;

	protected int citizenSebId_;

	protected int citizenSickSebId_;

	protected int citizenNewFriendSebId_;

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
