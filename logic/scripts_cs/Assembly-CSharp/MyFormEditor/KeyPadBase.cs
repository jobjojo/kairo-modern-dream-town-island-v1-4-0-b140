using System.Collections.Generic;
using UnityEngine;
using kairo.unity.ui;

namespace MyFormEditor;

public class KeyPadBase
{
	public enum BUTTON_ID
	{
		NONE = -1,
		LEFT = 0,
		DOWN = 1,
		RIGHT = 2,
		UP = 3,
		SELECT = 4,
		BACK = 5,
		MAX = 6
	}

	public enum SCREEN_ID
	{
		NONE = -1,
		YOKO_RIGHT = 0,
		YOKO_LEFT = 1,
		TATE = 2,
		MAX = 3
	}

	protected const int WAIT_FRAME_PAGE_BUTTON_FIRST = 10;

	protected const int WAIT_FRAME_PAGE_BUTTON = 2;

	private int touchCounter_;

	private Key.ID touchedKeyId_;

	private Key.STATE keyState_;

	private int buttonBetweenX_;

	private int buttonBetweenY_;

	private int minScreenWidth_;

	private int minScreenHeight_;

	private bool isRightForYokoScreen_;

	private Vector2Int plusPosYoko_;

	private Vector2Int plusPosTate_;

	public static Dictionary<SCREEN_ID, Dictionary<BUTTON_ID, int>> SebFrameId { get; }

	public static Dictionary<BUTTON_ID, Key.ID> KeyId { get; }

	public static Dictionary<SCREEN_ID, BUTTON_ID[][]> ButtonIds { get; }

	public Key.ID PressKeyId => Key.ID._0;

	public Key.STATE KeyState
	{
		get
		{
			return Key.STATE.CUSTOM_1;
		}
		set
		{
		}
	}

	public int ButtonBetweenX
	{
		get
		{
			return 0;
		}
		protected set
		{
		}
	}

	public int ButtonBetweenY
	{
		get
		{
			return 0;
		}
		protected set
		{
		}
	}

	public int MinScreenWidth
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int MinScreenHeight
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsRightForYokoScreen
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Vector2Int PlusPosYoko
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2Int PlusPosTate
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public virtual Key.ID Update()
	{
		return Key.ID._0;
	}

	public virtual void Draw(kairo.unity.ui.Graphics g, int leftX, int topY)
	{
	}
}
