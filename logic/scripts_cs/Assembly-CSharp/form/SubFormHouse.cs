using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormHouse : SubFormEx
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

	protected bool isVisible63_;

	protected int rotRate63_;

	protected int dx63_;

	protected int dy63_;

	protected int width63_;

	protected int height63_;

	protected int frameAmplitude63_;

	protected int alpha63_;

	protected int u63_;

	protected int v63_;

	protected int swidth63_;

	protected int sheight63_;

	protected int imageId63_;

	protected bool isVisible207_;

	protected int rotRate207_;

	protected int dx207_;

	protected int dy207_;

	protected int width207_;

	protected int height207_;

	protected int frameAmplitude207_;

	protected bool isVisible173_;

	protected int rotRate173_;

	protected int dx173_;

	protected int dy173_;

	protected int width173_;

	protected int height173_;

	protected int frameAmplitude173_;

	protected int alpha173_;

	protected bool isVisible175_;

	protected int rotRate175_;

	protected int dx175_;

	protected int dy175_;

	protected int width175_;

	protected int height175_;

	protected int frameAmplitude175_;

	protected int scale175_;

	protected int alpha175_;

	protected int frame175_;

	protected int imageId175_;

	protected int loopNum175_;

	protected int[] randImageIds175_;

	public int flipMode175_;

	protected int sebId175_;

	protected bool isVisible177_;

	protected int rotRate177_;

	protected int dx177_;

	protected int dy177_;

	protected int width177_;

	protected int height177_;

	protected int frameAmplitude177_;

	protected int alpha177_;

	protected bool isVisible179_;

	protected int rotRate179_;

	protected int dx179_;

	protected int dy179_;

	protected int width179_;

	protected int height179_;

	protected int frameAmplitude179_;

	protected string text179_;

	protected int alpha179_;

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

	protected bool isVisible183_;

	protected int rotRate183_;

	protected int dx183_;

	protected int dy183_;

	protected int width183_;

	protected int height183_;

	protected int frameAmplitude183_;

	protected int alpha183_;

	protected bool isVisible185_;

	protected int rotRate185_;

	protected int dx185_;

	protected int dy185_;

	protected int width185_;

	protected int height185_;

	protected int frameAmplitude185_;

	protected string text185_;

	protected int alpha185_;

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

	protected int alpha189_;

	protected bool isVisible191_;

	protected int rotRate191_;

	protected int dx191_;

	protected int dy191_;

	protected int width191_;

	protected int height191_;

	protected int frameAmplitude191_;

	protected string text191_;

	protected int alpha191_;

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

	protected bool isVisible197_;

	protected int rotRate197_;

	protected int dx197_;

	protected int dy197_;

	protected int width197_;

	protected int height197_;

	protected int frameAmplitude197_;

	protected string text197_;

	protected int alpha197_;

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected int alpha147_;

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

	protected bool isVisible151_;

	protected int rotRate151_;

	protected int dx151_;

	protected int dy151_;

	protected int width151_;

	protected int height151_;

	protected int frameAmplitude151_;

	protected int alpha151_;

	protected bool isVisible153_;

	protected int rotRate153_;

	protected int dx153_;

	protected int dy153_;

	protected int width153_;

	protected int height153_;

	protected int frameAmplitude153_;

	protected string text153_;

	protected int alpha153_;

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

	protected int alpha157_;

	protected bool isVisible159_;

	protected int rotRate159_;

	protected int dx159_;

	protected int dy159_;

	protected int width159_;

	protected int height159_;

	protected int frameAmplitude159_;

	protected string text159_;

	protected int alpha159_;

	protected bool isVisible161_;

	protected int rotRate161_;

	protected int dx161_;

	protected int dy161_;

	protected int width161_;

	protected int height161_;

	protected int frameAmplitude161_;

	protected int scale161_;

	protected int alpha161_;

	protected int frame161_;

	protected int imageId161_;

	protected int loopNum161_;

	protected int[] randImageIds161_;

	public int flipMode161_;

	protected int sebId161_;

	protected bool isVisible163_;

	protected int rotRate163_;

	protected int dx163_;

	protected int dy163_;

	protected int width163_;

	protected int height163_;

	protected int frameAmplitude163_;

	protected int alpha163_;

	protected bool isVisible165_;

	protected int rotRate165_;

	protected int dx165_;

	protected int dy165_;

	protected int width165_;

	protected int height165_;

	protected int frameAmplitude165_;

	protected string text165_;

	protected int alpha165_;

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

	protected bool isVisible169_;

	protected int rotRate169_;

	protected int dx169_;

	protected int dy169_;

	protected int width169_;

	protected int height169_;

	protected int frameAmplitude169_;

	protected int alpha169_;

	protected bool isVisible171_;

	protected int rotRate171_;

	protected int dx171_;

	protected int dy171_;

	protected int width171_;

	protected int height171_;

	protected int frameAmplitude171_;

	protected string text171_;

	protected int alpha171_;

	protected bool isVisible96_;

	protected int rotRate96_;

	protected int dx96_;

	protected int dy96_;

	protected int width96_;

	protected int height96_;

	protected int frameAmplitude96_;

	protected int alpha96_;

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

	protected bool isVisible58_;

	protected int rotRate58_;

	protected int dx58_;

	protected int dy58_;

	protected int width58_;

	protected int height58_;

	protected int frameAmplitude58_;

	protected int alpha58_;

	protected bool isVisible53_;

	protected int rotRate53_;

	protected int dx53_;

	protected int dy53_;

	protected int width53_;

	protected int height53_;

	protected int frameAmplitude53_;

	protected string text53_;

	protected int alpha53_;

	protected bool isVisible21_;

	protected int rotRate21_;

	protected int dx21_;

	protected int dy21_;

	protected int width21_;

	protected int height21_;

	protected int frameAmplitude21_;

	protected int scale21_;

	protected int alpha21_;

	protected int frame21_;

	protected int imageId21_;

	protected int loopNum21_;

	protected int[] randImageIds21_;

	public int flipMode21_;

	protected int sebId21_;

	protected bool isVisible59_;

	protected int rotRate59_;

	protected int dx59_;

	protected int dy59_;

	protected int width59_;

	protected int height59_;

	protected int frameAmplitude59_;

	protected int alpha59_;

	protected bool isVisible50_;

	protected int rotRate50_;

	protected int dx50_;

	protected int dy50_;

	protected int width50_;

	protected int height50_;

	protected int frameAmplitude50_;

	protected string text50_;

	protected int alpha50_;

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

	protected bool isVisible60_;

	protected int rotRate60_;

	protected int dx60_;

	protected int dy60_;

	protected int width60_;

	protected int height60_;

	protected int frameAmplitude60_;

	protected int alpha60_;

	protected bool isVisible51_;

	protected int rotRate51_;

	protected int dx51_;

	protected int dy51_;

	protected int width51_;

	protected int height51_;

	protected int frameAmplitude51_;

	protected string text51_;

	protected int alpha51_;

	protected bool isVisible23_;

	protected int rotRate23_;

	protected int dx23_;

	protected int dy23_;

	protected int width23_;

	protected int height23_;

	protected int frameAmplitude23_;

	protected int scale23_;

	protected int alpha23_;

	protected int frame23_;

	protected int imageId23_;

	protected int loopNum23_;

	protected int[] randImageIds23_;

	public int flipMode23_;

	protected int sebId23_;

	protected bool isVisible61_;

	protected int rotRate61_;

	protected int dx61_;

	protected int dy61_;

	protected int width61_;

	protected int height61_;

	protected int frameAmplitude61_;

	protected int alpha61_;

	protected bool isVisible49_;

	protected int rotRate49_;

	protected int dx49_;

	protected int dy49_;

	protected int width49_;

	protected int height49_;

	protected int frameAmplitude49_;

	protected string text49_;

	protected int alpha49_;

	protected bool isVisible126_;

	protected int rotRate126_;

	protected int dx126_;

	protected int dy126_;

	protected int width126_;

	protected int height126_;

	protected int frameAmplitude126_;

	protected int alpha126_;

	protected bool isVisible128_;

	protected int rotRate128_;

	protected int dx128_;

	protected int dy128_;

	protected int width128_;

	protected int height128_;

	protected int frameAmplitude128_;

	protected int scale128_;

	protected int alpha128_;

	protected int frame128_;

	protected int imageId128_;

	protected int loopNum128_;

	protected int[] randImageIds128_;

	public int flipMode128_;

	protected int sebId128_;

	protected bool isVisible130_;

	protected int rotRate130_;

	protected int dx130_;

	protected int dy130_;

	protected int width130_;

	protected int height130_;

	protected int frameAmplitude130_;

	protected int scale130_;

	protected int alpha130_;

	protected int frame130_;

	protected int imageId130_;

	protected int loopNum130_;

	protected int[] randImageIds130_;

	public int flipMode130_;

	protected int sebId130_;

	protected bool isVisible132_;

	protected int rotRate132_;

	protected int dx132_;

	protected int dy132_;

	protected int width132_;

	protected int height132_;

	protected int frameAmplitude132_;

	protected int alpha132_;

	protected int u132_;

	protected int v132_;

	protected int swidth132_;

	protected int sheight132_;

	public Gauge gauge132_;

	protected bool isVisible134_;

	protected int rotRate134_;

	protected int dx134_;

	protected int dy134_;

	protected int width134_;

	protected int height134_;

	protected int frameAmplitude134_;

	protected string text134_;

	protected int alpha134_;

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

	protected int scale120_;

	protected int alpha120_;

	protected int frame120_;

	protected int imageId120_;

	protected int loopNum120_;

	protected int[] randImageIds120_;

	public int flipMode120_;

	protected int sebId120_;

	protected bool isVisible122_;

	protected int rotRate122_;

	protected int dx122_;

	protected int dy122_;

	protected int width122_;

	protected int height122_;

	protected int frameAmplitude122_;

	protected int alpha122_;

	protected int u122_;

	protected int v122_;

	protected int swidth122_;

	protected int sheight122_;

	public Gauge gauge122_;

	protected bool isVisible124_;

	protected int rotRate124_;

	protected int dx124_;

	protected int dy124_;

	protected int width124_;

	protected int height124_;

	protected int frameAmplitude124_;

	protected string text124_;

	protected int alpha124_;

	protected bool isVisible110_;

	protected int rotRate110_;

	protected int dx110_;

	protected int dy110_;

	protected int width110_;

	protected int height110_;

	protected int frameAmplitude110_;

	protected int alpha110_;

	protected bool isVisible111_;

	protected int rotRate111_;

	protected int dx111_;

	protected int dy111_;

	protected int width111_;

	protected int height111_;

	protected int frameAmplitude111_;

	protected int scale111_;

	protected int alpha111_;

	protected int frame111_;

	protected int imageId111_;

	protected int loopNum111_;

	protected int[] randImageIds111_;

	public int flipMode111_;

	protected int sebId111_;

	protected bool isVisible112_;

	protected int rotRate112_;

	protected int dx112_;

	protected int dy112_;

	protected int width112_;

	protected int height112_;

	protected int frameAmplitude112_;

	protected int scale112_;

	protected int alpha112_;

	protected int frame112_;

	protected int imageId112_;

	protected int loopNum112_;

	protected int[] randImageIds112_;

	public int flipMode112_;

	protected int sebId112_;

	protected bool isVisible113_;

	protected int rotRate113_;

	protected int dx113_;

	protected int dy113_;

	protected int width113_;

	protected int height113_;

	protected int frameAmplitude113_;

	protected int alpha113_;

	protected int u113_;

	protected int v113_;

	protected int swidth113_;

	protected int sheight113_;

	public Gauge gauge113_;

	protected bool isVisible114_;

	protected int rotRate114_;

	protected int dx114_;

	protected int dy114_;

	protected int width114_;

	protected int height114_;

	protected int frameAmplitude114_;

	protected string text114_;

	protected int alpha114_;

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected int scale145_;

	protected int alpha145_;

	protected int frame145_;

	protected int imageId145_;

	protected int loopNum145_;

	protected int[] randImageIds145_;

	public int flipMode145_;

	protected int sebId145_;

	protected bool isVisible57_;

	protected int rotRate57_;

	protected int dx57_;

	protected int dy57_;

	protected int width57_;

	protected int height57_;

	protected int frameAmplitude57_;

	protected int alpha57_;

	protected int u57_;

	protected int v57_;

	protected int swidth57_;

	protected int sheight57_;

	protected int imageId57_;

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

	protected bool isVisible343_;

	protected int rotRate343_;

	protected int dx343_;

	protected int dy343_;

	protected int width343_;

	protected int height343_;

	protected int frameAmplitude343_;

	protected string text343_;

	protected int alpha343_;

	protected MyTextLayout textLayout343_;

	protected string oldTextLayoutText343_;

	private bool isDrawed343_;

	protected bool isVisible348_;

	protected int rotRate348_;

	protected int dx348_;

	protected int dy348_;

	protected int width348_;

	protected int height348_;

	protected int frameAmplitude348_;

	protected int alpha348_;

	protected int u348_;

	protected int v348_;

	protected int swidth348_;

	protected int sheight348_;

	protected int imageId348_;

	protected bool isVisible349_;

	protected int rotRate349_;

	protected int dx349_;

	protected int dy349_;

	protected int width349_;

	protected int height349_;

	protected int frameAmplitude349_;

	protected string text349_;

	protected int alpha349_;

	protected MyTextLayout textLayout349_;

	protected string oldTextLayoutText349_;

	private bool isDrawed349_;

	protected bool isVisible361_;

	protected int rotRate361_;

	protected int dx361_;

	protected int dy361_;

	protected int width361_;

	protected int height361_;

	protected int frameAmplitude361_;

	protected int scale361_;

	protected int alpha361_;

	protected int frame361_;

	protected int imageId361_;

	protected int loopNum361_;

	protected int[] randImageIds361_;

	public int flipMode361_;

	protected int sebId361_;

	protected bool isVisible64_;

	protected int rotRate64_;

	protected int dx64_;

	protected int dy64_;

	protected int width64_;

	protected int height64_;

	protected int frameAmplitude64_;

	protected string text64_;

	protected int alpha64_;

	protected bool isVisible362_;

	protected int rotRate362_;

	protected int dx362_;

	protected int dy362_;

	protected int width362_;

	protected int height362_;

	protected int frameAmplitude362_;

	protected int scale362_;

	protected int alpha362_;

	protected int frame362_;

	protected int imageId362_;

	protected int loopNum362_;

	protected int[] randImageIds362_;

	public int flipMode362_;

	protected int sebId362_;

	protected bool isVisible363_;

	protected int rotRate363_;

	protected int dx363_;

	protected int dy363_;

	protected int width363_;

	protected int height363_;

	protected int frameAmplitude363_;

	protected string text363_;

	protected int alpha363_;

	protected MyTextLayout textLayout363_;

	protected string oldTextLayoutText363_;

	private bool isDrawed363_;

	protected bool isVisible206_;

	protected int rotRate206_;

	protected int dx206_;

	protected int dy206_;

	protected int width206_;

	protected int height206_;

	protected int frameAmplitude206_;

	protected bool isVisible8_;

	protected int rotRate8_;

	protected int dx8_;

	protected int dy8_;

	protected int width8_;

	protected int height8_;

	protected int frameAmplitude8_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId8_;

	protected bool isVisible79_;

	protected int rotRate79_;

	protected int dx79_;

	protected int dy79_;

	protected int width79_;

	protected int height79_;

	protected int frameAmplitude79_;

	protected int alpha79_;

	protected bool isVisible198_;

	protected int rotRate198_;

	protected int dx198_;

	protected int dy198_;

	protected int width198_;

	protected int height198_;

	protected int frameAmplitude198_;

	protected string text198_;

	protected int alpha198_;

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

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected string text10_;

	protected int alpha10_;

	protected MyTextLayout[] textLayout10_;

	protected string[] oldTextLayoutText10_;

	private bool isDrawed10_;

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

	protected bool isVisible199_;

	protected int rotRate199_;

	protected int dx199_;

	protected int dy199_;

	protected int width199_;

	protected int height199_;

	protected int frameAmplitude199_;

	protected int scale199_;

	protected int alpha199_;

	protected int frame199_;

	protected int imageId199_;

	protected int loopNum199_;

	protected int[] randImageIds199_;

	public int flipMode199_;

	protected int sebId199_;

	protected bool isVisible200_;

	protected int rotRate200_;

	protected int dx200_;

	protected int dy200_;

	protected int width200_;

	protected int height200_;

	protected int frameAmplitude200_;

	protected int scale200_;

	protected int alpha200_;

	protected int frame200_;

	protected int imageId200_;

	protected int loopNum200_;

	protected int[] randImageIds200_;

	public int flipMode200_;

	protected int sebId200_;

	protected bool isVisible201_;

	protected int rotRate201_;

	protected int dx201_;

	protected int dy201_;

	protected int width201_;

	protected int height201_;

	protected int frameAmplitude201_;

	protected int scale201_;

	protected int alpha201_;

	protected int frame201_;

	protected int imageId201_;

	protected int loopNum201_;

	protected int[] randImageIds201_;

	public int flipMode201_;

	protected int sebId201_;

	protected bool isVisible202_;

	protected int rotRate202_;

	protected int dx202_;

	protected int dy202_;

	protected int width202_;

	protected int height202_;

	protected int frameAmplitude202_;

	protected int scale202_;

	protected int alpha202_;

	protected int frame202_;

	protected int imageId202_;

	protected int loopNum202_;

	protected int[] randImageIds202_;

	public int flipMode202_;

	protected int sebId202_;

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

	protected bool isVisible354_;

	protected int rotRate354_;

	protected int dx354_;

	protected int dy354_;

	protected int width354_;

	protected int height354_;

	protected int frameAmplitude354_;

	protected int alpha354_;

	protected int u354_;

	protected int v354_;

	protected int swidth354_;

	protected int sheight354_;

	protected int imageId354_;

	protected bool isVisible367_;

	protected int rotRate367_;

	protected int dx367_;

	protected int dy367_;

	protected int width367_;

	protected int height367_;

	protected int frameAmplitude367_;

	protected int scale367_;

	protected int alpha367_;

	protected int frame367_;

	protected int imageId367_;

	protected int loopNum367_;

	protected int[] randImageIds367_;

	public int flipMode367_;

	protected int sebId367_;

	protected bool isVisible209_;

	protected int rotRate209_;

	protected int dx209_;

	protected int dy209_;

	protected int width209_;

	protected int height209_;

	protected int frameAmplitude209_;

	protected ScrollList scrollList2_;

	protected bool isEnableScrollListKeyInput2_;

	protected int mouseOverId209_;

	protected bool isVisible211_;

	protected int rotRate211_;

	protected int dx211_;

	protected int dy211_;

	protected int width211_;

	protected int height211_;

	protected int frameAmplitude211_;

	protected int alpha211_;

	protected bool isVisible215_;

	protected int rotRate215_;

	protected int dx215_;

	protected int dy215_;

	protected int width215_;

	protected int height215_;

	protected int frameAmplitude215_;

	protected int scale215_;

	protected int alpha215_;

	protected int frame215_;

	protected int imageId215_;

	protected int loopNum215_;

	protected int[] randImageIds215_;

	public int flipMode215_;

	protected int sebId215_;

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

	protected bool isVisible219_;

	protected int rotRate219_;

	protected int dx219_;

	protected int dy219_;

	protected int width219_;

	protected int height219_;

	protected int frameAmplitude219_;

	protected int scale219_;

	protected int alpha219_;

	protected int frame219_;

	protected int imageId219_;

	protected int loopNum219_;

	protected int[] randImageIds219_;

	public int flipMode219_;

	protected int sebId219_;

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

	protected int scale223_;

	protected int alpha223_;

	protected int frame223_;

	protected int imageId223_;

	protected int loopNum223_;

	protected int[] randImageIds223_;

	public int flipMode223_;

	protected int sebId223_;

	protected bool isVisible225_;

	protected int rotRate225_;

	protected int dx225_;

	protected int dy225_;

	protected int width225_;

	protected int height225_;

	protected int frameAmplitude225_;

	protected int scale225_;

	protected int alpha225_;

	protected int frame225_;

	protected int imageId225_;

	protected int loopNum225_;

	protected int[] randImageIds225_;

	public int flipMode225_;

	protected int sebId225_;

	protected bool isVisible227_;

	protected int rotRate227_;

	protected int dx227_;

	protected int dy227_;

	protected int width227_;

	protected int height227_;

	protected int frameAmplitude227_;

	protected int scale227_;

	protected int alpha227_;

	protected int frame227_;

	protected int imageId227_;

	protected int loopNum227_;

	protected int[] randImageIds227_;

	public int flipMode227_;

	protected int sebId227_;

	protected bool isVisible229_;

	protected int rotRate229_;

	protected int dx229_;

	protected int dy229_;

	protected int width229_;

	protected int height229_;

	protected int frameAmplitude229_;

	protected int scale229_;

	protected int alpha229_;

	protected int frame229_;

	protected int imageId229_;

	protected int loopNum229_;

	protected int[] randImageIds229_;

	public int flipMode229_;

	protected int sebId229_;

	protected bool isVisible350_;

	protected int rotRate350_;

	protected int dx350_;

	protected int dy350_;

	protected int width350_;

	protected int height350_;

	protected int frameAmplitude350_;

	protected string text350_;

	protected int alpha350_;

	protected bool isVisible353_;

	protected int rotRate353_;

	protected int dx353_;

	protected int dy353_;

	protected int width353_;

	protected int height353_;

	protected int frameAmplitude353_;

	protected int alpha353_;

	protected int u353_;

	protected int v353_;

	protected int swidth353_;

	protected int sheight353_;

	protected int imageId353_;

	protected bool isVisible366_;

	protected int rotRate366_;

	protected int dx366_;

	protected int dy366_;

	protected int width366_;

	protected int height366_;

	protected int frameAmplitude366_;

	protected int scale366_;

	protected int alpha366_;

	protected int frame366_;

	protected int imageId366_;

	protected int loopNum366_;

	protected int[] randImageIds366_;

	public int flipMode366_;

	protected int sebId366_;

	protected bool isVisible205_;

	protected int rotRate205_;

	protected int dx205_;

	protected int dy205_;

	protected int width205_;

	protected int height205_;

	protected int frameAmplitude205_;

	protected bool isVisible80_;

	protected int rotRate80_;

	protected int dx80_;

	protected int dy80_;

	protected int width80_;

	protected int height80_;

	protected int frameAmplitude80_;

	protected int alpha80_;

	protected bool isVisible355_;

	protected int rotRate355_;

	protected int dx355_;

	protected int dy355_;

	protected int width355_;

	protected int height355_;

	protected int frameAmplitude355_;

	protected int alpha355_;

	protected int u355_;

	protected int v355_;

	protected int swidth355_;

	protected int sheight355_;

	protected int imageId355_;

	protected bool isVisible40_;

	protected int rotRate40_;

	protected int dx40_;

	protected int dy40_;

	protected int width40_;

	protected int height40_;

	protected int frameAmplitude40_;

	protected string text40_;

	protected int alpha40_;

	protected MyTextLayout textLayout40_;

	protected string oldTextLayoutText40_;

	private bool isDrawed40_;

	protected bool isVisible47_;

	protected int rotRate47_;

	protected int dx47_;

	protected int dy47_;

	protected int width47_;

	protected int height47_;

	protected int frameAmplitude47_;

	protected string text47_;

	protected int alpha47_;

	protected bool isVisible82_;

	protected int rotRate82_;

	protected int dx82_;

	protected int dy82_;

	protected int width82_;

	protected int height82_;

	protected int frameAmplitude82_;

	protected int alpha82_;

	protected bool isVisible357_;

	protected int rotRate357_;

	protected int dx357_;

	protected int dy357_;

	protected int width357_;

	protected int height357_;

	protected int frameAmplitude357_;

	protected int alpha357_;

	protected int u357_;

	protected int v357_;

	protected int swidth357_;

	protected int sheight357_;

	protected int imageId357_;

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected string text48_;

	protected int alpha48_;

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

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected int alpha88_;

	protected bool isVisible359_;

	protected int rotRate359_;

	protected int dx359_;

	protected int dy359_;

	protected int width359_;

	protected int height359_;

	protected int frameAmplitude359_;

	protected int alpha359_;

	protected int u359_;

	protected int v359_;

	protected int swidth359_;

	protected int sheight359_;

	protected int imageId359_;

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

	protected bool isVisible233_;

	protected int rotRate233_;

	protected int dx233_;

	protected int dy233_;

	protected int width233_;

	protected int height233_;

	protected int frameAmplitude233_;

	protected bool isVisible287_;

	protected int rotRate287_;

	protected int dx287_;

	protected int dy287_;

	protected int width287_;

	protected int height287_;

	protected int frameAmplitude287_;

	protected int alpha287_;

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

	protected bool isVisible291_;

	protected int rotRate291_;

	protected int dx291_;

	protected int dy291_;

	protected int width291_;

	protected int height291_;

	protected int frameAmplitude291_;

	protected int alpha291_;

	protected bool isVisible293_;

	protected int rotRate293_;

	protected int dx293_;

	protected int dy293_;

	protected int width293_;

	protected int height293_;

	protected int frameAmplitude293_;

	protected string text293_;

	protected int alpha293_;

	protected bool isVisible295_;

	protected int rotRate295_;

	protected int dx295_;

	protected int dy295_;

	protected int width295_;

	protected int height295_;

	protected int frameAmplitude295_;

	protected int scale295_;

	protected int alpha295_;

	protected int frame295_;

	protected int imageId295_;

	protected int loopNum295_;

	protected int[] randImageIds295_;

	public int flipMode295_;

	protected int sebId295_;

	protected bool isVisible297_;

	protected int rotRate297_;

	protected int dx297_;

	protected int dy297_;

	protected int width297_;

	protected int height297_;

	protected int frameAmplitude297_;

	protected int alpha297_;

	protected bool isVisible299_;

	protected int rotRate299_;

	protected int dx299_;

	protected int dy299_;

	protected int width299_;

	protected int height299_;

	protected int frameAmplitude299_;

	protected string text299_;

	protected int alpha299_;

	protected bool isVisible301_;

	protected int rotRate301_;

	protected int dx301_;

	protected int dy301_;

	protected int width301_;

	protected int height301_;

	protected int frameAmplitude301_;

	protected int scale301_;

	protected int alpha301_;

	protected int frame301_;

	protected int imageId301_;

	protected int loopNum301_;

	protected int[] randImageIds301_;

	public int flipMode301_;

	protected int sebId301_;

	protected bool isVisible303_;

	protected int rotRate303_;

	protected int dx303_;

	protected int dy303_;

	protected int width303_;

	protected int height303_;

	protected int frameAmplitude303_;

	protected int alpha303_;

	protected bool isVisible305_;

	protected int rotRate305_;

	protected int dx305_;

	protected int dy305_;

	protected int width305_;

	protected int height305_;

	protected int frameAmplitude305_;

	protected string text305_;

	protected int alpha305_;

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

	protected bool isVisible309_;

	protected int rotRate309_;

	protected int dx309_;

	protected int dy309_;

	protected int width309_;

	protected int height309_;

	protected int frameAmplitude309_;

	protected int alpha309_;

	protected bool isVisible311_;

	protected int rotRate311_;

	protected int dx311_;

	protected int dy311_;

	protected int width311_;

	protected int height311_;

	protected int frameAmplitude311_;

	protected string text311_;

	protected int alpha311_;

	protected bool isVisible347_;

	protected int rotRate347_;

	protected int dx347_;

	protected int dy347_;

	protected int width347_;

	protected int height347_;

	protected int frameAmplitude347_;

	protected string text347_;

	protected int alpha347_;

	protected MyTextLayout textLayout347_;

	protected string oldTextLayoutText347_;

	private bool isDrawed347_;

	protected bool isVisible345_;

	protected int rotRate345_;

	protected int dx345_;

	protected int dy345_;

	protected int width345_;

	protected int height345_;

	protected int frameAmplitude345_;

	protected string text345_;

	protected int alpha345_;

	protected MyTextLayout textLayout345_;

	protected string oldTextLayoutText345_;

	private bool isDrawed345_;

	protected bool isVisible346_;

	protected int rotRate346_;

	protected int dx346_;

	protected int dy346_;

	protected int width346_;

	protected int height346_;

	protected int frameAmplitude346_;

	protected string text346_;

	protected int alpha346_;

	protected MyTextLayout textLayout346_;

	protected string oldTextLayoutText346_;

	private bool isDrawed346_;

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

	protected bool isVisible333_;

	protected int rotRate333_;

	protected int dx333_;

	protected int dy333_;

	protected int width333_;

	protected int height333_;

	protected int frameAmplitude333_;

	protected int alpha333_;

	protected bool isVisible335_;

	protected int rotRate335_;

	protected int dx335_;

	protected int dy335_;

	protected int width335_;

	protected int height335_;

	protected int frameAmplitude335_;

	protected int scale335_;

	protected int alpha335_;

	protected int frame335_;

	protected int imageId335_;

	protected int loopNum335_;

	protected int[] randImageIds335_;

	public int flipMode335_;

	protected int sebId335_;

	protected bool isVisible364_;

	protected int rotRate364_;

	protected int dx364_;

	protected int dy364_;

	protected int width364_;

	protected int height364_;

	protected int frameAmplitude364_;

	protected int scale364_;

	protected int alpha364_;

	protected int frame364_;

	protected int imageId364_;

	protected int loopNum364_;

	protected int[] randImageIds364_;

	public int flipMode364_;

	protected int sebId364_;

	protected bool isVisible368_;

	protected int rotRate368_;

	protected int dx368_;

	protected int dy368_;

	protected int width368_;

	protected int height368_;

	protected int frameAmplitude368_;

	protected string text368_;

	protected int alpha368_;

	protected MyTextLayout textLayout368_;

	protected string oldTextLayoutText368_;

	private bool isDrawed368_;

	protected bool isVisible365_;

	protected int rotRate365_;

	protected int dx365_;

	protected int dy365_;

	protected int width365_;

	protected int height365_;

	protected int frameAmplitude365_;

	protected int scale365_;

	protected int alpha365_;

	protected int frame365_;

	protected int imageId365_;

	protected int loopNum365_;

	protected int[] randImageIds365_;

	public int flipMode365_;

	protected int sebId365_;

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

	protected bool isVisible339_;

	protected int rotRate339_;

	protected int dx339_;

	protected int dy339_;

	protected int width339_;

	protected int height339_;

	protected int frameAmplitude339_;

	protected int alpha339_;

	protected int u339_;

	protected int v339_;

	protected int swidth339_;

	protected int sheight339_;

	public Gauge gauge339_;

	protected bool isVisible341_;

	protected int rotRate341_;

	protected int dx341_;

	protected int dy341_;

	protected int width341_;

	protected int height341_;

	protected int frameAmplitude341_;

	protected string text341_;

	protected int alpha341_;

	protected bool isVisible371_;

	protected int rotRate371_;

	protected int dx371_;

	protected int dy371_;

	protected int width371_;

	protected int height371_;

	protected int frameAmplitude371_;

	protected int alpha371_;

	protected int u371_;

	protected int v371_;

	protected int swidth371_;

	protected int sheight371_;

	protected int imageId371_;

	protected int buildingSebId_;

	protected int buildingImgId_;

	protected int landPrice_;

	protected int landPriceMax_;

	protected bool isLandPriceMax_;

	protected int comfortableLiving_;

	protected int comfortableLivingMax_;

	protected bool isComfortableLivingMax_;

	protected string[] citizenNameList_;

	protected int[] citizenHeadImgIdList_;

	protected int[] citizenArmImgIdList_;

	protected int[] citizenBodyImgIdList_;

	protected float[] citizenHappinessGaugeList_;

	protected bool[] isCitizenHappinessMaxList_;

	protected bool isPossiblePet_;

	protected int livingNum_;

	protected int livingMax_;

	protected bool[] isCitizenParam1MaxList_;

	protected bool[] isCitizenParam2MaxList_;

	protected bool[] isCitizenParam3MaxList_;

	protected bool[] isCitizenParam4MaxList_;

	protected int citizenMoney_;

	protected int[] citizenParam1List_;

	protected int[] citizenParam2List_;

	protected int[] citizenParam3List_;

	protected int[] citizenParam4List_;

	protected int[] citizenLevelList_;

	protected int letterNum_;

	protected bool[] viewCitizenList_;

	protected bool[] isBabyList_;

	protected bool viewPet_;

	protected int petImgId_;

	protected string petName_;

	protected bool[] viewIconList1_;

	protected bool[] viewIconList2_;

	protected bool[] viewIconList3_;

	protected bool[] viewIconList4_;

	protected bool[] viewIconList5_;

	protected int[] iconFrameList1_;

	protected int[] iconFrameList2_;

	protected int[] iconFrameList3_;

	protected int[] iconFrameList4_;

	protected int[] iconFrameList5_;

	protected bool[] hasRequestList_;

	protected bool isLivingAlone_;

	protected string[] fukidashiList_;

	protected int[] citizenSebIdList_;

	protected bool isAbsence_;

	protected bool[] viewHobbyIconList_;

	protected int[] hobbyIconFrameList_;

	protected bool hasPartner_;

	protected int partnerHeadImgId_;

	protected bool isPossibleRebuilding_;

	protected string landPriceText_;

	protected string comfortableLivingText_;

	protected string moneyText_;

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

	private void DrawScrollList2(Graphics g, float x, float y, int id = 0, int width = 0, int height = 0, int alpha = 255, bool isSelecting = false, bool isOutOfRange = false)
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
