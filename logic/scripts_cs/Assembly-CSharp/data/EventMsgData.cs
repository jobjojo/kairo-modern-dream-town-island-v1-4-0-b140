namespace data;

public class EventMsgData : BaseData
{
	public enum ID
	{
		NEW_AREA = 0,
		COMFORTABLE_LIVING_UP = 4,
		RANKING_GO_NEXT = 5
	}

	public int timeline_ { get; private set; }

	public string text_ { get; private set; }

	public string args_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
