using System.Collections.Generic;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;
using main;
using surface;

namespace ext.ui;

public class ScrollList
{
	public delegate List<object> SetList();

	public delegate int[] DrawItem(Graphics g, int x, int y, object obj, bool focus, int index, int touchType, int touchValue);

	public List<object> list_;

	public int showMax_;

	public int STEP_Y;

	public int div_;

	public int STEP_X;

	public int select_;

	public int scrollValue_;

	public bool touchCommandCnacel_;

	public float camX_;

	public float camY_;

	private Canvas canvas_;

	private AppData apdat_;

	private GameView view_;

	private int drawSlipScrollTmp_;

	private int drawHorizontallScrollTmp_;

	public bool[] slipScrollControlKeyState_;

	private int _slipScrollUpdateValueTmp_;

	private int _slipScrollUpdateSizeTmp_;

	internal Vector3D touchCameraSpeed_;

	internal Vector3D touchCameraDecimal_;

	internal FastVector touchCameraPoint_;

	internal bool touchDragCamera_;

	internal int[] touchDrugStart_;

	private int setCameraTmp_;

	public ScrollList(List<object> list, int showMax, int step, int div = 1, int stepX = 0)
	{
	}

	public ScrollList(SetList set, int showMax, int step, int div = 1, int stepX = 0)
	{
	}

	public ScrollList(Vector vec, int showMax, int step, int div = 1, int stepX = 0)
	{
	}

	private void Init(List<object> list, int showMax, int step, int div, int stepX)
	{
	}

	public void Update()
	{
	}

	public void ResetCamera()
	{
	}

	public void DrawList(Graphics g, int dx, int dy, int clipX, int clipY, int clipW, int clipH, DrawItem draw, bool isMark = false, bool enter = false, bool touch = true)
	{
	}

	public void DrawScrollBar(Graphics g, int x, int y, int h, bool drag = true, bool margin = true)
	{
	}

	public T GetSelectItem<T>()
	{
		return default;
	}

	public object GetSelectItem(int index)
	{
		return null;
	}

	internal void AddTouchSlipClick(Graphics g, int x, int y, int w, int h, int value)
	{
	}

	internal void AddTouchSlipClick(Graphics g, int x, int y, int w, int h, int value, bool isMark)
	{
	}

	internal void AddTouchSlipEnter(Graphics g, int x, int y, int w, int h, int value)
	{
	}

	internal void AddTouchSlipScroll(Graphics g, int x, int y, int w, int h, int step, int num, int showMax)
	{
	}

	internal void AddTouchSlipScroll(Graphics g, int x, int y, int w, int h, int step, int num, int showMax, int div)
	{
	}

	internal void DrawSlipScroll(Graphics g, int x, int y, int h, int listSize, int showMax)
	{
	}

	internal void DrawSlipScroll(Graphics g, int x, int y, int h, int listSize, int showMax, int focus)
	{
	}

	internal void DrawSlipScroll(Graphics g, int x, int y, int h, int listSize, int showMax, int focus, int scroll, int div)
	{
	}

	private int GetSlipScrollValue(int stepH)
	{
		return 0;
	}

	public void SlipScrollControl(int add)
	{
	}

	internal int SlipScrollControl(int listSize, int showMax, int stepH)
	{
		return 0;
	}

	internal int SlipScrollControl(int listSize, int showMax, int stepH, int div)
	{
		return 0;
	}

	internal int SlipScrollControl(int listSize, int showMax, int stepH, int div, int value)
	{
		return 0;
	}

	internal void SlipScrollUpdate(int listSize, int showMax, int stepH)
	{
	}

	internal void SlipScrollUpdate(int value, int listSize, int showMax, int stepH)
	{
	}

	internal void SlipScrollUpdate(int value, int listSize, int showMax, int stepH, int div)
	{
	}

	internal int SlipHorizontallScrollControl(int listSize, int showMax, int stepW)
	{
		return 0;
	}

	internal int SlipHorizontallScrollControl(int listSize, int showMax, int stepW, int div)
	{
		return 0;
	}

	internal int SlipHorizontallScrollControl(int listSize, int showMax, int stepW, int div, int value)
	{
		return 0;
	}

	internal void SlipHorizontallScrollUpdate(int listSize, int showMax, int stepW)
	{
	}

	internal void SlipHorizontallScrollUpdate(int listSize, int showMax, int stepW, int div)
	{
	}

	internal void SlipHorizontallScrollUpdate(int value, int listSize, int showMax, int stepW, int div)
	{
	}

	internal int GetSlipHorizontallScrollValue(int stepW)
	{
		return 0;
	}

	internal void DrawHorizontallScroll(Graphics g, int x, int y, int w, int listSize, int showMax)
	{
	}

	internal void DrawHorizontallScroll(Graphics g, int x, int y, int w, int listSize, int showMax, int div)
	{
	}

	internal void DrawHorizontallScroll(Graphics g, int x, int y, int w, int listSize, int showMax, int focus, int scroll, int div)
	{
	}

	private int _slipScrollControl(int listSize, int showMax, int stepH, int value, int div, bool VH)
	{
		return 0;
	}

	internal void ForceUpdateSlipScroll()
	{
	}

	private void _slipScrollUpdate(int value, int listSize, int showMax, int step, int div, bool VH)
	{
	}

	private int _getSlipScrollValue(int step, bool VH)
	{
		return 0;
	}

	internal void ResetSlipCameraValue()
	{
	}

	public void CameraUpdate()
	{
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	private void CameraClick(TouchComponent c, int x, int y)
	{
	}

	private void SetCamera(float x, float y)
	{
	}

	private void SetCamera(float x, float y, int value)
	{
	}
}
