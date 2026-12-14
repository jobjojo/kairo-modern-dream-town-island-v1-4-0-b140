namespace data;

public class PointData : BaseData
{
	public enum ID
	{
		_1 = 0,
		_2 = 1,
		_3 = 2,
		_4 = 3
	}

	public string name_ { get; private set; }

	public int bootValue_ { get; private set; }

	public int price_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
