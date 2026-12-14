namespace data;

public class BuildingTargetData : BaseData
{
	public enum TYPE
	{
		NONE = -1,
		BUILDING_LEVEL = 0,
		LAND_PRICE = 1,
		POPULAR = 2,
		NATURE_NUM = 3,
		DECORATION_NUM = 4,
		NEIGHBOR_MODEL = 5,
		FLOOR_MODEL = 6
	}

	public int level_ { get; private set; }

	public int landPrice_ { get; private set; }

	public int popular_ { get; private set; }

	public int range_ { get; private set; }

	public int natureNum_ { get; private set; }

	public int decorationNum_ { get; private set; }

	public int neighborModelId_ { get; private set; }

	public int floorModelId_ { get; private set; }

	public new TYPE GetType()
	{
		return TYPE.BUILDING_LEVEL;
	}

	public string GetText()
	{
		return null;
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
