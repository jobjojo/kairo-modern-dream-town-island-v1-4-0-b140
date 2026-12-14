namespace data;

public class HobbyData : BaseData
{
	public string name_ { get; private set; }

	public int cond_ { get; private set; }

	public int[] rate_ { get; private set; }

	public string[] balloonList_ { get; private set; }

	public int[] expMax_ { get; private set; }

	public int motionId_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public string GetBalloonText()
	{
		return null;
	}
}
