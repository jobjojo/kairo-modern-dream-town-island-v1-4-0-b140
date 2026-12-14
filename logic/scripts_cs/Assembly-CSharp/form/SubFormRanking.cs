using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormRanking : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		end = 3,
		countdown = 4,
		popup = 5,
		result = 6,
		result_fixed = 7,
		branch = 8,
		popup_end = 9,
		popup_short = 10,
		popup_short_end = 11,
		reward = 12,
		popup_fixed = 13,
		MAX_ID = 14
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

	protected List<KeyFrame> listKeyFrames20_;

	protected bool isVisible20_;

	protected int rotRate20_;

	protected int dx20_;

	protected int dy20_;

	protected int width20_;

	protected int height20_;

	protected int frameAmplitude20_;

	protected int alpha20_;

	protected bool isVisible53_;

	protected int rotRate53_;

	protected int dx53_;

	protected int dy53_;

	protected int width53_;

	protected int height53_;

	protected int frameAmplitude53_;

	protected int alpha53_;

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

	protected bool isVisible223_;

	protected int rotRate223_;

	protected int dx223_;

	protected int dy223_;

	protected int width223_;

	protected int height223_;

	protected int frameAmplitude223_;

	protected int alpha223_;

	protected List<KeyFrame> listKeyFrames214_;

	protected bool isVisible214_;

	protected int rotRate214_;

	protected int dx214_;

	protected int dy214_;

	protected int width214_;

	protected int height214_;

	protected int frameAmplitude214_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId214_;

	protected bool isVisible215_;

	protected int rotRate215_;

	protected int dx215_;

	protected int dy215_;

	protected int width215_;

	protected int height215_;

	protected int frameAmplitude215_;

	protected int alpha215_;

	protected bool isVisible71_;

	protected int rotRate71_;

	protected int dx71_;

	protected int dy71_;

	protected int width71_;

	protected int height71_;

	protected int frameAmplitude71_;

	protected int scale71_;

	protected int alpha71_;

	protected int frame71_;

	protected int imageId71_;

	protected int loopNum71_;

	protected int[] randImageIds71_;

	public int flipMode71_;

	protected int sebId71_;

	protected bool isVisible216_;

	protected int rotRate216_;

	protected int dx216_;

	protected int dy216_;

	protected int width216_;

	protected int height216_;

	protected int frameAmplitude216_;

	protected int alpha216_;

	protected bool isVisible217_;

	protected int rotRate217_;

	protected int dx217_;

	protected int dy217_;

	protected int width217_;

	protected int height217_;

	protected int frameAmplitude217_;

	protected string text217_;

	protected int alpha217_;

	protected MyTextLayout[] textLayout217_;

	protected string[] oldTextLayoutText217_;

	private bool isDrawed217_;

	protected bool isVisible222_;

	protected int rotRate222_;

	protected int dx222_;

	protected int dy222_;

	protected int width222_;

	protected int height222_;

	protected int frameAmplitude222_;

	protected string text222_;

	protected int alpha222_;

	protected MyTextLayout[] textLayout222_;

	protected string[] oldTextLayoutText222_;

	private bool isDrawed222_;

	protected bool isVisible69_;

	protected int rotRate69_;

	protected int dx69_;

	protected int dy69_;

	protected int width69_;

	protected int height69_;

	protected int frameAmplitude69_;

	protected int alpha69_;

	protected int u69_;

	protected int v69_;

	protected int swidth69_;

	protected int sheight69_;

	protected int imageId69_;

	protected bool isVisible21_;

	protected int rotRate21_;

	protected int dx21_;

	protected int dy21_;

	protected int width21_;

	protected int height21_;

	protected int frameAmplitude21_;

	protected string text21_;

	protected int alpha21_;

	protected MyTextLayout textLayout21_;

	protected string oldTextLayoutText21_;

	private bool isDrawed21_;

	protected List<KeyFrame> listKeyFrames84_;

	protected bool isVisible84_;

	protected int rotRate84_;

	protected int dx84_;

	protected int dy84_;

	protected int width84_;

	protected int height84_;

	protected int frameAmplitude84_;

	protected string text84_;

	protected int alpha84_;

	protected MyTextLayout textLayout84_;

	protected string oldTextLayoutText84_;

	private bool isDrawed84_;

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

	protected List<KeyFrame> listKeyFrames207_;

	protected bool isVisible207_;

	protected int rotRate207_;

	protected int dx207_;

	protected int dy207_;

	protected int width207_;

	protected int height207_;

	protected int frameAmplitude207_;

	protected int alpha207_;

	protected bool isVisible208_;

	protected int rotRate208_;

	protected int dx208_;

	protected int dy208_;

	protected int width208_;

	protected int height208_;

	protected int frameAmplitude208_;

	protected int alpha208_;

	protected int u208_;

	protected int v208_;

	protected int swidth208_;

	protected int sheight208_;

	private float patternAutoMovePlusX208_;

	private float patternAutoMovePlusY208_;

	protected int imageId208_;

	protected List<KeyFrame> listKeyFrames93_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected int alpha93_;

	protected bool isVisible185_;

	protected int rotRate185_;

	protected int dx185_;

	protected int dy185_;

	protected int width185_;

	protected int height185_;

	protected int frameAmplitude185_;

	protected int alpha185_;

	protected bool isVisible204_;

	protected int rotRate204_;

	protected int dx204_;

	protected int dy204_;

	protected int width204_;

	protected int height204_;

	protected int frameAmplitude204_;

	protected int alpha204_;

	protected bool isVisible187_;

	protected int rotRate187_;

	protected int dx187_;

	protected int dy187_;

	protected int width187_;

	protected int height187_;

	protected int frameAmplitude187_;

	protected int scale187_;

	protected int alpha187_;

	protected int frame187_;

	protected int imageId187_;

	protected int loopNum187_;

	protected int[] randImageIds187_;

	public int flipMode187_;

	protected int sebId187_;

	protected bool isVisible189_;

	protected int rotRate189_;

	protected int dx189_;

	protected int dy189_;

	protected int width189_;

	protected int height189_;

	protected int frameAmplitude189_;

	protected string text189_;

	protected int alpha189_;

	protected MyTextLayout textLayout189_;

	protected string oldTextLayoutText189_;

	private bool isDrawed189_;

	protected bool isVisible191_;

	protected int rotRate191_;

	protected int dx191_;

	protected int dy191_;

	protected int width191_;

	protected int height191_;

	protected int frameAmplitude191_;

	protected string text191_;

	protected int alpha191_;

	protected MyTextLayout textLayout191_;

	protected string oldTextLayoutText191_;

	private bool isDrawed191_;

	protected bool isVisible193_;

	protected int rotRate193_;

	protected int dx193_;

	protected int dy193_;

	protected int width193_;

	protected int height193_;

	protected int frameAmplitude193_;

	protected int scale193_;

	protected int alpha193_;

	protected int frame193_;

	protected int imageId193_;

	protected int loopNum193_;

	protected int[] randImageIds193_;

	public int flipMode193_;

	protected int sebId193_;

	protected bool isVisible195_;

	protected int rotRate195_;

	protected int dx195_;

	protected int dy195_;

	protected int width195_;

	protected int height195_;

	protected int frameAmplitude195_;

	protected int alpha195_;

	protected bool isVisible206_;

	protected int rotRate206_;

	protected int dx206_;

	protected int dy206_;

	protected int width206_;

	protected int height206_;

	protected int frameAmplitude206_;

	protected int alpha206_;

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

	protected string text199_;

	protected int alpha199_;

	protected MyTextLayout textLayout199_;

	protected string oldTextLayoutText199_;

	private bool isDrawed199_;

	protected bool isVisible201_;

	protected int rotRate201_;

	protected int dx201_;

	protected int dy201_;

	protected int width201_;

	protected int height201_;

	protected int frameAmplitude201_;

	protected string text201_;

	protected int alpha201_;

	protected MyTextLayout textLayout201_;

	protected string oldTextLayoutText201_;

	private bool isDrawed201_;

	protected bool isVisible203_;

	protected int rotRate203_;

	protected int dx203_;

	protected int dy203_;

	protected int width203_;

	protected int height203_;

	protected int frameAmplitude203_;

	protected int scale203_;

	protected int alpha203_;

	protected int frame203_;

	protected int imageId203_;

	protected int loopNum203_;

	protected int[] randImageIds203_;

	public int flipMode203_;

	protected int sebId203_;

	protected bool isVisible158_;

	protected int rotRate158_;

	protected int dx158_;

	protected int dy158_;

	protected int width158_;

	protected int height158_;

	protected int frameAmplitude158_;

	protected int alpha158_;

	protected bool isVisible212_;

	protected int rotRate212_;

	protected int dx212_;

	protected int dy212_;

	protected int width212_;

	protected int height212_;

	protected int frameAmplitude212_;

	protected int alpha212_;

	protected int u212_;

	protected int v212_;

	protected int swidth212_;

	protected int sheight212_;

	protected int imageId212_;

	protected bool isVisible211_;

	protected int rotRate211_;

	protected int dx211_;

	protected int dy211_;

	protected int width211_;

	protected int height211_;

	protected int frameAmplitude211_;

	protected string text211_;

	protected int alpha211_;

	protected MyBalloon balloon211_;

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

	protected List<KeyFrame> listKeyFrames22_;

	protected bool isVisible22_;

	protected int rotRate22_;

	protected int dx22_;

	protected int dy22_;

	protected int width22_;

	protected int height22_;

	protected int frameAmplitude22_;

	protected int alpha22_;

	protected List<KeyFrame> listKeyFrames87_;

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

	protected int imageId87_;

	protected bool isVisible160_;

	protected int rotRate160_;

	protected int dx160_;

	protected int dy160_;

	protected int width160_;

	protected int height160_;

	protected int frameAmplitude160_;

	protected int alpha160_;

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected int alpha88_;

	protected int u88_;

	protected int v88_;

	protected int swidth88_;

	protected int sheight88_;

	protected int imageId88_;

	protected bool isVisible91_;

	protected int rotRate91_;

	protected int dx91_;

	protected int dy91_;

	protected int width91_;

	protected int height91_;

	protected int frameAmplitude91_;

	protected int scale91_;

	protected int alpha91_;

	protected int frame91_;

	protected int imageId91_;

	protected int loopNum91_;

	protected int[] randImageIds91_;

	public int flipMode91_;

	protected int sebId91_;

	protected bool isVisible89_;

	protected int rotRate89_;

	protected int dx89_;

	protected int dy89_;

	protected int width89_;

	protected int height89_;

	protected int frameAmplitude89_;

	protected int alpha89_;

	protected int u89_;

	protected int v89_;

	protected int swidth89_;

	protected int sheight89_;

	protected int imageId89_;

	protected bool isVisible79_;

	protected int rotRate79_;

	protected int dx79_;

	protected int dy79_;

	protected int width79_;

	protected int height79_;

	protected int frameAmplitude79_;

	protected int scale79_;

	protected int alpha79_;

	protected int frame79_;

	protected int imageId79_;

	protected int loopNum79_;

	protected int[] randImageIds79_;

	public int flipMode79_;

	protected int sebId79_;

	protected bool isVisible81_;

	protected int rotRate81_;

	protected int dx81_;

	protected int dy81_;

	protected int width81_;

	protected int height81_;

	protected int frameAmplitude81_;

	protected string text81_;

	protected int alpha81_;

	protected MyBalloon balloon81_;

	protected bool isVisible63_;

	protected int rotRate63_;

	protected int dx63_;

	protected int dy63_;

	protected int width63_;

	protected int height63_;

	protected int frameAmplitude63_;

	protected int scale63_;

	protected int alpha63_;

	protected int frame63_;

	protected int imageId63_;

	protected int loopNum63_;

	protected int[] randImageIds63_;

	public int flipMode63_;

	protected int sebId63_;

	protected bool isVisible159_;

	protected int rotRate159_;

	protected int dx159_;

	protected int dy159_;

	protected int width159_;

	protected int height159_;

	protected int frameAmplitude159_;

	protected string text159_;

	protected int alpha159_;

	protected MyTextLayout textLayout159_;

	protected string oldTextLayoutText159_;

	private bool isDrawed159_;

	protected bool isVisible230_;

	protected int rotRate230_;

	protected int dx230_;

	protected int dy230_;

	protected int width230_;

	protected int height230_;

	protected int frameAmplitude230_;

	protected string text230_;

	protected int alpha230_;

	protected bool isVisible161_;

	protected int rotRate161_;

	protected int dx161_;

	protected int dy161_;

	protected int width161_;

	protected int height161_;

	protected int frameAmplitude161_;

	protected string text161_;

	protected int alpha161_;

	protected MyTextLayout textLayout161_;

	protected string oldTextLayoutText161_;

	private bool isDrawed161_;

	protected bool isVisible164_;

	protected int rotRate164_;

	protected int dx164_;

	protected int dy164_;

	protected int width164_;

	protected int height164_;

	protected int frameAmplitude164_;

	protected string text164_;

	protected int alpha164_;

	protected MyTextLayout textLayout164_;

	protected string oldTextLayoutText164_;

	private bool isDrawed164_;

	protected List<KeyFrame> listKeyFrames213_;

	protected bool isVisible213_;

	protected int rotRate213_;

	protected int dx213_;

	protected int dy213_;

	protected int width213_;

	protected int height213_;

	protected int frameAmplitude213_;

	protected int alpha213_;

	protected List<KeyFrame> listKeyFrames4_;

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected int alpha4_;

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

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected bool isVisible50_;

	protected int rotRate50_;

	protected int dx50_;

	protected int dy50_;

	protected int width50_;

	protected int height50_;

	protected int frameAmplitude50_;

	protected string text50_;

	protected int alpha50_;

	protected MyTextLayout textLayout50_;

	protected string oldTextLayoutText50_;

	private bool isDrawed50_;

	protected List<KeyFrame> listKeyFrames116_;

	protected bool isVisible116_;

	protected int rotRate116_;

	protected int dx116_;

	protected int dy116_;

	protected int width116_;

	protected int height116_;

	protected int frameAmplitude116_;

	protected int alpha116_;

	protected bool isVisible157_;

	protected int rotRate157_;

	protected int dx157_;

	protected int dy157_;

	protected int width157_;

	protected int height157_;

	protected int frameAmplitude157_;

	protected int alpha157_;

	protected bool isVisible124_;

	protected int rotRate124_;

	protected int dx124_;

	protected int dy124_;

	protected int width124_;

	protected int height124_;

	protected int frameAmplitude124_;

	protected int scale124_;

	protected int alpha124_;

	protected int frame124_;

	protected int imageId124_;

	protected int loopNum124_;

	protected int[] randImageIds124_;

	public int flipMode124_;

	protected int sebId124_;

	protected bool isVisible123_;

	protected int rotRate123_;

	protected int dx123_;

	protected int dy123_;

	protected int width123_;

	protected int height123_;

	protected int frameAmplitude123_;

	protected int alpha123_;

	protected bool isVisible121_;

	protected int rotRate121_;

	protected int dx121_;

	protected int dy121_;

	protected int width121_;

	protected int height121_;

	protected int frameAmplitude121_;

	protected string text121_;

	protected int alpha121_;

	protected MyTextLayout textLayout121_;

	protected string oldTextLayoutText121_;

	private bool isDrawed121_;

	protected bool isVisible118_;

	protected int rotRate118_;

	protected int dx118_;

	protected int dy118_;

	protected int width118_;

	protected int height118_;

	protected int frameAmplitude118_;

	protected string text118_;

	protected int alpha118_;

	protected MyTextLayout textLayout118_;

	protected string oldTextLayoutText118_;

	private bool isDrawed118_;

	protected bool isVisible231_;

	protected int rotRate231_;

	protected int dx231_;

	protected int dy231_;

	protected int width231_;

	protected int height231_;

	protected int frameAmplitude231_;

	protected string text231_;

	protected int alpha231_;

	protected bool isVisible120_;

	protected int rotRate120_;

	protected int dx120_;

	protected int dy120_;

	protected int width120_;

	protected int height120_;

	protected int frameAmplitude120_;

	protected string text120_;

	protected int alpha120_;

	protected bool isVisible119_;

	protected int rotRate119_;

	protected int dx119_;

	protected int dy119_;

	protected int width119_;

	protected int height119_;

	protected int frameAmplitude119_;

	protected string text119_;

	protected int alpha119_;

	protected MyTextLayout textLayout119_;

	protected string oldTextLayoutText119_;

	private bool isDrawed119_;

	protected List<KeyFrame> listKeyFrames127_;

	protected bool isVisible127_;

	protected int rotRate127_;

	protected int dx127_;

	protected int dy127_;

	protected int width127_;

	protected int height127_;

	protected int frameAmplitude127_;

	protected int alpha127_;

	protected bool isVisible129_;

	protected int rotRate129_;

	protected int dx129_;

	protected int dy129_;

	protected int width129_;

	protected int height129_;

	protected int frameAmplitude129_;

	protected int alpha129_;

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

	protected bool isVisible133_;

	protected int rotRate133_;

	protected int dx133_;

	protected int dy133_;

	protected int width133_;

	protected int height133_;

	protected int frameAmplitude133_;

	protected int alpha133_;

	protected bool isVisible137_;

	protected int rotRate137_;

	protected int dx137_;

	protected int dy137_;

	protected int width137_;

	protected int height137_;

	protected int frameAmplitude137_;

	protected string text137_;

	protected int alpha137_;

	protected MyTextLayout textLayout137_;

	protected string oldTextLayoutText137_;

	private bool isDrawed137_;

	protected bool isVisible135_;

	protected int rotRate135_;

	protected int dx135_;

	protected int dy135_;

	protected int width135_;

	protected int height135_;

	protected int frameAmplitude135_;

	protected string text135_;

	protected int alpha135_;

	protected MyTextLayout textLayout135_;

	protected string oldTextLayoutText135_;

	private bool isDrawed135_;

	protected bool isVisible141_;

	protected int rotRate141_;

	protected int dx141_;

	protected int dy141_;

	protected int width141_;

	protected int height141_;

	protected int frameAmplitude141_;

	protected string text141_;

	protected int alpha141_;

	protected MyTextLayout textLayout141_;

	protected string oldTextLayoutText141_;

	private bool isDrawed141_;

	protected List<KeyFrame> listKeyFrames143_;

	protected bool isVisible143_;

	protected int rotRate143_;

	protected int dx143_;

	protected int dy143_;

	protected int width143_;

	protected int height143_;

	protected int frameAmplitude143_;

	protected int alpha143_;

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected int alpha145_;

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected int scale147_;

	protected int alpha147_;

	protected int frame147_;

	protected int imageId147_;

	protected int loopNum147_;

	protected int[] randImageIds147_;

	public int flipMode147_;

	protected int sebId147_;

	protected bool isVisible149_;

	protected int rotRate149_;

	protected int dx149_;

	protected int dy149_;

	protected int width149_;

	protected int height149_;

	protected int frameAmplitude149_;

	protected int alpha149_;

	protected bool isVisible151_;

	protected int rotRate151_;

	protected int dx151_;

	protected int dy151_;

	protected int width151_;

	protected int height151_;

	protected int frameAmplitude151_;

	protected string text151_;

	protected int alpha151_;

	protected MyTextLayout textLayout151_;

	protected string oldTextLayoutText151_;

	private bool isDrawed151_;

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

	protected string text155_;

	protected int alpha155_;

	protected MyTextLayout textLayout155_;

	protected string oldTextLayoutText155_;

	private bool isDrawed155_;

	protected List<KeyFrame> listKeyFrames17_;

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

	protected List<KeyFrame> listKeyFrames18_;

	protected bool isVisible18_;

	protected int rotRate18_;

	protected int dx18_;

	protected int dy18_;

	protected int width18_;

	protected int height18_;

	protected int frameAmplitude18_;

	protected string text18_;

	protected int alpha18_;

	protected MyBalloon balloon18_;

	protected bool isVisible229_;

	protected int rotRate229_;

	protected int dx229_;

	protected int dy229_;

	protected int width229_;

	protected int height229_;

	protected int frameAmplitude229_;

	protected int alpha229_;

	protected int u229_;

	protected int v229_;

	protected int swidth229_;

	protected int sheight229_;

	private float patternAutoMovePlusX229_;

	private float patternAutoMovePlusY229_;

	protected int imageId229_;

	protected bool isVisible228_;

	protected int rotRate228_;

	protected int dx228_;

	protected int dy228_;

	protected int width228_;

	protected int height228_;

	protected int frameAmplitude228_;

	protected int alpha228_;

	protected int u228_;

	protected int v228_;

	protected int swidth228_;

	protected int sheight228_;

	private float patternAutoMovePlusX228_;

	private float patternAutoMovePlusY228_;

	protected int imageId228_;

	protected bool isVisible227_;

	protected int rotRate227_;

	protected int dx227_;

	protected int dy227_;

	protected int width227_;

	protected int height227_;

	protected int frameAmplitude227_;

	protected int alpha227_;

	protected int u227_;

	protected int v227_;

	protected int swidth227_;

	protected int sheight227_;

	protected int imageId227_;

	protected bool isVisible226_;

	protected int rotRate226_;

	protected int dx226_;

	protected int dy226_;

	protected int width226_;

	protected int height226_;

	protected int frameAmplitude226_;

	protected int alpha226_;

	protected int u226_;

	protected int v226_;

	protected int swidth226_;

	protected int sheight226_;

	protected int imageId226_;

	protected bool isVisible225_;

	protected int rotRate225_;

	protected int dx225_;

	protected int dy225_;

	protected int width225_;

	protected int height225_;

	protected int frameAmplitude225_;

	protected int alpha225_;

	protected int u225_;

	protected int v225_;

	protected int swidth225_;

	protected int sheight225_;

	protected int imageId225_;

	protected bool isVisible224_;

	protected int rotRate224_;

	protected int dx224_;

	protected int dy224_;

	protected int width224_;

	protected int height224_;

	protected int frameAmplitude224_;

	protected int alpha224_;

	protected int u224_;

	protected int v224_;

	protected int swidth224_;

	protected int sheight224_;

	protected int imageId224_;

	public const int ENTRY_MAX = 3;

	protected bool[] viewBuildingList_;

	protected int[] buildingSebIdList_;

	protected int[] buildingImgIdList_;

	protected string[] buildingNameList_;

	protected int[] buildingLandPriceList_;

	protected string[] buildingRankList_;

	protected string rankingName_;

	protected string townName_;

	protected int year_;

	protected string seasonName_;

	protected int popupRank_;

	protected int popupSebId_;

	protected int popupImgId_;

	protected int wallPaperY_;

	protected int[] popupShortPosList_;

	protected bool[] viewPopupShortList_;

	protected bool viewAnnouncer_;

	protected int announcerY_;

	protected int[] kiranFrameList_;

	protected int entryNum_;

	protected float buildingScale_;

	protected bool viewBest_;

	protected string[] buildingFullNameList_;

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

	protected virtual void OnDrawCitizens(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawCitizens(OnDrawData arg)
	{
	}

	private void DrawScrollList0(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
	{
	}

	protected virtual void OnDrawBackTopGround(Graphics g, int x, int y, int idByScrollList)
	{
	}

	protected virtual void OnDrawBackTopGround(OnDrawData arg)
	{
	}

	protected virtual bool IsVisibleImagePattern208(int chipX, int chipY, int maxChipX, int maxChipY)
	{
		return false;
	}

	protected virtual void OnDrawBackCountDownGround(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawBackCountDownGround(OnDrawData arg)
	{
	}

	protected virtual void OnDrawCountDown(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawCountDown(OnDrawData arg)
	{
	}

	protected virtual void OnDrawBackGround(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawBackGround(OnDrawData arg)
	{
	}

	protected virtual bool IsVisibleImagePattern229(int chipX, int chipY, int maxChipX, int maxChipY)
	{
		return false;
	}

	protected virtual bool IsVisibleImagePattern228(int chipX, int chipY, int maxChipX, int maxChipY)
	{
		return false;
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
