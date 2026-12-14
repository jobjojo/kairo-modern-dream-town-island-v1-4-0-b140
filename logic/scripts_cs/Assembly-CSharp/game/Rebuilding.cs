using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Rebuilding : BaseGame, ISerializable
{
	public RebuildingData data_;

	public bool dummy_;

	public bool isPossibleViewCond_;

	public int rebuildCount_;

	public const int REBUILD_COUNT_MAX = 9999;

	public void Init(RebuildingData data)
	{
	}

	public void AddRebuildCount()
	{
	}

	public bool IsPossiblePurchaseHint()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static List<Rebuilding> GetRebuildingList(ChipModelData modelData)
	{
		return null;
	}
}
