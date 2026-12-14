using System.Collections.Generic;

namespace data;

public class ProductData : BaseData
{
	public enum ID
	{
		HELI = 107,
		MEDICINE = 222,
		PHONE = 306,
		LETTER = 324
	}

	public enum TYPE
	{
		PET = 0,
		VEHICLE = 1,
		FOOD = 2,
		GOODS = 3,
		MAX = 4
	}

	public enum RARE
	{
		N = 0,
		R = 1,
		SR = 2,
		SSR = 3,
		UR = 4
	}

	public static List<List<ProductData>> typeDataList_;

	public string name_ { get; private set; }

	public int type_ { get; private set; }

	public string res_ { get; private set; }

	public int imgId_ { get; private set; }

	public int sebId1_ { get; private set; }

	public int sebId2_ { get; private set; }

	public int dataId_ { get; private set; }

	public bool isLimited_ { get; private set; }

	public int[] rate_ { get; private set; }

	public int cost_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public static ProductData GetData(int id)
	{
		return null;
	}

	public static List<ProductData> GetTypeDataList(TYPE type)
	{
		return null;
	}

	public bool IsType(TYPE type)
	{
		return false;
	}

	public TYPE GetProductType()
	{
		return TYPE.PET;
	}

	public T GetTypeData<T>()
	{
		return default;
	}

	public string GetName()
	{
		return null;
	}
}
