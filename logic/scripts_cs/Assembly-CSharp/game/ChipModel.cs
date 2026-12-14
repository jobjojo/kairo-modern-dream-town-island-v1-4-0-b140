using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class ChipModel : BaseGame, ISerializable
{
	public enum BUILD_TYPE
	{
		UNLIMITED = 0,
		STOCK = 1,
		BUILD_COST = 2,
		NONE = 3
	}

	public struct VisitPriceDetail(int basePrice, int workerBonus, int itemBonus, int buildingRankBonus, int popularBonus, int actualPrice)
	{
		public int BasePrice = 0;

		public int WorkerBonus = 0;

		public int ItemBonus = 0;

		public int BuildingRankBonus = 0;

		public int PopularBonus = 0;

		public int ActualPrice = 0;
	}

	public ChipModelData data_;

	public BuildingRankData rankData_;

	public int rankExp_;

	public int haveNum_;

	public const int HAVE_NUM_MAX = 99;

	public int buildCount_;

	public const int BUILD_COUNT_MAX = 9999;

	public int visitNum_;

	public const int VISIT_NUM_MAX = 9999;

	public int[] areaBonus_;

	public int visitPrice_;

	public const int VISIT_PRICE_MAX = 999;

	public bool isFind_;

	public bool isNew_;

	public bool isNewBuilding_;

	public bool isPossibleBuildCost_;

	public bool isExecuteAdvice_;

	public int totalSales_;

	public const int SALES_MAX = 999999999;

	public BuildingLevelData levelData_;

	public int exp_;

	public const int LEVEL_MIN = 1;

	public int targetIndex_;

	public bool dummy_;

	public bool isReceivedTargetReward_;

	public bool isVisible_;

	[NonSerialized]
	public static int allBuildingTargetNum_;

	public void Init(ChipModelData data)
	{
	}

	private void _executeMonthlyEvent()
	{
	}

	private void _executeYearlyEvent()
	{
	}

	public string GetName()
	{
		return null;
	}

	public int GetBuildCost()
	{
		return 0;
	}

	public BUILD_TYPE GetBuildType()
	{
		return BUILD_TYPE.UNLIMITED;
	}

	public int GetAllHaveNum()
	{
		return 0;
	}

	public void AddHaveNum(int num)
	{
	}

	public void SetHaveNum(int num)
	{
	}

	public void Find()
	{
	}

	public void AddBuildCount()
	{
	}

	public bool HasRank()
	{
		return false;
	}

	public bool IsRankMax()
	{
		return false;
	}

	public void RankUp()
	{
	}

	public int GetCondParamValueToGetExp()
	{
		return 0;
	}

	public bool HasBonus(AreaBonusData.TYPE bonusType)
	{
		return false;
	}

	public bool IsReceiveBonus()
	{
		return false;
	}

	public bool IsBonusMax(AreaBonusData.TYPE bonusType)
	{
		return false;
	}

	public void AddBonus(AreaBonusData.TYPE bonusType, int value)
	{
	}

	public int GetBonus(AreaBonusData.TYPE bonusType)
	{
		return 0;
	}

	public int GetBonusMax(AreaBonusData.TYPE bonusType)
	{
		return 0;
	}

	public bool IsVisitPriceMax()
	{
		return false;
	}

	public void AddVisitPrice(int value)
	{
	}

	public VisitPriceDetail GetVisitPriceDetail()
	{
		return default;
	}

	public int GetVisitPriceMax()
	{
		return 0;
	}

	public void AddSales(int value)
	{
	}

	private void InitLevel()
	{
	}

	public int GetLevel()
	{
		return 0;
	}

	public BuildingLevelData GetLevelData()
	{
		return null;
	}

	public void AddExp(int exp)
	{
	}

	public void LevelUp()
	{
	}

	public void SetLevel(BuildingLevelData levelData)
	{
	}

	public bool IsLevelLimited()
	{
		return false;
	}

	public bool IsLevelMax()
	{
		return false;
	}

	public int GetLevelLimited()
	{
		return 0;
	}

	public int GetNextExp()
	{
		return 0;
	}

	public int GetRemainExp()
	{
		return 0;
	}

	public int GetRemainTargetNum()
	{
		return 0;
	}

	public List<ProductData> GetUnlockProductList()
	{
		return null;
	}

	public int GetBuildingTargetCompleteNum()
	{
		return 0;
	}

	public bool IsReceivedTargetReward(BuildingTargetResultData.ID id)
	{
		return false;
	}

	public bool IsPossibleBuildCost()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static ChipModel GetInstance(int id)
	{
		return null;
	}

	public static void ExecuteMonthlyEvent()
	{
	}

	public static void ExecuteYearlyEvent()
	{
	}

	public static int GetRankMax()
	{
		return 0;
	}

	public static int GetTotalBuildCount()
	{
		return 0;
	}

	public static int GetTotalBuildingTargetCompleteNum()
	{
		return 0;
	}
}
