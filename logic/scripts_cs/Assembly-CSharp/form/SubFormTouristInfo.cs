using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormTouristInfo : SubFormEx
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

	protected bool isVisible5_;

	protected int rotRate5_;

	protected int dx5_;

	protected int dy5_;

	protected int width5_;

	protected int height5_;

	protected int frameAmplitude5_;

	protected ScrollList scrollList0_;

	protected bool isEnableScrollListKeyInput0_;

	protected int mouseOverId5_;

	protected bool isVisible20_;

	protected int rotRate20_;

	protected int dx20_;

	protected int dy20_;

	protected int width20_;

	protected int height20_;

	protected int frameAmplitude20_;

	protected int alpha20_;

	protected bool isVisible122_;

	protected int rotRate122_;

	protected int dx122_;

	protected int dy122_;

	protected int width122_;

	protected int height122_;

	protected int frameAmplitude122_;

	protected int alpha122_;

	protected bool isVisible120_;

	protected int rotRate120_;

	protected int dx120_;

	protected int dy120_;

	protected int width120_;

	protected int height120_;

	protected int frameAmplitude120_;

	protected int alpha120_;

	protected bool isVisible93_;

	protected int rotRate93_;

	protected int dx93_;

	protected int dy93_;

	protected int width93_;

	protected int height93_;

	protected int frameAmplitude93_;

	protected int scale93_;

	protected int alpha93_;

	protected int frame93_;

	protected int imageId93_;

	protected int loopNum93_;

	protected int[] randImageIds93_;

	public int flipMode93_;

	protected int sebId93_;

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

	protected bool isVisible139_;

	protected int rotRate139_;

	protected int dx139_;

	protected int dy139_;

	protected int width139_;

	protected int height139_;

	protected int frameAmplitude139_;

	protected string text139_;

	protected int alpha139_;

	protected MyTextLayout[] textLayout139_;

	protected string[] oldTextLayoutText139_;

	private bool isDrawed139_;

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

	protected bool isVisible102_;

	protected int rotRate102_;

	protected int dx102_;

	protected int dy102_;

	protected int width102_;

	protected int height102_;

	protected int frameAmplitude102_;

	protected string text102_;

	protected int alpha102_;

	protected MyTextLayout[] textLayout102_;

	protected string[] oldTextLayoutText102_;

	private bool isDrawed102_;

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

	protected bool isVisible42_;

	protected int rotRate42_;

	protected int dx42_;

	protected int dy42_;

	protected int width42_;

	protected int height42_;

	protected int frameAmplitude42_;

	protected int alpha42_;

	protected bool isVisible132_;

	protected int rotRate132_;

	protected int dx132_;

	protected int dy132_;

	protected int width132_;

	protected int height132_;

	protected int frameAmplitude132_;

	protected int alpha132_;

	protected bool isVisible124_;

	protected int rotRate124_;

	protected int dx124_;

	protected int dy124_;

	protected int width124_;

	protected int height124_;

	protected int frameAmplitude124_;

	protected int alpha124_;

	protected bool isVisible95_;

	protected int rotRate95_;

	protected int dx95_;

	protected int dy95_;

	protected int width95_;

	protected int height95_;

	protected int frameAmplitude95_;

	protected int scale95_;

	protected int alpha95_;

	protected int frame95_;

	protected int imageId95_;

	protected int loopNum95_;

	protected int[] randImageIds95_;

	public int flipMode95_;

	protected int sebId95_;

	protected bool isVisible86_;

	protected int rotRate86_;

	protected int dx86_;

	protected int dy86_;

	protected int width86_;

	protected int height86_;

	protected int frameAmplitude86_;

	protected int scale86_;

	protected int alpha86_;

	protected int frame86_;

	protected int imageId86_;

	protected int loopNum86_;

	protected int[] randImageIds86_;

	public int flipMode86_;

	protected int sebId86_;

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

	protected bool isVisible141_;

	protected int rotRate141_;

	protected int dx141_;

	protected int dy141_;

	protected int width141_;

	protected int height141_;

	protected int frameAmplitude141_;

	protected string text141_;

	protected int alpha141_;

	protected MyTextLayout[] textLayout141_;

	protected string[] oldTextLayoutText141_;

	private bool isDrawed141_;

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

	protected bool isVisible104_;

	protected int rotRate104_;

	protected int dx104_;

	protected int dy104_;

	protected int width104_;

	protected int height104_;

	protected int frameAmplitude104_;

	protected string text104_;

	protected int alpha104_;

	protected MyTextLayout[] textLayout104_;

	protected string[] oldTextLayoutText104_;

	private bool isDrawed104_;

	protected bool isVisible113_;

	protected int rotRate113_;

	protected int dx113_;

	protected int dy113_;

	protected int width113_;

	protected int height113_;

	protected int frameAmplitude113_;

	protected int scale113_;

	protected int alpha113_;

	protected int frame113_;

	protected int imageId113_;

	protected int loopNum113_;

	protected int[] randImageIds113_;

	public int flipMode113_;

	protected int sebId113_;

	protected bool isVisible50_;

	protected int rotRate50_;

	protected int dx50_;

	protected int dy50_;

	protected int width50_;

	protected int height50_;

	protected int frameAmplitude50_;

	protected int alpha50_;

	protected bool isVisible134_;

	protected int rotRate134_;

	protected int dx134_;

	protected int dy134_;

	protected int width134_;

	protected int height134_;

	protected int frameAmplitude134_;

	protected int alpha134_;

	protected bool isVisible126_;

	protected int rotRate126_;

	protected int dx126_;

	protected int dy126_;

	protected int width126_;

	protected int height126_;

	protected int frameAmplitude126_;

	protected int alpha126_;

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

	protected bool isVisible88_;

	protected int rotRate88_;

	protected int dx88_;

	protected int dy88_;

	protected int width88_;

	protected int height88_;

	protected int frameAmplitude88_;

	protected int scale88_;

	protected int alpha88_;

	protected int frame88_;

	protected int imageId88_;

	protected int loopNum88_;

	protected int[] randImageIds88_;

	public int flipMode88_;

	protected int sebId88_;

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

	protected bool isVisible143_;

	protected int rotRate143_;

	protected int dx143_;

	protected int dy143_;

	protected int width143_;

	protected int height143_;

	protected int frameAmplitude143_;

	protected string text143_;

	protected int alpha143_;

	protected MyTextLayout[] textLayout143_;

	protected string[] oldTextLayoutText143_;

	private bool isDrawed143_;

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

	protected bool isVisible106_;

	protected int rotRate106_;

	protected int dx106_;

	protected int dy106_;

	protected int width106_;

	protected int height106_;

	protected int frameAmplitude106_;

	protected string text106_;

	protected int alpha106_;

	protected MyTextLayout[] textLayout106_;

	protected string[] oldTextLayoutText106_;

	private bool isDrawed106_;

	protected bool isVisible115_;

	protected int rotRate115_;

	protected int dx115_;

	protected int dy115_;

	protected int width115_;

	protected int height115_;

	protected int frameAmplitude115_;

	protected int scale115_;

	protected int alpha115_;

	protected int frame115_;

	protected int imageId115_;

	protected int loopNum115_;

	protected int[] randImageIds115_;

	public int flipMode115_;

	protected int sebId115_;

	protected bool isVisible58_;

	protected int rotRate58_;

	protected int dx58_;

	protected int dy58_;

	protected int width58_;

	protected int height58_;

	protected int frameAmplitude58_;

	protected int alpha58_;

	protected bool isVisible136_;

	protected int rotRate136_;

	protected int dx136_;

	protected int dy136_;

	protected int width136_;

	protected int height136_;

	protected int frameAmplitude136_;

	protected int alpha136_;

	protected bool isVisible128_;

	protected int rotRate128_;

	protected int dx128_;

	protected int dy128_;

	protected int width128_;

	protected int height128_;

	protected int frameAmplitude128_;

	protected int alpha128_;

	protected bool isVisible99_;

	protected int rotRate99_;

	protected int dx99_;

	protected int dy99_;

	protected int width99_;

	protected int height99_;

	protected int frameAmplitude99_;

	protected int scale99_;

	protected int alpha99_;

	protected int frame99_;

	protected int imageId99_;

	protected int loopNum99_;

	protected int[] randImageIds99_;

	public int flipMode99_;

	protected int sebId99_;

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

	protected bool isVisible145_;

	protected int rotRate145_;

	protected int dx145_;

	protected int dy145_;

	protected int width145_;

	protected int height145_;

	protected int frameAmplitude145_;

	protected string text145_;

	protected int alpha145_;

	protected MyTextLayout[] textLayout145_;

	protected string[] oldTextLayoutText145_;

	private bool isDrawed145_;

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

	protected bool isVisible108_;

	protected int rotRate108_;

	protected int dx108_;

	protected int dy108_;

	protected int width108_;

	protected int height108_;

	protected int frameAmplitude108_;

	protected string text108_;

	protected int alpha108_;

	protected MyTextLayout[] textLayout108_;

	protected string[] oldTextLayoutText108_;

	private bool isDrawed108_;

	protected bool isVisible117_;

	protected int rotRate117_;

	protected int dx117_;

	protected int dy117_;

	protected int width117_;

	protected int height117_;

	protected int frameAmplitude117_;

	protected int scale117_;

	protected int alpha117_;

	protected int frame117_;

	protected int imageId117_;

	protected int loopNum117_;

	protected int[] randImageIds117_;

	public int flipMode117_;

	protected int sebId117_;

	protected bool isVisible66_;

	protected int rotRate66_;

	protected int dx66_;

	protected int dy66_;

	protected int width66_;

	protected int height66_;

	protected int frameAmplitude66_;

	protected int alpha66_;

	protected bool isVisible138_;

	protected int rotRate138_;

	protected int dx138_;

	protected int dy138_;

	protected int width138_;

	protected int height138_;

	protected int frameAmplitude138_;

	protected int alpha138_;

	protected bool isVisible130_;

	protected int rotRate130_;

	protected int dx130_;

	protected int dy130_;

	protected int width130_;

	protected int height130_;

	protected int frameAmplitude130_;

	protected int alpha130_;

	protected bool isVisible101_;

	protected int rotRate101_;

	protected int dx101_;

	protected int dy101_;

	protected int width101_;

	protected int height101_;

	protected int frameAmplitude101_;

	protected int scale101_;

	protected int alpha101_;

	protected int frame101_;

	protected int imageId101_;

	protected int loopNum101_;

	protected int[] randImageIds101_;

	public int flipMode101_;

	protected int sebId101_;

	protected bool isVisible92_;

	protected int rotRate92_;

	protected int dx92_;

	protected int dy92_;

	protected int width92_;

	protected int height92_;

	protected int frameAmplitude92_;

	protected int scale92_;

	protected int alpha92_;

	protected int frame92_;

	protected int imageId92_;

	protected int loopNum92_;

	protected int[] randImageIds92_;

	public int flipMode92_;

	protected int sebId92_;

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

	protected bool isVisible147_;

	protected int rotRate147_;

	protected int dx147_;

	protected int dy147_;

	protected int width147_;

	protected int height147_;

	protected int frameAmplitude147_;

	protected string text147_;

	protected int alpha147_;

	protected MyTextLayout[] textLayout147_;

	protected string[] oldTextLayoutText147_;

	private bool isDrawed147_;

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

	protected bool isVisible110_;

	protected int rotRate110_;

	protected int dx110_;

	protected int dy110_;

	protected int width110_;

	protected int height110_;

	protected int frameAmplitude110_;

	protected string text110_;

	protected int alpha110_;

	protected MyTextLayout[] textLayout110_;

	protected string[] oldTextLayoutText110_;

	private bool isDrawed110_;

	protected bool isVisible119_;

	protected int rotRate119_;

	protected int dx119_;

	protected int dy119_;

	protected int width119_;

	protected int height119_;

	protected int frameAmplitude119_;

	protected int scale119_;

	protected int alpha119_;

	protected int frame119_;

	protected int imageId119_;

	protected int loopNum119_;

	protected int[] randImageIds119_;

	public int flipMode119_;

	protected int sebId119_;

	protected bool isVisible6_;

	protected int rotRate6_;

	protected int dx6_;

	protected int dy6_;

	protected int width6_;

	protected int height6_;

	protected int frameAmplitude6_;

	protected string text6_;

	protected int alpha6_;

	protected MyTextLayout[] textLayout6_;

	protected string[] oldTextLayoutText6_;

	private bool isDrawed6_;

	protected string[] nameList_;

	protected bool[] viewLevel1List_;

	protected bool[] viewLevel2List_;

	protected bool[] viewLevel3List_;

	protected bool[] viewLevel4List_;

	protected bool[] viewLevel5List_;

	protected bool[] viewBuildingList1_;

	protected bool[] viewBuildingList2_;

	protected bool[] viewBuildingList3_;

	protected bool[] viewBuildingList4_;

	protected bool[] viewBuildingList5_;

	protected int[] buildingSebIdList1_;

	protected int[] buildingSebIdList2_;

	protected int[] buildingSebIdList3_;

	protected int[] buildingSebIdList4_;

	protected int[] buildingSebIdList5_;

	protected int[] buildingImgIdList1_;

	protected int[] buildingImgIdList2_;

	protected int[] buildingImgIdList3_;

	protected int[] buildingImgIdList4_;

	protected int[] buildingImgIdList5_;

	protected bool[] viewEffectList1_;

	protected bool[] viewEffectList2_;

	protected bool[] viewEffectList3_;

	protected bool[] viewEffectList4_;

	protected bool[] viewEffectList5_;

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
