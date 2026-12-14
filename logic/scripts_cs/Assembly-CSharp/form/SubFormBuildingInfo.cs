using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormBuildingInfo : SubFormEx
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

	protected List<KeyFrame> listKeyFrames268_;

	protected bool isVisible268_;

	protected int rotRate268_;

	protected int dx268_;

	protected int dy268_;

	protected int width268_;

	protected int height268_;

	protected int frameAmplitude268_;

	protected int alpha268_;

	protected bool isVisible216_;

	protected int rotRate216_;

	protected int dx216_;

	protected int dy216_;

	protected int width216_;

	protected int height216_;

	protected int frameAmplitude216_;

	protected string text216_;

	protected int alpha216_;

	protected MyTextLayout textLayout216_;

	protected string oldTextLayoutText216_;

	private bool isDrawed216_;

	protected bool isVisible217_;

	protected int rotRate217_;

	protected int dx217_;

	protected int dy217_;

	protected int width217_;

	protected int height217_;

	protected int frameAmplitude217_;

	protected string text217_;

	protected int alpha217_;

	protected MyTextLayout textLayout217_;

	protected string oldTextLayoutText217_;

	private bool isDrawed217_;

	protected bool isVisible222_;

	protected int rotRate222_;

	protected int dx222_;

	protected int dy222_;

	protected int width222_;

	protected int height222_;

	protected int frameAmplitude222_;

	protected int scale222_;

	protected int alpha222_;

	protected int frame222_;

	protected int imageId222_;

	protected int loopNum222_;

	protected int[] randImageIds222_;

	public int flipMode222_;

	protected int sebId222_;

	protected bool isVisible221_;

	protected int rotRate221_;

	protected int dx221_;

	protected int dy221_;

	protected int width221_;

	protected int height221_;

	protected int frameAmplitude221_;

	protected int alpha221_;

	protected int u221_;

	protected int v221_;

	protected int swidth221_;

	protected int sheight221_;

	protected int imageId221_;

	protected bool isVisible174_;

	protected int rotRate174_;

	protected int dx174_;

	protected int dy174_;

	protected int width174_;

	protected int height174_;

	protected int frameAmplitude174_;

	protected Dictionary<int, TimeLineEventId> timeLineEventIdByScrollBar0_;

	protected TabScrollBar scrollBar0_;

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

	protected List<KeyFrame> listKeyFrames178_;

	protected bool isVisible178_;

	protected int rotRate178_;

	protected int dx178_;

	protected int dy178_;

	protected int width178_;

	protected int height178_;

	protected int frameAmplitude178_;

	protected int alpha178_;

	protected int u178_;

	protected int v178_;

	protected int swidth178_;

	protected int sheight178_;

	protected int imageId178_;

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected int alpha6_;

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

	protected int imageId177_;

	protected bool isVisible269_;

	protected int rotRate269_;

	protected int dx269_;

	protected int dy269_;

	protected int width269_;

	protected int height269_;

	protected int frameAmplitude269_;

	protected int alpha269_;

	protected bool isVisible270_;

	protected int rotRate270_;

	protected int dx270_;

	protected int dy270_;

	protected int width270_;

	protected int height270_;

	protected int frameAmplitude270_;

	protected int alpha270_;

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

	protected bool isVisible278_;

	protected int rotRate278_;

	protected int dx278_;

	protected int dy278_;

	protected int width278_;

	protected int height278_;

	protected int frameAmplitude278_;

	protected int alpha278_;

	protected bool isVisible234_;

	protected int rotRate234_;

	protected int dx234_;

	protected int dy234_;

	protected int width234_;

	protected int height234_;

	protected int frameAmplitude234_;

	protected int scale234_;

	protected int alpha234_;

	protected int frame234_;

	protected int imageId234_;

	protected int loopNum234_;

	protected int[] randImageIds234_;

	public int flipMode234_;

	protected int sebId234_;

	protected bool isVisible235_;

	protected int rotRate235_;

	protected int dx235_;

	protected int dy235_;

	protected int width235_;

	protected int height235_;

	protected int frameAmplitude235_;

	protected string text235_;

	protected int alpha235_;

	protected MyTextLayout textLayout235_;

	protected string oldTextLayoutText235_;

	private bool isDrawed235_;

	protected bool isVisible277_;

	protected int rotRate277_;

	protected int dx277_;

	protected int dy277_;

	protected int width277_;

	protected int height277_;

	protected int frameAmplitude277_;

	protected int alpha277_;

	protected bool isVisible274_;

	protected int rotRate274_;

	protected int dx274_;

	protected int dy274_;

	protected int width274_;

	protected int height274_;

	protected int frameAmplitude274_;

	protected int scale274_;

	protected int alpha274_;

	protected int frame274_;

	protected int imageId274_;

	protected int loopNum274_;

	protected int[] randImageIds274_;

	public int flipMode274_;

	protected int sebId274_;

	protected bool isVisible276_;

	protected int rotRate276_;

	protected int dx276_;

	protected int dy276_;

	protected int width276_;

	protected int height276_;

	protected int frameAmplitude276_;

	protected string text276_;

	protected int alpha276_;

	protected MyTextLayout textLayout276_;

	protected string oldTextLayoutText276_;

	private bool isDrawed276_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected int alpha23_;

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected string text24_;

	protected int alpha24_;

	protected MyTextLayout textLayout24_;

	protected string oldTextLayoutText24_;

	private bool isDrawed24_;

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected string text145_;

	protected int alpha145_;

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected int alpha26_;

	protected bool isVisible144_;

	protected int rotRate144_;

	protected int dx144_;

	protected int dy144_;

	protected int width144_;

	protected int height144_;

	protected int frameAmplitude144_;

	protected string text144_;

	protected int alpha144_;

	protected MyTextLayout textLayout144_;

	protected string oldTextLayoutText144_;

	private bool isDrawed144_;

	protected bool isVisible260_;

	protected int rotRate260_;

	protected int dx260_;

	protected int dy260_;

	protected int width260_;

	protected int height260_;

	protected int frameAmplitude260_;

	protected int alpha260_;

	protected bool isVisible267_;

	protected int rotRate267_;

	protected int dx267_;

	protected int dy267_;

	protected int width267_;

	protected int height267_;

	protected int frameAmplitude267_;

	protected string text267_;

	protected int alpha267_;

	protected MyTextLayout textLayout267_;

	protected string oldTextLayoutText267_;

	private bool isDrawed267_;

	protected bool isVisible33_;

	protected int rotRate33_;

	protected int dx33_;

	protected int dy33_;

	protected int width33_;

	protected int height33_;

	protected int frameAmplitude33_;

	protected int alpha33_;

	protected int u33_;

	protected int v33_;

	protected int swidth33_;

	protected int sheight33_;

	public Gauge gauge33_;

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

	protected bool isVisible232_;

	protected int rotRate232_;

	protected int dx232_;

	protected int dy232_;

	protected int width232_;

	protected int height232_;

	protected int frameAmplitude232_;

	protected string text232_;

	protected int alpha232_;

	protected MyTextLayout textLayout232_;

	protected string oldTextLayoutText232_;

	private bool isDrawed232_;

	protected bool isVisible31_;

	protected int rotRate31_;

	protected int dx31_;

	protected int dy31_;

	protected int width31_;

	protected int height31_;

	protected int frameAmplitude31_;

	protected string text31_;

	protected int alpha31_;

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

	protected bool isVisible37_;

	protected int rotRate37_;

	protected int dx37_;

	protected int dy37_;

	protected int width37_;

	protected int height37_;

	protected int frameAmplitude37_;

	protected int alpha37_;

	protected bool isVisible38_;

	protected int rotRate38_;

	protected int dx38_;

	protected int dy38_;

	protected int width38_;

	protected int height38_;

	protected int frameAmplitude38_;

	protected string text38_;

	protected int alpha38_;

	protected MyTextLayout textLayout38_;

	protected string oldTextLayoutText38_;

	private bool isDrawed38_;

	protected bool isVisible146_;

	protected int rotRate146_;

	protected int dx146_;

	protected int dy146_;

	protected int width146_;

	protected int height146_;

	protected int frameAmplitude146_;

	protected string text146_;

	protected int alpha146_;

	protected bool isVisible138_;

	protected int rotRate138_;

	protected int dx138_;

	protected int dy138_;

	protected int width138_;

	protected int height138_;

	protected int frameAmplitude138_;

	protected string text138_;

	protected int alpha138_;

	protected MyTextLayout textLayout138_;

	protected string oldTextLayoutText138_;

	private bool isDrawed138_;

	protected bool isVisible150_;

	protected int rotRate150_;

	protected int dx150_;

	protected int dy150_;

	protected int width150_;

	protected int height150_;

	protected int frameAmplitude150_;

	protected string text150_;

	protected int alpha150_;

	protected bool isVisible127_;

	protected int rotRate127_;

	protected int dx127_;

	protected int dy127_;

	protected int width127_;

	protected int height127_;

	protected int frameAmplitude127_;

	protected int alpha127_;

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

	protected bool isVisible261_;

	protected int rotRate261_;

	protected int dx261_;

	protected int dy261_;

	protected int width261_;

	protected int height261_;

	protected int frameAmplitude261_;

	protected int alpha261_;

	protected bool isVisible263_;

	protected int rotRate263_;

	protected int dx263_;

	protected int dy263_;

	protected int width263_;

	protected int height263_;

	protected int frameAmplitude263_;

	protected string text263_;

	protected int alpha263_;

	protected MyTextLayout textLayout263_;

	protected string oldTextLayoutText263_;

	private bool isDrawed263_;

	protected bool isVisible262_;

	protected int rotRate262_;

	protected int dx262_;

	protected int dy262_;

	protected int width262_;

	protected int height262_;

	protected int frameAmplitude262_;

	protected int alpha262_;

	protected bool isVisible265_;

	protected int rotRate265_;

	protected int dx265_;

	protected int dy265_;

	protected int width265_;

	protected int height265_;

	protected int frameAmplitude265_;

	protected string text265_;

	protected int alpha265_;

	protected MyTextLayout textLayout265_;

	protected string oldTextLayoutText265_;

	private bool isDrawed265_;

	protected bool isVisible28_;

	protected int rotRate28_;

	protected int dx28_;

	protected int dy28_;

	protected int width28_;

	protected int height28_;

	protected int frameAmplitude28_;

	protected string text28_;

	protected int alpha28_;

	protected MyTextLayout textLayout28_;

	protected string oldTextLayoutText28_;

	private bool isDrawed28_;

	protected bool isVisible151_;

	protected int rotRate151_;

	protected int dx151_;

	protected int dy151_;

	protected int width151_;

	protected int height151_;

	protected int frameAmplitude151_;

	protected string text151_;

	protected int alpha151_;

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

	protected bool isVisible180_;

	protected int rotRate180_;

	protected int dx180_;

	protected int dy180_;

	protected int width180_;

	protected int height180_;

	protected int frameAmplitude180_;

	protected int alpha180_;

	protected int u180_;

	protected int v180_;

	protected int swidth180_;

	protected int sheight180_;

	protected int imageId180_;

	protected bool isVisible181_;

	protected int rotRate181_;

	protected int dx181_;

	protected int dy181_;

	protected int width181_;

	protected int height181_;

	protected int frameAmplitude181_;

	protected string text181_;

	protected int alpha181_;

	protected MyTextLayout textLayout181_;

	protected string oldTextLayoutText181_;

	private bool isDrawed181_;

	protected bool isVisible223_;

	protected int rotRate223_;

	protected int dx223_;

	protected int dy223_;

	protected int width223_;

	protected int height223_;

	protected int frameAmplitude223_;

	protected int alpha223_;

	protected List<KeyFrame> listKeyFrames179_;

	protected bool isVisible179_;

	protected int rotRate179_;

	protected int dx179_;

	protected int dy179_;

	protected int width179_;

	protected int height179_;

	protected int frameAmplitude179_;

	protected int alpha179_;

	protected int u179_;

	protected int v179_;

	protected int swidth179_;

	protected int sheight179_;

	protected int imageId179_;

	protected bool isVisible70_;

	protected int rotRate70_;

	protected int dx70_;

	protected int dy70_;

	protected int width70_;

	protected int height70_;

	protected int frameAmplitude70_;

	protected string text70_;

	protected int alpha70_;

	protected bool isVisible134_;

	protected int rotRate134_;

	protected int dx134_;

	protected int dy134_;

	protected int width134_;

	protected int height134_;

	protected int frameAmplitude134_;

	protected int alpha134_;

	protected bool isVisible136_;

	protected int rotRate136_;

	protected int dx136_;

	protected int dy136_;

	protected int width136_;

	protected int height136_;

	protected int frameAmplitude136_;

	protected string text136_;

	protected int alpha136_;

	protected bool isVisible135_;

	protected int rotRate135_;

	protected int dx135_;

	protected int dy135_;

	protected int width135_;

	protected int height135_;

	protected int frameAmplitude135_;

	protected ScrollList scrollList1_;

	protected bool isEnableScrollListKeyInput1_;

	protected int mouseOverId135_;

	protected bool isVisible152_;

	protected int rotRate152_;

	protected int dx152_;

	protected int dy152_;

	protected int width152_;

	protected int height152_;

	protected int frameAmplitude152_;

	protected int scale152_;

	protected int alpha152_;

	protected int frame152_;

	protected int imageId152_;

	protected int loopNum152_;

	protected int[] randImageIds152_;

	public int flipMode152_;

	protected int sebId152_;

	protected bool isVisible137_;

	protected int rotRate137_;

	protected int dx137_;

	protected int dy137_;

	protected int width137_;

	protected int height137_;

	protected int frameAmplitude137_;

	protected string text137_;

	protected int alpha137_;

	protected MyTextLayout[] textLayout137_;

	protected string[] oldTextLayoutText137_;

	private bool isDrawed137_;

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

	protected bool isVisible119_;

	protected int rotRate119_;

	protected int dx119_;

	protected int dy119_;

	protected int width119_;

	protected int height119_;

	protected int frameAmplitude119_;

	protected string text119_;

	protected int alpha119_;

	protected bool isVisible71_;

	protected int rotRate71_;

	protected int dx71_;

	protected int dy71_;

	protected int width71_;

	protected int height71_;

	protected int frameAmplitude71_;

	protected int alpha71_;

	protected bool isVisible84_;

	protected int rotRate84_;

	protected int dx84_;

	protected int dy84_;

	protected int width84_;

	protected int height84_;

	protected int frameAmplitude84_;

	protected int scale84_;

	protected int alpha84_;

	protected int frame84_;

	protected int imageId84_;

	protected int loopNum84_;

	protected int[] randImageIds84_;

	public int flipMode84_;

	protected int sebId84_;

	protected bool isVisible85_;

	protected int rotRate85_;

	protected int dx85_;

	protected int dy85_;

	protected int width85_;

	protected int height85_;

	protected int frameAmplitude85_;

	protected int alpha85_;

	protected bool isVisible86_;

	protected int rotRate86_;

	protected int dx86_;

	protected int dy86_;

	protected int width86_;

	protected int height86_;

	protected int frameAmplitude86_;

	protected string text86_;

	protected int alpha86_;

	protected MyTextLayout textLayout86_;

	protected string oldTextLayoutText86_;

	private bool isDrawed86_;

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected int alpha88_;

	protected bool isVisible90_;

	protected int rotRate90_;

	protected int dx90_;

	protected int dy90_;

	protected int width90_;

	protected int height90_;

	protected int frameAmplitude90_;

	protected int scale90_;

	protected int alpha90_;

	protected int frame90_;

	protected int imageId90_;

	protected int loopNum90_;

	protected int[] randImageIds90_;

	public int flipMode90_;

	protected int sebId90_;

	protected bool isVisible92_;

	protected int rotRate92_;

	protected int dx92_;

	protected int dy92_;

	protected int width92_;

	protected int height92_;

	protected int frameAmplitude92_;

	protected int alpha92_;

	protected bool isVisible94_;

	protected int rotRate94_;

	protected int dx94_;

	protected int dy94_;

	protected int width94_;

	protected int height94_;

	protected int frameAmplitude94_;

	protected string text94_;

	protected int alpha94_;

	protected MyTextLayout textLayout94_;

	protected string oldTextLayoutText94_;

	private bool isDrawed94_;

	protected bool isVisible96_;

	protected int rotRate96_;

	protected int dx96_;

	protected int dy96_;

	protected int width96_;

	protected int height96_;

	protected int frameAmplitude96_;

	protected int alpha96_;

	protected bool isVisible98_;

	protected int rotRate98_;

	protected int dx98_;

	protected int dy98_;

	protected int width98_;

	protected int height98_;

	protected int frameAmplitude98_;

	protected int scale98_;

	protected int alpha98_;

	protected int frame98_;

	protected int imageId98_;

	protected int loopNum98_;

	protected int[] randImageIds98_;

	public int flipMode98_;

	protected int sebId98_;

	protected bool isVisible100_;

	protected int rotRate100_;

	protected int dx100_;

	protected int dy100_;

	protected int width100_;

	protected int height100_;

	protected int frameAmplitude100_;

	protected int alpha100_;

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

	protected string text110_;

	protected int alpha110_;

	protected MyTextLayout textLayout110_;

	protected string oldTextLayoutText110_;

	private bool isDrawed110_;

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected int alpha42_;

	protected bool isVisible45_;

	protected int rotRate45_;

	protected int dx45_;

	protected int dy45_;

	protected int width45_;

	protected int height45_;

	protected int frameAmplitude45_;

	protected int alpha45_;

	protected bool isVisible47_;

	protected int rotRate47_;

	protected int dx47_;

	protected int dy47_;

	protected int width47_;

	protected int height47_;

	protected int frameAmplitude47_;

	protected int alpha47_;

	protected bool isVisible49_;

	protected int rotRate49_;

	protected int dx49_;

	protected int dy49_;

	protected int width49_;

	protected int height49_;

	protected int frameAmplitude49_;

	protected int alpha49_;

	protected bool isVisible55_;

	protected int rotRate55_;

	protected int dx55_;

	protected int dy55_;

	protected int width55_;

	protected int height55_;

	protected int frameAmplitude55_;

	protected int scale55_;

	protected int alpha55_;

	protected int frame55_;

	protected int imageId55_;

	protected int loopNum55_;

	protected int[] randImageIds55_;

	public int flipMode55_;

	protected int sebId55_;

	protected bool isVisible62_;

	protected int rotRate62_;

	protected int dx62_;

	protected int dy62_;

	protected int width62_;

	protected int height62_;

	protected int frameAmplitude62_;

	protected int alpha62_;

	protected bool isVisible69_;

	protected int rotRate69_;

	protected int dx69_;

	protected int dy69_;

	protected int width69_;

	protected int height69_;

	protected int frameAmplitude69_;

	protected string text69_;

	protected int alpha69_;

	protected MyTextLayout textLayout69_;

	protected string oldTextLayoutText69_;

	private bool isDrawed69_;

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

	protected bool isVisible60_;

	protected int rotRate60_;

	protected int dx60_;

	protected int dy60_;

	protected int width60_;

	protected int height60_;

	protected int frameAmplitude60_;

	protected int alpha60_;

	protected bool isVisible67_;

	protected int rotRate67_;

	protected int dx67_;

	protected int dy67_;

	protected int width67_;

	protected int height67_;

	protected int frameAmplitude67_;

	protected string text67_;

	protected int alpha67_;

	protected MyTextLayout textLayout67_;

	protected string oldTextLayoutText67_;

	private bool isDrawed67_;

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

	protected bool isVisible58_;

	protected int rotRate58_;

	protected int dx58_;

	protected int dy58_;

	protected int width58_;

	protected int height58_;

	protected int frameAmplitude58_;

	protected int alpha58_;

	protected bool isVisible65_;

	protected int rotRate65_;

	protected int dx65_;

	protected int dy65_;

	protected int width65_;

	protected int height65_;

	protected int frameAmplitude65_;

	protected string text65_;

	protected int alpha65_;

	protected MyTextLayout textLayout65_;

	protected string oldTextLayoutText65_;

	private bool isDrawed65_;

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

	protected bool isVisible56_;

	protected int rotRate56_;

	protected int dx56_;

	protected int dy56_;

	protected int width56_;

	protected int height56_;

	protected int frameAmplitude56_;

	protected int alpha56_;

	protected bool isVisible63_;

	protected int rotRate63_;

	protected int dx63_;

	protected int dy63_;

	protected int width63_;

	protected int height63_;

	protected int frameAmplitude63_;

	protected string text63_;

	protected int alpha63_;

	protected MyTextLayout textLayout63_;

	protected string oldTextLayoutText63_;

	private bool isDrawed63_;

	protected bool isVisible218_;

	protected int rotRate218_;

	protected int dx218_;

	protected int dy218_;

	protected int width218_;

	protected int height218_;

	protected int frameAmplitude218_;

	protected string text218_;

	protected int alpha218_;

	protected MyTextLayout textLayout218_;

	protected string oldTextLayoutText218_;

	private bool isDrawed218_;

	protected bool isVisible257_;

	protected int rotRate257_;

	protected int dx257_;

	protected int dy257_;

	protected int width257_;

	protected int height257_;

	protected int frameAmplitude257_;

	protected string text257_;

	protected int alpha257_;

	protected MyTextLayout textLayout257_;

	protected string oldTextLayoutText257_;

	private bool isDrawed257_;

	protected List<KeyFrame> listKeyFrames183_;

	protected bool isVisible183_;

	protected int rotRate183_;

	protected int dx183_;

	protected int dy183_;

	protected int width183_;

	protected int height183_;

	protected int frameAmplitude183_;

	protected int alpha183_;

	protected int u183_;

	protected int v183_;

	protected int swidth183_;

	protected int sheight183_;

	protected int imageId183_;

	protected bool isVisible254_;

	protected int rotRate254_;

	protected int dx254_;

	protected int dy254_;

	protected int width254_;

	protected int height254_;

	protected int frameAmplitude254_;

	protected int alpha254_;

	protected bool isVisible185_;

	protected int rotRate185_;

	protected int dx185_;

	protected int dy185_;

	protected int width185_;

	protected int height185_;

	protected int frameAmplitude185_;

	protected string text185_;

	protected int alpha185_;

	protected MyTextLayout textLayout185_;

	protected string oldTextLayoutText185_;

	private bool isDrawed185_;

	protected bool isVisible203_;

	protected int rotRate203_;

	protected int dx203_;

	protected int dy203_;

	protected int width203_;

	protected int height203_;

	protected int frameAmplitude203_;

	protected int alpha203_;

	protected int u203_;

	protected int v203_;

	protected int swidth203_;

	protected int sheight203_;

	protected int imageId203_;

	protected bool isVisible210_;

	protected int rotRate210_;

	protected int dx210_;

	protected int dy210_;

	protected int width210_;

	protected int height210_;

	protected int frameAmplitude210_;

	protected int alpha210_;

	protected int u210_;

	protected int v210_;

	protected int swidth210_;

	protected int sheight210_;

	public Gauge gauge210_;

	protected bool isVisible209_;

	protected int rotRate209_;

	protected int dx209_;

	protected int dy209_;

	protected int width209_;

	protected int height209_;

	protected int frameAmplitude209_;

	protected int alpha209_;

	protected int u209_;

	protected int v209_;

	protected int swidth209_;

	protected int sheight209_;

	public Gauge gauge209_;

	protected bool isVisible279_;

	protected int rotRate279_;

	protected int dx279_;

	protected int dy279_;

	protected int width279_;

	protected int height279_;

	protected int frameAmplitude279_;

	protected int scale279_;

	protected int alpha279_;

	protected int frame279_;

	protected int imageId279_;

	protected int loopNum279_;

	protected int[] randImageIds279_;

	public int flipMode279_;

	protected int sebId279_;

	protected bool isVisible282_;

	protected int rotRate282_;

	protected int dx282_;

	protected int dy282_;

	protected int width282_;

	protected int height282_;

	protected int frameAmplitude282_;

	protected int scale282_;

	protected int alpha282_;

	protected int frame282_;

	protected int imageId282_;

	protected int loopNum282_;

	protected int[] randImageIds282_;

	public int flipMode282_;

	protected int sebId282_;

	protected bool isVisible205_;

	protected int rotRate205_;

	protected int dx205_;

	protected int dy205_;

	protected int width205_;

	protected int height205_;

	protected int frameAmplitude205_;

	protected int alpha205_;

	protected int u205_;

	protected int v205_;

	protected int swidth205_;

	protected int sheight205_;

	protected int imageId205_;

	protected bool isVisible211_;

	protected int rotRate211_;

	protected int dx211_;

	protected int dy211_;

	protected int width211_;

	protected int height211_;

	protected int frameAmplitude211_;

	protected int alpha211_;

	protected int u211_;

	protected int v211_;

	protected int swidth211_;

	protected int sheight211_;

	public Gauge gauge211_;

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

	public Gauge gauge212_;

	protected bool isVisible280_;

	protected int rotRate280_;

	protected int dx280_;

	protected int dy280_;

	protected int width280_;

	protected int height280_;

	protected int frameAmplitude280_;

	protected int scale280_;

	protected int alpha280_;

	protected int frame280_;

	protected int imageId280_;

	protected int loopNum280_;

	protected int[] randImageIds280_;

	public int flipMode280_;

	protected int sebId280_;

	protected bool isVisible283_;

	protected int rotRate283_;

	protected int dx283_;

	protected int dy283_;

	protected int width283_;

	protected int height283_;

	protected int frameAmplitude283_;

	protected int scale283_;

	protected int alpha283_;

	protected int frame283_;

	protected int imageId283_;

	protected int loopNum283_;

	protected int[] randImageIds283_;

	public int flipMode283_;

	protected int sebId283_;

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

	protected bool isVisible213_;

	protected int rotRate213_;

	protected int dx213_;

	protected int dy213_;

	protected int width213_;

	protected int height213_;

	protected int frameAmplitude213_;

	protected int alpha213_;

	protected int u213_;

	protected int v213_;

	protected int swidth213_;

	protected int sheight213_;

	public Gauge gauge213_;

	protected bool isVisible214_;

	protected int rotRate214_;

	protected int dx214_;

	protected int dy214_;

	protected int width214_;

	protected int height214_;

	protected int frameAmplitude214_;

	protected int alpha214_;

	protected int u214_;

	protected int v214_;

	protected int swidth214_;

	protected int sheight214_;

	public Gauge gauge214_;

	protected bool isVisible281_;

	protected int rotRate281_;

	protected int dx281_;

	protected int dy281_;

	protected int width281_;

	protected int height281_;

	protected int frameAmplitude281_;

	protected int scale281_;

	protected int alpha281_;

	protected int frame281_;

	protected int imageId281_;

	protected int loopNum281_;

	protected int[] randImageIds281_;

	public int flipMode281_;

	protected int sebId281_;

	protected bool isVisible284_;

	protected int rotRate284_;

	protected int dx284_;

	protected int dy284_;

	protected int width284_;

	protected int height284_;

	protected int frameAmplitude284_;

	protected int scale284_;

	protected int alpha284_;

	protected int frame284_;

	protected int imageId284_;

	protected int loopNum284_;

	protected int[] randImageIds284_;

	public int flipMode284_;

	protected int sebId284_;

	protected bool isVisible256_;

	protected int rotRate256_;

	protected int dx256_;

	protected int dy256_;

	protected int width256_;

	protected int height256_;

	protected int frameAmplitude256_;

	protected string text256_;

	protected int alpha256_;

	protected MyTextLayout textLayout256_;

	protected string oldTextLayoutText256_;

	private bool isDrawed256_;

	protected bool isVisible225_;

	protected int rotRate225_;

	protected int dx225_;

	protected int dy225_;

	protected int width225_;

	protected int height225_;

	protected int frameAmplitude225_;

	protected string text225_;

	protected int alpha225_;

	protected MyTextLayout textLayout225_;

	protected string oldTextLayoutText225_;

	private bool isDrawed225_;

	protected bool isVisible172_;

	protected int rotRate172_;

	protected int dx172_;

	protected int dy172_;

	protected int width172_;

	protected int height172_;

	protected int frameAmplitude172_;

	protected int scale172_;

	protected int alpha172_;

	protected int frame172_;

	protected int imageId172_;

	protected int loopNum172_;

	protected int[] randImageIds172_;

	public int flipMode172_;

	protected int sebId172_;

	protected bool isVisible173_;

	protected int rotRate173_;

	protected int dx173_;

	protected int dy173_;

	protected int width173_;

	protected int height173_;

	protected int frameAmplitude173_;

	protected int scale173_;

	protected int alpha173_;

	protected int frame173_;

	protected int imageId173_;

	protected int loopNum173_;

	protected int[] randImageIds173_;

	public int flipMode173_;

	protected int sebId173_;

	protected bool isVisible233_;

	protected int rotRate233_;

	protected int dx233_;

	protected int dy233_;

	protected int width233_;

	protected int height233_;

	protected int frameAmplitude233_;

	protected string text233_;

	protected int alpha233_;

	protected MyTextLayout textLayout233_;

	protected string oldTextLayoutText233_;

	private bool isDrawed233_;

	protected List<KeyFrame> listKeyFrames236_;

	protected bool isVisible236_;

	protected int rotRate236_;

	protected int dx236_;

	protected int dy236_;

	protected int width236_;

	protected int height236_;

	protected int frameAmplitude236_;

	protected int alpha236_;

	protected int u236_;

	protected int v236_;

	protected int swidth236_;

	protected int sheight236_;

	protected int imageId236_;

	protected bool isVisible237_;

	protected int rotRate237_;

	protected int dx237_;

	protected int dy237_;

	protected int width237_;

	protected int height237_;

	protected int frameAmplitude237_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId237_;

	protected bool isVisible253_;

	protected int rotRate253_;

	protected int dx253_;

	protected int dy253_;

	protected int width253_;

	protected int height253_;

	protected int frameAmplitude253_;

	protected int scale253_;

	protected int alpha253_;

	protected int frame253_;

	protected int imageId253_;

	protected int loopNum253_;

	protected int[] randImageIds253_;

	public int flipMode253_;

	protected int sebId253_;

	protected bool isVisible240_;

	protected int rotRate240_;

	protected int dx240_;

	protected int dy240_;

	protected int width240_;

	protected int height240_;

	protected int frameAmplitude240_;

	protected int scale240_;

	protected int alpha240_;

	protected int frame240_;

	protected int imageId240_;

	protected int loopNum240_;

	protected int[] randImageIds240_;

	public int flipMode240_;

	protected int sebId240_;

	protected bool isVisible238_;

	protected int rotRate238_;

	protected int dx238_;

	protected int dy238_;

	protected int width238_;

	protected int height238_;

	protected int frameAmplitude238_;

	protected string text238_;

	protected int alpha238_;

	protected MyTextLayout[] textLayout238_;

	protected string[] oldTextLayoutText238_;

	private bool isDrawed238_;

	protected bool isVisible247_;

	protected int rotRate247_;

	protected int dx247_;

	protected int dy247_;

	protected int width247_;

	protected int height247_;

	protected int frameAmplitude247_;

	protected string text247_;

	protected int alpha247_;

	protected MyTextLayout[] textLayout247_;

	protected string[] oldTextLayoutText247_;

	private bool isDrawed247_;

	protected bool isVisible246_;

	protected int rotRate246_;

	protected int dx246_;

	protected int dy246_;

	protected int width246_;

	protected int height246_;

	protected int frameAmplitude246_;

	protected string text246_;

	protected int alpha246_;

	protected bool isVisible251_;

	protected int rotRate251_;

	protected int dx251_;

	protected int dy251_;

	protected int width251_;

	protected int height251_;

	protected int frameAmplitude251_;

	protected int alpha251_;

	protected bool isVisible249_;

	protected int rotRate249_;

	protected int dx249_;

	protected int dy249_;

	protected int width249_;

	protected int height249_;

	protected int frameAmplitude249_;

	protected int scale249_;

	protected int alpha249_;

	protected int frame249_;

	protected int imageId249_;

	protected int loopNum249_;

	protected int[] randImageIds249_;

	public int flipMode249_;

	protected int sebId249_;

	protected bool isVisible252_;

	protected int rotRate252_;

	protected int dx252_;

	protected int dy252_;

	protected int width252_;

	protected int height252_;

	protected int frameAmplitude252_;

	protected string text252_;

	protected int alpha252_;

	protected MyTextLayout[] textLayout252_;

	protected string[] oldTextLayoutText252_;

	private bool isDrawed252_;

	protected bool isVisible258_;

	protected int rotRate258_;

	protected int dx258_;

	protected int dy258_;

	protected int width258_;

	protected int height258_;

	protected int frameAmplitude258_;

	protected string text258_;

	protected int alpha258_;

	protected MyTextLayout textLayout258_;

	protected string oldTextLayoutText258_;

	private bool isDrawed258_;

	protected List<KeyFrame> listKeyFrames250_;

	protected bool isVisible250_;

	protected int rotRate250_;

	protected int dx250_;

	protected int dy250_;

	protected int width250_;

	protected int height250_;

	protected int frameAmplitude250_;

	protected string text250_;

	protected int alpha250_;

	protected MyTextLayout textLayout250_;

	protected string oldTextLayoutText250_;

	private bool isDrawed250_;

	protected List<KeyFrame> listKeyFrames271_;

	protected bool isVisible271_;

	protected int rotRate271_;

	protected int dx271_;

	protected int dy271_;

	protected int width271_;

	protected int height271_;

	protected int frameAmplitude271_;

	protected int alpha271_;

	protected string buildingName_;

	protected int buildingImgId_;

	protected int buildingSebId_;

	protected string buildingIntro_;

	protected int buildingSalary_;

	protected int buildingVisitPrice_;

	protected int buildingVisitPriceWorkerBonus_;

	protected int buildingVisitPricePopularBonus_;

	protected int buildingLandPrice_;

	protected int buildingCost_;

	protected string buildingLevel_;

	protected float buildingExpGauge_;

	protected int buildingRemainExp_;

	protected int buildingPopular_;

	protected string[] buildingParamNameList_;

	protected int[] buildingAddParamValueList_;

	protected string[] buildingPointNameList_;

	protected int[] buildingAddPointValueList_;

	protected int buildingYearlyVisit_;

	protected int buildingYearlySales_;

	protected string[] productNameList_;

	protected int[] productSalesRateList_;

	protected bool hasProduct_;

	protected int buildingLandPriceMax_;

	protected int buildingPopularMax_;

	protected bool isPossibleRebuilding_;

	protected int buildingBigPurchaseRate_;

	protected bool isCategoryShop_;

	protected bool isBuildingLandPriceMax_;

	protected bool isBuildingPopularMax_;

	protected int[] productIconFrameList_;

	protected bool isWeekday_;

	protected bool isWeekend_;

	protected int rank_;

	protected bool viewHobbyIcon_;

	protected int hobbyIconFrame_;

	protected float[] chemistryManGaugeList_;

	protected float[] chemistryWomanGaugeList_;

	protected int scrollMax_;

	protected string workerName_;

	protected bool[] viewBuildingPointList_;

	protected bool[] viewBuildingParamList_;

	protected bool[] isProductLockList_;

	protected int[] productLockLevelList_;

	protected bool isWorkerLock_;

	protected int workerHeadImgId_;

	protected bool viewWorker_;

	protected int itemNum_;

	protected bool isBuildingLevelLock_;

	protected bool isWorkOnly_;

	protected bool isVisitOnly_;

	protected bool hasBuildingLevel_;

	protected string hobbyName_;

	protected int expParamId_;

	protected int expParamValue_;

	protected bool[] isTargetCompleteList_;

	protected string[] targetNameList_;

	protected string[] targetResultList_;

	protected int[] targetCondValueList_;

	protected int[] targetCondMaxList_;

	protected bool isTargetListZero_;

	protected int[] targetIconFrameList_;

	protected float buildingScale_;

	protected string buildingBaseName_;

	protected bool isPossibleRecruit_;

	protected bool viewWorkerTouch_;

	protected string landPriceText_;

	protected string popularText_;

	protected string bigPurchaseText_;

	protected string buildingVisitPriceText_;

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

	protected virtual void OnDrawGround(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawGround(OnDrawData arg)
	{
	}

	private void DrawScrollList1(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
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
