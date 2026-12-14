namespace data;

public class TownRankData : BaseData
{
	public string name_ { get; private set; }

	public int[] condList_ { get; private set; }

	public int preCitizenRate_ { get; private set; }

	public int citizenMax_ { get; private set; }

	public int feverMax_ { get; private set; }

	public bool[] weatherList_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
