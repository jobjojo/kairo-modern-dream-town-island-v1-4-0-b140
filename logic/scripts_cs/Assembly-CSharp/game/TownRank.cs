using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class TownRank : BaseGame, ISerializable
{
	public class Cond : BaseGame, ISerializable
	{
		public TownRankCondData data_;

		public bool isComplete_;

		public void Init(TownRankCondData data)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public List<Cond> condList_;

	[NonSerialized]
	private int checkFrame_;

	public void Init()
	{
	}

	public void InitCondList(int rank)
	{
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

	public static bool IsPossibleRankUp()
	{
		return false;
	}

	public static long GetRankUpCondValue(TownRankCondData condData)
	{
		return 0L;
	}

	public static bool IsRankUpCondOK(TownRankCondData condData)
	{
		return false;
	}

	public static int GetCondCompleteNum()
	{
		return 0;
	}

	public static void TownRankUp()
	{
	}

	public static int GetTownRank()
	{
		return 0;
	}

	public static bool IsTownRankMax()
	{
		return false;
	}

	public static int GetTownRankMax()
	{
		return 0;
	}

	public static TownRankData GetTownRankData()
	{
		return null;
	}
}
