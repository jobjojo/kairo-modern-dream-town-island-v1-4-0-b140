namespace data;

public class TownMeetingData : BaseData
{
	public string name_ { get; private set; }

	public string arg_ { get; private set; }

	public bool isDummy_ { get; private set; }

	public int needCitizenNum_ { get; private set; }

	public int needAgreeNum_ { get; private set; }

	public int cost_ { get; private set; }

	public int[] paramList_ { get; private set; }

	public int carryRate_ { get; private set; }

	public int citizenPeriod_ { get; private set; }

	public int[][] termScript_ { get; private set; }

	public int modelId_ { get; private set; }

	public int[][] execScript_ { get; private set; }

	public string talk_ { get; private set; }

	public string word_ { get; private set; }

	public string successTalk_ { get; private set; }

	public string failedTalk_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
