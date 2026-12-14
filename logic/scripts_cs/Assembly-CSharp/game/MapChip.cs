using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace game;

public class MapChip : MapChipBase, ISerializable
{
	public enum EFFECT
	{
		A_0 = 0,
		A_1 = 1,
		A_2 = 2,
		A_3 = 3,
		A_4 = 4,
		B_0 = 100,
		B_1 = 101,
		A_00_KANSEI = 200,
		A_00_SECCHI = 201,
		A_04_LV_UP = 202,
		B_01_KOUKA_ARI = 203,
		B_01_KOUKA_BATUGUN = 204,
		B_01_KOUKA_NASHI = 205,
		B_01_MINUS = 206
	}

	public class Coin : BaseGame, ISerializable
	{
		public AppData.Parabola parabola_;

		public int frame_;

		public void Init(AppData.Parabola parabola, int frame)
		{
		}

		public void Update()
		{
		}

		public static Seb GetSeb()
		{
			return null;
		}

		public static int GetMaxFrame()
		{
			return 0;
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Construct : BaseGame, ISerializable
	{
		public int constructLv_;

		public int constructTime_;

		public int constructTimeInterval_;

		public const int CONSTRUCT_LV_MAX = 3;

		public int frame_;

		public int layer_;

		public void Init(int constructTimeInterval)
		{
		}

		public bool isFinished()
		{
			return false;
		}

		public void Update()
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public POS basePos_;

	public Construct construct_;

	public int layer_;

	public const int LAYER_HIGHT = 12;

	public const int LAYER_MAX = 4;

	public int effectFrame_;

	public EFFECT effect_;

	public List<Coin> coinList_;

	[NonSerialized]
	public List<MapBase.StructPos> frontPosList_;

	public override void Reset()
	{
	}

	public void Replace(int topModelID, int flip, int turn, Construct construct)
	{
	}

	public override void Update()
	{
	}

	public void Update2()
	{
	}

	public override int GetDrawY()
	{
		return 0;
	}

	public override int GetDrawZ()
	{
		return 0;
	}

	public bool isModelType(ChipModelData.TYPE type)
	{
		return false;
	}

	public bool isConstructing()
	{
		return false;
	}

	public void StartConstruct(int constructTimeInterval)
	{
	}

	public void StopConstruct()
	{
	}

	public bool isEffecting()
	{
		return false;
	}

	public int GetEffectFrameMax()
	{
		return 0;
	}

	public Res.RESEFFECT_SEB GetEffectSebId()
	{
		return Res.RESEFFECT_SEB.KIRARIN_0;
	}

	public Res.RESEFFECT_IMG GetEffectImg()
	{
		return Res.RESEFFECT_IMG.KIRARIN_0;
	}

	public void StartEffect(EFFECT effect)
	{
	}

	public void StopEffect()
	{
	}

	public int GetSize()
	{
		return 0;
	}

	public void AddLayer(int value)
	{
	}

	public bool isLayerBottom()
	{
		return false;
	}

	public bool isLayerMax()
	{
		return false;
	}

	public void ResetLayer()
	{
	}

	public void AddCoin(int num, int x, int y)
	{
	}

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
