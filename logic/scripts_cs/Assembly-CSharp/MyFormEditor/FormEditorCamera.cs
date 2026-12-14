using System;
using System.Collections.Generic;
using UnityEngine;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace MyFormEditor;

public class FormEditorCamera
{
	public enum STATE
	{
		STAY = 0,
		MOVE = 1,
		ZOOM = 2,
		WAIT = 3
	}

	public const int MIN_CAMERA_X_IN_HOME = -180;

	public const int MAX_CAMERA_X_IN_HOME = 180;

	public const int MIN_CAMERA_Y_IN_HOME = -120;

	public const int MAX_CAMERA_Y_IN_HOME = 240;

	public const int MIN_CAMERA_SCALE = 50;

	public const int MAX_CAMERA_SCALE = 200;

	private const int PINCH_SACLE_PADDING = 40;

	public const int BASE_Y = 0;

	private float camX_;

	private float camY_;

	private float addX_;

	private float addY_;

	private float oldX_;

	private float oldY_;

	private float oldTouchCameraX_;

	private float oldTouchCameraY_;

	private float scale_;

	private bool isTouchedScreen_;

	private bool isTouchDragCamera_;

	private int viewW_;

	private FastVector touchCameraPoint_;

	private int pinchScaleValue_;

	private int screenWidth_;

	private State<STATE> state_;

	private List<FormEditorCameraStateData> listStateData_;

	public bool IsEnableMove { get; set; }

	public int MinScale { get; private set; }

	public int MaxScale { get; private set; }

	public int CamX => 0;

	public int CamY => 0;

	public float DragAddX => 0f;

	public float DragAddY => 0f;

	public float Scale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool IsTouchedScreen => false;

	public bool IsTouchDragCamera => false;

	public int MinX { get; set; }

	public int MaxX { get; set; }

	public int MinY { get; set; }

	public int MaxY { get; set; }

	public bool IsEnableControl { get; set; }

	public void Init(int maxScale, int minScale)
	{
	}

	public bool IsStay()
	{
		return false;
	}

	public bool IsStayOrWait()
	{
		return false;
	}

	public void AddStateMove(int x, int y)
	{
	}

	public void EndAddState()
	{
	}

	public void Update()
	{
	}

	private void StateStay()
	{
	}

	private bool StateMove(FormEditorCameraStateData stateData)
	{
		return false;
	}

	public void UpdateMaxLR()
	{
	}

	public Vector2? OnTouchCamera(TouchEvent e)
	{
		return null;
	}

	private void UpdatePinch(int pinch)
	{
	}

	private void SetScale(int scale)
	{
	}

	public void AddScale(int addScale)
	{
	}

	public void AddCameraPosition(int addX, int addY)
	{
	}

	public void AddX(int addX)
	{
	}

	public void SetX(int x)
	{
	}

	public void SetPos(int x, int y)
	{
	}

	public void UpdateLimitX()
	{
	}

	public void UpdateLimitY()
	{
	}

	public void AddY(int addY)
	{
	}

	public void SetY(int y)
	{
	}

	public void Draw(kairo.unity.ui.Graphics g)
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

	public int GetOffscreenWidth()
	{
		return 0;
	}

	public int GetOffscreenHeight()
	{
		return 0;
	}

	public bool CheckViewArea(int x = 0, int corrX = 0)
	{
		return false;
	}

	public void SaveOrLoad(IDisposable stream)
	{
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static float ClampMin(float val, float min)
	{
		return 0f;
	}

	public static float ClampMax(float val, float max)
	{
		return 0f;
	}
}
