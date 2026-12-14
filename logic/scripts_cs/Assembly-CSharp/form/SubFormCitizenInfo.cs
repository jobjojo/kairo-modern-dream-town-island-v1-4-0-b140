using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormCitizenInfo : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		p4 = 3,
		p5 = 4,
		p6 = 5,
		MAX_ID = 6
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

	protected List<KeyFrame> listKeyFrames142_;

	protected bool isVisible142_;

	protected int rotRate142_;

	protected int dx142_;

	protected int dy142_;

	protected int width142_;

	protected int height142_;

	protected int frameAmplitude142_;

	protected int alpha142_;

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected string text6_;

	protected int alpha6_;

	protected MyTextLayout textLayout6_;

	protected string oldTextLayoutText6_;

	private bool isDrawed6_;

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected string text145_;

	protected int alpha145_;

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

	protected bool isVisible144_;

	protected int rotRate144_;

	protected int dx144_;

	protected int dy144_;

	protected int width144_;

	protected int height144_;

	protected int frameAmplitude144_;

	protected int scale144_;

	protected int alpha144_;

	protected int frame144_;

	protected int imageId144_;

	protected int loopNum144_;

	protected int[] randImageIds144_;

	public int flipMode144_;

	protected int sebId144_;

	protected bool isVisible235_;

	protected int rotRate235_;

	protected int dx235_;

	protected int dy235_;

	protected int width235_;

	protected int height235_;

	protected int frameAmplitude235_;

	protected int scale235_;

	protected int alpha235_;

	protected int frame235_;

	protected int imageId235_;

	protected int loopNum235_;

	protected int[] randImageIds235_;

	public int flipMode235_;

	protected int sebId235_;

	protected List<KeyFrame> listKeyFrames334_;

	protected bool isVisible334_;

	protected int rotRate334_;

	protected int dx334_;

	protected int dy334_;

	protected int width334_;

	protected int height334_;

	protected int frameAmplitude334_;

	protected int scale334_;

	protected int alpha334_;

	protected int frame334_;

	protected int imageId334_;

	protected int loopNum334_;

	protected int[] randImageIds334_;

	public int flipMode334_;

	protected int sebId334_;

	protected bool isVisible166_;

	protected int rotRate166_;

	protected int dx166_;

	protected int dy166_;

	protected int width166_;

	protected int height166_;

	protected int frameAmplitude166_;

	protected int alpha166_;

	protected int u166_;

	protected int v166_;

	protected int swidth166_;

	protected int sheight166_;

	protected int imageId166_;

	protected List<KeyFrame> listKeyFrames4_;

	protected bool isVisible4_;

	protected int rotRate4_;

	protected int dx4_;

	protected int dy4_;

	protected int width4_;

	protected int height4_;

	protected int frameAmplitude4_;

	protected int alpha4_;

	protected bool isVisible360_;

	protected int rotRate360_;

	protected int dx360_;

	protected int dy360_;

	protected int width360_;

	protected int height360_;

	protected int frameAmplitude360_;

	protected int alpha360_;

	protected int u360_;

	protected int v360_;

	protected int swidth360_;

	protected int sheight360_;

	protected int imageId360_;

	protected bool isVisible358_;

	protected int rotRate358_;

	protected int dx358_;

	protected int dy358_;

	protected int width358_;

	protected int height358_;

	protected int frameAmplitude358_;

	protected int alpha358_;

	protected int u358_;

	protected int v358_;

	protected int swidth358_;

	protected int sheight358_;

	public Gauge gauge358_;

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected ScrollList scrollList2_;

	protected bool isEnableScrollListKeyInput2_;

	protected int mouseOverId42_;

	protected bool isVisible43_;

	protected int rotRate43_;

	protected int dx43_;

	protected int dy43_;

	protected int width43_;

	protected int height43_;

	protected int frameAmplitude43_;

	protected int alpha43_;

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

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected int scale48_;

	protected int alpha48_;

	protected int frame48_;

	protected int imageId48_;

	protected int loopNum48_;

	protected int[] randImageIds48_;

	public int flipMode48_;

	protected int sebId48_;

	protected bool isVisible169_;

	protected int rotRate169_;

	protected int dx169_;

	protected int dy169_;

	protected int width169_;

	protected int height169_;

	protected int frameAmplitude169_;

	protected int alpha169_;

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected string text147_;

	protected int alpha147_;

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

	protected int scale47_;

	protected int alpha47_;

	protected int frame47_;

	protected int imageId47_;

	protected int loopNum47_;

	protected int[] randImageIds47_;

	public int flipMode47_;

	protected int sebId47_;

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

	protected bool isVisible62_;

	protected int rotRate62_;

	protected int dx62_;

	protected int dy62_;

	protected int width62_;

	protected int height62_;

	protected int frameAmplitude62_;

	protected int scale62_;

	protected int alpha62_;

	protected int frame62_;

	protected int imageId62_;

	protected int loopNum62_;

	protected int[] randImageIds62_;

	public int flipMode62_;

	protected int sebId62_;

	protected bool isVisible167_;

	protected int rotRate167_;

	protected int dx167_;

	protected int dy167_;

	protected int width167_;

	protected int height167_;

	protected int frameAmplitude167_;

	protected int scale167_;

	protected int alpha167_;

	protected int frame167_;

	protected int imageId167_;

	protected int loopNum167_;

	protected int[] randImageIds167_;

	public int flipMode167_;

	protected int sebId167_;

	protected bool isVisible152_;

	protected int rotRate152_;

	protected int dx152_;

	protected int dy152_;

	protected int width152_;

	protected int height152_;

	protected int frameAmplitude152_;

	protected int alpha152_;

	protected bool isVisible154_;

	protected int rotRate154_;

	protected int dx154_;

	protected int dy154_;

	protected int width154_;

	protected int height154_;

	protected int frameAmplitude154_;

	protected string text154_;

	protected int alpha154_;

	protected MyTextLayout textLayout154_;

	protected string oldTextLayoutText154_;

	private bool isDrawed154_;

	protected bool isVisible317_;

	protected int rotRate317_;

	protected int dx317_;

	protected int dy317_;

	protected int width317_;

	protected int height317_;

	protected int frameAmplitude317_;

	protected int scale317_;

	protected int alpha317_;

	protected int frame317_;

	protected int imageId317_;

	protected int loopNum317_;

	protected int[] randImageIds317_;

	public int flipMode317_;

	protected int sebId317_;

	protected bool isVisible322_;

	protected int rotRate322_;

	protected int dx322_;

	protected int dy322_;

	protected int width322_;

	protected int height322_;

	protected int frameAmplitude322_;

	protected int alpha322_;

	protected bool isVisible323_;

	protected int rotRate323_;

	protected int dx323_;

	protected int dy323_;

	protected int width323_;

	protected int height323_;

	protected int frameAmplitude323_;

	protected string text323_;

	protected int alpha323_;

	protected MyTextLayout textLayout323_;

	protected string oldTextLayoutText323_;

	private bool isDrawed323_;

	protected bool isVisible324_;

	protected int rotRate324_;

	protected int dx324_;

	protected int dy324_;

	protected int width324_;

	protected int height324_;

	protected int frameAmplitude324_;

	protected int scale324_;

	protected int alpha324_;

	protected int frame324_;

	protected int imageId324_;

	protected int loopNum324_;

	protected int[] randImageIds324_;

	public int flipMode324_;

	protected int sebId324_;

	protected bool isVisible371_;

	protected int rotRate371_;

	protected int dx371_;

	protected int dy371_;

	protected int width371_;

	protected int height371_;

	protected int frameAmplitude371_;

	protected int scale371_;

	protected int alpha371_;

	protected int frame371_;

	protected int imageId371_;

	protected int loopNum371_;

	protected int[] randImageIds371_;

	public int flipMode371_;

	protected int sebId371_;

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

	protected bool isVisible59_;

	protected int rotRate59_;

	protected int dx59_;

	protected int dy59_;

	protected int width59_;

	protected int height59_;

	protected int frameAmplitude59_;

	protected string text59_;

	protected int alpha59_;

	protected MyTextLayout textLayout59_;

	protected string oldTextLayoutText59_;

	private bool isDrawed59_;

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

	protected bool isVisible61_;

	protected int rotRate61_;

	protected int dx61_;

	protected int dy61_;

	protected int width61_;

	protected int height61_;

	protected int frameAmplitude61_;

	protected string text61_;

	protected int alpha61_;

	protected MyTextLayout textLayout61_;

	protected string oldTextLayoutText61_;

	private bool isDrawed61_;

	protected bool isVisible337_;

	protected int rotRate337_;

	protected int dx337_;

	protected int dy337_;

	protected int width337_;

	protected int height337_;

	protected int frameAmplitude337_;

	protected int scale337_;

	protected int alpha337_;

	protected int frame337_;

	protected int imageId337_;

	protected int loopNum337_;

	protected int[] randImageIds337_;

	public int flipMode337_;

	protected int sebId337_;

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

	protected bool isVisible95_;

	protected int rotRate95_;

	protected int dx95_;

	protected int dy95_;

	protected int width95_;

	protected int height95_;

	protected int frameAmplitude95_;

	protected int alpha95_;

	protected int u95_;

	protected int v95_;

	protected int swidth95_;

	protected int sheight95_;

	public Gauge gauge95_;

	protected bool isVisible146_;

	protected int rotRate146_;

	protected int dx146_;

	protected int dy146_;

	protected int width146_;

	protected int height146_;

	protected int frameAmplitude146_;

	protected string text146_;

	protected int alpha146_;

	protected MyTextLayout textLayout146_;

	protected string oldTextLayoutText146_;

	private bool isDrawed146_;

	protected bool isVisible335_;

	protected int rotRate335_;

	protected int dx335_;

	protected int dy335_;

	protected int width335_;

	protected int height335_;

	protected int frameAmplitude335_;

	protected string text335_;

	protected int alpha335_;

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

	protected bool isVisible329_;

	protected int rotRate329_;

	protected int dx329_;

	protected int dy329_;

	protected int width329_;

	protected int height329_;

	protected int frameAmplitude329_;

	protected string text329_;

	protected int alpha329_;

	protected MyTextLayout textLayout329_;

	protected string oldTextLayoutText329_;

	private bool isDrawed329_;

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

	protected bool isVisible156_;

	protected int rotRate156_;

	protected int dx156_;

	protected int dy156_;

	protected int width156_;

	protected int height156_;

	protected int frameAmplitude156_;

	protected string text156_;

	protected int alpha156_;

	protected MyTextLayout textLayout156_;

	protected string oldTextLayoutText156_;

	private bool isDrawed156_;

	protected bool isVisible218_;

	protected int rotRate218_;

	protected int dx218_;

	protected int dy218_;

	protected int width218_;

	protected int height218_;

	protected int frameAmplitude218_;

	protected int alpha218_;

	protected int u218_;

	protected int v218_;

	protected int swidth218_;

	protected int sheight218_;

	protected int imageId218_;

	protected bool isVisible219_;

	protected int rotRate219_;

	protected int dx219_;

	protected int dy219_;

	protected int width219_;

	protected int height219_;

	protected int frameAmplitude219_;

	protected string text219_;

	protected int alpha219_;

	protected MyTextLayout textLayout219_;

	protected string oldTextLayoutText219_;

	private bool isDrawed219_;

	protected bool isVisible331_;

	protected int rotRate331_;

	protected int dx331_;

	protected int dy331_;

	protected int width331_;

	protected int height331_;

	protected int frameAmplitude331_;

	protected int alpha331_;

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

	protected bool isVisible316_;

	protected int rotRate316_;

	protected int dx316_;

	protected int dy316_;

	protected int width316_;

	protected int height316_;

	protected int frameAmplitude316_;

	protected int scale316_;

	protected int alpha316_;

	protected int frame316_;

	protected int imageId316_;

	protected int loopNum316_;

	protected int[] randImageIds316_;

	public int flipMode316_;

	protected int sebId316_;

	protected bool isVisible205_;

	protected int rotRate205_;

	protected int dx205_;

	protected int dy205_;

	protected int width205_;

	protected int height205_;

	protected int frameAmplitude205_;

	protected int alpha205_;

	protected bool isVisible207_;

	protected int rotRate207_;

	protected int dx207_;

	protected int dy207_;

	protected int width207_;

	protected int height207_;

	protected int frameAmplitude207_;

	protected string text207_;

	protected int alpha207_;

	protected MyTextLayout textLayout207_;

	protected string oldTextLayoutText207_;

	private bool isDrawed207_;

	protected bool isVisible318_;

	protected int rotRate318_;

	protected int dx318_;

	protected int dy318_;

	protected int width318_;

	protected int height318_;

	protected int frameAmplitude318_;

	protected int scale318_;

	protected int alpha318_;

	protected int frame318_;

	protected int imageId318_;

	protected int loopNum318_;

	protected int[] randImageIds318_;

	public int flipMode318_;

	protected int sebId318_;

	protected bool isVisible325_;

	protected int rotRate325_;

	protected int dx325_;

	protected int dy325_;

	protected int width325_;

	protected int height325_;

	protected int frameAmplitude325_;

	protected int alpha325_;

	protected bool isVisible326_;

	protected int rotRate326_;

	protected int dx326_;

	protected int dy326_;

	protected int width326_;

	protected int height326_;

	protected int frameAmplitude326_;

	protected string text326_;

	protected int alpha326_;

	protected bool isVisible327_;

	protected int rotRate327_;

	protected int dx327_;

	protected int dy327_;

	protected int width327_;

	protected int height327_;

	protected int frameAmplitude327_;

	protected int scale327_;

	protected int alpha327_;

	protected int frame327_;

	protected int imageId327_;

	protected int loopNum327_;

	protected int[] randImageIds327_;

	public int flipMode327_;

	protected int sebId327_;

	protected bool isVisible319_;

	protected int rotRate319_;

	protected int dx319_;

	protected int dy319_;

	protected int width319_;

	protected int height319_;

	protected int frameAmplitude319_;

	protected int alpha319_;

	protected bool isVisible320_;

	protected int rotRate320_;

	protected int dx320_;

	protected int dy320_;

	protected int width320_;

	protected int height320_;

	protected int frameAmplitude320_;

	protected string text320_;

	protected int alpha320_;

	protected MyTextLayout textLayout320_;

	protected string oldTextLayoutText320_;

	private bool isDrawed320_;

	protected bool isVisible321_;

	protected int rotRate321_;

	protected int dx321_;

	protected int dy321_;

	protected int width321_;

	protected int height321_;

	protected int frameAmplitude321_;

	protected int scale321_;

	protected int alpha321_;

	protected int frame321_;

	protected int imageId321_;

	protected int loopNum321_;

	protected int[] randImageIds321_;

	public int flipMode321_;

	protected int sebId321_;

	protected bool isVisible338_;

	protected int rotRate338_;

	protected int dx338_;

	protected int dy338_;

	protected int width338_;

	protected int height338_;

	protected int frameAmplitude338_;

	protected string text338_;

	protected int alpha338_;

	protected MyTextLayout textLayout338_;

	protected string oldTextLayoutText338_;

	private bool isDrawed338_;

	protected bool isVisible339_;

	protected int rotRate339_;

	protected int dx339_;

	protected int dy339_;

	protected int width339_;

	protected int height339_;

	protected int frameAmplitude339_;

	protected string text339_;

	protected int alpha339_;

	protected MyTextLayout textLayout339_;

	protected string oldTextLayoutText339_;

	private bool isDrawed339_;

	protected bool isVisible370_;

	protected int rotRate370_;

	protected int dx370_;

	protected int dy370_;

	protected int width370_;

	protected int height370_;

	protected int frameAmplitude370_;

	protected string text370_;

	protected int alpha370_;

	protected List<KeyFrame> listKeyFrames25_;

	protected bool isVisible25_;

	protected int rotRate25_;

	protected int dx25_;

	protected int dy25_;

	protected int width25_;

	protected int height25_;

	protected int frameAmplitude25_;

	protected int alpha25_;

	protected bool isVisible26_;

	protected int rotRate26_;

	protected int dx26_;

	protected int dy26_;

	protected int width26_;

	protected int height26_;

	protected int frameAmplitude26_;

	protected ScrollList scrollList1_;

	protected bool isEnableScrollListKeyInput1_;

	protected int mouseOverId26_;

	protected bool isVisible369_;

	protected int rotRate369_;

	protected int dx369_;

	protected int dy369_;

	protected int width369_;

	protected int height369_;

	protected int frameAmplitude369_;

	protected int alpha369_;

	protected bool isVisible28_;

	protected int rotRate28_;

	protected int dx28_;

	protected int dy28_;

	protected int width28_;

	protected int height28_;

	protected int frameAmplitude28_;

	protected int alpha28_;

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

	public Gauge gauge141_;

	protected bool isVisible233_;

	protected int rotRate233_;

	protected int dx233_;

	protected int dy233_;

	protected int width233_;

	protected int height233_;

	protected int frameAmplitude233_;

	protected string text233_;

	protected int alpha233_;

	protected MyTextLayout[] textLayout233_;

	protected string[] oldTextLayoutText233_;

	private bool isDrawed233_;

	protected bool isVisible336_;

	protected int rotRate336_;

	protected int dx336_;

	protected int dy336_;

	protected int width336_;

	protected int height336_;

	protected int frameAmplitude336_;

	protected string text336_;

	protected int alpha336_;

	protected MyTextLayout[] textLayout336_;

	protected string[] oldTextLayoutText336_;

	private bool isDrawed336_;

	protected bool isVisible359_;

	protected int rotRate359_;

	protected int dx359_;

	protected int dy359_;

	protected int width359_;

	protected int height359_;

	protected int frameAmplitude359_;

	protected int alpha359_;

	protected bool isVisible39_;

	protected int rotRate39_;

	protected int dx39_;

	protected int dy39_;

	protected int width39_;

	protected int height39_;

	protected int frameAmplitude39_;

	protected string text39_;

	protected int alpha39_;

	protected bool isVisible165_;

	protected int rotRate165_;

	protected int dx165_;

	protected int dy165_;

	protected int width165_;

	protected int height165_;

	protected int frameAmplitude165_;

	protected int alpha165_;

	protected int u165_;

	protected int v165_;

	protected int swidth165_;

	protected int sheight165_;

	protected int imageId165_;

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected int alpha102_;

	protected bool isVisible104_;

	protected int rotRate104_;

	protected int dx104_;

	protected int dy104_;

	protected int width104_;

	protected int height104_;

	protected int frameAmplitude104_;

	protected int alpha104_;

	protected int u104_;

	protected int v104_;

	protected int swidth104_;

	protected int sheight104_;

	protected int imageId104_;

	protected bool isVisible105_;

	protected int rotRate105_;

	protected int dx105_;

	protected int dy105_;

	protected int width105_;

	protected int height105_;

	protected int frameAmplitude105_;

	protected int scale105_;

	protected int alpha105_;

	protected int frame105_;

	protected int imageId105_;

	protected int loopNum105_;

	protected int[] randImageIds105_;

	public int flipMode105_;

	protected int sebId105_;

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

	protected bool isVisible107_;

	protected int rotRate107_;

	protected int dx107_;

	protected int dy107_;

	protected int width107_;

	protected int height107_;

	protected int frameAmplitude107_;

	protected string text107_;

	protected int alpha107_;

	protected bool isVisible108_;

	protected int rotRate108_;

	protected int dx108_;

	protected int dy108_;

	protected int width108_;

	protected int height108_;

	protected int frameAmplitude108_;

	protected string text108_;

	protected int alpha108_;

	protected bool isVisible103_;

	protected int rotRate103_;

	protected int dx103_;

	protected int dy103_;

	protected int width103_;

	protected int height103_;

	protected int frameAmplitude103_;

	protected string text103_;

	protected int alpha103_;

	protected bool isVisible188_;

	protected int rotRate188_;

	protected int dx188_;

	protected int dy188_;

	protected int width188_;

	protected int height188_;

	protected int frameAmplitude188_;

	protected int alpha188_;

	protected int u188_;

	protected int v188_;

	protected int swidth188_;

	protected int sheight188_;

	protected int imageId188_;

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

	protected bool isVisible189_;

	protected int rotRate189_;

	protected int dx189_;

	protected int dy189_;

	protected int width189_;

	protected int height189_;

	protected int frameAmplitude189_;

	protected string text189_;

	protected int alpha189_;

	protected List<KeyFrame> listKeyFrames70_;

	protected bool isVisible70_;

	protected int rotRate70_;

	protected int dx70_;

	protected int dy70_;

	protected int width70_;

	protected int height70_;

	protected int frameAmplitude70_;

	protected int alpha70_;

	protected bool isVisible195_;

	protected int rotRate195_;

	protected int dx195_;

	protected int dy195_;

	protected int width195_;

	protected int height195_;

	protected int frameAmplitude195_;

	protected string text195_;

	protected int alpha195_;

	protected bool isVisible196_;

	protected int rotRate196_;

	protected int dx196_;

	protected int dy196_;

	protected int width196_;

	protected int height196_;

	protected int frameAmplitude196_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId196_;

	protected bool isVisible198_;

	protected int rotRate198_;

	protected int dx198_;

	protected int dy198_;

	protected int width198_;

	protected int height198_;

	protected int frameAmplitude198_;

	protected string text198_;

	protected int alpha198_;

	protected MyTextLayout[] textLayout198_;

	protected string[] oldTextLayoutText198_;

	private bool isDrawed198_;

	protected bool isVisible199_;

	protected int rotRate199_;

	protected int dx199_;

	protected int dy199_;

	protected int width199_;

	protected int height199_;

	protected int frameAmplitude199_;

	protected string text199_;

	protected int alpha199_;

	protected MyTextLayout[] textLayout199_;

	protected string[] oldTextLayoutText199_;

	private bool isDrawed199_;

	protected bool isVisible204_;

	protected int rotRate204_;

	protected int dx204_;

	protected int dy204_;

	protected int width204_;

	protected int height204_;

	protected int frameAmplitude204_;

	protected int scale204_;

	protected int alpha204_;

	protected int frame204_;

	protected int imageId204_;

	protected int loopNum204_;

	protected int[] randImageIds204_;

	public int flipMode204_;

	protected int sebId204_;

	protected bool isVisible209_;

	protected int rotRate209_;

	protected int dx209_;

	protected int dy209_;

	protected int width209_;

	protected int height209_;

	protected int frameAmplitude209_;

	protected int alpha209_;

	protected bool isVisible210_;

	protected int rotRate210_;

	protected int dx210_;

	protected int dy210_;

	protected int width210_;

	protected int height210_;

	protected int frameAmplitude210_;

	protected string text210_;

	protected int alpha210_;

	protected MyTextLayout[] textLayout210_;

	protected string[] oldTextLayoutText210_;

	private bool isDrawed210_;

	protected bool isVisible333_;

	protected int rotRate333_;

	protected int dx333_;

	protected int dy333_;

	protected int width333_;

	protected int height333_;

	protected int frameAmplitude333_;

	protected int scale333_;

	protected int alpha333_;

	protected int frame333_;

	protected int imageId333_;

	protected int loopNum333_;

	protected int[] randImageIds333_;

	public int flipMode333_;

	protected int sebId333_;

	protected bool isVisible332_;

	protected int rotRate332_;

	protected int dx332_;

	protected int dy332_;

	protected int width332_;

	protected int height332_;

	protected int frameAmplitude332_;

	protected string text332_;

	protected int alpha332_;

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

	protected bool isVisible213_;

	protected int rotRate213_;

	protected int dx213_;

	protected int dy213_;

	protected int width213_;

	protected int height213_;

	protected int frameAmplitude213_;

	protected string text213_;

	protected int alpha213_;

	protected bool isVisible220_;

	protected int rotRate220_;

	protected int dx220_;

	protected int dy220_;

	protected int width220_;

	protected int height220_;

	protected int frameAmplitude220_;

	protected int alpha220_;

	protected int u220_;

	protected int v220_;

	protected int swidth220_;

	protected int sheight220_;

	protected int imageId220_;

	protected bool isVisible221_;

	protected int rotRate221_;

	protected int dx221_;

	protected int dy221_;

	protected int width221_;

	protected int height221_;

	protected int frameAmplitude221_;

	protected string text221_;

	protected int alpha221_;

	protected MyTextLayout textLayout221_;

	protected string oldTextLayoutText221_;

	private bool isDrawed221_;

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

	protected bool isVisible228_;

	protected int rotRate228_;

	protected int dx228_;

	protected int dy228_;

	protected int width228_;

	protected int height228_;

	protected int frameAmplitude228_;

	protected string text228_;

	protected int alpha228_;

	protected MyTextLayout textLayout228_;

	protected string oldTextLayoutText228_;

	private bool isDrawed228_;

	protected bool isVisible184_;

	protected int rotRate184_;

	protected int dx184_;

	protected int dy184_;

	protected int width184_;

	protected int height184_;

	protected int frameAmplitude184_;

	protected Dictionary<int, TimeLineEventId> timeLineEventIdByScrollBar0_;

	protected TabScrollBar scrollBar0_;

	protected List<KeyFrame> listKeyFrames236_;

	protected bool isVisible236_;

	protected int rotRate236_;

	protected int dx236_;

	protected int dy236_;

	protected int width236_;

	protected int height236_;

	protected int frameAmplitude236_;

	protected int alpha236_;

	protected bool isVisible237_;

	protected int rotRate237_;

	protected int dx237_;

	protected int dy237_;

	protected int width237_;

	protected int height237_;

	protected int frameAmplitude237_;

	protected string text237_;

	protected int alpha237_;

	protected MyTextLayout textLayout237_;

	protected string oldTextLayoutText237_;

	private bool isDrawed237_;

	protected bool isVisible238_;

	protected int rotRate238_;

	protected int dx238_;

	protected int dy238_;

	protected int width238_;

	protected int height238_;

	protected int frameAmplitude238_;

	protected ScrollList scrollList3_;

	protected bool isEnableScrollListKeyInput3_;

	protected int mouseOverId238_;

	protected bool isVisible355_;

	protected int rotRate355_;

	protected int dx355_;

	protected int dy355_;

	protected int width355_;

	protected int height355_;

	protected int frameAmplitude355_;

	protected int alpha355_;

	protected bool isVisible241_;

	protected int rotRate241_;

	protected int dx241_;

	protected int dy241_;

	protected int width241_;

	protected int height241_;

	protected int frameAmplitude241_;

	protected int scale241_;

	protected int alpha241_;

	protected int frame241_;

	protected int imageId241_;

	protected int loopNum241_;

	protected int[] randImageIds241_;

	public int flipMode241_;

	protected int sebId241_;

	protected bool isVisible242_;

	protected int rotRate242_;

	protected int dx242_;

	protected int dy242_;

	protected int width242_;

	protected int height242_;

	protected int frameAmplitude242_;

	protected int alpha242_;

	protected bool isVisible240_;

	protected int rotRate240_;

	protected int dx240_;

	protected int dy240_;

	protected int width240_;

	protected int height240_;

	protected int frameAmplitude240_;

	protected string text240_;

	protected int alpha240_;

	protected MyTextLayout[] textLayout240_;

	protected string[] oldTextLayoutText240_;

	private bool isDrawed240_;

	protected bool isVisible373_;

	protected int rotRate373_;

	protected int dx373_;

	protected int dy373_;

	protected int width373_;

	protected int height373_;

	protected int frameAmplitude373_;

	protected int scale373_;

	protected int alpha373_;

	protected int frame373_;

	protected int imageId373_;

	protected int loopNum373_;

	protected int[] randImageIds373_;

	public int flipMode373_;

	protected int sebId373_;

	protected bool isVisible376_;

	protected int rotRate376_;

	protected int dx376_;

	protected int dy376_;

	protected int width376_;

	protected int height376_;

	protected int frameAmplitude376_;

	protected int alpha376_;

	protected List<KeyFrame> listKeyFrames245_;

	protected bool isVisible245_;

	protected int rotRate245_;

	protected int dx245_;

	protected int dy245_;

	protected int width245_;

	protected int height245_;

	protected int frameAmplitude245_;

	protected int alpha245_;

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

	protected bool isVisible247_;

	protected int rotRate247_;

	protected int dx247_;

	protected int dy247_;

	protected int width247_;

	protected int height247_;

	protected int frameAmplitude247_;

	protected string text247_;

	protected int alpha247_;

	protected bool isVisible249_;

	protected int rotRate249_;

	protected int dx249_;

	protected int dy249_;

	protected int width249_;

	protected int height249_;

	protected int frameAmplitude249_;

	protected int alpha249_;

	protected int u249_;

	protected int v249_;

	protected int swidth249_;

	protected int sheight249_;

	protected int imageId249_;

	protected bool isVisible251_;

	protected int rotRate251_;

	protected int dx251_;

	protected int dy251_;

	protected int width251_;

	protected int height251_;

	protected int frameAmplitude251_;

	protected int alpha251_;

	protected int u251_;

	protected int v251_;

	protected int swidth251_;

	protected int sheight251_;

	protected int imageId251_;

	protected bool isVisible252_;

	protected int rotRate252_;

	protected int dx252_;

	protected int dy252_;

	protected int width252_;

	protected int height252_;

	protected int frameAmplitude252_;

	protected int alpha252_;

	protected int u252_;

	protected int v252_;

	protected int swidth252_;

	protected int sheight252_;

	protected int imageId252_;

	protected bool isVisible253_;

	protected int rotRate253_;

	protected int dx253_;

	protected int dy253_;

	protected int width253_;

	protected int height253_;

	protected int frameAmplitude253_;

	protected int alpha253_;

	protected int u253_;

	protected int v253_;

	protected int swidth253_;

	protected int sheight253_;

	protected int imageId253_;

	protected bool isVisible298_;

	protected int rotRate298_;

	protected int dx298_;

	protected int dy298_;

	protected int width298_;

	protected int height298_;

	protected int frameAmplitude298_;

	protected string text298_;

	protected int alpha298_;

	protected MyTextLayout textLayout298_;

	protected string oldTextLayoutText298_;

	private bool isDrawed298_;

	protected bool isVisible308_;

	protected int rotRate308_;

	protected int dx308_;

	protected int dy308_;

	protected int width308_;

	protected int height308_;

	protected int frameAmplitude308_;

	protected int scale308_;

	protected int alpha308_;

	protected int frame308_;

	protected int imageId308_;

	protected int loopNum308_;

	protected int[] randImageIds308_;

	public int flipMode308_;

	protected int sebId308_;

	protected bool isVisible364_;

	protected int rotRate364_;

	protected int dx364_;

	protected int dy364_;

	protected int width364_;

	protected int height364_;

	protected int frameAmplitude364_;

	protected string text364_;

	protected int alpha364_;

	protected bool isVisible260_;

	protected int rotRate260_;

	protected int dx260_;

	protected int dy260_;

	protected int width260_;

	protected int height260_;

	protected int frameAmplitude260_;

	protected bool isVisible284_;

	protected int rotRate284_;

	protected int dx284_;

	protected int dy284_;

	protected int width284_;

	protected int height284_;

	protected int frameAmplitude284_;

	protected bool isVisible297_;

	protected int rotRate297_;

	protected int dx297_;

	protected int dy297_;

	protected int width297_;

	protected int height297_;

	protected int frameAmplitude297_;

	protected string text297_;

	protected int alpha297_;

	protected MyTextLayout textLayout297_;

	protected string oldTextLayoutText297_;

	private bool isDrawed297_;

	protected bool isVisible307_;

	protected int rotRate307_;

	protected int dx307_;

	protected int dy307_;

	protected int width307_;

	protected int height307_;

	protected int frameAmplitude307_;

	protected int scale307_;

	protected int alpha307_;

	protected int frame307_;

	protected int imageId307_;

	protected int loopNum307_;

	protected int[] randImageIds307_;

	public int flipMode307_;

	protected int sebId307_;

	protected bool isVisible363_;

	protected int rotRate363_;

	protected int dx363_;

	protected int dy363_;

	protected int width363_;

	protected int height363_;

	protected int frameAmplitude363_;

	protected string text363_;

	protected int alpha363_;

	protected bool isVisible294_;

	protected int rotRate294_;

	protected int dx294_;

	protected int dy294_;

	protected int width294_;

	protected int height294_;

	protected int frameAmplitude294_;

	protected string text294_;

	protected int alpha294_;

	protected MyTextLayout textLayout294_;

	protected string oldTextLayoutText294_;

	private bool isDrawed294_;

	protected bool isVisible305_;

	protected int rotRate305_;

	protected int dx305_;

	protected int dy305_;

	protected int width305_;

	protected int height305_;

	protected int frameAmplitude305_;

	protected int scale305_;

	protected int alpha305_;

	protected int frame305_;

	protected int imageId305_;

	protected int loopNum305_;

	protected int[] randImageIds305_;

	public int flipMode305_;

	protected int sebId305_;

	protected bool isVisible362_;

	protected int rotRate362_;

	protected int dx362_;

	protected int dy362_;

	protected int width362_;

	protected int height362_;

	protected int frameAmplitude362_;

	protected string text362_;

	protected int alpha362_;

	protected bool isVisible255_;

	protected int rotRate255_;

	protected int dx255_;

	protected int dy255_;

	protected int width255_;

	protected int height255_;

	protected int frameAmplitude255_;

	protected bool isVisible266_;

	protected int rotRate266_;

	protected int dx266_;

	protected int dy266_;

	protected int width266_;

	protected int height266_;

	protected int frameAmplitude266_;

	protected bool isVisible269_;

	protected int rotRate269_;

	protected int dx269_;

	protected int dy269_;

	protected int width269_;

	protected int height269_;

	protected int frameAmplitude269_;

	protected int alpha269_;

	protected int u269_;

	protected int v269_;

	protected int swidth269_;

	protected int sheight269_;

	protected int imageId269_;

	protected bool isVisible270_;

	protected int rotRate270_;

	protected int dx270_;

	protected int dy270_;

	protected int width270_;

	protected int height270_;

	protected int frameAmplitude270_;

	protected int alpha270_;

	protected int u270_;

	protected int v270_;

	protected int swidth270_;

	protected int sheight270_;

	protected int imageId270_;

	protected bool isVisible300_;

	protected int rotRate300_;

	protected int dx300_;

	protected int dy300_;

	protected int width300_;

	protected int height300_;

	protected int frameAmplitude300_;

	protected string text300_;

	protected int alpha300_;

	protected MyTextLayout textLayout300_;

	protected string oldTextLayoutText300_;

	private bool isDrawed300_;

	protected bool isVisible309_;

	protected int rotRate309_;

	protected int dx309_;

	protected int dy309_;

	protected int width309_;

	protected int height309_;

	protected int frameAmplitude309_;

	protected int scale309_;

	protected int alpha309_;

	protected int frame309_;

	protected int imageId309_;

	protected int loopNum309_;

	protected int[] randImageIds309_;

	public int flipMode309_;

	protected int sebId309_;

	protected bool isVisible366_;

	protected int rotRate366_;

	protected int dx366_;

	protected int dy366_;

	protected int width366_;

	protected int height366_;

	protected int frameAmplitude366_;

	protected string text366_;

	protected int alpha366_;

	protected bool isVisible285_;

	protected int rotRate285_;

	protected int dx285_;

	protected int dy285_;

	protected int width285_;

	protected int height285_;

	protected int frameAmplitude285_;

	protected bool isVisible275_;

	protected int rotRate275_;

	protected int dx275_;

	protected int dy275_;

	protected int width275_;

	protected int height275_;

	protected int frameAmplitude275_;

	protected bool isVisible277_;

	protected int rotRate277_;

	protected int dx277_;

	protected int dy277_;

	protected int width277_;

	protected int height277_;

	protected int frameAmplitude277_;

	protected int alpha277_;

	protected int u277_;

	protected int v277_;

	protected int swidth277_;

	protected int sheight277_;

	protected int imageId277_;

	protected bool isVisible328_;

	protected int rotRate328_;

	protected int dx328_;

	protected int dy328_;

	protected int width328_;

	protected int height328_;

	protected int frameAmplitude328_;

	protected int alpha328_;

	protected bool isVisible278_;

	protected int rotRate278_;

	protected int dx278_;

	protected int dy278_;

	protected int width278_;

	protected int height278_;

	protected int frameAmplitude278_;

	protected bool isVisible282_;

	protected int rotRate282_;

	protected int dx282_;

	protected int dy282_;

	protected int width282_;

	protected int height282_;

	protected int frameAmplitude282_;

	protected bool isVisible283_;

	protected int rotRate283_;

	protected int dx283_;

	protected int dy283_;

	protected int width283_;

	protected int height283_;

	protected int frameAmplitude283_;

	protected int alpha283_;

	protected int u283_;

	protected int v283_;

	protected int swidth283_;

	protected int sheight283_;

	protected int imageId283_;

	protected bool isVisible302_;

	protected int rotRate302_;

	protected int dx302_;

	protected int dy302_;

	protected int width302_;

	protected int height302_;

	protected int frameAmplitude302_;

	protected string text302_;

	protected int alpha302_;

	protected MyTextLayout textLayout302_;

	protected string oldTextLayoutText302_;

	private bool isDrawed302_;

	protected bool isVisible311_;

	protected int rotRate311_;

	protected int dx311_;

	protected int dy311_;

	protected int width311_;

	protected int height311_;

	protected int frameAmplitude311_;

	protected int scale311_;

	protected int alpha311_;

	protected int frame311_;

	protected int imageId311_;

	protected int loopNum311_;

	protected int[] randImageIds311_;

	public int flipMode311_;

	protected int sebId311_;

	protected bool isVisible368_;

	protected int rotRate368_;

	protected int dx368_;

	protected int dy368_;

	protected int width368_;

	protected int height368_;

	protected int frameAmplitude368_;

	protected string text368_;

	protected int alpha368_;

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

	protected bool isVisible301_;

	protected int rotRate301_;

	protected int dx301_;

	protected int dy301_;

	protected int width301_;

	protected int height301_;

	protected int frameAmplitude301_;

	protected string text301_;

	protected int alpha301_;

	protected MyTextLayout textLayout301_;

	protected string oldTextLayoutText301_;

	private bool isDrawed301_;

	protected bool isVisible310_;

	protected int rotRate310_;

	protected int dx310_;

	protected int dy310_;

	protected int width310_;

	protected int height310_;

	protected int frameAmplitude310_;

	protected int scale310_;

	protected int alpha310_;

	protected int frame310_;

	protected int imageId310_;

	protected int loopNum310_;

	protected int[] randImageIds310_;

	public int flipMode310_;

	protected int sebId310_;

	protected bool isVisible367_;

	protected int rotRate367_;

	protected int dx367_;

	protected int dy367_;

	protected int width367_;

	protected int height367_;

	protected int frameAmplitude367_;

	protected string text367_;

	protected int alpha367_;

	protected bool isVisible289_;

	protected int rotRate289_;

	protected int dx289_;

	protected int dy289_;

	protected int width289_;

	protected int height289_;

	protected int frameAmplitude289_;

	protected int scale289_;

	protected int alpha289_;

	protected int frame289_;

	protected int imageId289_;

	protected int loopNum289_;

	protected int[] randImageIds289_;

	public int flipMode289_;

	protected int sebId289_;

	protected bool isVisible290_;

	protected int rotRate290_;

	protected int dx290_;

	protected int dy290_;

	protected int width290_;

	protected int height290_;

	protected int frameAmplitude290_;

	protected string text290_;

	protected int alpha290_;

	protected MyTextLayout textLayout290_;

	protected string oldTextLayoutText290_;

	private bool isDrawed290_;

	protected bool isVisible299_;

	protected int rotRate299_;

	protected int dx299_;

	protected int dy299_;

	protected int width299_;

	protected int height299_;

	protected int frameAmplitude299_;

	protected string text299_;

	protected int alpha299_;

	protected MyTextLayout textLayout299_;

	protected string oldTextLayoutText299_;

	private bool isDrawed299_;

	protected bool isVisible306_;

	protected int rotRate306_;

	protected int dx306_;

	protected int dy306_;

	protected int width306_;

	protected int height306_;

	protected int frameAmplitude306_;

	protected int scale306_;

	protected int alpha306_;

	protected int frame306_;

	protected int imageId306_;

	protected int loopNum306_;

	protected int[] randImageIds306_;

	public int flipMode306_;

	protected int sebId306_;

	protected bool isVisible365_;

	protected int rotRate365_;

	protected int dx365_;

	protected int dy365_;

	protected int width365_;

	protected int height365_;

	protected int frameAmplitude365_;

	protected string text365_;

	protected int alpha365_;

	protected bool isVisible293_;

	protected int rotRate293_;

	protected int dx293_;

	protected int dy293_;

	protected int width293_;

	protected int height293_;

	protected int frameAmplitude293_;

	protected string text293_;

	protected int alpha293_;

	protected MyTextLayout textLayout293_;

	protected string oldTextLayoutText293_;

	private bool isDrawed293_;

	protected bool isVisible304_;

	protected int rotRate304_;

	protected int dx304_;

	protected int dy304_;

	protected int width304_;

	protected int height304_;

	protected int frameAmplitude304_;

	protected int scale304_;

	protected int alpha304_;

	protected int frame304_;

	protected int imageId304_;

	protected int loopNum304_;

	protected int[] randImageIds304_;

	public int flipMode304_;

	protected int sebId304_;

	protected bool isVisible361_;

	protected int rotRate361_;

	protected int dx361_;

	protected int dy361_;

	protected int width361_;

	protected int height361_;

	protected int frameAmplitude361_;

	protected string text361_;

	protected int alpha361_;

	protected bool isVisible303_;

	protected int rotRate303_;

	protected int dx303_;

	protected int dy303_;

	protected int width303_;

	protected int height303_;

	protected int frameAmplitude303_;

	protected string text303_;

	protected int alpha303_;

	protected List<KeyFrame> listKeyFrames343_;

	protected bool isVisible343_;

	protected int rotRate343_;

	protected int dx343_;

	protected int dy343_;

	protected int width343_;

	protected int height343_;

	protected int frameAmplitude343_;

	protected int alpha343_;

	protected bool isVisible345_;

	protected int rotRate345_;

	protected int dx345_;

	protected int dy345_;

	protected int width345_;

	protected int height345_;

	protected int frameAmplitude345_;

	protected ScrollList scrollList4_;

	protected bool isEnableScrollListKeyInput4_;

	protected int mouseOverId345_;

	protected bool isVisible352_;

	protected int rotRate352_;

	protected int dx352_;

	protected int dy352_;

	protected int width352_;

	protected int height352_;

	protected int frameAmplitude352_;

	protected int alpha352_;

	protected bool isVisible351_;

	protected int rotRate351_;

	protected int dx351_;

	protected int dy351_;

	protected int width351_;

	protected int height351_;

	protected int frameAmplitude351_;

	protected int scale351_;

	protected int alpha351_;

	protected int frame351_;

	protected int imageId351_;

	protected int loopNum351_;

	protected int[] randImageIds351_;

	public int flipMode351_;

	protected int sebId351_;

	protected bool isVisible348_;

	protected int rotRate348_;

	protected int dx348_;

	protected int dy348_;

	protected int width348_;

	protected int height348_;

	protected int frameAmplitude348_;

	protected int alpha348_;

	protected bool isVisible354_;

	protected int rotRate354_;

	protected int dx354_;

	protected int dy354_;

	protected int width354_;

	protected int height354_;

	protected int frameAmplitude354_;

	protected string text354_;

	protected int alpha354_;

	protected MyTextLayout[] textLayout354_;

	protected string[] oldTextLayoutText354_;

	private bool isDrawed354_;

	protected bool isVisible379_;

	protected int rotRate379_;

	protected int dx379_;

	protected int dy379_;

	protected int width379_;

	protected int height379_;

	protected int frameAmplitude379_;

	protected string text379_;

	protected int alpha379_;

	protected MyTextLayout textLayout379_;

	protected string oldTextLayoutText379_;

	private bool isDrawed379_;

	protected List<KeyFrame> listKeyFrames344_;

	protected bool isVisible344_;

	protected int rotRate344_;

	protected int dx344_;

	protected int dy344_;

	protected int width344_;

	protected int height344_;

	protected int frameAmplitude344_;

	protected string text344_;

	protected int alpha344_;

	protected MyTextLayout textLayout344_;

	protected string oldTextLayoutText344_;

	private bool isDrawed344_;

	protected bool isVisible349_;

	protected int rotRate349_;

	protected int dx349_;

	protected int dy349_;

	protected int width349_;

	protected int height349_;

	protected int frameAmplitude349_;

	protected string text349_;

	protected int alpha349_;

	protected List<KeyFrame> listKeyFrames239_;

	protected bool isVisible239_;

	protected int rotRate239_;

	protected int dx239_;

	protected int dy239_;

	protected int width239_;

	protected int height239_;

	protected int frameAmplitude239_;

	protected string text239_;

	protected int alpha239_;

	protected MyTextLayout textLayout239_;

	protected string oldTextLayoutText239_;

	private bool isDrawed239_;

	protected List<KeyFrame> listKeyFrames377_;

	protected bool isVisible377_;

	protected int rotRate377_;

	protected int dx377_;

	protected int dy377_;

	protected int width377_;

	protected int height377_;

	protected int frameAmplitude377_;

	protected int alpha377_;

	protected bool isVisible374_;

	protected int rotRate374_;

	protected int dx374_;

	protected int dy374_;

	protected int width374_;

	protected int height374_;

	protected int frameAmplitude374_;

	protected int alpha374_;

	protected int u374_;

	protected int v374_;

	protected int swidth374_;

	protected int sheight374_;

	protected int imageId374_;

	protected bool isVisible375_;

	protected int rotRate375_;

	protected int dx375_;

	protected int dy375_;

	protected int width375_;

	protected int height375_;

	protected int frameAmplitude375_;

	protected int alpha375_;

	protected string citizenName_;

	protected int citizenMoney_;

	protected int citizenHeadImgId_;

	protected int citizenBodyImgId_;

	protected int citizenArmImgId_;

	protected int citizenMoneyMax_;

	protected string citizenDistanceText_;

	protected string partnerName_;

	protected int[] friendCitizenHeadImgList_;

	protected int[] friendCitizenBodyImgList_;

	protected int[] friendCitizenArmImgList_;

	protected float[] friendshipGaugeList_;

	protected bool isCitizenFriendZero_;

	protected string[] paramNameList_;

	protected int partnerPeriod_;

	protected int houseSebId_;

	protected int houseImgId_;

	protected int[] paramIdList_;

	protected bool hasPartner_;

	protected int partnerHeadImg_;

	protected bool isBaby_;

	protected int happiness_;

	protected int happinessMax_;

	protected float happinessGauge_;

	protected string partnerRelation_;

	protected int conditionIconFrame_;

	protected int[] friendshipGaugeImgIdList_;

	protected bool isCitizenMoneyMax_;

	protected bool isCitizenHappinessMax_;

	protected bool[] isParamMaxList_;

	protected string workPlaceName_;

	protected bool[] viewIcon_;

	protected string[] historyTextList_;

	protected bool[] isHistoryFoundList_;

	protected int citizenLevel_;

	protected int[] paramList_;

	protected bool hasHobby_;

	protected float hobbyGauge_;

	protected string[] friendNameList_;

	protected int totalFriendNum_;

	protected int scrollMax_;

	protected string[] diaryNameList_;

	protected string[] diaryEffectList_;

	protected bool[] viewDiaryHeadList_;

	protected int[] diaryHeadImgIdList_;

	protected int goOutNum_;

	protected int totalGoOutNum_;

	protected int eatingNum_;

	protected int totalEatingNum_;

	protected int[] diaryYearList_;

	protected string[] diarySeasonList_;

	protected string[] diaryHolidayList_;

	protected string[] vehicleNameList_;

	protected bool[] viewVehicleList_;

	protected int[] vehicleSebIdList_;

	protected int[] vehicleImgIdList_;

	protected int generationCount_;

	protected bool[] viewGenerationList_;

	protected int[] generationHeadImgIdList_;

	protected string conditionName_;

	protected int itemNum_;

	protected string[] diaryAddHappinessList_;

	protected string[] friendRelationshipList_;

	protected int hobbyIcon_;

	protected string citizenPersonalityName_;

	protected bool viewItemBtn_;

	protected int citizenSebId_;

	protected int[] friendCitizenSebIdList_;

	protected string hobbyName_;

	protected int[] productIconList_;

	protected int[] productHaveNumList_;

	protected int productHaveNum_;

	protected int productHaveNumMax_;

	protected bool[] viewProductHaveNumList_;

	protected string[] productNameList_;

	protected float conditionGaugeValue_;

	protected bool[] friendCitizenIsGrayOutList_;

	protected string[] generationNameList_;

	protected bool[] isVehicleFindList_;

	protected int partnerIconFrame_;

	protected bool hasRequest_;

	protected int requestNum_;

	protected bool[] isVehicleGrayOutList_;

	protected bool viewWorkPlaceTouch_;

	protected string goOutNumText_;

	protected string eatingNumText_;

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

	private void DrawScrollList2(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
	{
	}

	private void DrawScrollList1(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
	{
	}

	private void DrawScrollList0(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
	{
	}

	private void DrawScrollList3(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
	{
	}

	private void DrawScrollList4(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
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
