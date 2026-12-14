using System.Collections.Generic;
using MyFormEditor;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormMarry : SubFormEx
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

	protected bool isVisible32_;

	protected int rotRate32_;

	protected int dx32_;

	protected int dy32_;

	protected int width32_;

	protected int height32_;

	protected int frameAmplitude32_;

	protected int alpha32_;

	protected int u32_;

	protected int v32_;

	protected int swidth32_;

	protected int sheight32_;

	protected int imageId32_;

	protected bool isVisible54_;

	protected int rotRate54_;

	protected int dx54_;

	protected int dy54_;

	protected int width54_;

	protected int height54_;

	protected int frameAmplitude54_;

	protected int alpha54_;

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

	protected bool isVisible80_;

	protected int rotRate80_;

	protected int dx80_;

	protected int dy80_;

	protected int width80_;

	protected int height80_;

	protected int frameAmplitude80_;

	protected int scale80_;

	protected int alpha80_;

	protected int frame80_;

	protected int imageId80_;

	protected int loopNum80_;

	protected int[] randImageIds80_;

	public int flipMode80_;

	protected int sebId80_;

	protected bool isVisible86_;

	protected int rotRate86_;

	protected int dx86_;

	protected int dy86_;

	protected int width86_;

	protected int height86_;

	protected int frameAmplitude86_;

	protected int alpha86_;

	protected bool isVisible96_;

	protected int rotRate96_;

	protected int dx96_;

	protected int dy96_;

	protected int width96_;

	protected int height96_;

	protected int frameAmplitude96_;

	protected int alpha96_;

	protected bool isVisible87_;

	protected int rotRate87_;

	protected int dx87_;

	protected int dy87_;

	protected int width87_;

	protected int height87_;

	protected int frameAmplitude87_;

	protected string text87_;

	protected int alpha87_;

	protected MyTextLayout textLayout87_;

	protected string oldTextLayoutText87_;

	private bool isDrawed87_;

	protected bool isVisible100_;

	protected int rotRate100_;

	protected int dx100_;

	protected int dy100_;

	protected int width100_;

	protected int height100_;

	protected int frameAmplitude100_;

	protected int alpha100_;

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected string text88_;

	protected int alpha88_;

	protected MyTextLayout textLayout88_;

	protected string oldTextLayoutText88_;

	private bool isDrawed88_;

	protected bool isVisible52_;

	protected int rotRate52_;

	protected int dx52_;

	protected int dy52_;

	protected int width52_;

	protected int height52_;

	protected int frameAmplitude52_;

	protected int alpha52_;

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

	protected bool isVisible78_;

	protected int rotRate78_;

	protected int dx78_;

	protected int dy78_;

	protected int width78_;

	protected int height78_;

	protected int frameAmplitude78_;

	protected int scale78_;

	protected int alpha78_;

	protected int frame78_;

	protected int imageId78_;

	protected int loopNum78_;

	protected int[] randImageIds78_;

	public int flipMode78_;

	protected int sebId78_;

	protected bool isVisible89_;

	protected int rotRate89_;

	protected int dx89_;

	protected int dy89_;

	protected int width89_;

	protected int height89_;

	protected int frameAmplitude89_;

	protected int alpha89_;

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

	protected bool isVisible91_;

	protected int rotRate91_;

	protected int dx91_;

	protected int dy91_;

	protected int width91_;

	protected int height91_;

	protected int frameAmplitude91_;

	protected int alpha91_;

	protected bool isVisible85_;

	protected int rotRate85_;

	protected int dx85_;

	protected int dy85_;

	protected int width85_;

	protected int height85_;

	protected int frameAmplitude85_;

	protected string text85_;

	protected int alpha85_;

	protected MyTextLayout textLayout85_;

	protected string oldTextLayoutText85_;

	private bool isDrawed85_;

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

	protected bool isVisible81_;

	protected int rotRate81_;

	protected int dx81_;

	protected int dy81_;

	protected int width81_;

	protected int height81_;

	protected int frameAmplitude81_;

	protected int scale81_;

	protected int alpha81_;

	protected int frame81_;

	protected int imageId81_;

	protected int loopNum81_;

	protected int[] randImageIds81_;

	public int flipMode81_;

	protected int sebId81_;

	protected bool isVisible48_;

	protected int rotRate48_;

	protected int dx48_;

	protected int dy48_;

	protected int width48_;

	protected int height48_;

	protected int frameAmplitude48_;

	protected string text48_;

	protected int alpha48_;

	protected MyTextLayout textLayout48_;

	protected string oldTextLayoutText48_;

	private bool isDrawed48_;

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

	protected bool isVisible82_;

	protected int rotRate82_;

	protected int dx82_;

	protected int dy82_;

	protected int width82_;

	protected int height82_;

	protected int frameAmplitude82_;

	protected int scale82_;

	protected int alpha82_;

	protected int frame82_;

	protected int imageId82_;

	protected int loopNum82_;

	protected int[] randImageIds82_;

	public int flipMode82_;

	protected int sebId82_;

	protected bool isVisible49_;

	protected int rotRate49_;

	protected int dx49_;

	protected int dy49_;

	protected int width49_;

	protected int height49_;

	protected int frameAmplitude49_;

	protected string text49_;

	protected int alpha49_;

	protected MyTextLayout textLayout49_;

	protected string oldTextLayoutText49_;

	private bool isDrawed49_;

	protected bool isVisible64_;

	protected int rotRate64_;

	protected int dx64_;

	protected int dy64_;

	protected int width64_;

	protected int height64_;

	protected int frameAmplitude64_;

	protected int alpha64_;

	protected bool isVisible67_;

	protected int rotRate67_;

	protected int dx67_;

	protected int dy67_;

	protected int width67_;

	protected int height67_;

	protected int frameAmplitude67_;

	protected int alpha67_;

	protected bool isVisible68_;

	protected int rotRate68_;

	protected int dx68_;

	protected int dy68_;

	protected int width68_;

	protected int height68_;

	protected int frameAmplitude68_;

	protected int alpha68_;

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

	protected bool isVisible66_;

	protected int rotRate66_;

	protected int dx66_;

	protected int dy66_;

	protected int width66_;

	protected int height66_;

	protected int frameAmplitude66_;

	protected int alpha66_;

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

	protected bool isVisible70_;

	protected int rotRate70_;

	protected int dx70_;

	protected int dy70_;

	protected int width70_;

	protected int height70_;

	protected int frameAmplitude70_;

	protected int alpha70_;

	protected bool isVisible71_;

	protected int rotRate71_;

	protected int dx71_;

	protected int dy71_;

	protected int width71_;

	protected int height71_;

	protected int frameAmplitude71_;

	protected int alpha71_;

	protected bool isVisible72_;

	protected int rotRate72_;

	protected int dx72_;

	protected int dy72_;

	protected int width72_;

	protected int height72_;

	protected int frameAmplitude72_;

	protected string text72_;

	protected int alpha72_;

	protected MyTextLayout textLayout72_;

	protected string oldTextLayoutText72_;

	private bool isDrawed72_;

	protected bool isVisible73_;

	protected int rotRate73_;

	protected int dx73_;

	protected int dy73_;

	protected int width73_;

	protected int height73_;

	protected int frameAmplitude73_;

	protected int alpha73_;

	protected bool isVisible74_;

	protected int rotRate74_;

	protected int dx74_;

	protected int dy74_;

	protected int width74_;

	protected int height74_;

	protected int frameAmplitude74_;

	protected int alpha74_;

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

	protected bool isVisible50_;

	protected int rotRate50_;

	protected int dx50_;

	protected int dy50_;

	protected int width50_;

	protected int height50_;

	protected int frameAmplitude50_;

	protected int alpha50_;

	protected int u50_;

	protected int v50_;

	protected int swidth50_;

	protected int sheight50_;

	protected int imageId50_;

	protected bool isVisible51_;

	protected int rotRate51_;

	protected int dx51_;

	protected int dy51_;

	protected int width51_;

	protected int height51_;

	protected int frameAmplitude51_;

	protected string text51_;

	protected int alpha51_;

	protected string[] citizenFamilyNameList_;

	protected string[] citizenNameList_;

	protected int[] citizenHeadImgIdList_;

	protected int[] citizenArmImgIdList_;

	protected int[] citizenBodyImgIdList_;

	protected int[] buildingSebIdList_;

	protected int[] buildingImgIdList_;

	protected bool[] isSelectFamilyNameList_;

	protected bool[] isSelectHouseList_;

	protected int[] citizenSebIdList_;

	protected bool[] viewPetList_;

	protected int[] petImgIdList_;

	protected int[] landPriceList_;

	protected int[] comfortableLivingList_;

	protected Color[] paramColorList_;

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
