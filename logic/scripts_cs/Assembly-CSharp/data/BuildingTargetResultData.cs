namespace data;

public class BuildingTargetResultData : BaseData
{
	public enum ID
	{
		ADD_PRODUCT = 0,
		UNLOCK_RECRUIT = 1,
		UNLOCK_BUILD_PRICE = 2
	}

	public string name_ { get; private set; }

	public string text_ { get; private set; }

	public int iconFrame_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
