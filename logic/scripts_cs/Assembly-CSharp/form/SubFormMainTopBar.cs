using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormMainTopBar : SubFormEx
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

	protected bool isVisible158_;

	protected int rotRate158_;

	protected int dx158_;

	protected int dy158_;

	protected int width158_;

	protected int height158_;

	protected int frameAmplitude158_;

	protected int alpha158_;

	protected bool isVisible148_;

	protected int rotRate148_;

	protected int dx148_;

	protected int dy148_;

	protected int width148_;

	protected int height148_;

	protected int frameAmplitude148_;

	protected int alpha148_;

	protected int u148_;

	protected int v148_;

	protected int swidth148_;

	protected int sheight148_;

	protected int imageId148_;

	protected bool isVisible149_;

	protected int rotRate149_;

	protected int dx149_;

	protected int dy149_;

	protected int width149_;

	protected int height149_;

	protected int frameAmplitude149_;

	protected int scale149_;

	protected int alpha149_;

	protected int frame149_;

	protected int imageId149_;

	protected int loopNum149_;

	protected int[] randImageIds149_;

	public int flipMode149_;

	protected int sebId149_;

	protected bool isVisible150_;

	protected int rotRate150_;

	protected int dx150_;

	protected int dy150_;

	protected int width150_;

	protected int height150_;

	protected int frameAmplitude150_;

	protected string text150_;

	protected int alpha150_;

	protected MyTextLayout textLayout150_;

	protected string oldTextLayoutText150_;

	private bool isDrawed150_;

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

	protected string text54_;

	protected int alpha54_;

	protected bool isVisible55_;

	protected int rotRate55_;

	protected int dx55_;

	protected int dy55_;

	protected int width55_;

	protected int height55_;

	protected int frameAmplitude55_;

	protected string text55_;

	protected int alpha55_;

	protected MyTextLayout textLayout55_;

	protected string oldTextLayoutText55_;

	private bool isDrawed55_;

	protected bool isVisible99_;

	protected int rotRate99_;

	protected int dx99_;

	protected int dy99_;

	protected int width99_;

	protected int height99_;

	protected int frameAmplitude99_;

	protected int alpha99_;

	protected int u99_;

	protected int v99_;

	protected int swidth99_;

	protected int sheight99_;

	protected int imageId99_;

	protected bool isVisible3_;

	protected int rotRate3_;

	protected int dx3_;

	protected int dy3_;

	protected int width3_;

	protected int height3_;

	protected int frameAmplitude3_;

	protected int alpha3_;

	protected bool isVisible97_;

	protected int rotRate97_;

	protected int dx97_;

	protected int dy97_;

	protected int width97_;

	protected int height97_;

	protected int frameAmplitude97_;

	protected int scale97_;

	protected int alpha97_;

	protected int frame97_;

	protected int imageId97_;

	protected int loopNum97_;

	protected int[] randImageIds97_;

	public int flipMode97_;

	protected int sebId97_;

	protected bool isVisible70_;

	protected int rotRate70_;

	protected int dx70_;

	protected int dy70_;

	protected int width70_;

	protected int height70_;

	protected int frameAmplitude70_;

	protected int scale70_;

	protected int alpha70_;

	protected int frame70_;

	protected int imageId70_;

	protected int loopNum70_;

	protected int[] randImageIds70_;

	public int flipMode70_;

	protected int sebId70_;

	protected bool isVisible71_;

	protected int rotRate71_;

	protected int dx71_;

	protected int dy71_;

	protected int width71_;

	protected int height71_;

	protected int frameAmplitude71_;

	protected int alpha71_;

	protected int u71_;

	protected int v71_;

	protected int swidth71_;

	protected int sheight71_;

	public Gauge gauge71_;

	protected bool isVisible72_;

	protected int rotRate72_;

	protected int dx72_;

	protected int dy72_;

	protected int width72_;

	protected int height72_;

	protected int frameAmplitude72_;

	protected string text72_;

	protected int alpha72_;

	protected bool isVisible76_;

	protected int rotRate76_;

	protected int dx76_;

	protected int dy76_;

	protected int width76_;

	protected int height76_;

	protected int frameAmplitude76_;

	protected string text76_;

	protected int alpha76_;

	protected MyTextLayout textLayout76_;

	protected string oldTextLayoutText76_;

	private bool isDrawed76_;

	protected bool isVisible78_;

	protected int rotRate78_;

	protected int dx78_;

	protected int dy78_;

	protected int width78_;

	protected int height78_;

	protected int frameAmplitude78_;

	protected string text78_;

	protected int alpha78_;

	protected MyTextLayout textLayout78_;

	protected string oldTextLayoutText78_;

	private bool isDrawed78_;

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

	protected bool isVisible74_;

	protected int rotRate74_;

	protected int dx74_;

	protected int dy74_;

	protected int width74_;

	protected int height74_;

	protected int frameAmplitude74_;

	protected string text74_;

	protected int alpha74_;

	protected MyTextLayout textLayout74_;

	protected string oldTextLayoutText74_;

	private bool isDrawed74_;

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected string text5_;

	protected int alpha5_;

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected int alpha102_;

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

	protected bool isVisible50_;

	protected int rotRate50_;

	protected int dx50_;

	protected int dy50_;

	protected int width50_;

	protected int height50_;

	protected int frameAmplitude50_;

	protected int alpha50_;

	protected bool isVisible41_;

	protected int rotRate41_;

	protected int dx41_;

	protected int dy41_;

	protected int width41_;

	protected int height41_;

	protected int frameAmplitude41_;

	protected int scale41_;

	protected int alpha41_;

	protected int frame41_;

	protected int imageId41_;

	protected int loopNum41_;

	protected int[] randImageIds41_;

	public int flipMode41_;

	protected int sebId41_;

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected int alpha48_;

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

	protected bool isVisible44_;

	protected int rotRate44_;

	protected int dx44_;

	protected int dy44_;

	protected int width44_;

	protected int height44_;

	protected int frameAmplitude44_;

	protected int alpha44_;

	protected bool isVisible104_;

	protected int rotRate104_;

	protected int dx104_;

	protected int dy104_;

	protected int width104_;

	protected int height104_;

	protected int frameAmplitude104_;

	protected int alpha104_;

	protected bool isVisible106_;

	protected int rotRate106_;

	protected int dx106_;

	protected int dy106_;

	protected int width106_;

	protected int height106_;

	protected int frameAmplitude106_;

	protected int scale106_;

	protected int alpha106_;

	protected int frame106_;

	protected int imageId106_;

	protected int loopNum106_;

	protected int[] randImageIds106_;

	public int flipMode106_;

	protected int sebId106_;

	protected bool isVisible108_;

	protected int rotRate108_;

	protected int dx108_;

	protected int dy108_;

	protected int width108_;

	protected int height108_;

	protected int frameAmplitude108_;

	protected int alpha108_;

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

	protected bool isVisible112_;

	protected int rotRate112_;

	protected int dx112_;

	protected int dy112_;

	protected int width112_;

	protected int height112_;

	protected int frameAmplitude112_;

	protected int alpha112_;

	protected bool isVisible114_;

	protected int rotRate114_;

	protected int dx114_;

	protected int dy114_;

	protected int width114_;

	protected int height114_;

	protected int frameAmplitude114_;

	protected int scale114_;

	protected int alpha114_;

	protected int frame114_;

	protected int imageId114_;

	protected int loopNum114_;

	protected int[] randImageIds114_;

	public int flipMode114_;

	protected int sebId114_;

	protected bool isVisible116_;

	protected int rotRate116_;

	protected int dx116_;

	protected int dy116_;

	protected int width116_;

	protected int height116_;

	protected int frameAmplitude116_;

	protected int alpha116_;

	protected bool isVisible118_;

	protected int rotRate118_;

	protected int dx118_;

	protected int dy118_;

	protected int width118_;

	protected int height118_;

	protected int frameAmplitude118_;

	protected int scale118_;

	protected int alpha118_;

	protected int frame118_;

	protected int imageId118_;

	protected int loopNum118_;

	protected int[] randImageIds118_;

	public int flipMode118_;

	protected int sebId118_;

	protected bool isVisible120_;

	protected int rotRate120_;

	protected int dx120_;

	protected int dy120_;

	protected int width120_;

	protected int height120_;

	protected int frameAmplitude120_;

	protected int alpha120_;

	protected bool isVisible52_;

	protected int rotRate52_;

	protected int dx52_;

	protected int dy52_;

	protected int width52_;

	protected int height52_;

	protected int frameAmplitude52_;

	protected int alpha52_;

	protected int u52_;

	protected int v52_;

	protected int swidth52_;

	protected int sheight52_;

	protected int imageId52_;

	protected bool isVisible151_;

	protected int rotRate151_;

	protected int dx151_;

	protected int dy151_;

	protected int width151_;

	protected int height151_;

	protected int frameAmplitude151_;

	protected int alpha151_;

	protected int u151_;

	protected int v151_;

	protected int swidth151_;

	protected int sheight151_;

	protected int imageId151_;

	protected bool isVisible153_;

	protected int rotRate153_;

	protected int dx153_;

	protected int dy153_;

	protected int width153_;

	protected int height153_;

	protected int frameAmplitude153_;

	protected string text153_;

	protected int alpha153_;

	protected MyTextLayout textLayout153_;

	protected string oldTextLayoutText153_;

	private bool isDrawed153_;

	protected bool isVisible155_;

	protected int rotRate155_;

	protected int dx155_;

	protected int dy155_;

	protected int width155_;

	protected int height155_;

	protected int frameAmplitude155_;

	protected int scale155_;

	protected int alpha155_;

	protected int frame155_;

	protected int imageId155_;

	protected int loopNum155_;

	protected int[] randImageIds155_;

	public int flipMode155_;

	protected int sebId155_;

	protected bool isVisible157_;

	protected int rotRate157_;

	protected int dx157_;

	protected int dy157_;

	protected int width157_;

	protected int height157_;

	protected int frameAmplitude157_;

	protected string text157_;

	protected int alpha157_;

	protected MyTextLayout textLayout157_;

	protected string oldTextLayoutText157_;

	private bool isDrawed157_;

	protected bool isVisible87_;

	protected int rotRate87_;

	protected int dx87_;

	protected int dy87_;

	protected int width87_;

	protected int height87_;

	protected int frameAmplitude87_;

	protected int alpha87_;

	protected int u87_;

	protected int v87_;

	protected int swidth87_;

	protected int sheight87_;

	public Gauge gauge87_;

	protected bool isVisible140_;

	protected int rotRate140_;

	protected int dx140_;

	protected int dy140_;

	protected int width140_;

	protected int height140_;

	protected int frameAmplitude140_;

	protected int alpha140_;

	protected bool isVisible89_;

	protected int rotRate89_;

	protected int dx89_;

	protected int dy89_;

	protected int width89_;

	protected int height89_;

	protected int frameAmplitude89_;

	protected string text89_;

	protected int alpha89_;

	protected MyTextLayout textLayout89_;

	protected string oldTextLayoutText89_;

	private bool isDrawed89_;

	protected bool isVisible91_;

	protected int rotRate91_;

	protected int dx91_;

	protected int dy91_;

	protected int width91_;

	protected int height91_;

	protected int frameAmplitude91_;

	protected string text91_;

	protected int alpha91_;

	protected MyTextLayout textLayout91_;

	protected string oldTextLayoutText91_;

	private bool isDrawed91_;

	protected bool isVisible130_;

	protected int rotRate130_;

	protected int dx130_;

	protected int dy130_;

	protected int width130_;

	protected int height130_;

	protected int frameAmplitude130_;

	protected string text130_;

	protected int alpha130_;

	protected bool isVisible92_;

	protected int rotRate92_;

	protected int dx92_;

	protected int dy92_;

	protected int width92_;

	protected int height92_;

	protected int frameAmplitude92_;

	protected int alpha92_;

	protected bool isVisible96_;

	protected int rotRate96_;

	protected int dx96_;

	protected int dy96_;

	protected int width96_;

	protected int height96_;

	protected int frameAmplitude96_;

	protected int scale96_;

	protected int alpha96_;

	protected int frame96_;

	protected int imageId96_;

	protected int loopNum96_;

	protected int[] randImageIds96_;

	public int flipMode96_;

	protected int sebId96_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected string text93_;

	protected int alpha93_;

	protected MyTextLayout textLayout93_;

	protected string oldTextLayoutText93_;

	private bool isDrawed93_;

	protected bool isVisible95_;

	protected int rotRate95_;

	protected int dx95_;

	protected int dy95_;

	protected int width95_;

	protected int height95_;

	protected int frameAmplitude95_;

	protected string text95_;

	protected int alpha95_;

	protected bool isVisible121_;

	protected int rotRate121_;

	protected int dx121_;

	protected int dy121_;

	protected int width121_;

	protected int height121_;

	protected int frameAmplitude121_;

	protected int alpha121_;

	protected bool isVisible146_;

	protected int rotRate146_;

	protected int dx146_;

	protected int dy146_;

	protected int width146_;

	protected int height146_;

	protected int frameAmplitude146_;

	protected int alpha146_;

	protected int u146_;

	protected int v146_;

	protected int swidth146_;

	protected int sheight146_;

	protected int imageId146_;

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected int alpha145_;

	protected int u145_;

	protected int v145_;

	protected int swidth145_;

	protected int sheight145_;

	protected int imageId145_;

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

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected int alpha147_;

	protected bool isVisible131_;

	protected int rotRate131_;

	protected int dx131_;

	protected int dy131_;

	protected int width131_;

	protected int height131_;

	protected int frameAmplitude131_;

	protected int scale131_;

	protected int alpha131_;

	protected int frame131_;

	protected int imageId131_;

	protected int loopNum131_;

	protected int[] randImageIds131_;

	public int flipMode131_;

	protected int sebId131_;

	protected bool isVisible123_;

	protected int rotRate123_;

	protected int dx123_;

	protected int dy123_;

	protected int width123_;

	protected int height123_;

	protected int frameAmplitude123_;

	protected int scale123_;

	protected int alpha123_;

	protected int frame123_;

	protected int imageId123_;

	protected int loopNum123_;

	protected int[] randImageIds123_;

	public int flipMode123_;

	protected int sebId123_;

	protected bool isVisible129_;

	protected int rotRate129_;

	protected int dx129_;

	protected int dy129_;

	protected int width129_;

	protected int height129_;

	protected int frameAmplitude129_;

	protected int alpha129_;

	protected bool isVisible142_;

	protected int rotRate142_;

	protected int dx142_;

	protected int dy142_;

	protected int width142_;

	protected int height142_;

	protected int frameAmplitude142_;

	protected string text142_;

	protected int alpha142_;

	protected MyTextLayout textLayout142_;

	protected string oldTextLayoutText142_;

	private bool isDrawed142_;

	protected bool isVisible125_;

	protected int rotRate125_;

	protected int dx125_;

	protected int dy125_;

	protected int width125_;

	protected int height125_;

	protected int frameAmplitude125_;

	protected string text125_;

	protected int alpha125_;

	protected MyTextLayout textLayout125_;

	protected string oldTextLayoutText125_;

	private bool isDrawed125_;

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

	protected bool isVisible144_;

	protected int rotRate144_;

	protected int dx144_;

	protected int dy144_;

	protected int width144_;

	protected int height144_;

	protected int frameAmplitude144_;

	protected int alpha144_;

	protected int u144_;

	protected int v144_;

	protected int swidth144_;

	protected int sheight144_;

	protected int imageId144_;

	protected bool isVisible80_;

	protected int rotRate80_;

	protected int dx80_;

	protected int dy80_;

	protected int width80_;

	protected int height80_;

	protected int frameAmplitude80_;

	protected string text80_;

	protected int alpha80_;

	protected bool isVisible82_;

	protected int rotRate82_;

	protected int dx82_;

	protected int dy82_;

	protected int width82_;

	protected int height82_;

	protected int frameAmplitude82_;

	protected string text82_;

	protected int alpha82_;

	protected int year_;

	protected string seasonText_;

	protected bool isHoliday_;

	protected string timeZone_;

	protected float timeZoneGauge_;

	protected int hour_;

	protected string money_;

	protected int[] ptsList_;

	protected int townRank_;

	protected bool viewTownRevitalization_;

	protected string townRevitalizationName_;

	protected bool viewMission_;

	protected string missionName_;

	protected float missionGauge_;

	protected int weather_;

	protected bool viewReceiveBtn_;

	protected int receiveNum_;

	protected int missionNum_;

	protected bool viewMedalNum_;

	protected int medalNum_;

	protected int seasonFrame_;

	protected bool isMissionClose_;

	protected bool viewRecruit_;

	protected string recruitCitizenName_;

	protected int recruitCitizenSebId_;

	protected int recruitCItizenHeadImgId_;

	protected int recruitCitizenArmImgId_;

	protected int recruitCitizenBodyImgId_;

	protected bool isRecruitSuccess_;

	protected string recruitBuildingName_;

	protected int recruitBuildingSebId_;

	protected int recruitBuildingImgId_;

	protected int medalNumPos_;

	protected int missionPos_;

	public bool viewFavoriteMedal_;

	protected int favoriteMedalFrame_;

	protected string favoriteMedalName_;

	protected string townName_;

	protected int fontSize_;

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
