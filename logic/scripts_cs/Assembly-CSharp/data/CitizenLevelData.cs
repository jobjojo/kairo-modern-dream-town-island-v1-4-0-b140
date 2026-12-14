namespace data;

public class CitizenLevelData : BaseData
{
	public enum COND_ID
	{
		TOTAL_GET_MONEY = 0,
		TOTAL_VISIT_NUM = 1,
		VEHICLE_NUM = 2,
		PET_NUM = 3,
		TOTAL_FRIENDS_NUM = 4,
		JOB_LICENSE_NUM = 5
	}

	public int expMax_ { get; private set; }

	public int livingBonus_ { get; private set; }

	public int livingBonusPts_ { get; private set; }

	public int[] livingCond_ { get; private set; }

	public int productMax_ { get; private set; }

	public int happinessMax_ { get; private set; }

	public int moneyMax_ { get; private set; }

	public int disatance_ { get; private set; }

	public int addPlantProgress_ { get; private set; }

	public int addBigPurchaseRate_ { get; private set; }

	public int bigPurchasePriceRate_ { get; private set; }

	public int[][] param_ { get; private set; }

	public static CitizenLevelData GetLevelMaxData()
	{
		return null;
	}

	public bool IsLevelMax()
	{
		return false;
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
