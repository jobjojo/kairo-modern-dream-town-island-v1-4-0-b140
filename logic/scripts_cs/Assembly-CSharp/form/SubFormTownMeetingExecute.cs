using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormTownMeetingExecute : SubFormEx
{
	public enum TimeLineEventId
	{
		NONE_ID = -1,
		p1 = 0,
		p2 = 1,
		p3 = 2,
		p4 = 3,
		vote = 4,
		agree = 5,
		disagree = 6,
		end = 7,
		MAX_ID = 8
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

	protected bool isVisible264_;

	protected int rotRate264_;

	protected int dx264_;

	protected int dy264_;

	protected int width264_;

	protected int height264_;

	protected int frameAmplitude264_;

	protected int alpha264_;

	protected int u264_;

	protected int v264_;

	protected int swidth264_;

	protected int sheight264_;

	private float patternAutoMovePlusX264_;

	private float patternAutoMovePlusY264_;

	protected int imageId264_;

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

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected int alpha5_;

	protected int u5_;

	protected int v5_;

	protected int swidth5_;

	protected int sheight5_;

	protected int imageId5_;

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected int scale6_;

	protected int alpha6_;

	protected int frame6_;

	protected int imageId6_;

	protected int loopNum6_;

	protected int[] randImageIds6_;

	public int flipMode6_;

	protected int sebId6_;

	protected List<KeyFrame> listKeyFrames73_;

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected int alpha73_;

	protected bool isVisible75_;

	protected int rotRate75_;

	protected int dx75_;

	protected int dy75_;

	protected int width75_;

	protected int height75_;

	protected int frameAmplitude75_;

	protected string text75_;

	protected int alpha75_;

	protected MyTextLayout textLayout75_;

	protected string oldTextLayoutText75_;

	private bool isDrawed75_;

	protected List<KeyFrame> listKeyFrames71_;

	protected bool isVisible71_;

	protected int rotRate71_;

	protected int dx71_;

	protected int dy71_;

	protected int width71_;

	protected int height71_;

	protected int frameAmplitude71_;

	protected string text71_;

	protected int alpha71_;

	protected MyTextLayout textLayout71_;

	protected string oldTextLayoutText71_;

	private bool isDrawed71_;

	protected List<KeyFrame> listKeyFrames444_;

	protected bool isVisible444_;

	protected int rotRate444_;

	protected int dx444_;

	protected int dy444_;

	protected int width444_;

	protected int height444_;

	protected int frameAmplitude444_;

	protected string text444_;

	protected int alpha444_;

	protected MyTextLayout textLayout444_;

	protected string oldTextLayoutText444_;

	protected long labelStartTime444_;

	private bool isDrawed444_;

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

	protected bool isVisible10_;

	protected int rotRate10_;

	protected int dx10_;

	protected int dy10_;

	protected int width10_;

	protected int height10_;

	protected int frameAmplitude10_;

	protected int alpha10_;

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

	protected bool isVisible206_;

	protected int rotRate206_;

	protected int dx206_;

	protected int dy206_;

	protected int width206_;

	protected int height206_;

	protected int frameAmplitude206_;

	protected int alpha206_;

	protected int u206_;

	protected int v206_;

	protected int swidth206_;

	protected int sheight206_;

	protected int imageId206_;

	protected bool isVisible326_;

	protected int rotRate326_;

	protected int dx326_;

	protected int dy326_;

	protected int width326_;

	protected int height326_;

	protected int frameAmplitude326_;

	protected int alpha326_;

	protected int u326_;

	protected int v326_;

	protected int swidth326_;

	protected int sheight326_;

	protected int imageId326_;

	protected bool isVisible325_;

	protected int rotRate325_;

	protected int dx325_;

	protected int dy325_;

	protected int width325_;

	protected int height325_;

	protected int frameAmplitude325_;

	protected int alpha325_;

	protected int u325_;

	protected int v325_;

	protected int swidth325_;

	protected int sheight325_;

	protected int imageId325_;

	protected bool isVisible12_;

	protected int rotRate12_;

	protected int dx12_;

	protected int dy12_;

	protected int width12_;

	protected int height12_;

	protected int frameAmplitude12_;

	protected int scale12_;

	protected int alpha12_;

	protected int frame12_;

	protected int imageId12_;

	protected int loopNum12_;

	protected int[] randImageIds12_;

	public int flipMode12_;

	protected int sebId12_;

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

	protected int imageId208_;

	protected bool isVisible328_;

	protected int rotRate328_;

	protected int dx328_;

	protected int dy328_;

	protected int width328_;

	protected int height328_;

	protected int frameAmplitude328_;

	protected int alpha328_;

	protected int u328_;

	protected int v328_;

	protected int swidth328_;

	protected int sheight328_;

	protected int imageId328_;

	protected bool isVisible386_;

	protected int rotRate386_;

	protected int dx386_;

	protected int dy386_;

	protected int width386_;

	protected int height386_;

	protected int frameAmplitude386_;

	protected int alpha386_;

	protected int u386_;

	protected int v386_;

	protected int swidth386_;

	protected int sheight386_;

	protected int imageId386_;

	protected bool isVisible14_;

	protected int rotRate14_;

	protected int dx14_;

	protected int dy14_;

	protected int width14_;

	protected int height14_;

	protected int frameAmplitude14_;

	protected int scale14_;

	protected int alpha14_;

	protected int frame14_;

	protected int imageId14_;

	protected int loopNum14_;

	protected int[] randImageIds14_;

	public int flipMode14_;

	protected int sebId14_;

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

	protected int imageId210_;

	protected bool isVisible330_;

	protected int rotRate330_;

	protected int dx330_;

	protected int dy330_;

	protected int width330_;

	protected int height330_;

	protected int frameAmplitude330_;

	protected int alpha330_;

	protected int u330_;

	protected int v330_;

	protected int swidth330_;

	protected int sheight330_;

	protected int imageId330_;

	protected bool isVisible388_;

	protected int rotRate388_;

	protected int dx388_;

	protected int dy388_;

	protected int width388_;

	protected int height388_;

	protected int frameAmplitude388_;

	protected int alpha388_;

	protected int u388_;

	protected int v388_;

	protected int swidth388_;

	protected int sheight388_;

	protected int imageId388_;

	protected bool isVisible16_;

	protected int rotRate16_;

	protected int dx16_;

	protected int dy16_;

	protected int width16_;

	protected int height16_;

	protected int frameAmplitude16_;

	protected int scale16_;

	protected int alpha16_;

	protected int frame16_;

	protected int imageId16_;

	protected int loopNum16_;

	protected int[] randImageIds16_;

	public int flipMode16_;

	protected int sebId16_;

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

	protected bool isVisible332_;

	protected int rotRate332_;

	protected int dx332_;

	protected int dy332_;

	protected int width332_;

	protected int height332_;

	protected int frameAmplitude332_;

	protected int alpha332_;

	protected int u332_;

	protected int v332_;

	protected int swidth332_;

	protected int sheight332_;

	protected int imageId332_;

	protected bool isVisible390_;

	protected int rotRate390_;

	protected int dx390_;

	protected int dy390_;

	protected int width390_;

	protected int height390_;

	protected int frameAmplitude390_;

	protected int alpha390_;

	protected int u390_;

	protected int v390_;

	protected int swidth390_;

	protected int sheight390_;

	protected int imageId390_;

	protected bool isVisible18_;

	protected int rotRate18_;

	protected int dx18_;

	protected int dy18_;

	protected int width18_;

	protected int height18_;

	protected int frameAmplitude18_;

	protected int scale18_;

	protected int alpha18_;

	protected int frame18_;

	protected int imageId18_;

	protected int loopNum18_;

	protected int[] randImageIds18_;

	public int flipMode18_;

	protected int sebId18_;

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

	protected int imageId214_;

	protected bool isVisible334_;

	protected int rotRate334_;

	protected int dx334_;

	protected int dy334_;

	protected int width334_;

	protected int height334_;

	protected int frameAmplitude334_;

	protected int alpha334_;

	protected int u334_;

	protected int v334_;

	protected int swidth334_;

	protected int sheight334_;

	protected int imageId334_;

	protected bool isVisible392_;

	protected int rotRate392_;

	protected int dx392_;

	protected int dy392_;

	protected int width392_;

	protected int height392_;

	protected int frameAmplitude392_;

	protected int alpha392_;

	protected int u392_;

	protected int v392_;

	protected int swidth392_;

	protected int sheight392_;

	protected int imageId392_;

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

	protected bool isVisible216_;

	protected int rotRate216_;

	protected int dx216_;

	protected int dy216_;

	protected int width216_;

	protected int height216_;

	protected int frameAmplitude216_;

	protected int alpha216_;

	protected int u216_;

	protected int v216_;

	protected int swidth216_;

	protected int sheight216_;

	protected int imageId216_;

	protected bool isVisible336_;

	protected int rotRate336_;

	protected int dx336_;

	protected int dy336_;

	protected int width336_;

	protected int height336_;

	protected int frameAmplitude336_;

	protected int alpha336_;

	protected int u336_;

	protected int v336_;

	protected int swidth336_;

	protected int sheight336_;

	protected int imageId336_;

	protected bool isVisible394_;

	protected int rotRate394_;

	protected int dx394_;

	protected int dy394_;

	protected int width394_;

	protected int height394_;

	protected int frameAmplitude394_;

	protected int alpha394_;

	protected int u394_;

	protected int v394_;

	protected int swidth394_;

	protected int sheight394_;

	protected int imageId394_;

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

	protected bool isVisible338_;

	protected int rotRate338_;

	protected int dx338_;

	protected int dy338_;

	protected int width338_;

	protected int height338_;

	protected int frameAmplitude338_;

	protected int alpha338_;

	protected int u338_;

	protected int v338_;

	protected int swidth338_;

	protected int sheight338_;

	protected int imageId338_;

	protected bool isVisible396_;

	protected int rotRate396_;

	protected int dx396_;

	protected int dy396_;

	protected int width396_;

	protected int height396_;

	protected int frameAmplitude396_;

	protected int alpha396_;

	protected int u396_;

	protected int v396_;

	protected int swidth396_;

	protected int sheight396_;

	protected int imageId396_;

	protected bool isVisible24_;

	protected int rotRate24_;

	protected int dx24_;

	protected int dy24_;

	protected int width24_;

	protected int height24_;

	protected int frameAmplitude24_;

	protected int scale24_;

	protected int alpha24_;

	protected int frame24_;

	protected int imageId24_;

	protected int loopNum24_;

	protected int[] randImageIds24_;

	public int flipMode24_;

	protected int sebId24_;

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

	protected bool isVisible340_;

	protected int rotRate340_;

	protected int dx340_;

	protected int dy340_;

	protected int width340_;

	protected int height340_;

	protected int frameAmplitude340_;

	protected int alpha340_;

	protected int u340_;

	protected int v340_;

	protected int swidth340_;

	protected int sheight340_;

	protected int imageId340_;

	protected bool isVisible398_;

	protected int rotRate398_;

	protected int dx398_;

	protected int dy398_;

	protected int width398_;

	protected int height398_;

	protected int frameAmplitude398_;

	protected int alpha398_;

	protected int u398_;

	protected int v398_;

	protected int swidth398_;

	protected int sheight398_;

	protected int imageId398_;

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

	protected bool isVisible222_;

	protected int rotRate222_;

	protected int dx222_;

	protected int dy222_;

	protected int width222_;

	protected int height222_;

	protected int frameAmplitude222_;

	protected int alpha222_;

	protected int u222_;

	protected int v222_;

	protected int swidth222_;

	protected int sheight222_;

	protected int imageId222_;

	protected bool isVisible342_;

	protected int rotRate342_;

	protected int dx342_;

	protected int dy342_;

	protected int width342_;

	protected int height342_;

	protected int frameAmplitude342_;

	protected int alpha342_;

	protected int u342_;

	protected int v342_;

	protected int swidth342_;

	protected int sheight342_;

	protected int imageId342_;

	protected bool isVisible400_;

	protected int rotRate400_;

	protected int dx400_;

	protected int dy400_;

	protected int width400_;

	protected int height400_;

	protected int frameAmplitude400_;

	protected int alpha400_;

	protected int u400_;

	protected int v400_;

	protected int swidth400_;

	protected int sheight400_;

	protected int imageId400_;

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

	protected bool isVisible344_;

	protected int rotRate344_;

	protected int dx344_;

	protected int dy344_;

	protected int width344_;

	protected int height344_;

	protected int frameAmplitude344_;

	protected int alpha344_;

	protected int u344_;

	protected int v344_;

	protected int swidth344_;

	protected int sheight344_;

	protected int imageId344_;

	protected bool isVisible402_;

	protected int rotRate402_;

	protected int dx402_;

	protected int dy402_;

	protected int width402_;

	protected int height402_;

	protected int frameAmplitude402_;

	protected int alpha402_;

	protected int u402_;

	protected int v402_;

	protected int swidth402_;

	protected int sheight402_;

	protected int imageId402_;

	protected bool isVisible445_;

	protected int rotRate445_;

	protected int dx445_;

	protected int dy445_;

	protected int width445_;

	protected int height445_;

	protected int frameAmplitude445_;

	protected int alpha445_;

	protected int u445_;

	protected int v445_;

	protected int swidth445_;

	protected int sheight445_;

	protected int imageId445_;

	protected bool isVisible30_;

	protected int rotRate30_;

	protected int dx30_;

	protected int dy30_;

	protected int width30_;

	protected int height30_;

	protected int frameAmplitude30_;

	protected int scale30_;

	protected int alpha30_;

	protected int frame30_;

	protected int imageId30_;

	protected int loopNum30_;

	protected int[] randImageIds30_;

	public int flipMode30_;

	protected int sebId30_;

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

	protected bool isVisible346_;

	protected int rotRate346_;

	protected int dx346_;

	protected int dy346_;

	protected int width346_;

	protected int height346_;

	protected int frameAmplitude346_;

	protected int alpha346_;

	protected int u346_;

	protected int v346_;

	protected int swidth346_;

	protected int sheight346_;

	protected int imageId346_;

	protected bool isVisible404_;

	protected int rotRate404_;

	protected int dx404_;

	protected int dy404_;

	protected int width404_;

	protected int height404_;

	protected int frameAmplitude404_;

	protected int alpha404_;

	protected int u404_;

	protected int v404_;

	protected int swidth404_;

	protected int sheight404_;

	protected int imageId404_;

	protected bool isVisible32_;

	protected int rotRate32_;

	protected int dx32_;

	protected int dy32_;

	protected int width32_;

	protected int height32_;

	protected int frameAmplitude32_;

	protected int scale32_;

	protected int alpha32_;

	protected int frame32_;

	protected int imageId32_;

	protected int loopNum32_;

	protected int[] randImageIds32_;

	public int flipMode32_;

	protected int sebId32_;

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

	protected int imageId228_;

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

	protected bool isVisible406_;

	protected int rotRate406_;

	protected int dx406_;

	protected int dy406_;

	protected int width406_;

	protected int height406_;

	protected int frameAmplitude406_;

	protected int alpha406_;

	protected int u406_;

	protected int v406_;

	protected int swidth406_;

	protected int sheight406_;

	protected int imageId406_;

	protected bool isVisible34_;

	protected int rotRate34_;

	protected int dx34_;

	protected int dy34_;

	protected int width34_;

	protected int height34_;

	protected int frameAmplitude34_;

	protected int scale34_;

	protected int alpha34_;

	protected int frame34_;

	protected int imageId34_;

	protected int loopNum34_;

	protected int[] randImageIds34_;

	public int flipMode34_;

	protected int sebId34_;

	protected bool isVisible230_;

	protected int rotRate230_;

	protected int dx230_;

	protected int dy230_;

	protected int width230_;

	protected int height230_;

	protected int frameAmplitude230_;

	protected int alpha230_;

	protected int u230_;

	protected int v230_;

	protected int swidth230_;

	protected int sheight230_;

	protected int imageId230_;

	protected bool isVisible350_;

	protected int rotRate350_;

	protected int dx350_;

	protected int dy350_;

	protected int width350_;

	protected int height350_;

	protected int frameAmplitude350_;

	protected int alpha350_;

	protected int u350_;

	protected int v350_;

	protected int swidth350_;

	protected int sheight350_;

	protected int imageId350_;

	protected bool isVisible408_;

	protected int rotRate408_;

	protected int dx408_;

	protected int dy408_;

	protected int width408_;

	protected int height408_;

	protected int frameAmplitude408_;

	protected int alpha408_;

	protected int u408_;

	protected int v408_;

	protected int swidth408_;

	protected int sheight408_;

	protected int imageId408_;

	protected bool isVisible36_;

	protected int rotRate36_;

	protected int dx36_;

	protected int dy36_;

	protected int width36_;

	protected int height36_;

	protected int frameAmplitude36_;

	protected int scale36_;

	protected int alpha36_;

	protected int frame36_;

	protected int imageId36_;

	protected int loopNum36_;

	protected int[] randImageIds36_;

	public int flipMode36_;

	protected int sebId36_;

	protected bool isVisible232_;

	protected int rotRate232_;

	protected int dx232_;

	protected int dy232_;

	protected int width232_;

	protected int height232_;

	protected int frameAmplitude232_;

	protected int alpha232_;

	protected int u232_;

	protected int v232_;

	protected int swidth232_;

	protected int sheight232_;

	protected int imageId232_;

	protected bool isVisible352_;

	protected int rotRate352_;

	protected int dx352_;

	protected int dy352_;

	protected int width352_;

	protected int height352_;

	protected int frameAmplitude352_;

	protected int alpha352_;

	protected int u352_;

	protected int v352_;

	protected int swidth352_;

	protected int sheight352_;

	protected int imageId352_;

	protected bool isVisible410_;

	protected int rotRate410_;

	protected int dx410_;

	protected int dy410_;

	protected int width410_;

	protected int height410_;

	protected int frameAmplitude410_;

	protected int alpha410_;

	protected int u410_;

	protected int v410_;

	protected int swidth410_;

	protected int sheight410_;

	protected int imageId410_;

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

	protected bool isVisible234_;

	protected int rotRate234_;

	protected int dx234_;

	protected int dy234_;

	protected int width234_;

	protected int height234_;

	protected int frameAmplitude234_;

	protected int alpha234_;

	protected int u234_;

	protected int v234_;

	protected int swidth234_;

	protected int sheight234_;

	protected int imageId234_;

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

	protected bool isVisible412_;

	protected int rotRate412_;

	protected int dx412_;

	protected int dy412_;

	protected int width412_;

	protected int height412_;

	protected int frameAmplitude412_;

	protected int alpha412_;

	protected int u412_;

	protected int v412_;

	protected int swidth412_;

	protected int sheight412_;

	protected int imageId412_;

	protected bool isVisible40_;

	protected int rotRate40_;

	protected int dx40_;

	protected int dy40_;

	protected int width40_;

	protected int height40_;

	protected int frameAmplitude40_;

	protected int scale40_;

	protected int alpha40_;

	protected int frame40_;

	protected int imageId40_;

	protected int loopNum40_;

	protected int[] randImageIds40_;

	public int flipMode40_;

	protected int sebId40_;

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

	protected bool isVisible356_;

	protected int rotRate356_;

	protected int dx356_;

	protected int dy356_;

	protected int width356_;

	protected int height356_;

	protected int frameAmplitude356_;

	protected int alpha356_;

	protected int u356_;

	protected int v356_;

	protected int swidth356_;

	protected int sheight356_;

	protected int imageId356_;

	protected bool isVisible414_;

	protected int rotRate414_;

	protected int dx414_;

	protected int dy414_;

	protected int width414_;

	protected int height414_;

	protected int frameAmplitude414_;

	protected int alpha414_;

	protected int u414_;

	protected int v414_;

	protected int swidth414_;

	protected int sheight414_;

	protected int imageId414_;

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected int scale42_;

	protected int alpha42_;

	protected int frame42_;

	protected int imageId42_;

	protected int loopNum42_;

	protected int[] randImageIds42_;

	public int flipMode42_;

	protected int sebId42_;

	protected bool isVisible238_;

	protected int rotRate238_;

	protected int dx238_;

	protected int dy238_;

	protected int width238_;

	protected int height238_;

	protected int frameAmplitude238_;

	protected int alpha238_;

	protected int u238_;

	protected int v238_;

	protected int swidth238_;

	protected int sheight238_;

	protected int imageId238_;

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

	protected int imageId358_;

	protected bool isVisible416_;

	protected int rotRate416_;

	protected int dx416_;

	protected int dy416_;

	protected int width416_;

	protected int height416_;

	protected int frameAmplitude416_;

	protected int alpha416_;

	protected int u416_;

	protected int v416_;

	protected int swidth416_;

	protected int sheight416_;

	protected int imageId416_;

	protected bool isVisible44_;

	protected int rotRate44_;

	protected int dx44_;

	protected int dy44_;

	protected int width44_;

	protected int height44_;

	protected int frameAmplitude44_;

	protected int scale44_;

	protected int alpha44_;

	protected int frame44_;

	protected int imageId44_;

	protected int loopNum44_;

	protected int[] randImageIds44_;

	public int flipMode44_;

	protected int sebId44_;

	protected bool isVisible240_;

	protected int rotRate240_;

	protected int dx240_;

	protected int dy240_;

	protected int width240_;

	protected int height240_;

	protected int frameAmplitude240_;

	protected int alpha240_;

	protected int u240_;

	protected int v240_;

	protected int swidth240_;

	protected int sheight240_;

	protected int imageId240_;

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

	protected bool isVisible418_;

	protected int rotRate418_;

	protected int dx418_;

	protected int dy418_;

	protected int width418_;

	protected int height418_;

	protected int frameAmplitude418_;

	protected int alpha418_;

	protected int u418_;

	protected int v418_;

	protected int swidth418_;

	protected int sheight418_;

	protected int imageId418_;

	protected bool isVisible46_;

	protected int rotRate46_;

	protected int dx46_;

	protected int dy46_;

	protected int width46_;

	protected int height46_;

	protected int frameAmplitude46_;

	protected int scale46_;

	protected int alpha46_;

	protected int frame46_;

	protected int imageId46_;

	protected int loopNum46_;

	protected int[] randImageIds46_;

	public int flipMode46_;

	protected int sebId46_;

	protected bool isVisible242_;

	protected int rotRate242_;

	protected int dx242_;

	protected int dy242_;

	protected int width242_;

	protected int height242_;

	protected int frameAmplitude242_;

	protected int alpha242_;

	protected int u242_;

	protected int v242_;

	protected int swidth242_;

	protected int sheight242_;

	protected int imageId242_;

	protected bool isVisible362_;

	protected int rotRate362_;

	protected int dx362_;

	protected int dy362_;

	protected int width362_;

	protected int height362_;

	protected int frameAmplitude362_;

	protected int alpha362_;

	protected int u362_;

	protected int v362_;

	protected int swidth362_;

	protected int sheight362_;

	protected int imageId362_;

	protected bool isVisible420_;

	protected int rotRate420_;

	protected int dx420_;

	protected int dy420_;

	protected int width420_;

	protected int height420_;

	protected int frameAmplitude420_;

	protected int alpha420_;

	protected int u420_;

	protected int v420_;

	protected int swidth420_;

	protected int sheight420_;

	protected int imageId420_;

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

	protected bool isVisible244_;

	protected int rotRate244_;

	protected int dx244_;

	protected int dy244_;

	protected int width244_;

	protected int height244_;

	protected int frameAmplitude244_;

	protected int alpha244_;

	protected int u244_;

	protected int v244_;

	protected int swidth244_;

	protected int sheight244_;

	protected int imageId244_;

	protected bool isVisible364_;

	protected int rotRate364_;

	protected int dx364_;

	protected int dy364_;

	protected int width364_;

	protected int height364_;

	protected int frameAmplitude364_;

	protected int alpha364_;

	protected int u364_;

	protected int v364_;

	protected int swidth364_;

	protected int sheight364_;

	protected int imageId364_;

	protected bool isVisible422_;

	protected int rotRate422_;

	protected int dx422_;

	protected int dy422_;

	protected int width422_;

	protected int height422_;

	protected int frameAmplitude422_;

	protected int alpha422_;

	protected int u422_;

	protected int v422_;

	protected int swidth422_;

	protected int sheight422_;

	protected int imageId422_;

	protected bool isVisible447_;

	protected int rotRate447_;

	protected int dx447_;

	protected int dy447_;

	protected int width447_;

	protected int height447_;

	protected int frameAmplitude447_;

	protected int alpha447_;

	protected int u447_;

	protected int v447_;

	protected int swidth447_;

	protected int sheight447_;

	protected int imageId447_;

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

	protected bool isVisible204_;

	protected int rotRate204_;

	protected int dx204_;

	protected int dy204_;

	protected int width204_;

	protected int height204_;

	protected int frameAmplitude204_;

	protected int alpha204_;

	protected int u204_;

	protected int v204_;

	protected int swidth204_;

	protected int sheight204_;

	protected int imageId204_;

	protected bool isVisible366_;

	protected int rotRate366_;

	protected int dx366_;

	protected int dy366_;

	protected int width366_;

	protected int height366_;

	protected int frameAmplitude366_;

	protected int alpha366_;

	protected int u366_;

	protected int v366_;

	protected int swidth366_;

	protected int sheight366_;

	protected int imageId366_;

	protected bool isVisible424_;

	protected int rotRate424_;

	protected int dx424_;

	protected int dy424_;

	protected int width424_;

	protected int height424_;

	protected int frameAmplitude424_;

	protected int alpha424_;

	protected int u424_;

	protected int v424_;

	protected int swidth424_;

	protected int sheight424_;

	protected int imageId424_;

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

	protected bool isVisible368_;

	protected int rotRate368_;

	protected int dx368_;

	protected int dy368_;

	protected int width368_;

	protected int height368_;

	protected int frameAmplitude368_;

	protected int alpha368_;

	protected int u368_;

	protected int v368_;

	protected int swidth368_;

	protected int sheight368_;

	protected int imageId368_;

	protected bool isVisible426_;

	protected int rotRate426_;

	protected int dx426_;

	protected int dy426_;

	protected int width426_;

	protected int height426_;

	protected int frameAmplitude426_;

	protected int alpha426_;

	protected int u426_;

	protected int v426_;

	protected int swidth426_;

	protected int sheight426_;

	protected int imageId426_;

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

	protected bool isVisible248_;

	protected int rotRate248_;

	protected int dx248_;

	protected int dy248_;

	protected int width248_;

	protected int height248_;

	protected int frameAmplitude248_;

	protected int alpha248_;

	protected int u248_;

	protected int v248_;

	protected int swidth248_;

	protected int sheight248_;

	protected int imageId248_;

	protected bool isVisible370_;

	protected int rotRate370_;

	protected int dx370_;

	protected int dy370_;

	protected int width370_;

	protected int height370_;

	protected int frameAmplitude370_;

	protected int alpha370_;

	protected int u370_;

	protected int v370_;

	protected int swidth370_;

	protected int sheight370_;

	protected int imageId370_;

	protected bool isVisible428_;

	protected int rotRate428_;

	protected int dx428_;

	protected int dy428_;

	protected int width428_;

	protected int height428_;

	protected int frameAmplitude428_;

	protected int alpha428_;

	protected int u428_;

	protected int v428_;

	protected int swidth428_;

	protected int sheight428_;

	protected int imageId428_;

	protected bool isVisible56_;

	protected int rotRate56_;

	protected int dx56_;

	protected int dy56_;

	protected int width56_;

	protected int height56_;

	protected int frameAmplitude56_;

	protected int scale56_;

	protected int alpha56_;

	protected int frame56_;

	protected int imageId56_;

	protected int loopNum56_;

	protected int[] randImageIds56_;

	public int flipMode56_;

	protected int sebId56_;

	protected bool isVisible250_;

	protected int rotRate250_;

	protected int dx250_;

	protected int dy250_;

	protected int width250_;

	protected int height250_;

	protected int frameAmplitude250_;

	protected int alpha250_;

	protected int u250_;

	protected int v250_;

	protected int swidth250_;

	protected int sheight250_;

	protected int imageId250_;

	protected bool isVisible372_;

	protected int rotRate372_;

	protected int dx372_;

	protected int dy372_;

	protected int width372_;

	protected int height372_;

	protected int frameAmplitude372_;

	protected int alpha372_;

	protected int u372_;

	protected int v372_;

	protected int swidth372_;

	protected int sheight372_;

	protected int imageId372_;

	protected bool isVisible430_;

	protected int rotRate430_;

	protected int dx430_;

	protected int dy430_;

	protected int width430_;

	protected int height430_;

	protected int frameAmplitude430_;

	protected int alpha430_;

	protected int u430_;

	protected int v430_;

	protected int swidth430_;

	protected int sheight430_;

	protected int imageId430_;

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

	protected bool isVisible432_;

	protected int rotRate432_;

	protected int dx432_;

	protected int dy432_;

	protected int width432_;

	protected int height432_;

	protected int frameAmplitude432_;

	protected int alpha432_;

	protected int u432_;

	protected int v432_;

	protected int swidth432_;

	protected int sheight432_;

	protected int imageId432_;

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

	protected bool isVisible254_;

	protected int rotRate254_;

	protected int dx254_;

	protected int dy254_;

	protected int width254_;

	protected int height254_;

	protected int frameAmplitude254_;

	protected int alpha254_;

	protected int u254_;

	protected int v254_;

	protected int swidth254_;

	protected int sheight254_;

	protected int imageId254_;

	protected bool isVisible376_;

	protected int rotRate376_;

	protected int dx376_;

	protected int dy376_;

	protected int width376_;

	protected int height376_;

	protected int frameAmplitude376_;

	protected int alpha376_;

	protected int u376_;

	protected int v376_;

	protected int swidth376_;

	protected int sheight376_;

	protected int imageId376_;

	protected bool isVisible434_;

	protected int rotRate434_;

	protected int dx434_;

	protected int dy434_;

	protected int width434_;

	protected int height434_;

	protected int frameAmplitude434_;

	protected int alpha434_;

	protected int u434_;

	protected int v434_;

	protected int swidth434_;

	protected int sheight434_;

	protected int imageId434_;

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

	protected bool isVisible256_;

	protected int rotRate256_;

	protected int dx256_;

	protected int dy256_;

	protected int width256_;

	protected int height256_;

	protected int frameAmplitude256_;

	protected int alpha256_;

	protected int u256_;

	protected int v256_;

	protected int swidth256_;

	protected int sheight256_;

	protected int imageId256_;

	protected bool isVisible378_;

	protected int rotRate378_;

	protected int dx378_;

	protected int dy378_;

	protected int width378_;

	protected int height378_;

	protected int frameAmplitude378_;

	protected int alpha378_;

	protected int u378_;

	protected int v378_;

	protected int swidth378_;

	protected int sheight378_;

	protected int imageId378_;

	protected bool isVisible436_;

	protected int rotRate436_;

	protected int dx436_;

	protected int dy436_;

	protected int width436_;

	protected int height436_;

	protected int frameAmplitude436_;

	protected int alpha436_;

	protected int u436_;

	protected int v436_;

	protected int swidth436_;

	protected int sheight436_;

	protected int imageId436_;

	protected bool isVisible64_;

	protected int rotRate64_;

	protected int dx64_;

	protected int dy64_;

	protected int width64_;

	protected int height64_;

	protected int frameAmplitude64_;

	protected int scale64_;

	protected int alpha64_;

	protected int frame64_;

	protected int imageId64_;

	protected int loopNum64_;

	protected int[] randImageIds64_;

	public int flipMode64_;

	protected int sebId64_;

	protected bool isVisible258_;

	protected int rotRate258_;

	protected int dx258_;

	protected int dy258_;

	protected int width258_;

	protected int height258_;

	protected int frameAmplitude258_;

	protected int alpha258_;

	protected int u258_;

	protected int v258_;

	protected int swidth258_;

	protected int sheight258_;

	protected int imageId258_;

	protected bool isVisible380_;

	protected int rotRate380_;

	protected int dx380_;

	protected int dy380_;

	protected int width380_;

	protected int height380_;

	protected int frameAmplitude380_;

	protected int alpha380_;

	protected int u380_;

	protected int v380_;

	protected int swidth380_;

	protected int sheight380_;

	protected int imageId380_;

	protected bool isVisible438_;

	protected int rotRate438_;

	protected int dx438_;

	protected int dy438_;

	protected int width438_;

	protected int height438_;

	protected int frameAmplitude438_;

	protected int alpha438_;

	protected int u438_;

	protected int v438_;

	protected int swidth438_;

	protected int sheight438_;

	protected int imageId438_;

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

	protected bool isVisible260_;

	protected int rotRate260_;

	protected int dx260_;

	protected int dy260_;

	protected int width260_;

	protected int height260_;

	protected int frameAmplitude260_;

	protected int alpha260_;

	protected int u260_;

	protected int v260_;

	protected int swidth260_;

	protected int sheight260_;

	protected int imageId260_;

	protected bool isVisible382_;

	protected int rotRate382_;

	protected int dx382_;

	protected int dy382_;

	protected int width382_;

	protected int height382_;

	protected int frameAmplitude382_;

	protected int alpha382_;

	protected int u382_;

	protected int v382_;

	protected int swidth382_;

	protected int sheight382_;

	protected int imageId382_;

	protected bool isVisible440_;

	protected int rotRate440_;

	protected int dx440_;

	protected int dy440_;

	protected int width440_;

	protected int height440_;

	protected int frameAmplitude440_;

	protected int alpha440_;

	protected int u440_;

	protected int v440_;

	protected int swidth440_;

	protected int sheight440_;

	protected int imageId440_;

	protected bool isVisible68_;

	protected int rotRate68_;

	protected int dx68_;

	protected int dy68_;

	protected int width68_;

	protected int height68_;

	protected int frameAmplitude68_;

	protected int scale68_;

	protected int alpha68_;

	protected int frame68_;

	protected int imageId68_;

	protected int loopNum68_;

	protected int[] randImageIds68_;

	public int flipMode68_;

	protected int sebId68_;

	protected bool isVisible262_;

	protected int rotRate262_;

	protected int dx262_;

	protected int dy262_;

	protected int width262_;

	protected int height262_;

	protected int frameAmplitude262_;

	protected int alpha262_;

	protected int u262_;

	protected int v262_;

	protected int swidth262_;

	protected int sheight262_;

	protected int imageId262_;

	protected bool isVisible384_;

	protected int rotRate384_;

	protected int dx384_;

	protected int dy384_;

	protected int width384_;

	protected int height384_;

	protected int frameAmplitude384_;

	protected int alpha384_;

	protected int u384_;

	protected int v384_;

	protected int swidth384_;

	protected int sheight384_;

	protected int imageId384_;

	protected bool isVisible442_;

	protected int rotRate442_;

	protected int dx442_;

	protected int dy442_;

	protected int width442_;

	protected int height442_;

	protected int frameAmplitude442_;

	protected int alpha442_;

	protected int u442_;

	protected int v442_;

	protected int swidth442_;

	protected int sheight442_;

	protected int imageId442_;

	protected bool isVisible449_;

	protected int rotRate449_;

	protected int dx449_;

	protected int dy449_;

	protected int width449_;

	protected int height449_;

	protected int frameAmplitude449_;

	protected int alpha449_;

	protected int u449_;

	protected int v449_;

	protected int swidth449_;

	protected int sheight449_;

	protected int imageId449_;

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

	protected bool[] viewCitizenList_;

	protected int[] citizenBodyImgIdList_;

	protected int[] citizenArmImgIdList_;

	protected int[] citizenHeadImgIdList_;

	protected bool[] viewAgreeList_;

	protected bool[] viewDisagreeList_;

	protected int townMeetingCount_;

	protected string townName_;

	protected string townMeetingName_;

	protected int citizenNum_;

	protected int agreeNum_;

	protected int voteNum_;

	protected float voteGauge_;

	protected int[] citizenSebIdList_;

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

	protected virtual bool IsVisibleImagePattern264(int chipX, int chipY, int maxChipX, int maxChipY)
	{
		return false;
	}

	protected virtual void OnDrawChairs0(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawChairs0(OnDrawData arg)
	{
	}

	protected virtual void OnDrawChairs1(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawChairs1(OnDrawData arg)
	{
	}

	protected virtual void OnDrawChairs2(Graphics g, int x, int y)
	{
	}

	protected virtual void OnDrawChairs2(OnDrawData arg)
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
