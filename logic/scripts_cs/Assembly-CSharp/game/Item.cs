using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Item : BaseGame, ISerializable
{
	public class Develop : BaseGame, ISerializable
	{
		public ItemData data_;

		public int progress_;

		public int progressMax_;

		public void Init(ItemData data, int progressMax)
		{
		}

		public int GetAddProgress(Citizen.Param[] paramList)
		{
			return 0;
		}

		public void AddProgress(int progress)
		{
		}

		public bool IsProgressMax()
		{
			return false;
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public ItemData data_;

	public int haveNum_;

	public const int HAVE_NUM_MAX = 99;

	public bool isFind_;

	public void Init(ItemData data)
	{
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

	public AreaBonusData.TYPE GetBonusType()
	{
		return AreaBonusData.TYPE.LAND_PRICE;
	}

	public bool IsPossibleUseChipModelItem(ChipModel chipModel)
	{
		return false;
	}

	public int GetPossibleUseItemNum(ChipModel chipModel = null)
	{
		return 0;
	}

	public bool IsPossibleUseCitizenItem(Citizen citizen)
	{
		return false;
	}

	public int GetPossibleUseItemNum(Citizen citizen)
	{
		return 0;
	}

	public bool Use(Citizen citizen, int itemNum)
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
