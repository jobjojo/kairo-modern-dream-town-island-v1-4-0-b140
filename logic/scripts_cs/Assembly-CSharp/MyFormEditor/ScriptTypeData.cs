using System;
using UnityEngine;
using form.Script;

namespace MyFormEditor;

[Serializable]
public class ScriptTypeData
{
	public enum MOVE_TYPE
	{
		スピードを指定 = 0,
		フレームを指定して等速 = 1,
		フレームを指定して滑らか = 2
	}

	[SerializeField]
	private int uId_;

	[SerializeField]
	private bool isVisible_;

	[SerializeField]
	private string name_;

	[SerializeField]
	private string sebAnimName_;

	[SerializeField]
	private string sebAnimNameU_;

	[SerializeField]
	private bool isWaitSebLoop_;

	[SerializeField]
	private int maxSebLoopNumForWait_;

	[SerializeField]
	private bool isMove_;

	[SerializeField]
	private float moveSpeed_;

	[SerializeField]
	private bool isSpin_;

	[SerializeField]
	private int spinRadiusX_;

	[SerializeField]
	private int spinRadiusY_;

	[SerializeField]
	private int spinFrameNum_;

	[SerializeField]
	private int spinNum_;

	[SerializeField]
	private bool isShowFukidashi_;

	[SerializeField]
	private int frameNumFukidashi_;

	[SerializeField]
	private int fukidashiPlusX_;

	[SerializeField]
	private int fukidashiPlusY_;

	[SerializeField]
	private MOVE_TYPE moveType_;

	[SerializeField]
	private int maxFrame_;

	[NonSerialized]
	private ScriptData.SEB_ID sebAnimId_;

	[NonSerialized]
	private ScriptData.SEB_ID sebAnimIdU_;

	public int UId => 0;

	public bool IsVisible
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string SebAnimName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string SebAnimNameU
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsWaitSebLoop
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int MaxSebLoopNumForWait
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsMove
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float MoveSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool IsSpin
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int SpinRadiusX
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int SpinRadiusY
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int SpinFrameNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int SpinNum
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsShowFukidashi
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int FrameNumFukidashi
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int FukidashiPlusX
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int FukidashiPlusY
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public MOVE_TYPE MoveType
	{
		get
		{
			return MOVE_TYPE.スピードを指定;
		}
		set
		{
		}
	}

	public int MaxFrame
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ScriptData.SEB_ID SebAnimId
	{
		get
		{
			return ScriptData.SEB_ID.MAX;
		}
		set
		{
		}
	}

	public ScriptData.SEB_ID SebAnimIdU
	{
		get
		{
			return ScriptData.SEB_ID.MAX;
		}
		set
		{
		}
	}

	public ScriptTypeData(int uid)
	{
	}

	public ScriptTypeData(ScriptData.SEB_ID sebAnimId, bool isMove, float moveSpeed, bool isShowFukidashi, int frameNumFukidashi, int fukidashiPlusX, int fukidashiPlusY, int spinNum = 0, int spinFrame = 0, int spinRadiusX = 0, int spinRadiusY = 0, MOVE_TYPE moveType = MOVE_TYPE.スピードを指定, int maxFrame = 0, ScriptData.SEB_ID sebAnimIdU = ScriptData.SEB_ID.NONE, int maxSebLoopNumForWait = -1)
	{
	}
}
