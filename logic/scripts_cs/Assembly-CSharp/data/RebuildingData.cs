using System.Collections.Generic;

namespace data;

public class RebuildingData : BaseData
{
	public enum COND_ID
	{
		BUILDING_LV = 0,
		CITIZEN_MONEY = 1,
		COMFORTABLE_LIVING = 2,
		POPULAR = 3,
		LAND_PRICE = 4,
		MAX = 5
	}

	public int number_ { get; private set; }

	public int beforeModelId_ { get; private set; }

	public int afterModelId_ { get; private set; }

	public int[] cost_ { get; private set; }

	public bool once_ { get; private set; }

	public bool isHouse_ { get; private set; }

	public int[] cond_ { get; private set; }

	public int period_ { get; private set; }

	public int ppl_ { get; private set; }

	public int range_ { get; private set; }

	public int condModelId_ { get; private set; }

	public int[] condModelIdList_ { get; private set; }

	public int hintTownRank_ { get; private set; }

	public int[] hintCost_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public int GetCond(COND_ID condId)
	{
		return 0;
	}

	public bool IsCondOK(COND_ID condId, int value)
	{
		return false;
	}

	public List<COND_ID> GetCheckIdList()
	{
		return null;
	}
}
