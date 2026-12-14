using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MyFormEditor;
using data;
using game;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace form;

public class GameForm : MyFormBase
{
	public enum ANALYTICS_TYPE
	{
		LAND_PRICE = 0,
		POPULAR = 1,
		COMFORTABLE_LIVING = 2,
		SALES = 3,
		MAX = 4
	}

	public enum CHANGE_LAYER_MODE
	{
		NONE = -1,
		UP = 0,
		DOWN = 1,
		FLAT = 2
	}

	public enum BUILD_ASSIST_BTN
	{
		NONE = -1,
		NORMAL = 0,
		RENDER = 1,
		HIDE = 2,
		MAX = 3
	}

	public enum REPLACE_TYPE
	{
		NORMAL = 0,
		DIRECT = 1,
		REBUILD = 2
	}

	private enum DRAW
	{
		DYNAMIC = 0,
		STATIC = 1
	}

	private struct CellLocation(int xi, int yi)
	{
		public readonly int Xi = 0;

		public readonly int Yi = 0;
	}

	public enum BTN
	{
		ROTATE = 0,
		DECIDE = 1,
		START = 2,
		UP = 3,
		DOWN = 4,
		ADD_LAND = 5,
		REMOVE_LAND = 6
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateCellLocations_003Ed__198 : IEnumerable<CellLocation>, IEnumerable, IEnumerator<CellLocation>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private CellLocation _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private DRAW draw;

		public DRAW _003C_003E3__draw;

		public GameForm _003C_003E4__this;

		private int _003Cw_003E5__2;

		private int _003Ch_003E5__3;

		private MapBase.StructPos _003CcamLoc_003E5__4;

		private int _003Cwidth_003E5__5;

		private int _003Cheight_003E5__6;

		private int _003Ctyi_003E5__7;

		private int _003Ctxi_003E5__8;

