namespace data;

public class OwnerEventData : BaseData
{
	public int season_ { get; private set; }

	public int hour_ { get; private set; }

	public int rate_ { get; private set; }

	public bool once_ { get; private set; }

	public int ownerId_ { get; private set; }

	public int stockPriceHaveNum_ { get; private set; }

	public int[][] execScript_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
