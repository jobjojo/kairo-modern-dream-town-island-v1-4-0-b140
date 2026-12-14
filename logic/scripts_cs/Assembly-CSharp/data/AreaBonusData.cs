namespace data;

public class AreaBonusData : BaseData
{
	public enum TYPE
	{
		NONE = -1,
		LAND_PRICE = 0,
		POPULAR = 1,
		COMFORTABLE_LIVING = 2,
		MAX = 3
	}

	public static string[] TYPE_NAME;

	public static int VALUE_MAX;

	public int type_ { get; private set; }

	public int value_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
