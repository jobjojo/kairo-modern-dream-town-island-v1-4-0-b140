namespace data;

public class RivalData : BaseData
{
	public string familyName_ { get; private set; }

	public string name_ { get; private set; }

	public int nationality_ { get; private set; }

	public int gender_ { get; private set; }

	public int hobbyId_ { get; private set; }

	public int[] hobbyIdList_ { get; private set; }

	public int citizenLevelId_ { get; private set; }

	public int citizenId_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public bool CanJoin(int hobbyId)
	{
		return false;
	}
}
