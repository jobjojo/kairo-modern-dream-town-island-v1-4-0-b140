namespace data;

public class MapData : BaseData
{
	public string name_ { get; private set; }

	public int number_ { get; private set; }

	public int icon_ { get; private set; }

	public string fileName_ { get; private set; }

	public int[] pos_ { get; private set; }

	public int buildingMax_ { get; private set; }

	public bool isView_ { get; private set; }

	public bool isDbg_ { get; private set; }

	public int[][] areaPos_ { get; private set; }

	public string intro_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
