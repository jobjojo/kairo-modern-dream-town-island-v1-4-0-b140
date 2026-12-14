using ext.util;

namespace data;

public class OwnerData : BaseData
{
	public string name_ { get; private set; }

	public int chipModelId_ { get; private set; }

	public int characterDataId_ { get; private set; }

	public int satisfactionMax_ { get; private set; }

	public EnumData.PersonalityGroup citizenPrsonalityGroup_ { get; private set; }

	public EnumData.PersonalityGroup citizenPersonalityGroup_ { get; private set; }

	public int hobbyId_ { get; private set; }

	public int[] commandCost_ { get; private set; }

	public string stockInfoText_ { get; private set; }

	public int[][] baseStockPrice_ { get; private set; }

	public int[] addSrockPriceRate_ { get; private set; }

	public int addStockPriceTwiceRate_ { get; private set; }

	public int[] haveStockMax_ { get; private set; }

	public int stockPriceChargeRate_ { get; private set; }

	public int stockPriceChargeBonusRate_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
