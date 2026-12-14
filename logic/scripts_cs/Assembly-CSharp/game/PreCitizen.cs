using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class PreCitizen : BaseGame, ISerializable
{
	public enum SPAWN
	{
		NONE = 0,
		FIRST = 1,
		SECOND = 2
	}

	public class VisitHistory : BaseGame, ISerializable
	{
		public ChipModelData modelData_;

		public int count_;

		public const int COUNT_MAX = 999;

		public void Init(ChipModelData modelData)
		{
		}

		public void AddCount()
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public CitizenData data_;

	public bool isUnlock_;

	public bool isFind_;

	public bool isReady_;

	public bool isAppear_;

	public bool isLiving_;

	public bool isSatisfactionMax_;

	public int satisfaction_;

	public List<VisitHistory> visitHistoryList_;

	public TrophyData trophyData_;

	public bool isHappinessMax_;

	public CitizenLevelData levelData_;

	public bool isVisible_;

	public void Init(CitizenData data)
	{
	}

	public void _update()
	{
	}

	public int GetImgId(CitizenData.IMG_ID_PARTS parts)
	{
		return 0;
	}

	public void Find()
	{
	}

	public bool IsSatisfactionMax()
	{
		return false;
	}

	public int GetSatisfactionMax()
	{
		return 0;
	}

	public void AddSatisfaction(int value)
	{
	}

	public void AddVisitHistory(ChipModelData modelData)
	{
	}

	public bool IsInviteCondOK(Map.Building building)
	{
		return false;
	}

	public SPAWN IsPossibleSpawn()
	{
		return SPAWN.NONE;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static void Update()
	{
	}
}
