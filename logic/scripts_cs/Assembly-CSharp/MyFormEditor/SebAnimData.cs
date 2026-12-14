using System;
using System.Collections.Generic;
using UnityEngine;
using kairo.unity.ui;

namespace MyFormEditor;

[Serializable]
public class SebAnimData
{
	public enum LayerId
	{
		NONE = -1,
		HEAD = 0,
		BODY = 1,
		FOOT = 2,
		MAX = 3
	}

	public static Dictionary<int, LayerId> DefaultLayerNum;

	[SerializeField]
	private int uId_;

	[SerializeField]
	private int enumId_;

	[SerializeField]
	private string idName_;

	[SerializeField]
	private string sebFilePath_;

	[SerializeField]
	private int sebId_;

	[SerializeField]
	private bool isFlip_;

	public int UId => 0;

	public int EnumId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string IdName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string SebFilePath
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int SebId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsFlip
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ResourceManager Res { get; private set; }

	public SebAnimData(int uid)
	{
	}

	public SebAnimData(ResourceManager res, int sebId, bool isFlip)
	{
	}
}
