namespace data;

public class VehicleData : BaseData
{
	public enum CATEGORY
	{
		ROAD = 0,
		SKY = 1
	}

	public int category_ { get; private set; }

	public int speed_ { get; private set; }

	public int addDeistance_ { get; private set; }

	public int addDepth_ { get; private set; }

	public bool hasHead_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public bool isVehicleCategory(CATEGORY category)
	{
		return false;
	}

	public bool isUnlimitedDistance()
	{
		return false;
	}
}