		CellLocation IEnumerator<CellLocation>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateCellLocations_003Ed__198(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<CellLocation> IEnumerable<CellLocation>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private int eventCheckFrame_;

	public bool eventCheck_;

	private Offscreen offGameScreen_;

	private bool resetOffscreen_;

	public const int VIEW_X = 0;

	public const int VIEW_Y = 0;

	public static int VIEW_W;

	public static int VIEW_H;

	public int frame_;

	public int frame2_;

	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_DESTROY = 2;

	public const int STATE_REPLACE = 3;

	public const int STATE_CHANGE_LAYER = 4;

	public const int STATE_FOCUS = 5;

	public const int STATE_USE_AREA_DEED = 6;

	public const int STATE_INVITE = 7;

	public const int STATE_RESTORE_HOUSE = 8;

	public const int STATE_ANALYTICS = 9;

	public int state_;

	private static readonly int[][] softLabels_;

	private int select_;

	private int selected_;

	private int page_;

	public int camX_;

	public int camY_;

	public Map map_;

	public int mapIdx_;

	public int scale_;

	private int pinchScaleValue_;

	private const int PINCH_SCALE_HIDE_FRAME = 40;

	private int pinchScaleFrame_;

	private bool isPinch_;

	private static int PINCH_SACLE_PADDING;

	private int scaleMin_;

	private int scaleMax_;

	private const int SCALE_MIN = 50;

	private const int SCALE_MAX = 200;

	public POS curCelPos_;

	private bool outrange_;

	private BlurControl blurControl_;

	private SubFormMainTopBarSub mainTopBarSub_;

	private SubFormBackGroundSub backGroundSub_;

	private SubFormMainBtmBarSub mainBtmBarSub_;

	private SubFormUIBuildInfoSub uiBuildInfoSub_;

	private SubFormUIReportSub uiReportSub_;

	public SubFormRankUpReportSub uiTownRankUpReportSub_;

	public SubFormUIInviteSub uiInviteSub_;

	private bool isDemoTalkEnd_;

	private long touchBegin_;

	internal FastVector touchCameraPoint_;

	internal Vector3D touchCameraSpeed_;

	internal Vector3D touchCameraDecimal_;

	internal bool touchDragCamera_;

	internal bool isCameraDragging_;

	public bool touchSkip_;

	public bool touchCursorRevision_;

	private int[] getScaleRange_tmp;

	private static int CURSOR_HIDE_WAIT;

	private int cursorPressCnt_;

	private int cursorHideWait_;

	private bool isCursorButton_;

	private long lastPinchTime_;

	private List<POS> curCelPosList_;

	private AppData.Straight catchPos_;

	private ChipModel buildChipModel_;

	private int buildFlip_;

	private int buildTurn_;

	private POS buildStartPos_;

	private bool isBuildRender_;

	private List<POS> buildPosList_;

	private POS directPos_;

	private RebuildingData rebuildingData_;

	public CHANGE_LAYER_MODE changeLayerMode_;

	private Dictionary<Map.Building, CombinationData> buildingToCombinations_;

	private List<Matching> matchingList_;

	private int matchingNum_;

	public PreCitizen invitePreCitizen_;

	public Map.BackupHouse bkHouse_;

	private POS focusPos_;

	private bool isFocus_;

	private int focusSpeed_;

	private bool keepStateAfterFocus_;

	private const int FOCUS_SPEED_DEF = 20;

	public bool isFocusPsnger_;

	public Psnger focusPsnger_;

	public int focusWait_;

	public List<Map.Building> focusBuildingList_;

	public List<MapChip> focusChipList_;

	private bool viewConstructer_;

	private int constructerFrame_;

	private int waitFrame_;

	public int destroyAreaId_;

	public static string[] ANALITICS_NAME;

	public ANALYTICS_TYPE analyticsType_;

	public REPLACE_TYPE replaceType_;

	public static string[] BTN_TEXT;

	public static int[] BTN_TOUCH_ID;

	public override string ToString()
	{
		return null;
	}

	public GameForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public bool ChangeState(int state)
	{
		return false;
	}

	public void GameScreenLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public bool RenderGameScreen(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public void ResetOffscreen()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public void _update()
	{
	}

	private void _update2()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public void DrawPinchScaleForDebug(Graphics g, int x, int y)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public void OnTopFormChangedToSubForm()
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void SetSoftLabel(int state)
	{
	}

	public void SetSoftLabel(int labelLeft, int labelRight)
	{
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	private void SetScale(MapBase map, int scale, bool save = true)
	{
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	public bool MoveCursor(MapBase map)
	{
		return false;
	}

	public bool MoveCursor(bool key, MapBase map)
	{
		return false;
	}

	public void ResetCursor()
	{
	}

	public void SetCameraPosition(MapBase map, int x, int y)
	{
	}

	public void SetCursor(MapBase map, int x, int y)
	{
	}

	private void InitCursorPos(MapBase mapBase)
	{
	}

	private List<POS> GetCurCel(POS curCelPos)
	{
		return null;
	}

	private void InitCursor(MapBase mapBase)
	{
	}

	private void InitCatchPos(int x, int y)
	{
	}

	private void SetCatchPos(int sx, int sy, int ex, int ey, int len = 5)
	{
	}

	private void UpdateCatchPos(MapBase map)
	{
	}

	private void ResetCatchPos()
	{
	}

	private void TypeDown()
	{
	}

	private void TypeDrag(MapBase map, float dx, float dy, int[] pt, bool flg = false)
	{
	}

	private void TypeOn()
	{
	}

	private void TypeClick(int touchX, int touchY)
	{
	}

	private void TypeUp(float dx, float dy)
	{
	}

	private void TypePinch(MapBase map, TouchEvent e, bool scaling = true)
	{
	}

	public bool isCurrentState(int state)
	{
		return false;
	}

	public bool IsProgressTime()
	{
		return false;
	}

	private float GetFocusDistance(int x, int y)
	{
		return 0f;
	}

	private bool Focus(int x, int y, float speed)
	{
		return false;
	}

	private void ExecDelayEvent()
	{
	}

	private bool OutOfScreen(Graphics g, Creature creature)
	{
		return false;
	}

	private bool OutOfScreen(Graphics g, int x, int y, int w, int h)
	{
		return false;
	}

	private bool OutOfScreen(Graphics g, Creature creature, int offX, int offY)
	{
		return false;
	}

	private bool OutOfScreen2(Graphics g, int x, int y, int w, int h)
	{
		return false;
	}

	private bool CheckLotTouch(float touchX, float touchY, float touchW, float touchH, bool scale = true)
	{
		return false;
	}

	public static void DrawTextLayout(Graphics g, string text, float x, float y, float w, float h, int size, int color, int anchor, bool isTextLayout, int linespace = 0)
	{
	}

	private void ExecuteTimeEvent()
	{
	}

	private void ExecuteFrameEvent()
	{
	}

	private void ExecuteHourlyEvent()
	{
	}

	private void ExecuteTimeZoneEvent()
	{
	}

	private void ExecuteDailyEvent()
	{
	}

	private void ExecuteMonthlyEvent()
	{
	}

	private void ExecuteYearlyEvent()
	{
	}

	private void FinalExecuteHourlyEvent()
	{
	}

	private void FinalExecuteTimeZoneEvent()
	{
	}

	private void FinalExecuteDailyEvent()
	{
	}

	private void FinalExecuteMonthlyEvent()
	{
	}

	private void FinalExecuteYearlyEvent()
	{
	}

	private void InitMain()
	{
	}

	private void InsertAnalytics(Graphics g, int offX, int offY)
	{
	}

	private bool RenderGameScreenMain(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool StaticGameScreenMain(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool UpdateMain()
	{
		return false;
	}

	public override bool ProcessBackKey()
	{
		return false;
	}

	private bool UpdateMain2()
	{
		return false;
	}

	private void DrawMain(Graphics g)
	{
	}

	public bool OnTouchEventMain(TouchEvent e)
	{
		return false;
	}

	private void OnTouchCameraMain(int type, int v, TouchEvent e)
	{
	}

	public void ExecuteClickEvent()
	{
	}

	private void ExecuteClickEvent(POS oldCurSelPos)
	{
	}

	public List<Map.Building> GetCursorBuildingList()
	{
		return null;
	}

	private int GetFrontBuildingIndexOf(List<POS> curCelList)
	{
		return 0;
	}

	public void ExecuteTouchEventBuilding(Map.Building building)
	{
	}

	public void StartBuild(ChipModel buildChipModel)
	{
	}

	public void StartRebuild(POS pos, ChipModel buildChipModel, RebuildingData rebuildingData)
	{
	}

	public void SetBuildChip(ChipModel buildChipModel, POS excludePos)
	{
	}

	private void InitBuild()
	{
	}

	public void InitFocusPsnger(Psnger psnger)
	{
	}

	public void ResetFocusPsnger()
	{
	}

	public void InitFocusChip(int xi, int yi)
	{
	}

	public void InitFocusPos(int x, int y)
	{
	}

	public void ResetFocus()
	{
	}

	private void InitFocusSpeed(int x, int y)
	{
	}

	public void InitCameraPosition_Main(int xi, int yi)
	{
	}

	[IteratorStateMachine(typeof(_003CEnumerateCellLocations_003Ed__198))]
	private IEnumerable<CellLocation> EnumerateCellLocations(DRAW draw)
	{
		return null;
	}

	private void InsertMapChip_Main(Graphics g, int offX, int offY, DRAW draw, bool[] focusChips)
	{
	}

	private void InsertPsnger(Graphics g, int offX, int offY, bool[] focusChips)
	{
	}

	private void InsertShip(Graphics g, int offX, int offY, bool[] focusChips)
	{
	}

	private void RenderDrawMapChip(Graphics g, int offX, int offY)
	{
	}

	public void _renderDrawSelectFrame(Graphics g, int xi, int yi, int size, int offX, int offY, int frame, bool center = true, bool checkBuilding = false, bool checkFloor = false, bool isRenderMode = false, bool checkScreen = true)
	{
	}

	private void RenderDrawSelectBuildChip(Graphics g, int offX, int offY)
	{
	}

	private void _drawHeadList(Graphics g, Map.Building building, List<string> citizenIdList, float x, float y)
	{
	}

	private void _renderDrawSelectBuild(Graphics g, MapChip chip, ChipModelData buildModel, int offX, int offY, int flip, int turn)
	{
	}

	private void RenderDrawPsnger(Graphics g, int offX, int offY)
	{
	}

	private void RenderDrawBird(Graphics g, int offX, int offY)
	{
	}

	private void RenderDrawBuildPosList(Graphics g, int offX, int offY)
	{
	}

	private void DrawBuildBtn(Graphics g)
	{
	}

	public List<BTN> GetBtnList()
	{
		return null;
	}

	private void DrawCursorMain(Graphics g)
	{
	}

	private void DrawBuildAssistBtn(Graphics g)
	{
	}

	private bool TouchEvent_Decide(int type)
	{
		return false;
	}

	private void TouchEvent_Build(POS cursorPos)
	{
	}

	private void _buildNature(List<POS> list, ChipModel chipModel)
	{
	}

	private void _build(POS pos, int size, ChipModel chipModel, int price, int flip, int turn, bool isFinalize)
	{
	}

	private void TouchEvent_Destroy()
	{
	}

	public void TouchEvent_Replace(POS cursorPos, MapChip cursorChip)
	{
	}

	private void _replace(POS pos, ChipModel chipModel, RebuildingData rebuildingData, int flip, int turn, POS oldPos, int oldSize)
	{
	}

	private void TouchEvent_ChangeLayer(POS cursorPos, MapChip cursorChip)
	{
	}

	private void TouchEvent_Invite(POS cursorPos)
	{
	}

	private void TouchEvent_RestoreHouse(POS cursorPos)
	{
	}

	private void _restoreBkHouse(Map.BackupHouse bkHouse, POS pos)
	{
	}

	private bool TouchEvent_Rotate(int type)
	{
		return false;
	}

	private bool TouchEvent_Start(int type)
	{
		return false;
	}

	private bool TouchEvent_BuildAssistBtn(TouchEvent e)
	{
		return false;
	}

	private void ButtonEvent_BuildAssistBtn(int value)
	{
	}

	private bool TouchEvent_Up(int type)
	{
		return false;
	}

	private bool TouchEvent_Down(int type)
	{
		return false;
	}

	private bool TouchEvent_FocusReset(int type)
	{
		return false;
	}

	private bool CheckDirect(List<bool> list, MapChipBase.DIRECT direct)
	{
		return false;
	}

	private void ChangeDirect(MapChipBase.DIRECT direct, bool playSe = true)
	{
	}

	private void CheckSlopeDirect(POS pos)
	{
	}

	private List<POS> GetBuildPosList()
	{
		return null;
	}

	private bool IsOut(MapChip chip)
	{
		return false;
	}

	private bool IsCancel(MapChip chip)
	{
		return false;
	}

	private List<bool> GetSlopeDirect(int xi = -1, int yi = -1)
	{
		return null;
	}

	public BUILD_ASSIST_BTN GetBuildAssistBtn()
	{
		return BUILD_ASSIST_BTN.NORMAL;
	}

	public void Rotate()
	{
	}

	private int GetChangeLayerCost()
	{
		return 0;
	}

	private int GetChangeLayerCost(CHANGE_LAYER_MODE mode)
	{
		return 0;
	}

	public int GetPreMatchingNum(ChipModelData modelData)
	{
		return 0;
	}

	public bool MyContains(int[] array, int value)
	{
		return false;
	}

	public void DrawEmptyHouse(Graphics g, float x, float y, int num)
	{
	}

	public void DrawReservationWedding(Graphics g, float x, float y, List<Citizen> citizenList)
	{
	}

	public void DrawCoupleList(Graphics g, float x, float y, int num)
	{
	}

	public void DrawParkMeeting(Graphics g, float x, float y, List<Citizen> citizenList)
	{
	}

	public void DrawPlantZone(Graphics g, float x, float y, bool isHervest)
	{
	}

	public void DrawSchool(Graphics g, float x, float y, bool isComplete)
	{
	}

	public void DrawRecruiting(Graphics g, float x, float y)
	{
	}

	public void DrawPTransport(Graphics g, float x, float y, int num)
	{
	}

	public void DrawSales(Graphics g, float x, float y, int sales)
	{
	}

	public void DrawRebuilding(Graphics g, float x, float y)
	{
	}

	public void DrawCombo(Graphics g, float x, float y)
	{
	}
}
