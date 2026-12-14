namespace data;

public class ShopData : BaseData
{
	public enum TYPE
	{
		CHIPMODEL = 0,
		ITEM = 1
	}

	public int type_ { get; private set; }

	public int level_ { get; private set; }

	public int rality_ { get; private set; }

	public int dataId_ { get; private set; }

	public int costPointId_ { get; private set; }

	public int cost_ { get; private set; }

	public int stockNum_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}
}
